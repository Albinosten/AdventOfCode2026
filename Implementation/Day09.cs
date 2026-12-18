using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Implementation
{
	public class Day09
	{
		public long First(List<string> input)
		{
			var board = this.GetDeterminedBoard(input);
			return CalculateResult(board);
		}
		private bool ShouldAddd(Dictionary<Point2DKey, Point2D> map, Point2DKey nextValue)
		{

			foreach (var value in map.Where(x => x.Value.CanGuess))
			{
				if(value.Value.Neighbours.All(x => GetValue(x.Neighbour.C) > 0) && this.GetLinked(value.Value, map).Count != 2)
				{
					return false;
				}
			}


			var start = map[nextValue];
			var current = start;
			Point2D previous = null;
			var newVisited = new HashSet<Point2DKey>() { start.Key};

			while(true)
			{
				var next = GetLinked(current, map).FirstOrDefault(x => x != previous);
				if(next == start)
				{
					if (newVisited.Count == map.Count(x => x.Value.C != '#'))
					{
						return true;
					}
					return false;
				}
				if(next == null)
				{
					return true;
				}
				if(!newVisited.Add(next.Key))
				{
					return true;
				}
				previous = current;
				current = next;
			}
		}

		private List<Point2D> GetLinked(Point2D p, Dictionary<Point2DKey, Point2D> map, bool acceptDots = false)
		{
			var directions = Day09Helper.GetDirections(p.C);
			var result = new List<Point2D>();
			foreach (var neighbour in map[p.Key].Neighbours)
			{
				if (!directions.Contains(neighbour.orientation) || !map.TryGetValue(neighbour.Neighbour.Key, out var n))
				{
					continue;
				}
				if ((GetValue(n.C) > 0 || acceptDots && n.C == '.' )&& Day09Helper.GetDirections(n.C).Contains(neighbour.orientation.GetOposite()))
				{
					result.Add(n);
				}
			}
			return result;
		}
		private class QueueComparer : IComparer<int>
		{
			public int Compare(int x, int y)
			{
				if(x > y) return -1;
				if(x < y) return 1;
				return 0;
			}

		}


		public async Task<long> Second(List<string> input)
		{
			var board = this.GetDeterminedBoard(input);

			var guessingValues = new[] { '|', '-', 'F', '7', 'L', 'J', };
			//var stack = new ConcurrentStack<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)>();
			var stack = new ConcurrentBag<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)>();

			var n = this.Clone(board);
			var v = new HashSet<Point2DKey>{};
			long maxResult = 0L;
			this.Push(stack, (n[Point2DKey.Create(0, 0)], v, n));
			this.Print(board, board.Keys.First());

			var minUnmarked = int.MaxValue;
			long c = 0;

			var stopwatch = new Stopwatch();
			stopwatch.Start();


			Action run = () =>
			{
				while (stack.Count > 0)
				{
					var tries = 3;
					if (tries > 0 && this.TryPop(stack, out var s))
					{
						Interlocked.Increment(ref c);
						if (c % 10000 == 0)
						{
							if(c%100000 == 0)
							{
								this.Print(s.map, s.current.Key);
							}
							//Console.WriteLine("Priority: " + priority);
							//Console.WriteLine("Queue count: " + queue.Count);
							Console.WriteLine("tries: " + c + "	Time: " + stopwatch.Elapsed.ToString("hh\\:mm\\:ss\\.ff")) ;

						}
						if (!s.visited.Contains(s.current.Key))// && CalculateResult(s.map) >= maxResult)//lägga till o kolla antal olösta? kan potentiellt bli om man hittar en enkel lösning först 
						{
							if (s.current.C != '.' && AllConnected(s.map, s.current.Key))
							{
								var score = this.CalculateResult(s.map);
								if (score > maxResult) //small best result 662985 big best result 2663193
								{
									this.Print(s.map, s.current.Key);
									Console.WriteLine("Found one result: " + score);
									maxResult = score;
									stack.Clear();
								}
							}
							else if (s.current.C != '.')
							{
								var neighbours = this.GetLinked(s.current, s.map, true)
									.Where(x => !s.visited.Contains(x.Key))
									.ToList();

								foreach (var neighbour in neighbours)
								{
									var newMap = s.map;
									var newCurrent = newMap[neighbour.Key];
									var newVisited = s.visited.ToHashSet();
									newVisited.Add(s.current.Key);

									//queue.Enqueue((newCurrent, newVisited, newMap, CalculateResult(newMap)), newVisited.Count);
									this.Push(stack,(newCurrent, newVisited, newMap));
								}
							}
							else
							{
								var unmarked = s.map.Count(x => x.Value.CanGuess);
								if (unmarked < minUnmarked)
								{
									minUnmarked = unmarked;
									Console.WriteLine("Count of unmarked: " + unmarked + "	queue size: " + stack.Count + "	tries: " + c + "	time: " + stopwatch.Elapsed.ToString("hh\\:mm\\:ss\\.ff"));
								}

								var newValues = guessingValues
										.Where(s.current.CanFit)
										.ToList();
								foreach (var value in newValues)
								{

									var newMap = this.Clone(s.map);
									var newCurrent = newMap[s.current.Key];
									newCurrent.C = value;
									//if (this.ShouldAddd(s.map, s.current.Key))
									if (this.ShouldAddd(newMap, s.current.Key))
									{
										//queue.Enqueue((newCurrent, newVisited, newMap, CalculateResult(newMap)), newVisited.Count);
										var newVisited = s.visited.ToHashSet();
										this.Push(stack, (newCurrent, newVisited, newMap));
									}
								}
							}
						}
					}
					else
					{
						Thread.Sleep(500);
						tries--;
					}
				}
			};

			var tasks = new Task[Environment.ProcessorCount];
			for (int i = 0; i < tasks.Length; i++)
			{
				tasks[i] = Task.Factory.StartNew(run);
			}
			await Task.WhenAll(tasks);

			if (stack.Count > 0) 
			{
				throw new Exception("Did not run all tasks");
			}
			return maxResult;
		}

		private bool ValidateNewNumber(Point2D current, Dictionary<Point2DKey, Point2D> map)
		{
			foreach (var nKey in current.Neighbours.Select(x => x.Neighbour.Key))
			{
				var neighbour = map[nKey];
				var c = neighbour
					.Neighbours
					.Where(x => Day09Helper.GetDirections(x.Neighbour.C).Contains(x.orientation.GetOposite()))
					.Where(x => GetValue(x.Neighbour.C) > 0)
					.ToList();

				if(c.Count > 2)
				{
					//this.Print(map, current.Key);
					return false;
				}

			}
			return true;
		}
		private bool TryPop(ConcurrentStack<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)> stack, out (Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map) result)
		{
			return stack.TryPop(out result);
		}
		private void Push(ConcurrentStack<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)> stack, (Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map) value)
		{
			stack.Push(value);
		}
		private bool TryPop(ConcurrentBag<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)> stack, out (Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map) result)
		{
			return stack.TryTake(out result);
		}
		private void Push(ConcurrentBag<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)> stack, (Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map) value)
		{
			stack.Add(value);
		}

		private Dictionary<Point2DKey, Point2D> GetDeterminedBoard(List<string> input)
		{
			var board = this.Parse(input);
			var guessingValues = new[]{'|','-','F','7','L','J',};

			bool any = true;
			long totalCount = 0L;
			while (any)
			{
				any = false;
				var canGuesses = board.Values.Where(x => x.CanGuess).ToList();
				for(int i = 0; i < canGuesses.Count;i++)
				{
					totalCount++;
					var point = canGuesses[i];
					var newValues = guessingValues
						.Where(point.CanFit)
						.ToList();

					if (newValues.Count == 1)
					{
						point.C = newValues[0];
						any = true;
					}
				}
			}

			return board;
		}

		private bool AllConnected(Dictionary<Point2DKey, Point2D> board, Point2DKey startValue)
		{
			foreach (var item in board.Values)
			{
				var directions = Day09Helper.GetDirections(item.C);
				if (!item
					.Neighbours
					.Where(x => directions.Contains(x.orientation))
					.All(x => GetValue(x.Neighbour.C) >0))
				{
					return false;
				}
			}

			var visited = new HashSet<Point2DKey>();
			Point2D current = board[startValue];
			var guessingValues = new[] { '|', '-', 'F', '7', 'L', 'J', };

			while (current != null)
			{
				visited.Add(current.Key);

				var nextKey = current.Neighbours
					.Where(x => !visited.Contains(x.Neighbour.Key))
					.Where(x => Day09Helper.GetDirections(board[x.Neighbour.Key].C).Contains(x.orientation.GetOposite()))
					.Select(x => x.Neighbour.Key)
					.FirstOrDefault()
					;
				if (nextKey != null)
				{
					current = board[nextKey];
				}
				else
				{
					break;
				}

			}
			if(board.Where(x => guessingValues.Contains( x.Value.C)).All(x => visited.Contains(x.Key)))
			{
				//this.Print(board, current.Key);

				return true;
			}


			return false;
		}
		private long CalculateResult(Dictionary<Point2DKey, Point2D> board)
		{
			var result = 0L;
			foreach (var item in board)
			{
				result += GetValue(item.Value.C) * (item.Key.Y + 1 + item.Key.X * 1000);
			}
			return result;
		}
		public int GetValue(char c) => c switch
		{
'|' => 2 ,
'-' => 3 ,
'F' => 5 ,
'7' => 7 ,
'L' => 11 ,
'J' => 13 ,
_ => 0
		};

		public void Print(Dictionary<Point2DKey, Point2D> map, Point2DKey current)
		{
			Console.WriteLine("");
			Console.WriteLine("*****************");
			var size = Math.Sqrt( map.Count);
			for (int y = 0; y < size; y++) 
			{
				Console.WriteLine();
				for (int x = 0; x < size; x++)
				{
					var key = Point2DKey.Create(x, y);
					if(map.ContainsKey(key))
					{
						if (key == current)
						{

							Console.ForegroundColor = ConsoleColor.Blue;
						}
						else
						{
							Console.ForegroundColor = ConsoleColor.White;

						}
						Console.Write(PrittyText( map[key].C));
					}
				}
			}
			Console.WriteLine("");
		}
		private char PrittyText(char c) => c switch
		{
			'L' => '└',
			'|' => '│',
			'-' => '─',
			'F' => '┌',
			'7' => '┐',
			'J' => '┘',
			_ => c,
		};

		public Dictionary<Point2DKey, Point2D> Clone(Dictionary<Point2DKey, Point2D> map)
		{
			var result = new Dictionary<Point2DKey, Point2D>();
			foreach (var item in map)
			{
				var point = Point2D.Create(item.Value.X, item.Value.Y);
				point.C = item.Value.C;
				result.Add(item.Key, point);
			}
			foreach (var row in result.Values)
			{
				//foreach (var v in map[row.Key].Neighbours)
				for(int i = 0; i < 4;i++)
				{
					var v = map[row.Key].Neighbours[i];
					if (v.Neighbour.C == 'X')
					{
						row.Neighbours.Add((Point2D.CreateOutOfBounds(), v.orientation));
					}

					else
					{
						row.Neighbours.Add((result[v.Neighbour.Key], v.orientation));
						
					}
				}
			}


			return result;
		}
		public Dictionary<Point2DKey, Point2D> Parse(List<string> input)
		{
			var result = new Dictionary<Point2DKey ,Point2D>();

			for(int y = 0; y < input.Count;y++)
			{
				var row = input[y];
				for(int x = 0; x < input.Count;x++)
				{
					var v = row[x];
					var point = Point2D.Create(x, y);
					point.C = v;
					result.Add(point.Key,point);
				}
			}
			foreach(var row in result.Values)
			{
				foreach(var v in row.Key.GetNeighbours())
				{
					if(result.ContainsKey(v.key))
					{
						row.Neighbours.Add((result[v.key], v.orientation));
					}
					else
					{
						row.Neighbours.Add((Point2D.CreateOutOfBounds(), v.orientation));
					}
				}
			}

			return result;
		}

	}
	public record Point2DKey
	{

		public int X { get; private set; }
		public int Y { get; private set; }
		public static Point2DKey Create(int x, int y) => new Point2DKey() { X = x, Y = y };
	}
	/*
# is an obstruction; no traces can pass through this tile.
. is a damaged trace. A trace clearly was supposed to be here, but you can't tell what shape it needs to be.
| is a vertical trace. It connects to the tiles above and below it.
- is a horizontal trace. It connects to its left and right.
The last four types of tiles are all corner-shaped traces:
F connects to the tile below it and the tile to the right.
7 connects to the tile below it and the tile to the left.
L connects to the tile above it and the tile to the right.
J connects to the tile above it and the tile to the left.
*/
	public class Point2D
	{
		public char C { get; set; }
		public int X { get; private set; }
		public int Y { get; private set; }
		public List<(Point2D Neighbour, Orientation orientation)> Neighbours { get; set; }
		public bool CanGuess => this.C == '.' && this.Neighbours.Any(x => x.Neighbour.C != '.');

		private Point2DKey key;
		public Point2DKey Key => key ??= Point2DKey.Create(this.X,this.Y);
		public bool CanFit(char c)
		{
			var directions = Day09Helper.GetDirections(c);
			foreach (var direction in new[] { Orientation.Down, Orientation.Up, Orientation.Right, Orientation.Left }) 
			{
				var n = this.Neighbours.SingleOrDefault(x => x.orientation == direction);
				var neighbourDirections = Day09Helper.GetDirections(n.Neighbour.C);
				if(directions.Contains(direction))
				{
					if (!neighbourDirections.Contains(direction.GetOposite()))
					{
						return false;
					}
				}
				else
				{
					if(n.Neighbour.C != '.'&& n.Neighbour.C != '#' && neighbourDirections.Contains(direction.GetOposite()))
					{
						return false;
					}
				}


			}
			return true;
		}

		public Point2D()
		{
			this.Neighbours = new(4);
		}
		public static Point2D Create(int x, int y) => new() { X = x, Y = y };
		public static Point2D CreateOutOfBounds() => new() { C = 'X'};
	}
	public class Day09Helper
	{
		public static List<Orientation> GetDirections(char c) => c switch
		{
			'|' => [Orientation.Up, Orientation.Down],
			'-' => [Orientation.Right, Orientation.Left],
			'F' => [Orientation.Right, Orientation.Down],
			'7' => [Orientation.Left, Orientation.Down],
			'L' => [Orientation.Right, Orientation.Up],
			'J' => [Orientation.Left, Orientation.Up],
			//'#' => [Orientation.Down, Orientation.Up, Orientation.Right, Orientation.Left],
			'#' => [],
			'.' => [Orientation.Down, Orientation.Up, Orientation.Right, Orientation.Left],
			//'.' => [],
			'X' => [],
			
			_ => throw new NotImplementedException(),
		};
	}
}
