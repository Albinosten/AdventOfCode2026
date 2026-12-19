namespace Implementation
{
	public enum Orientation
	{
		Right,Left, Up, Down
	}
	public static class Helper
	{
		public static Orientation GetOposite(this Orientation orientation) => orientation switch
		{
			Orientation.Down => Orientation.Up,
			Orientation.Up => Orientation.Down,
			Orientation.Right=> Orientation.Left,
			Orientation.Left=> Orientation.Right,
		};
		public static List<(Point2DKey key, Orientation orientation)> GetNeighbours(this Point2DKey key)
		{
			return new List<(Point2DKey, Orientation)>()
			{
				(Point2DKey.Create(key.X + 1,key.Y),Orientation.Right),//right
				(Point2DKey.Create(key.X,key.Y + 1),Orientation.Down),//down
				(Point2DKey.Create(key.X - 1,key.Y),Orientation.Left),//left
				(Point2DKey.Create(key.X,key.Y - 1),Orientation.Up),//up
			};
		}
		public static List<((int x, int y) key, Orientation orientation)> GetNeighbours(this (int x,int y) key)
		{
			var result = new List<((int x, int y), Orientation)>()
			{
				((key.x + 1,key.y),Orientation.Right),//right
				((key.x,key.y + 1),Orientation.Down),//down
				((key.x - 1,key.y),Orientation.Left),//left
				((key.x,key.y - 1),Orientation.Up),//up
			};

			return result;

		}
		public static List<List<T>> GetPermutations<T>(this IEnumerable<T> list, int length, bool allowRepetition = false)
		{
			var items = list.ToList();
			if (length == 1) return items.Select(t => new List<T> { t }).ToList();

			return GetPermutations(items, length - 1, allowRepetition)
				.SelectMany(t => allowRepetition ? items : items.Where(e => !t.Contains(e)),
					(t1, t2) => t1.Concat(new[] { t2 }).ToList())
				.ToList();
		}
		public static void AddRange<T>(this IList<T> list, IEnumerable<T> range)
		{
			foreach (var r in range)
			{
				list.Add(r);
			}
		}
		public static void AddRange<T>(this HashSet<T> list, IEnumerable<T> range)
		{
			foreach (var r in range)
			{
				list.Add(r);
			}
		}

	}
}
