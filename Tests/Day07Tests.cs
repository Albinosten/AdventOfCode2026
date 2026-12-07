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
	}
}
