using Implementation;
using System.Diagnostics;

namespace Tests;

[TestClass]
public class Day02Test
{
	[TestMethod]
	[DataRow("roygbv", 11)]
	[DataRow("vbgyor", 30)]
	[DataRow("vvvvvv", 35)]
	[DataRow("rvvvbg", 33)]
	public void Day02_First_Example(string input, int count)
	{
		var day = new Day02();
		Assert.AreEqual(count, day.FirstPart(input));
	}
	[TestMethod]
	public void Day02_First()
	{
		var day = new Day02();
		Assert.AreEqual(3625, day.FirstPart(Filereader.GetInput(day)));
	}

	[TestMethod]
	[DataRow("rybryb", 32)]
	[DataRow("vrvbvg", 33)]
	[DataRow("groovyyoyo", 55)]
	[DataRow("roygbvroygbvroygbv", 103)]
	public void Day02_Second_Example(string input, int count)
	{
		var day = new Day02();
		Assert.AreEqual(count, day.SecondPart(input));
	}

	[TestMethod]
	public void Day02_Second()
	{
		var day = new Day02();
		Assert.AreEqual(6007, day.SecondPart(Filereader.GetInput(day)));
	}

}
