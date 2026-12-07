namespace Implementation
{
	public class Day03
	{
		public long FirstPart(List<string> input)
		{
			var trees = GetTrees(input);
			var treesList = trees.ToList(); ;

			var result = 0;

			for (int t = 0; t < trees.Count; t++)
			{
				var tree = treesList[t];
				for (int i = 0; i < trees.Count; i++)
				{
					var distanceX = treesList[i].x - tree.x;
					var distanceY = treesList[i].y - tree.y;

					if (distanceX > 0 && distanceY == 0)
					{
						if (trees.Contains((tree.x + distanceX, tree.y))
							&& trees.Contains((tree.x, tree.y + distanceX))
							&& trees.Contains((tree.x + distanceX, tree.y + distanceX)))
						{
							result++;
						}
					}
				}
			}
			return result;
		}


		public long SecondPart(List<string> input)
		{
			var trees = GetTrees(input);
			var treesList = trees.ToList(); ;

			var result = 0;
			
			for(int t = 0; t < trees.Count; t++)
			{
				var tree = treesList[t];
				for (int i = 0; i < trees.Count; i++)
				{
					var distanceX = treesList[i].x - tree.x;
					var distanceY = treesList[i].y - tree.y;

					if(distanceX > 0 && distanceY >= 0 && distanceX + distanceY > 0)
					{
						(int x, int y) offsetUpperRight = (tree.x + distanceX, tree.y + distanceY);
						(int x, int y) offsetLowerRight = (offsetUpperRight.x - distanceY, offsetUpperRight.y + distanceX);
						(int x, int y) offsetLowerLeft = (offsetLowerRight.x - distanceX, offsetLowerRight.y - distanceY);
						if (trees.Contains(offsetUpperRight)
							&& trees.Contains(offsetLowerRight)
							&& trees.Contains(offsetLowerLeft)
							)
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
				for (int x = 0; x < row.Length; x++)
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
