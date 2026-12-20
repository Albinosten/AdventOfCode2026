using System.Collections.Concurrent;
using System.Diagnostics;

namespace Implementation
{
	public class Day09
	{
		private Dictionary<char,List<Orientation>> Directions{ get; set; }
		private char[] guessingValues = new[] { '|', '-', 'F', '7', 'L', 'J', };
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
			};
		}

		public long First(List<string> input)
		{
			var board = this.GetDeterminedBoard(input);
			return CalculateResult(board);
		}
		

		public async Task<long> Second(List<string> input)
		{
			var board = this.GetDeterminedBoard(input);
			var stack = new ConcurrentStack<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)>();

			var n = this.Clone(board);
			var v = new HashSet<(int x, int y)> {};
			long maxResult = 0L;
			this.PushNew(stack, ((0, 0), v, n));

			var minUnmarked =int.MaxValue;
			long count = 0;

			var stopwatch = new Stopwatch();
			stopwatch.Start();
			int busy = 0;
			bool solved = false;

			Action run = () =>
			{
				var spin = new SpinWait();
				while (!solved)
				{
					Interlocked.Increment(ref busy);
					if (this.TryPopNew(stack, out var s))
					{
						Interlocked.Increment(ref count);

						if (!s.visited.Contains(s.current))
						{
							var c = this.GetValue(s.current, s.map);
							if (c != '.' && AllConnected(s.map, s.current))
							{
								var score = this.CalculateResult(s.map);
								if (score > maxResult)
								{
									maxResult = score;
									solved = true;
									Thread.Sleep(100);
									stack.Clear();
								}
							}
							else if (c != '.')
							{
								var neighbours = this.GetLinked(s.current, s.map, true)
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
									Console.WriteLine("Count of unmarked: " + unmarked + "	tries: " + count + "	stack count: " + stack.Count +  "	time: " + stopwatch.Elapsed.ToString("hh\\:mm\\:ss\\.ff"));
								}

								var newValues = guessingValues
										.Where(x => this.CanFit(s.current, x, s.map))
										.ToList();

								foreach (var value in newValues)
								{
									var newMap = this.Clone(s.map);
									newMap[s.current] = value;
									if (this.ShouldAdd(newMap, s.current))
									{
										var changed = this.GetDeterminedBoard(newMap, out var deadEnd);
										

										if (!deadEnd && changed.Select(x => this.ShouldAdd(newMap, x)).All(x => x == true))
										{
											if (this.SolveSmallCluster(stack, (s.current, s.visited.ToHashSet(), this.Clone(newMap)), out var deadEnd2))
											{}
											else if (!deadEnd2)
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
			return maxResult;
		}

		private bool SolveSmallCluster(ConcurrentStack<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)> stack
		, ((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map) s
		, out bool deadEnd
		)
		{
			deadEnd = false;
			var anyPushed = false;
			var clusterSize = 8;
			var clusters = this.GetClusters(s.map)
				.Where(x => x.Count <= clusterSize)
				.OrderByDescending(x => x.Count)
				.Take(1)
				.ToList();
			foreach (var cluster in clusters)
			{
				var clusterPossibilities = 0;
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
						.Where(x => this.CanFit(cl.current, x, cl.map))
						.ToList();
					if (this.ValidateCluster(cluster, cl.map))
					{
						clusterPossibilities++;
						anyPushed = true;
						this.PushNew(stack, (s.current, s.visited.ToHashSet(), this.Clone(cl.map)));
					}
					foreach (var va in newClusterValues)
					{
						var valueBefore = cl.map[cl.current];
						cl.map[cl.current] = va;
						if (this.ShouldAdd(cl.map, cl.current))
						{
							var newClustervisited = cl.visited.ToHashSet();
							newClustervisited.Add(cl.current);
							var newClusterCurrent = cluster.Where(x => !newClustervisited.Contains(x)).ToList();
							if (newClusterCurrent.Count > 0)
							{
								var newClusterMap = this.Clone(cl.map);
								clusterStack.Push((newClusterCurrent.First(), newClustervisited, newClusterMap));
							}
							else if (this.ValidateCluster(cluster, cl.map))
							{
								clusterPossibilities++;
								anyPushed = true;
								this.PushNew(stack, (s.current, s.visited.ToHashSet(), this.Clone(cl.map)));

							}
						}
						cl.map[cl.current] = valueBefore;

						
					}
				}
				if(clusterPossibilities==0)
				{
					deadEnd = true;
					return false;
				}
			}
			return anyPushed;
		}

		private bool ValidateCluster(List<(int x, int y)> cluster, Dictionary<(int x, int y), char> map)
		{
			foreach (var x in cluster) 
			{
				if(map[x] == '.')
				{
					return false;
				}
				var linked = GetLinked(x, map);
				if(linked.Count != 2)
				{
					return false;
				}
			}
			return true;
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

		private bool ShouldAdd(Dictionary<(int x, int y), char> map, (int x, int y) nextValue)
		{

			foreach (var value in map.Where(x => x.Value == '.'))
			{
				if (value.Key.GetNeighbours().All(x => GetValue(GetValue(x.key, map)) > 0) && this.GetLinked(value.Key, map).Count != 2)
				{
					return false;
				}
			}

			var start = nextValue;
			var current = start;
			var previous = current;
			var newVisited = new HashSet<(int x, int y)>() { start };

			while (true)
			{
				var next = GetLinked(current, map).Where(x => x != previous).ToList();
				if (next.Count == 0)
				{
					return true;
				}
				if (next[0] == start)
				{
					if (newVisited.Count == map.Count(x => x.Value != '#'))
					{
						return true;
					}
					return false;
				}

				if (!newVisited.Add(next[0]))
				{
					return true;
				}
				previous = current;
				current = next[0];
			}
		}
		
		private List<(int x, int y)> GetLinked((int x, int y) p, Dictionary<(int x, int y), char> map, bool acceptDots = false)
		{
			var directions = this.Directions[GetValue(p, map)];
			var result = new List<(int x, int y)>();
			foreach (var neighbour in p.GetNeighbours())
			{
				if (!directions.Contains(neighbour.orientation))
				{
					continue;
				}
				var n = map[neighbour.key];
				if ((GetValue(n) > 0 || acceptDots && n == '.') && this.Directions[n].Contains(neighbour.orientation.GetOposite()))
				{
					result.Add(neighbour.key);
				}
			}
			return result;
		}


		private bool TryPopNew(ConcurrentStack<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)> stack
			, out ((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map) result)
		{
			return stack.TryPop(out result);
		}

		private void PushNew(ConcurrentStack<((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map)> stack
		, ((int x, int y) current, HashSet<(int x, int y)> visited, Dictionary<(int x, int y), char> map) value)
		{
			stack.Push(value);
		}
		private List<(int x, int y)> GetDeterminedBoard(Dictionary<(int x, int y), char> board, out bool deadEnd)
		{
			deadEnd = false;
			var changed = new List<(int x, int y)>();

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
						.Where(x => this.CanFit(point.Key, x, board))
						.ToList();
					if(newValues.Count == 0)
					{
						deadEnd = true;
						return changed;
					}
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
		private Dictionary<(int x, int y), char> GetDeterminedBoard(List<string> input)
		{
			var board = this.ParseNew(input);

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
						.Where(x => this.CanFit(point.Key, x, board))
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

		private bool AllConnected(Dictionary<(int x, int y), char> board, (int x, int y) startValue) 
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
			var current = startValue;

			while (true)
			{
				visited.Add(current);

				var nextKey = current.GetNeighbours()
					.Where(x => !visited.Contains(x.key))
					.Where(x => this.Directions[GetValue(x.key, board)].Contains(x.orientation.GetOposite()))
					.Select(x => x.key)
					.ToList()
					;
				if (nextKey.Count > 0)
				{
					current = nextKey[0];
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
		private long CalculateResult(Dictionary<(int x, int y), char> board)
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
		public void Print(Dictionary<(int x, int y), char> map, (int x, int y) current)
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

		private char GetValue((int x, int y) point, Dictionary<(int x, int y), char> map)
		{
			return map.TryGetValue(point, out var v) ? v : '#';
		}

		public bool CanFit((int x, int y) point, char c, Dictionary<(int x, int y), char> map)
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
}