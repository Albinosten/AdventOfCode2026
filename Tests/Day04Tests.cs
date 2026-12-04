using Implementation;

namespace Tests
{
	[TestClass]
	public class Day04Tests
	{
		[TestMethod]
		public void Day04_First()
		{
			var day = new Day04();
			var result = day.Solve(Filereader.GetInputs(day));
			Assert.AreEqual(8029, result);
		}

		[TestMethod]
		public void Day04_Second() //should be able to be solved by first part if i concatenate all inputs
		{
			var day = new Day04();
			var result = day.Solve([string.Join("", Filereader.GetInputs(day))]);

			Assert.AreEqual(1605, result);
		}

		[TestMethod]
		public void Day04_First_Example()
		{
			var input = new[]
			{
				"rgbrgbrgbr",
				"?rv",
				"o??v???y",
				"??bg?v??",
				"??b?????",
				"???",
			};
			var day = new Day04();
			Assert.AreEqual(16, day.Solve(input));
		}

		[TestMethod]
		[DataRow("rgbrgbrgbr", 3)]
		[DataRow("?rv", 2)]
		[DataRow("o??v???y", 5)]
		[DataRow("??bg?v??", 4)]
		[DataRow("??b?????", 1)]
		[DataRow("???", 1)]
		[DataRow("?r??", 1)]
		[DataRow("g?r", 3)]
		[DataRow("?rv?y??", 4)]
		[DataRow("???bo?b?", 3)]
		[DataRow("????b?y?", 3)]
		public void Day04_First_Example_OneByOne(string input, int count)
		{
			var day = new Day04();
			Assert.AreEqual(count, day.Solve([input]));
		}

		[TestMethod]
		public void Day04_Second_Example()
		{
			var input = new[]
			{
"rro??",
"?g",
"?g???",
"??r?????",
"??g?",
"??",
"yy?v?o",
"???v",
"b?g??",
"?y??v?or",
"????r?o",
"??",
"?????",
"?r??v?r",
			};
			var day = new Day04();
			Assert.AreEqual(16, day.Solve([string.Join("", input)]));
		}
	}
}
