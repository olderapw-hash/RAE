using System.Collections.Generic;

namespace NextAIPolicyEditor2.ElementsFile;

internal class eFile
{
	public short version;

	public short sig;

	public List<eList> lists;

	public eFile()
	{
		lists = new List<eList>();
	}
}
