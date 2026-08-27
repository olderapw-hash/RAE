using System.Collections.Generic;

namespace NextAIPolicyEditor2;

public class CPolicyData
{
	public List<CTriggerData> CTD;

	public int version { get; set; }

	public int ID { get; set; }

	public CPolicyData(int id)
	{
		version = 1;
		ID = id;
		CTD = new List<CTriggerData>();
	}

	public CPolicyData()
	{
		version = 1;
		ID = 0;
		CTD = new List<CTriggerData>();
	}
}
