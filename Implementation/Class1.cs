
using System.Runtime.CompilerServices;

namespace Implementation
{
	/*
	 
	 A is at 0,2
SHOVEL is at 1,0
D is +1,+0 from SHOVEL
A is between B and C
D is between B and E
C is between D and E
X is -10,+8 from E

(0,0)

A is at 0,2
SHOVEL is at 1,0
D is +1,+0 from SHOVEL
A is between B and C
D is between B and E
C is between D and E
X is -10,+8 from E
G is between C and F
H is between E and F
	 */
	public class Day07_Second
	{          
		public (int x, int y) Second(List<string> inputs)
		{

			var instructions = new List<Instruction>();
//			inputs = new[]
//			{
//"M is at 200,300",
//"M is between A and B",
//"P is +10,+5 from A",
//"Q is +10,+5 from B",
//"Z is between P and Q",
//			}.ToList();
//			//Z = (210, 305)
			var key = "X";
			foreach (var item in inputs)
			{
				var ass = new[]
				{
					"DNJGJ is between NVWF and JTBDP","DNJGJ is between NVWF and JJ",
				};
				if(ass.Contains(item))
				{
					//instructions.Add(new Instruction(item));
				}
				instructions.Add(new Instruction(item));
			}


			var doubleTrouble = instructions.GroupBy(x => x.Key).Where(x => x.Count() >1).ToList();
			doubleTrouble.AddRange(instructions.GroupBy(x => x.Value3).Where(x => x.Count() > 1).ToList());
			doubleTrouble.AddRange(instructions.GroupBy(x => x.Value2).Where(x => x.Count() > 1).ToList());

			var newInstructions = new List<Instruction>();
			foreach (var item in doubleTrouble)
			{
				var first = item.First();

				if(item.Any(x => x.InstructionType == InstructionType.At) && item.Any(x => x.InstructionType == InstructionType.Between))
				{
					
				}

				if(first.InstructionType == InstructionType.From)
				{
					var equal = item
						.Where(x => x.InstructionType == InstructionType.From 
							&& x.localValues[x.Value2] == first.localValues[first.Value2]
							&& (x.Key == first.Key || x.Value3 == first.Value3)
							) // same +,+ and one number
						.ToList();
					if (equal.Count > 1)
					{
						foreach (var dd in equal.Except([first]))
						{
							var useKey = dd.Key != first.Key;

							var newInstructuction = new Instruction(
$"{ (useKey ? dd.Key : dd.Value3)} is 0,0 from {(useKey ? first.Key : first.Value3)}");
							//Console.WriteLine(newInstructuction.FullInput);
							instructions.Add(newInstructuction);
							newInstructions.Add(newInstructuction);
						}
					}
				}
				if(first.InstructionType == InstructionType.Between)
				{
					var equal = item
						.Where(x => x.InstructionType == InstructionType.Between
							&& x.Value2 == first.Value2 && x.Value3 == first.Value3)
						.ToList();
					if (equal.Count > 1)
					{
						foreach (var dd in equal.Except([first]))
						{
							var newInstructuction = new Instruction(
	$"{dd.Key} is 0,0 from {first.Key}");
							//Console.WriteLine(newInstructuction.FullInput);
							instructions.Add(newInstructuction);
							newInstructions.Add(newInstructuction);
						}
					}
					equal = item
						.Where(x => x.InstructionType == InstructionType.Between
							&& x.Key == first.Key && x.Value3 == first.Value3)
						.ToList();
					if (equal.Count > 1)
					{
						foreach (var dd in equal.Except([first]))
						{
							var newInstructuction = new Instruction(
	$"{dd.Value2} is 0,0 from {first.Value2}");
							//Console.WriteLine(newInstructuction.FullInput);
							instructions.Add(newInstructuction);
							newInstructions.Add(newInstructuction);
						}
					}
					equal = item
						.Where(x => x.InstructionType == InstructionType.Between
						&& x.Key == first.Key && x.Value2 == first.Value2)
						.ToList();
					if (equal.Count > 1)
					{
						foreach (var dd in equal.Except([first]))
						{
							var newInstructuction = new Instruction(
	$"{dd.Value3} is 0,0 from {first.Value3}");
							//Console.WriteLine(newInstructuction.FullInput);
							instructions.Add(newInstructuction);
							newInstructions.Add(newInstructuction);
						}
					}
				}

			}


			var x = instructions.Single(x => x.Key == key);
			var canFake = instructions.Select(x => x.Key).ToHashSet();
			this.Run(instructions, x.Key,canFake);

			var solved = instructions.Where(x => x.IsSolved).ToList(); //302 from origin input
			var unsolved = instructions.Where(x => !x.IsSolved).ToList(); //469 from origin input

			var solvedNew = newInstructions.Where(x => x.IsSolved).ToList();
			var unsolvedNew = newInstructions.Where(x => !x.IsSolved).ToList();

			Console.WriteLine("*****************");
			var unsolvedFromDoubleTrouble = doubleTrouble.SelectMany(x => x).Where(x => !x.IsSolved).ToList();
			foreach (var item in doubleTrouble)
			{
				foreach (var dsa in item.Where(x => !x.IsSolved))
				{
					
					Console.WriteLine(dsa.FullInput);
					var connected = GetInstruction(instructions, dsa.Key);
					foreach(var c in connected)
					{

						Console.WriteLine("    " + c.FullInput + "    " + c.IsSolved);
						foreach(var keyValue in c.localValues.Where(x => x.Key != "from"))
						{
							Console.WriteLine("        " + keyValue.Key + " : " + keyValue.Value);

						}

					}
				}
			}

			var solvedCount = solved.Count - solvedNew.Count;
			if(solvedCount > 302)
			{
				if(solvedCount > 306)
				{
					if (solvedCount > 320)
					{

					}
				}

			}
			var unsolvedCount = unsolved.Count - unsolvedNew.Count;

			var FS = this.GetInstruction(instructions, "FS");
			var CWMTWT = this.GetInstruction(instructions, "CWMTWT");
			var gw2 = this.GetInstruction(instructions, "NMWV");
			var a = x.Execute();
			if(a){
				Console.WriteLine("Result is: x=" + x.Result.x + " y=" +x.Result.y);
			}
			return  a ? x.Result : throw new Exception("No result");

			
		}

