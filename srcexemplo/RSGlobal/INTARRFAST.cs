namespace RSGlobal;

public class INTARRFAST
{
	private static int[] fast_arr = new int[1];

	public static int[] SetInt(int i)
	{
		fast_arr[0] = i;
		return fast_arr;
	}
}
