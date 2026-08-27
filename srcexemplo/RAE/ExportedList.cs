using System;
using System.Collections.Generic;

namespace RAE;

public class ExportedList
{
	public string name { get; set; }

	public int index { get; set; }

	public bool isMatter { get; set; }

	public string? typesList { get; set; }

	public string? subtypesList { get; set; }

	public List<ExportedItem> items { get; set; }

	public Dictionary<string, string> fieldsTranslation { get; set; }

	public ExportedList(string name, int index, bool isMatter, string? typesList, string? subtypesList, List<ExportedItem> items, Dictionary<string, string> fieldsTranslation)
	{
		this.name = name;
		this.index = index;
		this.isMatter = isMatter;
		this.typesList = typesList;
		this.subtypesList = subtypesList;
		this.items = items;
		this.fieldsTranslation = fieldsTranslation;
	}

	public void SaveToJsonFile(string fileName)
	{
		throw new NotSupportedException();
	}
}
