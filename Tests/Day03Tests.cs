using Implementation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Tests
{
	[TestClass]
	public class Day03Tests
	{
		[TestMethod]
		public void Day03_First_Example1()
		{
			var input = new[]
			{
				"#...#",
				".....",
				".....",
				".....",
				"#...#",
			}.ToList();
			var day = new Day03();
			var result = day.FirstPart(input);


			Assert.AreEqual(1, result);
		}
		[TestMethod]
		public void Day03_First_Example2()
		{
			var input = new[]
			{
				"#.###",
				".##.#",
				"##.##",
				".#.#.",
				".##.#",
			}.ToList();
			var day = new Day03();
			var result = day.FirstPart(input);


			Assert.AreEqual(1, result);
		}
		[TestMethod]
		public void Day03_First_Example3()
		{
			var input = new[]
			{
				"#..#",
				".##.",
				".##.",
				"#..#",
			}.ToList();
			var day = new Day03();
			var result = day.FirstPart(input);


			Assert.AreEqual(2, result);
		}
		[TestMethod]
		public void Day03_First_Example4()
		{
			var input = new[]
			{
				"#...#",
				".....",
				"..#.#",
				".....",
				"#.#.#",
			}.ToList();
			var day = new Day03();
			var result = day.FirstPart(input);


			Assert.AreEqual(2, result);
		}
		[TestMethod]
		public void Day03_First_Example5()
		{
			var input = new[]
			{
				"#.#.#",
				".....",
				"#.#.#",
				".....",
				"#.#.#",
			}.ToList();
			var day = new Day03();
			var result = day.FirstPart(input);


			Assert.AreEqual(5, result);
		}

		[TestMethod]
		public void Day03_First_Example6()
		{
			var input = new[]
			{
				"#####",
				"#####",
				"#####",
				"#####",
				"#####",
			}.ToList();
			var day = new Day03();
			var result = day.FirstPart(input);


			Assert.AreEqual(30, result);
		}
		[TestMethod]
		public void Day03_First()
		{
			var day = new Day03();
			var result = day.FirstPart(Filereader.GetInputs(day));


			Assert.AreEqual(283, result);
		}
		[TestMethod]
		public void Day03_Second_Example1()
		{
			var input = new[]
			{
				"#...#",
				".....",
				".....",
				".....",
				"#...#",
			}.ToList();
			var day = new Day03();
			var result = day.SecondPart(input);


			Assert.AreEqual(1, result);
		}
		[TestMethod]
		public void Day03_Second_Example2()
		{
			var input = new[]
			{
				".#...",
				"....#",
				".....",
				"#....",
				"...#.",
			}.ToList();
			var day = new Day03();
			var result = day.SecondPart(input);


			Assert.AreEqual(1, result);
		}
		[TestMethod]
		public void Day03_Second_Example3()
		{
			var input = new[]
			{
				"..#..",
				".....",
				"#...#",
				".....",
				"..#..",
			}.ToList();
			var day = new Day03();
			var result = day.SecondPart(input);


			Assert.AreEqual(1, result);
		}
		[TestMethod]
		public void Day03_Second_Example4()
		{
			var input = new[]
			{
				"#..#..#",
				".......",
				".......",
				"#..#..#",
				".......",
				".......",
				"#..#..#",

			}.ToList();
			var day = new Day03();
			var result = day.SecondPart(input);


			Assert.AreEqual(6, result);
		}
		[TestMethod]
		public void Day03_Second_Example5()
		{
			var input = new[]
			{
				"..#....",
				"....#..",
				".#....#",
				"...#...",
				"#....#.",
				"..#....",
				"....#..",

			}.ToList();
			var day = new Day03();
			var result = day.SecondPart(input);


			Assert.AreEqual(6, result);
		}

		[TestMethod]
		public void Day03_Second_Example6()
		{
			var input = new[]
			{
				"#.###",
				".##.#",
				"##.##",
				".#.#.",
				".##.#",

			}.ToList();
			var day = new Day03();
			var result = day.SecondPart(input);


			Assert.AreEqual(5, result);
		}
		[TestMethod]
		public void Day03_Second_Example7()
		{
			var input = new[]
			{
				"#######",
				"#######",
				"#######",
				"#######",
				"#######",
				"#######",
				"#######",
			}.ToList();
			var day = new Day03();
			var result = day.SecondPart(input);


			Assert.AreEqual(196, result);
		}

		[TestMethod]
		public void Day03_Second()
		{

			var day = new Day03();
			var result = day.SecondPart(Filereader.GetInputs(day));


			Assert.AreEqual(947, result);
		}
	}
}
