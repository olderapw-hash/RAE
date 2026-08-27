using System.Collections.Generic;

namespace NextAIPolicyEditor2;

public class AIPolicy
{
	public List<CPolicyData> controllers;

	public int header { get; set; }

	public AIPolicy()
	{
		header = 0;
		controllers = new List<CPolicyData>();
	}
}
