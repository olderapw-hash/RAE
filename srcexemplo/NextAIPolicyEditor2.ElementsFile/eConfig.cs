using System.Collections.Generic;

namespace NextAIPolicyEditor2.ElementsFile;

internal class eConfig
{
	public int list_count { get; set; }

	public int conv_list { get; set; }

	public List<eList> lists { get; set; }

	public eConfig()
	{
		lists = new List<eList>();
	}
}
