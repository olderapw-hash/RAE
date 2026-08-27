using System.Collections.Generic;

namespace NextAIPolicyEditor2.ElementsFile;

internal class eList
{
	public string name { get; set; }

	public int offset { get; set; }

	public byte[] header { get; set; }

	public List<string> fields { get; set; }

	public List<string> fields_translated { get; set; }

	public List<string> types { get; set; }

	public List<eItem> items { get; set; }

	public eList()
	{
		offset = -1;
		fields = new List<string>();
		fields_translated = new List<string>();
		types = new List<string>();
		items = new List<eItem>();
	}
}
