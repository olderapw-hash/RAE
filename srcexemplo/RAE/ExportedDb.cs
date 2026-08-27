using System;
using System.Collections.Generic;

namespace RAE;

public class ExportedDb
{
	public List<ExportedList> lists { get; set; }

	public Dictionary<string, string> listsTranslation { get; set; }

	public ExportedDb(List<ExportedList> lists, Dictionary<string, string> listsTranslation)
	{
		this.lists = lists;
		this.listsTranslation = listsTranslation;
	}

	public void SaveToJsonFile(string fileName)
	{
		throw new NotSupportedException();
	}

	public void SaveToJsonFiles(string path)
	{
		throw new NotSupportedException();
	}

	public void SaveToSqlFile(string fileName)
	{
		throw new NotImplementedException();
	}
}
