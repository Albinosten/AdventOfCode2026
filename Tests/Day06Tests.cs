using Implementation;

namespace Tests
{
	[TestClass]
	public class Day06Tests
	{
		[TestMethod]
		public void Day06_First_Example()
		{
			var day = new Day06();
			var inputs = Filereader.GetInputs(day, true);

			Assert.AreEqual(6, day.First(inputs));
		}

		[TestMethod]
		public void Day06_First()
		{
			var day = new Day06();
			var inputs = Filereader.GetInputs(day);

			Assert.AreEqual(499, day.First(inputs));
		}

		[TestMethod]
		public void Day06_Second()
		{
			var day = new Day06();
			var inputs = Filereader.GetInputs(day);

			Assert.AreEqual((45,55), day.Second(inputs));
		}
	}
}
