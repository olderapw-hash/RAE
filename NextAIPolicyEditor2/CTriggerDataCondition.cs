namespace NextAIPolicyEditor2;

public class CTriggerDataCondition
{
	public CTriggerDataCondition ConditionLeft;

	public CTriggerDataCondition ConditionRight;

	public int OperID { get; set; }

	public byte[] Value { get; set; }

	public int Type { get; set; }

	public int SubNodeL { get; set; }

	public int SubNodeR { get; set; }

	public CTriggerDataCondition()
	{
		OperID = 2;
		Value = new byte[0];
		Type = 3;
	}
}
