namespace Implementation
{
	public class Day03
	{
		
		public long FirstPart(List<string> input)
		{
			var trees = GetTrees(input);

			var result = 0;
			foreach(var tree in trees)
			{
				for(int distance = 1; distance < 150;distance++)
				{
					var upperRight = (tree.x + distance, tree.y);
					var lowerLeft= (tree.x, tree.y+distance);
					var lowerRight = (tree.x + distance, tree.y + distance);
					if(trees.Contains(upperRight) && trees.Contains(lowerLeft) && trees.Contains(lowerRight))
					{
						result++;
					}
				}
			}

			return result;
		}
		public long SecondPart(List<string> input)
		{
			var trees = GetTrees(input);

			var result = 0;
			foreach (var tree in trees)
			{
				for (int distance = 1; distance < 150; distance++)
				{
					for(int offset = 0; offset < 150;offset++)
					{
						(int x, int y) offsetUpperRight = (tree.x + distance, tree.y + offset);
						(int x, int y) offsetLowerRight = (offsetUpperRight.x - offset, offsetUpperRight.y + distance);
						(int x, int y) offsetLowerLeft = (offsetLowerRight.x - distance, offsetLowerRight.y - offset);
						if (trees.Contains(offsetUpperRight) && trees.Contains(offsetLowerLeft) && trees.Contains(offsetLowerRight))
						{
							result++;
						}
					}
				}
			}
			return result;
		}

		private HashSet<(int x, int y)> GetTrees(List<string>input)
		{
			var trees = new HashSet<(int x, int y)>();
			for (int y = 0; y < input.Count; y++)
			{
				var row = input[y];
				for (int x = 0; x < row.Count(); x++)
				{
					if (row[x] == '#')
					{
						trees.Add((x, y));
					}
				}
			}
			return trees;
		}
	}
}
