using System.Collections.Generic;

namespace NextAIPolicyEditor2;

public class CTriggerData
{
	public CTriggerDataCondition rootConditon;

	public List<CTriggerDataOperation> listOperation;

	public int version { get; set; }

	public byte[] szName { get; set; }

	public string Name
	{
		get
		{
			return new AIFile().GBKBytesToString(szName);
		}
		set
		{
			szName = new AIFile().GBKStringToBytes(value);
		}
	}

	public bool bActive { get; set; }

	public bool bRun { get; set; }

	public bool bAttackValid { get; set; }

	public int uID { get; set; }

	public CTriggerData(int v, int uid)
	{
		version = v;
		szName = new AIFile().GBKStringToBytes("new trigger");
		bActive = true;
		bRun = false;
		bAttackValid = false;
		uID = uid;
		rootConditon = new CTriggerDataCondition();
		listOperation = new List<CTriggerDataOperation>();
	}

	public CTriggerData()
	{
		version = 0;
		szName = new AIFile().GBKStringToBytes("");
		bActive = false;
		bRun = false;
		bAttackValid = false;
		uID = 0;
		rootConditon = new CTriggerDataCondition();
		listOperation = new List<CTriggerDataOperation>();
	}
}
