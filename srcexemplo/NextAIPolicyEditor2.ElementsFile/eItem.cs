using System.Collections.Generic;

namespace NextAIPolicyEditor2.ElementsFile;

internal class eItem
{
	public int ID { get; set; }

	public string name { get; set; }

	public List<object> values { get; set; }

	public eItem()
	{
		values = new List<object>();
	}
}
