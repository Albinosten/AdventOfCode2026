using Implementation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests
{
	[TestClass]
	public class Day07Tests
	{
		[TestMethod]
		public void Day07_First_example()
		{
			var day = new Day07();
			var input = Filereader.GetInputs(day, true);
			Assert.AreEqual((10185, 13797), day.First(input));
		}
		[TestMethod]
		public void Day07_First_example_SingleCommand()
		{

			var day = new Day07();
			var input = new[]
			{
				"A is at 123,456",
				"B is at 121,464",
				"SHOVEL is between A and B"
			}.ToList();
			Assert.AreEqual((122, 460), day.First(input));
		}

		[TestMethod]
		public void Day07_First()
		{
			var day = new Day07();
			var input = Filereader.GetInputs(day);
			Assert.AreEqual((11864, 12266), day.First(input));
		}
		[TestMethod]
		public void Day07_Second()
		{
			var day = new Day07();
			var input = Filereader.GetInputs(day);
			Assert.AreEqual((0,0), day.Second(input));
		}
		[TestMethod]
		public void Day07_Second_Example()
		{
			var day = new Day07();
			var input = Filereader.GetInputs(day);
			Assert.AreEqual((0,0), day.Second(["A is at 123,456"]));
		}

		[TestMethod]
		public void Day07_Second_Example_Between_Instruction()
		{
			var instruction = new Instruction("D is between E and B");
			instruction.UpdateValues("E", (0, 0));
			instruction.UpdateValues("B", (10, 10));
			var result = instruction.Execute();
			Assert.AreEqual((5, 5), instruction.Result);

			instruction = new Instruction("D is between E and B");
			instruction.UpdateValues("D", (0, 0));
			instruction.UpdateValues("B", (10, 10));
			result = instruction.Execute();
			Assert.AreEqual((-10, -10), instruction.Result);

			instruction = new Instruction("D is between E and B");
			instruction.UpdateValues("D", (0, 0));
			instruction.UpdateValues("E", (10, 10));
			result = instruction.Execute();
			Assert.AreEqual((-10, -10), instruction.Result);

			instruction = new Instruction("D is between E and B");
			instruction.UpdateValues("E", (10, 10));
			instruction.UpdateValues("B", (0, 0));
			result = instruction.Execute();
			Assert.AreEqual((5, 5), instruction.Result);

			instruction = new Instruction("D is between E and B");
			instruction.UpdateValues("D", (10, 10));
			instruction.UpdateValues("B", (0, 0));
			result = instruction.Execute();
			Assert.AreEqual((20, 20), instruction.Result);

			instruction = new Instruction("D is between E and B");
			instruction.UpdateValues("D", (10, 10));
			instruction.UpdateValues("E", (0, 0));
			result = instruction.Execute();
			Assert.AreEqual((20, 20), instruction.Result);
		}

		[TestMethod]
		public void Day07_Second_Example_From_Instruction()
		{
			var instruction = new Instruction("B is +17,-161 from A");
			instruction.UpdateValues("A", (0, 0));
			var result = instruction.Execute();
			Assert.AreEqual((17, -161), instruction.Result);
			
			instruction = new Instruction("B is +17,-161 from A");
			instruction.UpdateValues("B", (0, 0));
			result = instruction.Execute();
			Assert.AreEqual((-17, 161), instruction.Result);
		}

		[TestMethod]
		public void Day07_Second_Example_Instruction()
		{
			var instruction = new Instruction("KMSHS is +71,+183 from BK");
			instruction.UpdateValues("BK", (12807,11985));
			var result = instruction.Execute();
			Assert.AreEqual((12878, 12168), instruction.Result);
			Assert.IsTrue(instruction.validate());

			instruction = new Instruction("KMSHS is +71,+183 from BK");
			instruction.UpdateValues("KMSHS", (12878, 12168));
			result = instruction.Execute();
			Assert.AreEqual((12807, 11985), instruction.Result);
			Assert.IsTrue(instruction.validate());
		}

		[TestMethod]
		public void MyTestMetho2d()
		{
			
			var day = new Day07();
			var a = day.First(Filereader.GetInputs(day), "KMSHS");// (12878, 12168)
		}
	}
}
