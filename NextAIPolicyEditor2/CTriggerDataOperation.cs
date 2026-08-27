namespace NextAIPolicyEditor2;

public class CTriggerDataOperation
{
	public int iType { get; set; }

	public object[] pParam { get; set; }

	public int iTargetType { get; set; }

	public int pTargetParam { get; set; }

	public CTriggerDataOperation()
	{
		iType = 0;
		pParam = new object[0];
		iTargetType = 0;
		pTargetParam = 0;
	}
}
