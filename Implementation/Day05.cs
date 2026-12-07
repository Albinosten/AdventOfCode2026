using System.Collections.Concurrent;

namespace Implementation
{
	public class Day05
	{
		public long First(string input)
		{
			List<string> inputs = input
				.Split(' ')
				.Select(x => x.Replace("[", string.Empty).Replace("]", string.Empty))
				.ToList();
			var permutations = inputs.GetPermutations(3,true);

			var results = new HashSet<long>();
			foreach (var permutation in permutations) 
			{
				var result = 0L;
				for(int i = 0; i < 3; i++)
				{
					result = ExecuteCommand(result, permutation[i]);
				}
				results.Add(result);
			}

			return results.Sum();
		}

		public long Second(string input)
		{
			List<string> commands = input
				.Split(' ')
				.Select(x => x.Replace("[", string.Empty).Replace("]", string.Empty))
				.ToList();
			var results = new ConcurrentDictionary<long, bool>();

			var queue = new Queue<(long value, string command, int depth)>();
			foreach (var command in commands)
			{
				queue.Enqueue((0, command, 0));
			}
			while(queue.Count>0)
			{
				var q = queue.Dequeue();
				var n = this.ExecuteCommand(q.value, q.command);
				if(n<10000)
				{
					if(results.TryAdd(n, true))
					{

						foreach (var command in commands)
						{
							var d = q.depth+1;
							queue.Enqueue((n, command, d));
						}
					}
				}
			}
			return results.Keys.Sum();
		}


		
		private long ExecuteCommand(long value, string command) => command switch
		{
			string s when s[0] == '*' => Multiply(value,command),
			string s when s[0] == '/' => Divide(value,command),
			string s when s[0] == 'o' => Oct(value,command),
			string s when s.Contains("->") => Swap(value,command),
			string s when s == "bksp" => Bksp(value,command),
			_ => Nmbr(value,command),
		};

		private long Nmbr(long value, string command)
		{
			if(value == 0){ return int.Parse(command); }
			var v = value.ToString();
			v += command;
			return int.Parse(v);
		}
		private long Bksp(long value, string command)
		{
			var s = value.ToString();
			if(s.Length == 1){ return 0; }

			return GetValue(s.Take(s.Length - 1));
		}
		private long Swap(long value, string command)
		{
			var s = value.ToString();
			return GetValue(s.Replace(command[0], command[3]));
		}
		private long Oct(long value, string command)
		{
			return GetValue(Convert.ToString(value, 8));
		}
		private long Divide(long value, string command)
		{
			return value / GetValue(command.Skip(1));
		}
		private long Multiply(long value, string command)
		{
			return value * GetValue(command.Skip(1));
		}

		private long GetValue(IEnumerable<char> chars)
		{
			return long.Parse(string.Join("", chars));
		}
	}
}