		private IList<Instruction> GetInstruction(List<Instruction> instructions, string ToGet, bool onlywithkey = false)
		{
			if (onlywithkey) 
			{
				return instructions.Where(c => c.Key == ToGet).ToList();

			}
			return instructions.Where(c => c.Key == ToGet 
				|| c.Value2 == ToGet 
				||c.Value3 == ToGet
				).ToList();
		}
		private bool Run(List<Instruction> instructions, string ToGet, HashSet<string> canFake)
		{
			var x = instructions.Single(x => x.Key == ToGet);

			while (!x.CanExecute)
			{

				var toRun = instructions
					.Where(x => !x.IsSolved)
					.Where(x => x.CanExecute)
					.ToList();
				foreach (var instruction in toRun.Take(1))
				{
					var missing = instruction.GetMissing();
					if(missing == "KCSMGD"||missing == "VVFDV")
					{
					}

					if(!instruction.Execute())
					{
						return false;
					}

	//				if (!instruction.validate())//Just for now, can remove later
	//				{
	////					throw new Exception("Something is wrong with calculations");

	//				}
					if(!instructions.UpdateInstructions(missing, instruction.Result))
					{
						return false;
					}

				}
				if (toRun.Count == 0)
				{
					//Create assumption about
					//"M is at 200,300",
					//"M is between A and B" where a nd b is not solved set them to M
					var added = false;
					var betweeners = instructions.Where(x => !x.IsSolved
						&& x.InstructionType == InstructionType.Between
						&& canFake.Contains(x.Key)
						//&& x.CanFake
						).ToList();
					for(int i = 0; i < betweeners.Count;i++)
					{
						if(added){
							i = 1000;
							continue;
						}
						var betweener = betweeners[i];

						if(betweener.localValues.ContainsKey(betweener.Key))
						{
							if (!betweener.localValues.ContainsKey(betweener.Value2) && !betweener.localValues.ContainsKey(betweener.Value3))
							{

								var copies = instructions.Select(x => x.Clone()).ToList();
								copies.Add(new Instruction($"{betweener.Value2} is at {betweener.localValues[betweener.Key].x},{betweener.localValues[betweener.Key].y}"));

								//copies.UpdateInstructions(betweener.Value2, betweener.localValues[betweener.Key]);
								if (this.Run(copies, ToGet,canFake)) 
								{
									//instructions.UpdateInstructions(betweener.Value2, betweener.localValues[betweener.Key]);
									instructions.Add(new Instruction($"{betweener.Value2} is at {betweener.localValues[betweener.Key].x},{betweener.localValues[betweener.Key].y}"));
									added = true;
								}

							
								if (!added)
								{
									copies = instructions.Select(x => x.Clone()).ToList();
									copies.Add(new Instruction($"{betweener.Value3} is at {betweener.localValues[betweener.Key].x},{betweener.localValues[betweener.Key].y}"));
									//copies.UpdateInstructions(betweener.Value3, betweener.localValues[betweener.Key]);
									if (this.Run(copies, ToGet,canFake))
									{
										instructions.Add(new Instruction($"{betweener.Value3} is at {betweener.localValues[betweener.Key].x},{betweener.localValues[betweener.Key].y}"));
										added = true;
									}
									//instructions.UpdateInstructions(betweener.Value3, betweener.localValues[betweener.Key])
								}
								if(!added)
								{
									canFake.Remove(betweener.Key);
									//betweener.CanFake = false;
								}
							}
							
						}
					}
					if(!added)
					{
						break;
					}
				}
			}
			if (x.CanExecute) 
			{
				x.Execute();
				Console.WriteLine("x: " +x.Result.x + " y: " + x.Result.y);
			}
			return true;
		}
	}
	internal static class InstructionExtention
	{
		public static bool UpdateInstructions(this IEnumerable<Instruction> instructions, string key, (int x, int y) value)
		{
			foreach (var item in instructions)
			{
				if(!item.UpdateValues(key, value))
				{
					return false;
				}
				;
				if(!item.ValidateResults())
				{
					return false;
				}
			}
			return true;
		}
	}
	public enum InstructionType 
	{
		Between,From,At
	}
	public class Instruction
	{
		public Instruction Clone()
		{
			return new Instruction(this.FullInput) 
			{
				//CanFake = this.CanFake
			};
		}
		public Dictionary<string, (int x,int y)> localValues { get; set; }
		public bool CanExecute => localValues.Count > 1 || this.InstructionType == InstructionType.At;
		public bool IsSolved { get; set; }
		//public bool CanFake { get; set; }
		public string Key { get; set; }
		public string Value2 { get; set; }
		public string Value3 { get; set; }
		public InstructionType InstructionType { get; set; }
		public string FullInput { get; set; }

