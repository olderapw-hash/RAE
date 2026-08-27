using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace RAE;

public class ElementsToJsonExporter
{
	public static void ExportToFile(List<ListData> lists, string fileName)
	{
		using StreamWriter textWriter = File.CreateText(fileName);
		JsonSerializer jsonSerializer = new JsonSerializer();
		jsonSerializer.Formatting = Formatting.Indented;
		jsonSerializer.Serialize(textWriter, new { lists });
	}
}
