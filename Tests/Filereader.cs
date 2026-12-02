using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Xml.Linq;

namespace Tests
{
	internal class Filereader
	{
		public static List<string> GetInputs(object puzzle, bool test = false)
		{
			var name = GetFileName(puzzle, test); 
			var fileDirectory = GetFileDirectory(Directory.GetCurrentDirectory());

			var fileName = Path.Combine(fileDirectory, name);
			if (File.Exists(fileName)) 
			{
				return File.ReadAllLines(fileName).ToList();
			}
			throw new FileNotFoundException();
		}
		public static string GetInput(object puzzle, bool test = false)
		{
			var fileDirectory = GetFileDirectory(Directory.GetCurrentDirectory());
			var name = GetFileName(puzzle, test);
			var fileName = Path.Combine(fileDirectory, name);
			if (File.Exists(fileName)) 
			{
				return File.ReadAllLines(fileName).Single();
			}
			throw new FileNotFoundException();
		}
		private static string GetFileName(object puzzle, bool test = false)
		{
			return puzzle.GetType().Name
				+ (test ? "_test" : "")
				+ ".txt"; ;
		}

		public static string GetFileDirectory(string currentDir)
		{
			if(string.IsNullOrEmpty(currentDir))
			{
				throw new Exception();
			}
			var childDir = Directory.GetDirectories(currentDir);
			foreach (var dir in childDir) 
			{
				if(dir.Split(Path.DirectorySeparatorChar).Last() == "Input")
				{
					return dir;
				}
			}
			var a = Directory.GetParent(currentDir)?.FullName ?? "";
			return GetFileDirectory(a);
		}
	}
}