		public IEnumerable<(int x, int y)> GetCoordinates()
		{
			if(this.localValues.ContainsKey(this.Key))
			{

				yield return this.localValues[this.Key];
			}
			if (this.InstructionType == InstructionType.From)
			{
				if (this.localValues.ContainsKey(this.Value3))
				{

					yield return this.localValues[this.Value3];
				}

			}
			if (this.InstructionType == InstructionType.Between)
			{
				if (this.localValues.ContainsKey(this.Value2)){

					yield return this.localValues[this.Value2];
				}
			}
		}
		public string PrintWithNumbers()
		{
			if (this.InstructionType == InstructionType.At) 
			{
				return this.FullInput;
			}
			var keyExist = this.localValues.ContainsKey(this.Key);
			var value2Exists = this.localValues.ContainsKey(this.Value2);
			var value3Exists = this.localValues.ContainsKey(this.Value3);

			if (this.InstructionType == InstructionType.Between)
			{
				return this.FullInput;
			}

			return "";
		}

		public string GetMissing()
		{
			if(this.InstructionType == InstructionType.At){ return this.Key; }
			if(this.localValues.Count != 2){ throw new Exception("shouldbe2"); }
			if(!this.localValues.ContainsKey(this.Key))
			{
				return this.Key;
			}
			if(!this.localValues.ContainsKey(this.Value2))
			{
				return this.Value2;
			}
			if(!this.localValues.ContainsKey(this.Value3))
			{
				return this.Value3;
			}
			throw new Exception("ShouldHaveREsultByNow");
		}
		public Instruction(string input)
		{
			//this.CanFake = true;
			this.FullInput = input;
			this.localValues = new Dictionary<string, (int,int)>();
			//this.Values = result;
			this.Key = input.Split(' ')[0];
			if(input.Contains("between"))//D is between E and B
			{
				var a = input.Split("between ")[1].Split(" and ");

				this.Value2= a[0];
				this.Value3 = a[1];
				this.InstructionType = InstructionType.Between;
			}
			else if(input.Contains("at"))//A is at 10606,13707
			{
				var a = input
					.Split("at ")[1]
					.Split(",")
					.Select(int.Parse)
					.ToList();

				this.localValues.Add(this.Key, (a[0], a[1]));
				this.InstructionType = InstructionType.At;
			}
			else if(input.Contains("from"))//B is +17,-161 from A
			{
				var a = input.Split(" is ")[1];
				var b = a.Split(" from ");
				var values = b[0].Split(',').Select(int.Parse).ToList();
				this.Value2 = "from";




				//P is +10,+5 from A
				//B is -10,-5 from Q = Q is +10,+5 from B
				//Kasta om för att få samma from value?
				if (values[0] <0)
				{
					//values[0] = values[0] * -1;
					//values[1] = values[1] * -1;
				}

				this.localValues.Add("from", (values[0], values[1]));

				var from = b[1];
				this.Value3 = from;
				this.InstructionType = InstructionType.From;
			}
		}
		private void UpdateSolved()
		{
			if (this.localValues.Count == 3 && !this.IsSolved)
			{
				this.IsSolved = true;
			}
		}
		public bool UpdateValues(string key, (int x, int y)value, bool skipValidation = false)
		{
			if(this.Key == key)
			{
				if(this.localValues.TryAdd(key, value))
				{
					this.UpdateSolved();
					if(!skipValidation){
						return this.validate();
					}
				}
				;
			}
			if(key == Value2)
			{
				if (this.localValues.TryAdd(key, value))
				{
					this.UpdateSolved();
					if (!skipValidation){
						return this.validate();
					}
				}
				;
			}
			if(key == Value3 && this.localValues.TryAdd(key, value))
			{
				this.UpdateSolved();
				if (!skipValidation) {
					this.validate();
				}
			}

			if (this.localValues.ContainsKey(key) && this.localValues[key] != value)
			{
				return false;
			}
			return true;
		}
		public (int x, int y) Result { get; private set; }
		public bool Execute()
		{
			if(this.IsSolved)
			{
				this.Result = this.localValues[this.Key];
				return true;
			}
			this.IsSolved = true;

			if(this.InstructionType == InstructionType.At)
			{
				this.Result = this.localValues[this.Key];
				return true;
			}

			if (!localValues.ContainsKey(this.Key))
			{
				if(this.InstructionType == InstructionType.Between)
				{
					var value2 = this.localValues[this.Value2];
					var value3 = this.localValues[this.Value3];
					var dx = Math.Abs(value2.x - value3.x);
					var dy = Math.Abs(value2.y - value3.y);

					var v = (Math.Min(value2.x, value3.x) + (dx / 2), Math.Min(value2.y, value3.y) + (dy / 2));
					this.localValues.Add(this.Key, v);
				}
				else//from
				{
					var value2 = this.localValues[this.Value2];
					var value3 = this.localValues[this.Value3];
					var v = (value2.x + value3.x, value2.y + value3.y);
					this.localValues.Add(this.Key, v);
				}

				this.Result=this.localValues[this.Key];
				return true;
			}
			if (!localValues.ContainsKey(this.Value2)) 
			{
				if(this.InstructionType == InstructionType.Between) //SHOVEL is between F and C
				{
					var value1 = this.localValues[this.Key];
					var value3 = this.localValues[this.Value3];

					var dx = (value1.x - value3.x);
					var dy = (value1.y - value3.y);

					var v = (value1.x + dx, value1.y + dy);
					this.localValues.Add(this.Value2, v);
				}
				else//from
				{
					throw new Exception("this should always be set if from");
				}
				this.Result = localValues[this.Value2];
				return true;

			}
			if (!localValues.ContainsKey(this.Value3))
			{
				if (this.InstructionType == InstructionType.Between) //SHOVEL is between F and C
				{ 

					var m = this.FullInput;
					var value1 = this.localValues[this.Key];
					var value2 = this.localValues[this.Value2];

					var dx = (value1.x - value2.x);
					var dy = (value1.y - value2.y);

					var v = (value1.x + dx, value1.y + dy);
					this.localValues.Add(this.Value3, v);
				}
				else//from
				{
					var value2 = this.localValues[this.Key];
					var value3 = this.localValues[this.Value2];
					var v = (value2.x - value3.x, value2.y - value3.y);
					this.localValues.Add(this.Value3, v);

				}

				this.Result = localValues[this.Value3];
				return true;


			}

			throw new Exception("shouldReturnByNow");
		}

