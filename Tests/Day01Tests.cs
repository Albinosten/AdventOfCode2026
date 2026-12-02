using Implementation;

namespace Tests;

[TestClass]
public sealed partial class Day01Tests
{
	[TestMethod]
	public void Day01_First_Test()
	{
		var files = Filereader.GetInputs(new Day01(), true);
		var day01 = new Day01();

		var result = day01.FirstPart(files);
		Assert.AreEqual(186276, result);
	}

	[TestMethod]
	public void Day01_First()
	{
		var day01 = new Day01();
		var files = Filereader.GetInputs(new Day01());

		var result = day01.FirstPart(files);
		Assert.AreEqual(136963232, result);
	}

	[TestMethod]
	public void Day01_Second_Test()
	{
		var files = Filereader.GetInputs(new Day01(), true);
		var day01 = new Day01();

		var result = day01.SecondPart(files);
		Assert.AreEqual(193050, result);
	}

	[TestMethod]
	public void Day01_Second()
	{
		var day01 = new Day01();
		var files = Filereader.GetInputs(new Day01());

		var result = day01.SecondPart(files);
		Assert.AreEqual(482478000, result);
	}
}
