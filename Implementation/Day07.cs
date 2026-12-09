
namespace Implementation
{
	
	public class Day07
	{
		public (int x, int y) First(List<string> inputs, string o = "")
		{
			var instructions = new Dictionary<string, List<string>>();
			foreach (var input in inputs)
			{
				var key = input.Split(' ')[0];
				if (!instructions.ContainsKey(key))
				{
					instructions.Add(key, new List<string>());
				}
				instructions[key].Add(input);
			}

			var name = string.IsNullOrEmpty(o) ? "SHOVEL" : o;
			var shovel = instructions[name];
			return RunInstruction(shovel.Single(), instructions);
		}
		public (int x, int y) Second(List<string> inputs)
		{
			return (0,0);
		}



		public (int x, int y) RunInstruction(string instruction
			, Dictionary<string, List<string>> instructions) => instruction switch
		{
			string s when s.Contains("between") => Between(s, instructions),
			string s when s.Contains("at") => At(s, instructions),
			string s when s.Contains("from") => From(s, instructions),
			_ => throw new NotImplementedException(),
		};


		private (int x, int y ) From(string s, Dictionary<string, List<string>> instructions)
		{
			var a = s.Split(" is ")[1];
			var b = a.Split(" from ");
			var values = b[0].Split(',').Select(int.Parse).ToList();
			var from = b[1];


			var fromValue = RunInstruction(instructions[from].Single(), instructions);
					
			var v = (fromValue.x + values[0], fromValue.y+ values[1]);
			return v;
			
		}
		private (int x, int y )At(string s, Dictionary<string, List<string>> instructions)
		{
			var a = s
				.Split("at ")[1]
				.Split(",")
				.Select(int.Parse)
				.ToList();
			return (a[0], a[1]);
		}
		public (int x, int y) Between(string s
			, Dictionary<string, List<string>> instructions
			)
		{
			var a = s.Split("between ")[1].Split(" and ");

			var first = RunInstruction(instructions[a[0]].Single(), instructions);
			var second = RunInstruction(instructions[a[1]].Single(), instructions);

			var dx = Math.Abs(first.x - second.x);
			var dy = Math.Abs(first.y - second.y);

			var v = (Math.Min(first.x, second.x) + dx / 2, Math.Min(first.y, second.y) + dy / 2);

			return v;
		}
	}
}
