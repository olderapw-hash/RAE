using System.Drawing;

namespace sTASKedit;

public class Fields
{
	public bool EnableChangeConf = false;

	public bool EnableShowTips = true;

	public int PWDBLang = 0;

	public bool EnableBackups = true;

	public bool EnableToClipboard = true;

	public int Language = -1;

	public bool EnableShowDigits = false;

	public bool EnableShowPercents = false;

	public bool EnableAutoLoadTasks = false;

	public bool EnableAutoLoadElements = false;

	public bool EnableShowInfo = true;

	public bool EnableSetNewID = true;

	public bool EnableAutoDetectNewID = true;

	public bool EnableShowMarks = true;

	public bool EnableShowGreeting = true;

	public bool IgnoreColorCod = false;

	public bool UseUdE = false;

	public Size PWDBWindow_Size = new Size(0, 0);

	public Size SelectIdWindow_Size = new Size(0, 0);

	public Size SelectItemIdWindow_Size = new Size(0, 0);

	public Size SelectBuffIdWindow_Size = new Size(0, 0);

	public Size SelectWorldIdWindow_Size = new Size(0, 0);

	public Size SelectSkillIdWindow_Size = new Size(0, 0);

	public Size SelectTaskDescriptionIdWindow_Size = new Size(0, 0);

	public Size SelectRelayStationIdWindow_Size = new Size(0, 0);

	public Size SelectTransformedFormIdWindow_Size = new Size(0, 0);

	public Size SelectGrowthTargetWindow_Size = new Size(0, 0);

	public FilesPath FilesPath = new FilesPath();
}
