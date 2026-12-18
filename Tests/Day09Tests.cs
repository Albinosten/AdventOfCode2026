using Implementation;

namespace Tests;

[TestClass]
public sealed partial class Day09Tests
{
	[TestMethod]
	public void Day09_First_Test()
	{		
		var day = new Day09();
		var files = Filereader.GetInputs(day, true);

		var result = day.First(files);
		Assert.AreEqual(1853455, result);
	}

	[TestMethod]
	public void Day09_First()
	{
		var day = new Day09();
		var files = Filereader.GetInputs(day);

		var result = day.First(files);
		Assert.AreEqual(8049128194, result);
	}
	
	[TestMethod]
	public async Task Day09_Second_Test()
	{		
		var day = new Day09();
		var files = Filereader.GetInputs(day, true);

		var result = await day.Second(files);
		Assert.AreEqual(2663193, result);
	}

	[TestMethod]
	public async Task Day09_SecondAsync()
	{
		var day = new Day09();
		var files = Filereader.GetInputs(day);

		var result = await day.Second(files);
		Assert.AreEqual(0, result);
	}
}
