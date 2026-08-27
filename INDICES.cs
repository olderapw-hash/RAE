public struct INDICES
{
	public int a;

	public int b;

	public int c;

	public INDICES(int a, int b, int c)
	{
		this.a = a;
		this.b = b;
		this.c = c;
	}

	public INDICES(int a, int b)
	{
		c = 0;
		this.a = a;
		this.b = b;
	}

	public INDICES(int a)
	{
		b = 0;
		c = 0;
		this.a = a;
	}
}
