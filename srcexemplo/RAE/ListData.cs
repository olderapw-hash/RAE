using System.Collections.Generic;

namespace RAE;

public record ListData
{
	public string ListName { get; }

	public Dictionary<string, string> Fields { get; }

	public ListData(string ListName, string[] ElementFields, string[] ElementValues)
	{
		this.ListName = ListName;
		for (int i = 0; i < ElementFields.Length; i++)
		{
			string key = ElementFields[i];
			string value = ElementValues[i];
			Fields[key] = value;
		}
	}
}
