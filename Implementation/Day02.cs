namespace Implementation;

public class Day02
{
	public long FirstPart(string input)
	{
		var currentPos = 'r';
		long distance = 0;

		for (int i = 0; i < input.Length; i++)
		{
			var newPos = input[i];
			distance += GetDistance(currentPos, newPos);

			currentPos = newPos;
		}
		return distance;
	}

	public long SecondPart(string input)
	{
		var currentPos = 'r';
		long result = 0;

		var charGroup = input
			.GroupBy(x => x)
			.ToDictionary(x => x.Key, x => x.Count());

		while(charGroup.Any())
		{
			char maxDistanceChar = charGroup.First().Key;
			var maxDistance = GetDistance(currentPos, maxDistanceChar);
			foreach(var ch in charGroup)
			{
				var distance = GetDistance(currentPos, ch.Key);
				if (distance > maxDistance) 
				{
					maxDistance = distance;
					maxDistanceChar = ch.Key;
				}
			}

			result += maxDistance + 6 * (charGroup[maxDistanceChar]-1);
			currentPos = maxDistanceChar;
			charGroup.Remove(maxDistanceChar);
		}

		return result;
	}

	private int GetDistance(char start, char end)
	{
		var path = "roygbvroygbvroygbvroygbvroygbvroygbvroygbvroygbv";
		var indexOfStart = path.IndexOf(start);
		var indexOfEnd = path.Substring(indexOfStart).IndexOf(end);
		return indexOfEnd == 0
			? 6
			: indexOfEnd;
	}
}
