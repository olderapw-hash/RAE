using System.Collections.Generic;

namespace RAE;

public class ExportedDbSeparated
{
	public List<string> listsFiles { get; set; }

	public Dictionary<string, string> listsTranslation { get; set; }

	public ExportedDbSeparated(List<string> listsFiles, Dictionary<string, string> listsTranslation)
	{
		this.listsFiles = listsFiles;
		this.listsTranslation = listsTranslation;
	}
}
