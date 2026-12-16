using Implementation;

namespace Tests;

[TestClass]
public sealed partial class Day08Tests
{
	[TestMethod]
	public void Day01_First_Test()
	{		
		var day = new Day08();
		var files = Filereader.GetInputs(day, true);

		var result = day.Solve(files);
		Assert.AreEqual("dceacbed", result);
	}

	[TestMethod]
	public void Day01_First()
	{
		var day = new Day08();
		var files = Filereader.GetInputs(day);

		var result = day.Solve(files);
		Assert.AreEqual("nhkbmvwmdwkbmdnh", result);
	}
	
	[TestMethod]
	public void Day01_Second_Test()
	{		
		var day = new Day08();
		var files = Filereader.GetInputs(day, true);

		var result = day.Solve(files, true);
		Assert.AreEqual("edebcaac", result);
	}

	[TestMethod]
	public void Day01_Second()
	{
		var day = new Day08();
		var files = Filereader.GetInputs(day);

		var result = day.Solve(files,true);
		Assert.AreEqual("bdmvwnhkkwdnhkbm", result);
	}
}
