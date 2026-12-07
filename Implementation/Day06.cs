
using System.Reflection.Metadata;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;

namespace Implementation
{
	public class Day06
	{
		public long First(List<string> inputs)
		{
			var map = new Dictionary<int, HashSet<int>>(); //Two directional set
			for (int i = 0; i < inputs.Count; i++)
			{
				var input = inputs[i];
				var first = int.Parse(input.Split('-')[0]);
				var list = input.Split("-")[1].Split(',').Select(x => int.Parse(x)).ToList();
				AddToMap(first, list, map);
			}

			var distances = new Dictionary<int, Dictionary<int, int>>();
			var cache = new Dictionary<int, Dictionary<int, int>>();
			var edges = map
				.GroupBy(x => x.Value.Count)
				.First(x => x.Key == 2)
				.Select(x => x.Key)
				.ToList();
				;
			foreach (var edge in edges)
			{
				distances.Add(edge, new Dictionary<int, int>());
				foreach (var k in map.Keys)
				{
					//var distance = GetDistance(edge, k, map, cache);
					var distance = GetDistance(edge, k, map, cache);
					distances[edge].Add(k, distance);
				}
			}
			foreach (var k in map.Keys)
			{
				var a = distances[edges[0]][k];
				if (distances.All(x => x.Value[k] == a))
				{
					return k;
				}
			}
			throw new Exception("No Result");
		}
		private int GetMinValue( params (int x, int y)[] input)
		{
			var min = int.MaxValue;
			foreach (var x in input) 
			{
				if(x.x < min){ min = x.x; }
				if(x.y < min){ min = x.y; }
			}
			
			return min;
		}
		private int GetMaxValue( params (int x, int y)[] input)
		{
			var max = 0;
			foreach (var x in input) 
			{
				if(x.x > max) { max = x.x; }
				if(x.y > max) { max = x.y; }
			}
			
			return max;
		}
		public (int x, int y) Second(List<string> inputs)
		{
			var map = new Dictionary<int, HashSet<int>>(); //Two directional set
			for (int i = 0; i < inputs.Count; i++)
			{
				var input = inputs[i];
				var first = int.Parse(input.Split('-')[0]);
				var list = input.Split("-")[1].Split(',').Select(x => int.Parse(x)).ToList();
				AddToMap(first, list, map);
			}

			var number =  2026;
			var d1 = GetDistance(number, 1, map);
			var d2 = GetDistance(number, 2, map);
			var d3 = GetDistance(number, 3, map);
			
			var c1 = (47, 30);
			var c2 = (29, 59);
			var c3 = (56, 35);

			var edges = map
				.GroupBy(x => x.Value.Count)
				.First(x => x.Key == 2)
				.Select(x => x.Key)
				.ToList()
				;


			var mapSize = GetDistance(edges[0], edges[1],map);
			var min = GetMaxValue(c1, c2, c3) - mapSize;
			var max = GetMinValue(c1, c2, c3) + mapSize;

			//Find potential edges
			var edgeIndex = 0;
			var potentialedges = new HashSet<(int x, int y)>();

			var e1 = GetDistance(1, edges[edgeIndex], map);
			var e2 = GetDistance(2, edges[edgeIndex], map);
			var e3 = GetDistance(3, edges[edgeIndex], map);
			var dist = GetDistance(edges[edgeIndex], 2026, map);

			for (int x = min; x < max; x++)
			{
				for (int y = min; y < max; y++)
				{
					var potentialEdgePos = (x, y);
					if (GetDistance(potentialEdgePos, c1) == e1)
					{

						if (GetDistance(potentialEdgePos, c2) == e2)
						{

							if (GetDistance(potentialEdgePos, c3) == e3)
							{
								var result = CheckResult(potentialEdgePos
									, min, max, dist, c1, c2, c3, d1, d2, d3
								);
								if(result != (0,0))
								{
									return result;
								}
							}
						}
					}
				}
			}
			throw new Exception();
		}

		public (int x, int y) CheckResult((int x, int y) edgePos
			, int min
			, int max
			, int dist
			, (int x, int y) c1
			, (int x, int y) c2
			, (int x, int y) c3
			, int d1
			, int d2
			, int d3
			)
		{
			for (int x = min; x < max; x++)
			{
				for (int y = min; y < max; y++)
				{
					var potentialPos = (x, y);
					if (GetDistance(potentialPos, c1) == d1)
					{

						if (GetDistance(potentialPos, c2) == d2)
						{

							if (GetDistance(potentialPos, c3) == d3)
							{
								if (GetDistance(edgePos, potentialPos) == dist)
								{
									return potentialPos;
								}
							}
						}
					}
				}
			}
			return (0,0);
		}

		int GetDistance((int x, int y) a, (int x, int y)b)
		{
			return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
		}
		int GetDistance(int start, int end, Dictionary<int, HashSet<int>> map, Dictionary<int, Dictionary<int, int>> cache = null)
		{
			if(cache?.ContainsKey(start) ?? false)
			{
				var v = cache[start];
				if(v.ContainsKey(end))
				{
					return v[end];
				}
			}
			else
			{
				cache?.Add(start, new Dictionary<int, int>());
			}
			if (start == end) { return 0; }
			var neighbours = new HashSet<int>();
			neighbours.AddRange(map[start]);
			var visited = new HashSet<int>();
			var distance = 0;
			while (neighbours.Count > 0) 
			{
				distance++;
				var next = new HashSet<int>();
				foreach (var neighbor in neighbours)
				{
					if (end == neighbor) {
						return distance;
					}
					visited.Add(neighbor);
					if(cache != null)
					{
						cache[start].TryAdd(neighbor, distance);
					}
					next.AddRange(map[neighbor].Where(x => !visited.Contains(x)));
				}
				neighbours = next;
			}

			return 0;
		}

		void AddToMap(int a, List<int>b, Dictionary<int, HashSet<int>> map)
		{
			foreach (int item in b) 
			{
				map.TryAdd(a, new HashSet<int>());
				map[a].Add(item);
				map.TryAdd(item, new HashSet<int>());
				map[item].Add(a);
			}
		}
	}
}
