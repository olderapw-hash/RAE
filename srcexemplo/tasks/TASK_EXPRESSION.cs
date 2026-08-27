using System.IO;

namespace tasks;

public class TASK_EXPRESSION
{
	public int type { get; set; }

	public int value { get; set; }

	public static TASK_EXPRESSION[] New(int size)
	{
		TASK_EXPRESSION[] array = new TASK_EXPRESSION[size];
		for (int i = 0; i < size; i++)
		{
			array[i] = new TASK_EXPRESSION();
		}
		return array;
	}

	internal static void Read(int version, BinaryReader br, TASK_EXPRESSION TASK_EXPRESSION)
	{
		TASK_EXPRESSION.type = br.ReadInt32();
		TASK_EXPRESSION.value = br.ReadInt32();
	}

	internal static void Write(int version, BinaryWriter bw, TASK_EXPRESSION TASK_EXPRESSION)
	{
		bw.Write(TASK_EXPRESSION.type);
		bw.Write(TASK_EXPRESSION.value);
	}
}
