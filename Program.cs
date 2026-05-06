using System.Globalization;

namespace TextAnalyzer
{
	class Program
	{
		static string[] words;
		static double[] numbers;
		static string originalText = "";

		static void ReadFile(string filename)
		{
			FileInfo fileInfo = new FileInfo(filename);
			Console.WriteLine($"File size: {fileInfo.Length} bytes");

			originalText = File.ReadAllText(filename);

			// Protect decimal separators (commas or points between digits) from
			// being split
			for (int i = 1; i < originalText.Length-1; i++)
			{
				if ( char.IsDigit(originalText[i-1]) && 
					   char.IsDigit(originalText[i+1]) &&
					   ( originalText[i] == '.' || originalText[i] == ',') )
				{
					originalText = originalText.Remove(i, 1).Insert(i, "\x01");
				}
			}

			string[] blocks = originalText.Split(
				[' ', ',', '.', '\n', '\r', '\t', ';'],
				StringSplitOptions.RemoveEmptyEntries | 
				StringSplitOptions.TrimEntries);

			List<string> wordList = new List<string>();
			List<double> numberList = new List<double>();

			foreach (string block in blocks)
			{
				string restored = block.Replace('\x01', '.');
				if (IsNumber(restored))
				{
					numberList.Add(double.Parse(restored, NumberStyles.Any,
					 CultureInfo.InvariantCulture));
				}
				else
				{
					wordList.Add(restored);
				}
			}

			words = wordList.ToArray();
			numbers = numberList.ToArray();
		}

		static bool IsNumber(string text)
		{
			return double.TryParse(text, NumberStyles.Any ,
				CultureInfo.InvariantCulture, out _);
		}

		static void DisplayNumbers()
		{
			Console.WriteLine("Numbers:");
			Console.WriteLine(string.Join(", ", numbers));
		}

		static void DisplayWords()
		{
			Console.WriteLine("Words:");
			Console.WriteLine(string.Join(", ", words));
		}

		static int StartWithLetter(char letter)
		{
			int count = 0;
			Console.WriteLine($"Words starting with '{letter}':");

			foreach (string word in words)
			{
				if (!string.IsNullOrEmpty(word) &&
						char.ToLower(word[0]) == char.ToLower(letter))
				{
					Console.Write(word + ", ");
					count++;
				}
			}

			Console.WriteLine();
			return count;
		}

		static string Head(string filename)
		{
			int length = Math.Min(256, originalText.Length);
			string firstPart = originalText.Substring(0, length);
			return $"{filename} \"{firstPart}\"";
		}

		static void Main(string[] args)
		{
			string filename = "test.txt";

			if (!File.Exists(filename))
			{
				File.WriteAllText(filename,
						"Alice has 12 apples and Bob has 7.5 oranges. " +
						"Andrew bought 42 books and Anna read 3 novels. " +
						"The temperature was 18,6 degrees at 9 oclock.");
			}

			ReadFile(filename);

			DisplayNumbers();
			Console.WriteLine();

			DisplayWords();
			Console.WriteLine();

			char testLetter = 'A';
			int found = StartWithLetter(testLetter);
			Console.WriteLine($"Number of words starting with '{testLetter}': {found}");
			Console.WriteLine();

			Console.WriteLine("Head:");
			Console.WriteLine(Head(filename));
		}
	}
}