		public bool ValidateResults() //validate numbers and see if the expression is true;
		{
			if(this.InstructionType == InstructionType.Between && this.localValues.Count==3)
			{
				var v1 = this.localValues[this.Key];
				var v2 = this.localValues[this.Value2];
				var v3 = this.localValues[this.Value3];
				
				var dx = Math.Abs(v2.x - v3.x);
				var dy = Math.Abs(v2.y - v3.y);

				var v = (Math.Min(v2.x, v3.x) + dx / 2, Math.Min(v2.y, v3.y) + dy / 2);
				return v == v1;
			}
			if(this.InstructionType == InstructionType.From && this.localValues.Count == 3)
			{
				//GFJKWS is +89,+115 from QVGSRS
				//GFJKWS = 11903,11987
				//QVGSRS = 11814,11872
				var v1 = this.localValues[this.Key];
				var v2 = this.localValues[this.Value2];
				var v3 = this.localValues[this.Value3];

				var j = v1.x == v2.x + v3.x;
				var i = v1.y == v2.y + v3.y;
				return j&&i ;
			}
			return true;
		}
		public bool validate()//validates that calculating new values is correct by calculating them in many different way and look if they are the same
		{
			if(this.InstructionType == InstructionType.At){ return true; }
			if(this.localValues.Count != 3)
			{
				return true;
			}

			var i1 = new Instruction(this.FullInput);
			i1.UpdateValues(this.Key, this.localValues[this.Key],true);
			i1.UpdateValues(this.Value2, this.localValues[this.Value2],true);
			var v1 = i1.Execute();

			var i2 = new Instruction(this.FullInput);
			i2.UpdateValues(this.Value2, this.localValues[this.Value2],true);
			i2.UpdateValues(this.Value3, this.localValues[this.Value3], true);
			var v2 = i2.Execute();

			var i3 = new Instruction(this.FullInput);
			i3.UpdateValues(this.Key, this.localValues[this.Key], true);
			i3.UpdateValues(this.Value3, this.localValues[this.Value3], true);
			var v3 = this.InstructionType == InstructionType.From ? true : i3.Execute();

			var result = this.localValues[this.Value3] == i1.Result
				&& this.InstructionType == InstructionType.From ? true : this.localValues[this.Value2] == i3.Result
				&& this.localValues[this.Key] == i2.Result;
			if(!result){
				//throw new Exception("error in validation");
			}
			return result;
		}
	}
}
