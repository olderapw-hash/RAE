using System.Text.RegularExpressions;

namespace RSGlobal;

public class RSMySQL
{
	public static string EscapeCharacters(string s)
	{
		MatchEvaluator evaluator = Escaper;
		return Regex.Replace(s, "[\\x00'\"\"\\b\\n\\r\\t\\cZ\\\\%_]", evaluator);
	}

	private static string Escaper(Match match)
	{
		string value = match.Value;
		return value switch
		{
			"\0" => "\\0", 
			"\b" => "\\b", 
			"\n" => "\\n", 
			"\r" => "\\r", 
			"\t" => "\\t", 
			"\u001a" => "\\Z", 
			_ => "\\" + value, 
		};
	}
}
