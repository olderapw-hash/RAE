using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace RAE;

public static class Extensions
{
	public static string ToJsonIndented(this object @this)
	{
		return JsonConvert.SerializeObject(@this, Formatting.Indented);
	}

	public static string ToJson(this object @this)
	{
		return JsonConvert.SerializeObject(@this);
	}

	public static void ToJsonFile(this object @this, string fileName)
	{
		using StreamWriter textWriter = File.CreateText(fileName);
		new JsonSerializer().Serialize(textWriter, @this);
	}

	public static T FromJson<T>(this string @this)
	{
		return JsonConvert.DeserializeObject<T>(@this);
	}

	public static List<T> NullIfEmpty<T>(this List<T> @this)
	{
		if (@this != null && @this.Count != 0)
		{
			return @this;
		}
		return null;
	}
}
