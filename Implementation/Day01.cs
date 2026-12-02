namespace Implementation;

public partial class Day01
{
	public long FirstPart(List<string> input)
	{
		var values = input.Select(x => long.Parse(x)).ToList();
		var group = GetGroup(input, false);

		return group.Aggregate((item1, item2) => item1 *item2);
	}
	public long SecondPart(List<string> input)
	{
		var values = input.Select(x => long.Parse(x)).ToList();
		var group = GetGroup(input, true);
		return group.Aggregate((item1, item2) => item1 *item2);
	}

	public List<long> GetGroup(List<string> input, bool asc)
	{
		var values = input.Select(x => long.Parse(x)).ToList();
		var group = values
			.GroupBy(x => x);
		var ordered = asc 
			? group.OrderBy(x => x.Count())
			: group.OrderByDescending(x => x.Count());
		var result = ordered
			.Take(3)
			.Select(x => x.Key)
			.ToList()
			;
		return result;
	}
}
