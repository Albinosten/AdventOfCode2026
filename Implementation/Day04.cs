namespace Implementation
{
	public class Day04
	{

		//Regex could possible solve this but i dont like Regex
		public long Solve(IList<string>barcodes)
		{
			var result = 0;
			foreach (var barcode in barcodes)
			{
				for(int i = 1; i <= barcode.Length;i++)
				{
					if (TestSubstring(barcode, i))
					{
						result += i;
						break;
					}
				}
			}
			return result;
		}

		private bool TestSubstring(string barcode, int length) 
		{
			var substrings = barcode
				.Chunk(length)
				.ToList();
			var unique = new HashSet<char>();
			for (int i = 0; i < length; i++)
			{
				for (int j = 0; j < substrings.Count; j++)
				{
					try
					{
						var d = substrings[j][i];
						if(d != '?')
						{
							unique.Add(d);
						}
						if (unique.Count > 1)
						{
							return false;
						}
					}
					catch (IndexOutOfRangeException e) 
					{
					}
				}
				unique.Clear();
			}

			return true;
		}

		/// <summary>
		/// Old solution takes 400x time
		/// </summary>
		/// <param name="barcodes"></param>
		/// <returns></returns>
		public long SolveWithOldSolution(IList<string> barcodes)
		{
			var result = 0;
			foreach (var barcode in barcodes)
			{
				for (int i = 1; i <= barcode.Length; i++)
				{
					var substring = string.Join("", barcode.Take(i));

					var potentialSubstrings = GetPotentialStrings(substring.ToArray(), barcode);
					if (CheckSubstrings(potentialSubstrings, barcode))
					{
						result += i;
						break;
					}
				}
			}
			return result;
		}

		private bool CheckSubstrings(IEnumerable<string> substrings,string barcode)
		{
			foreach (var _subString in substrings)
			{
				var mask = Repeat(_subString, barcode.Length);

				if (Check(barcode, mask))
				{
					return true;
				}
			}
			return false;
		}

		private IEnumerable<string> GetPotentialStrings(char[] substring, string barcode)
		{
			var uniqueCharacter = barcode
					.Where(x => x != '?')
					.Distinct()
					.ToArray();
			return GetPotentialStrings(substring, uniqueCharacter, barcode, 0);
		}
		private IEnumerable<string> GetPotentialStrings(char[] substring, char[] uniqueCodes, string barcode, int startIndex)
		{
			for (int index = startIndex; index < substring.Length; index++)
			{ 
				if(substring[index] == '?')
				{
					for(int j = 0; j < uniqueCodes.Length; j++)
					{
						var newSubString = new Char[substring.Length];
						Array.Copy(substring, newSubString, substring.Length);
						newSubString[index] = uniqueCodes[j];
						var _newSubString = string.Join("", newSubString);
						var mask = Repeat(_newSubString, barcode.Length);
						if(PotentialCheck(barcode,mask))
						{
							foreach(var a in this.GetPotentialStrings(newSubString, uniqueCodes, barcode, index + 1))
							{
								yield return a;
							}
						}
						
					}
				}
			}
			if(!substring.Any(x => x == '?') || substring.All(x => x == '?'))
			{
				yield return string.Join("", substring);
			}
		}

		private string Repeat(string substring,int count)
		{
			return string.Join("", Enumerable.Repeat(substring, count / substring.Length + 1));
		}
		private bool Check(string barcode, string fixedBarcode)
		{
			for (int i = 0; i < barcode.Length; i++) 
			{
				var bar = barcode[i];
				var fix = fixedBarcode[i];
				if(!(bar == '?' ||bar == fix))
				{
					return false;
				}
			}

			return true;
		}
		private bool PotentialCheck(string barcode, string fixedBarcode)
		{
			for (int i = 0; i < barcode.Length; i++) 
			{
				var bar = barcode[i];
				var fix = fixedBarcode[i];
				if(!(bar == '?' || bar == fix || fix == '?'))
				{
					return false;
				}
			}

			return true;
		}
	}
}
