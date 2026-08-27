using System;
using System.Collections.Generic;
using tasks;

namespace RAE;

public class ExportedDbTasks
{
	public List<ExportedTask> tasks { get; set; }

	public ExportedDbTasks(List<ExportedTask> tasks)
	{
		this.tasks = tasks;
	}

	public void SaveToJsonFiles(string path, IDictionary<int, ATaskTempl> datas)
	{
		throw new NotSupportedException();
	}
}
