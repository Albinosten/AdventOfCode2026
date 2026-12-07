using Implementation;

namespace Tests
{
	[TestClass]
	public class Day05Tests
	{
		[TestMethod]
		public void Day05_First_example()
		{
			var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
			var day = new Day05();

			Assert.AreEqual(4268, day.First(input));
		}
		[TestMethod]
		public void Day05_First()
		{
			var day = new Day05();
			var input = Filereader.GetInput(day);

			Assert.AreEqual(23444, day.First(input));
		}
		[TestMethod]
		public void Day05_Second_example()
		{
			var input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
			var day = new Day05();

			Assert.AreEqual(35332647, day.Second(input));
		}

		[TestMethod]
		public void Day05_Second()
		{
			var day = new Day05();
			var input = Filereader.GetInput(day);

			Assert.AreEqual(40914088, day.Second(input));
		}
	}
}
