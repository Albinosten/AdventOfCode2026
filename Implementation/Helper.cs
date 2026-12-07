namespace Implementation
{
	public static class Helper
	{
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
