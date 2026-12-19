using System.Collections;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Implementation
{
	public class Day09
	{
	private Dictionary<char,List<Orientation>> Directions{ get; set; }
	private char[] guessingValues = new[] { '|', '-', 'F', '7', 'L', 'J', };
		private Random random;
		public Day09()
		{
			this.Directions = new Dictionary<char, List<Orientation>>() 
			{
				{'|' ,[Orientation.Up, Orientation.Down]},
				{'-', [Orientation.Right, Orientation.Left]},
				{'F', [Orientation.Right, Orientation.Down]},
				{'7', [Orientation.Left, Orientation.Down]},
				{'L', [Orientation.Right, Orientation.Up]},
				{'J', [Orientation.Left, Orientation.Up]},
				{'#', []},
				{'.', [Orientation.Down, Orientation.Up, Orientation.Right, Orientation.Left]},
				{'X', []},
			};
			this.random = new Random();

		}
		public long First(List<string> input)
		{
			var board = this.GetDeterminedBoardNew(input);
			return CalculateResultNew(board);
		}
		


		public async Task<long> Second(List<string> input)
		{
			var board = this.GetDeterminedBoardNew(input);

			
			//var stack = new ConcurrentStack<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)>();
			//var stack = new ConcurrentBag<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)>();
			var stack = new ConcurrentStack<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)>();
			//var stack = new ConcurrentBag<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)>();

			var n = this.Clone(board);
			var v = new HashSet<(int x, int y)> {};
			long maxResult = 0L;
			this.PushNew(stack, ((0, 0), v, n));
			//this.Print(board, board.Keys.First());

			var minUnmarked =int.MaxValue;
			long count = 0;

			var stopwatch = new Stopwatch();
			stopwatch.Start();
			int busy = 0;
			var resultingMap = new Dictionary<(int x, int y), char>();

			Action run = () =>
			{
				var spin = new SpinWait();
				while (true)
				{
					Interlocked.Increment(ref busy);
					if (this.TryPopNew(stack, out var s))
					{
						Interlocked.Increment(ref count);
						if(count %1000==0)
						{
							if(stack.Count>10000)
							{
								stack.Clear();
							}
						}
						if (count % 10000 == 0)
						{
							if(count %500000 == 0)
							{
								this.PrintNew(s.map, s.current);
							}
							Console.WriteLine("Count of unmarked: " + minUnmarked + "	tries: " + count + "	stack count: " + stack.Count + "	time: " + stopwatch.Elapsed.ToString("hh\\:mm\\:ss\\.ff"));

						}
						if (!s.visited.Contains(s.current))// && CalculateResult(s.map) >= maxResult)//lägga till o kolla antal olösta? kan potentiellt bli om man hittar en enkel lösning först 
						{
							var c = this.GetValue(s.current, s.map);
							if (c != '.' && AllConnectedNew(s.map, s.current))
							{
								var score = this.CalculateResultNew(s.map);
								if (score > maxResult) //small best result 662985 big best result 2663193
								{
									stack.Clear();
									Thread.Sleep(500);
									//this.PrintNew(s.map, s.current);
									resultingMap = s.map;
									Console.WriteLine("Found one result: " + score);
									maxResult = score;
								}
							}
							else if (c != '.')
							{
								var neighbours = this.GetLinkedNew(s.current, s.map, true)
									.Where(x => !s.visited.Contains(x))
									.ToList();

								foreach (var neighbour in neighbours)
								{
									var newMap = this.Clone(s.map);
									var newVisited = s.visited.ToHashSet();
									newVisited.Add(s.current);

									this.PushNew(stack,(neighbour, newVisited, newMap));
								}
							}
							else
							{
								var unmarked = s.map.Count(x => x.Value == '.');
								if (unmarked < minUnmarked)
								{
									minUnmarked = unmarked;
									if(minUnmarked<70)this.PrintNew(s.map, s.current);
									Console.WriteLine("Count of unmarked: " + unmarked + "	tries: " + count + "	stack count: " + stack.Count +  "	time: " + stopwatch.Elapsed.ToString("hh\\:mm\\:ss\\.ff"));
								}

								var newValues = guessingValues
										.Where(x => this.CanFitNew(s.current, x, s.map))
										.ToList();
								if (false)
								//if (this.SolveSmallCluster(stack, (s.current, s.visited.ToHashSet(), this.Clone(s.map))))
								{

								}
								else
								{
									foreach (var value in newValues)
									{
										var newMap = this.Clone(s.map);
										newMap[s.current] = value;


										if (this.SolveSmallCluster(stack, (s.current, s.visited.ToHashSet(), this.Clone(newMap))))
										{

										}
										else
											if (this.ShouldAddNew(newMap, s.current))
										{
											var changed = this.GetDeterminedBoardNew(newMap);
											var changedIsOkey = changed.Select(x => this.ShouldAddNew(newMap, x)).ToList();

											if (changedIsOkey.All(x => x == true))
											{
												var newVisited = s.visited.ToHashSet();
												this.PushNew(stack, (s.current, newVisited, newMap));
											}
										}
									}
								}
							}
						}
						Interlocked.Decrement(ref busy);
					}
					else
					{
						Interlocked.Decrement(ref busy);
						if(Volatile.Read(ref busy) == 0 && stack.IsEmpty)
						{
							break;
						}
						spin.SpinOnce();
					}
				}
		};

		var tasks = new Task[Environment.ProcessorCount];
			for (int i = 0; i<tasks.Length; i++)
			{
				tasks[i] = Task.Factory.StartNew(run);
			}
			await Task.WhenAll(tasks);

			if (stack.Count > 0) 
			{
				throw new Exception("Did not run all tasks");
			}
			this.PrintNew(resultingMap, resultingMap.First().Key);
			return maxResult;
		}

		private bool SolveSmallCluster(ConcurrentStack<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)> stack, ((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map) s)
		{
			var anyPushed = false;
			var clusterSize = 8;
			var clusters = this.GetClusters(s.map)
				.Where(x => x.Count <= clusterSize)
				.OrderBy(x => x.Count)
				//.Take(3)
				.ToList();
				if(clusters.Count>1)
				{

					var first = clusters.First();
			
					var indexes = Enumerable.Range(0,1).Select(x => this.random.Next(0, clusters.Count));
					clusters = clusters.Where(x => indexes.Contains(clusters.IndexOf(x))).ToList();
					clusters.Add(first);
				}

			var resultingMap = this.Clone(s.map);
			foreach (var cluster in clusters.Distinct())
			{
				var clusterPossibilities = 0;
				var clusterPossibilityMap = this.Clone(s.map);

				var clusterStack = new Stack<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)>();
				var newMap = this.Clone(s.map);

				clusterStack.Push((cluster.First(), new HashSet<(int x, int y)>(), newMap));
				if(anyPushed)
				{
					continue;
				}
				while (clusterStack.TryPop(out var cl))
				{
					var newClusterValues = guessingValues
						.Where(x => this.CanFitNew(cl.current, x, cl.map))
						.ToList();
					if (cl.visited.Count == clusterSize)
					{
					}
					if (this.ValidateCluster(cluster, cl.map))// && cluster.All(x => ShouldAddNew(cl.map, x) == true))
					{
						clusterPossibilities++;
						//Console.WriteLine("Cluster pushed. Cluster size: " + cluster.Count + "	" + string.Join(" - ", cluster.Select(x => $"{x.x},{x.y}")));
						this.PushNew(stack, (s.current, s.visited.ToHashSet(), this.Clone(cl.map)));
						anyPushed = true;
						foreach (var pos in cluster)
						{
							clusterPossibilityMap[pos] = cl.map[pos];
						}
					}
					foreach (var va in newClusterValues)
					{
						//var newClusterMap = this.Clone(cl.map);
						//newClusterMap[cl.current] = va;
						//if (this.ShouldAddNew(newClusterMap, cl.current))
						//{
						//	var newClustervisited = cl.visited.ToHashSet();
						//	newClustervisited.Add(cl.current);
						//	var newClusterCurrent = cluster.Where(x => !newClustervisited.Contains(x)).ToList();
						//	if (newClusterCurrent.Count > 0)
						//	{
						//		clusterStack.Push((newClusterCurrent.First(), newClustervisited, newClusterMap));
						//	}
						//}
						var valueBefore = cl.map[cl.current];
						cl.map[cl.current] = va;
						if (this.ShouldAddNew(cl.map, cl.current))
						{
							var newClustervisited = cl.visited.ToHashSet();
							newClustervisited.Add(cl.current);
							var newClusterCurrent = cluster.Where(x => !newClustervisited.Contains(x)).ToList();
							if (newClusterCurrent.Count > 0)
							{
								var newClusterMap = this.Clone(cl.map);
								clusterStack.Push((newClusterCurrent.First(), newClustervisited, newClusterMap));
							}
						}
						else{
							cl.map[cl.current] = valueBefore;

						}
					}
				}
				if(clusterPossibilities==1)
				{
					foreach (var pos in cluster)
					{
						resultingMap[pos] = clusterPossibilityMap[pos];
					}
					//this.PushNew(stack, (s.current, s.visited.ToHashSet(), resultingMap));
					//anyPushed = true;
				}
			}
			return anyPushed;
		}

		private bool ValidateCluster(List<(int x, int y)> cluster, Dictionary<(int x, int y), char> map)
		{
			foreach (var x in cluster) 
			{
				var linked = GetLinkedNew(x, map);
				if(linked.Count != 2)
				//if(!x.GetNeighbours().All(x => linked.Contains(x.key)))
				{
					return false;
				}
			}
			
			var shouldAdd = cluster.Select(x => this.ShouldAddNew(map, x)).All(x => x == true);

			if(!shouldAdd)
			{

			}

			return shouldAdd;
		}
		private List<List<(int x, int y)>> GetClusters(Dictionary<(int x, int y), char> map)
		{
			var result = new List<List<(int x, int y)>>();
			var freePoints = map.Where(x => x.Value == '.').Select(x => x.Key).ToList();
			while (freePoints.Count > 0)
			{
				var point = freePoints.First();
				var cluster = new HashSet<(int x, int y)>(){ point};
				freePoints.Remove(point);

				var neighbours = point.GetNeighbours().Where(x => freePoints.Contains(x.key)).Select(x => x.key).ToList();
				while(neighbours.Count > 0)
				{
					var next = new List<(int x, int y)>();
					foreach (var neighbour in neighbours)
					{
						freePoints.Remove(neighbour);
						next.AddRange(neighbour.GetNeighbours().Where(x => freePoints.Contains(x.key)).Select(x => x.key).ToList());
						cluster.Add(neighbour);
					}
					neighbours = next;
				}
				result.Add(cluster.ToList());

			}


			return result;
		}

		private bool ShouldAddNew(Dictionary<(int x, int y), char> map, (int x, int y) nextValue)
		{

			foreach (var value in map.Where(x => x.Value == '.'))
			{
				if (value.Key.GetNeighbours().All(x => GetValue(GetValue(x.key, map)) > 0) && this.GetLinkedNew(value.Key, map).Count != 2)
				{
					return false;
				}
			}


			var start = nextValue;
			var current = start;
			(int x, int y)? previous = null;
			var newVisited = new HashSet<(int x, int y)>() { start };

			while (true)
			{
				var next = GetLinkedNew(current, map).Where(x => x != previous).ToList();
				if (next.Count == 0)
				{
					return true;
				}
				if (next.First() == start)
				{
					if (newVisited.Count == map.Count(x => x.Value != '#'))
					{
						return true;
					}
					return false;
				}

				if (!newVisited.Add(next.First()))
				{
					return true;
				}
				previous = current;
				current = next.First();
			}
		}
		private bool ShouldAdd(Dictionary<Point2DKey, Point2D> map, Point2DKey nextValue)
		{

			foreach (var value in map.Where(x => x.Value.CanGuess))
			{
				if (value.Value.Neighbours.All(x => GetValue(x.Neighbour.C) > 0) && this.GetLinked(value.Value, map).Count != 2)
				{
					return false;
				}
			}


			var start = map[nextValue];
			var current = start;
			Point2D previous = null;
			var newVisited = new HashSet<Point2DKey>() { start.Key };

			while (true)
			{
				var next = GetLinked(current, map).FirstOrDefault(x => x != previous);
				if (next == start)
				{
					if (newVisited.Count == map.Count(x => x.Value.C != '#'))
					{
						return true;
					}
					return false;
				}
				if (next == null)
				{
					return true;
				}
				if (!newVisited.Add(next.Key))
				{
					return true;
				}
				previous = current;
				current = next;
			}
		}

		private List<(int x, int y)> GetLinkedNew((int x, int y) p, Dictionary<(int x, int y), char> map, bool acceptDots = false)
		{
			var directions = this.Directions[GetValue(p, map)];
			var result = new List<(int x, int y)>();
			foreach (var neighbour in p.GetNeighbours())
			{
				if (!directions.Contains(neighbour.orientation) || !map.TryGetValue(neighbour.key, out var n))
				{
					continue;
				}
				if ((GetValue(n) > 0 || acceptDots && n == '.') && this.Directions[n].Contains(neighbour.orientation.GetOposite()))
				{
					result.Add(neighbour.key);
				}
			}
			return result;
		}
		private List<Point2D> GetLinked(Point2D p, Dictionary<Point2DKey, Point2D> map, bool acceptDots = false)
		{
			var directions = this.Directions[p.C];
			var result = new List<Point2D>();
			foreach (var neighbour in map[p.Key].Neighbours)
			{
				if (!directions.Contains(neighbour.orientation) || !map.TryGetValue(neighbour.Neighbour.Key, out var n))
				{
					continue;
				}
				if ((GetValue(n.C) > 0 || acceptDots && n.C == '.') && this.Directions[n.C].Contains(neighbour.orientation.GetOposite()))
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
				if (x > y) return -1;
				if (x < y) return 1;
				return 0;
			}

		}
		private bool TryPop(ConcurrentStack<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)> stack, out (Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map) result)
		{
			return stack.TryPop(out result);
		}
		private bool TryPopNew(ConcurrentStack<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)> stack
			, out ((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map) result)
		{
			return stack.TryPop(out result);
		}
		private void Push(ConcurrentStack<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)> stack, (Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map) value)
		{
			stack.Push(value);
		}
		private void PushNew(ConcurrentBag<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)> stack
		, ((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map) value)
		{
			stack.Add(value);
		}
		private void PushNew(ConcurrentStack<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)> stack
		, ((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map) value)
		{
			stack.Push(value);
		}
		private bool TryPop(ConcurrentBag<(Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map)> stack, out (Point2D current, HashSet<Point2DKey> visited, Dictionary<Point2DKey, Point2D> map) result)
		{
			return stack.TryTake(out result);
		}
		private bool TryPopNew(ConcurrentBag<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)> stack
			, out ((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map) result)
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
						.Where(x => this.CanFit(point, x))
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
		private List<(int x, int y)> GetDeterminedBoardNew(Dictionary<(int x, int y), char> board)
		{
			var changed = new List<(int x, int y)>();
			var guessingValues = new[]{'|','-','F','7','L','J',};

			bool any = true;
			long totalCount = 0L;
			while (any)
			{
				any = false;
				var canGuesses = board.Where(x => x.Value == '.').ToList();
				for(int i = 0; i < canGuesses.Count;i++)
				{
					totalCount++;
					var point = canGuesses[i];
					
					var newValues = guessingValues
						.Where(x => this.CanFitNew(point.Key, x, board))
						.ToList();

					if (newValues.Count == 1)
					{
						board[point.Key] = newValues[0];
						changed.Add(point.Key);
						any = true;
					}
				}
			}
			return changed;
		}
		private Dictionary<(int x, int y), char> GetDeterminedBoardNew(List<string> input)
		{
			var board = this.ParseNew(input);
			var guessingValues = new[]{'|','-','F','7','L','J',};

			bool any = true;
			long totalCount = 0L;
			while (any)
			{
				any = false;
				var canGuesses = board.Where(x => x.Value == '.').ToList();
				for(int i = 0; i < canGuesses.Count;i++)
				{
					totalCount++;
					var point = canGuesses[i];
					
					var newValues = guessingValues
						.Where(x => this.CanFitNew(point.Key, x, board))
						.ToList();

					if (newValues.Count == 1)
					{
						board[point.Key] = newValues[0];
						any = true;
					}
				}
			}
			return board;
		}

		private bool AllConnectedNew(Dictionary<(int x, int y), char> board, (int x, int y) startValue) 
		{
			foreach (var item in board)
			{
				var directions = this.Directions[GetValue(item.Key,board)];
				if (!item.Key.GetNeighbours()
					.Where(x => directions.Contains(x.orientation))
					.All(x => GetValue(GetValue(x.key, board)) > 0))
				{
					return false;
				}
			}

			var visited = new HashSet<(int x, int y)>();
			(int x, int y)? current = startValue;
			var guessingValues = new[] { '|', '-', 'F', '7', 'L', 'J', };

			while (current != null)
			{
				visited.Add(current.Value);

				var nextKey = current.Value.GetNeighbours()
					.Where(x => !visited.Contains(x.key))
					.Where(x => this.Directions[GetValue(x.key,board)].Contains(x.orientation.GetOposite()))
					.Select(x => x.key)
					.ToList()
					;
				if (nextKey.Count > 0)
				{
					current = nextKey.First();
				}
				else
				{
					break;
				}

			}
			if (board.Where(x => guessingValues.Contains(x.Value)).All(x => visited.Contains(x.Key)))
			{
				return true;
			}


			return false;
		}
		private bool AllConnected(Dictionary<Point2DKey, Point2D> board, Point2DKey startValue)
		{
			foreach (var item in board.Values)
			{
				var directions = this.Directions[item.C];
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
					.Where(x => this.Directions[board[x.Neighbour.Key].C].Contains(x.orientation.GetOposite()))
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
		private long CalculateResultNew(Dictionary<(int x, int y), char> board)
		{
			var result = 0L;
			foreach (var item in board)
			{
				result += GetValue(item.Value) * (item.Key.y + 1 + item.Key.x * 1000);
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
		public void PrintNew(Dictionary<(int x, int y), char> map, (int x, int y) current)
		{
			Console.WriteLine("");
			Console.WriteLine("*****************");
			var size = Math.Sqrt( map.Count);
			for (int y = 0; y < size; y++) 
			{
				Console.WriteLine();
				for (int x = 0; x < size; x++)
				{
					var key = (x, y);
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
						Console.Write(PrittyText( map[key]));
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

		public Dictionary<(int x, int y), char> Clone(Dictionary<(int x, int y), char> map)
		{
			return map.ToDictionary(x => x.Key, x => x.Value);
		}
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
		public Dictionary<(int x, int y), char> ParseNew(List<string> input)
		{
			var result = new Dictionary<(int x, int y), char>();

			for (int y = 0; y < input.Count; y++)
			{
				var row = input[y];
				for (int x = 0; x < input.Count; x++)
				{
					var v = row[x];
					result.Add((x,y), v);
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
		public bool CanFit(Point2D point, char c)
		{
			var directions = this.Directions[c];
			foreach (var direction in new[] { Orientation.Down, Orientation.Up, Orientation.Right, Orientation.Left })
			{
				var n = point.Neighbours.SingleOrDefault(x => x.orientation == direction);
				var neighbourDirections = this.Directions[n.Neighbour.C];
				if (directions.Contains(direction))
				{
					if (!neighbourDirections.Contains(direction.GetOposite()))
					{
						return false;
					}
				}
				else
				{
					if (n.Neighbour.C != '.' && n.Neighbour.C != '#' && neighbourDirections.Contains(direction.GetOposite()))
					{
						return false;
					}
				}


			}
			return true;
		}

		private char GetValue((int x, int y) point, Dictionary<(int x, int y), char> map)
		{
			return map.TryGetValue(point, out var v) ? v : 'X';
		}

		public bool CanFitNew((int x, int y) point, char c, Dictionary<(int x, int y), char> map)
		{
			var directions = this.Directions[c];
			foreach (var direction in new[] { Orientation.Down, Orientation.Up, Orientation.Right, Orientation.Left })
			{
				var n = point.GetNeighbours().SingleOrDefault(x => x.orientation == direction);
				var value = GetValue(n.key, map);
				var neighbourDirections = this.Directions[value];
				if (directions.Contains(direction))
				{
					if (!neighbourDirections.Contains(direction.GetOposite()))
					{
						return false;
					}
				}
				else
				{
					if (value != '.' && value != '#' && neighbourDirections.Contains(direction.GetOposite()))
					{
						return false;
					}
				}


			}
			return true;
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
		

		public Point2D()
		{
			this.Neighbours = new(4);
		}
		public static Point2D Create(int x, int y) => new() { X = x, Y = y };
		public static Point2D CreateOutOfBounds() => new() { C = 'X'};
	}

}
