using System;
using System.Text;

public class eChoice
{
	public int Control;

	public byte[] ChoiceText;

	public string GetText()
	{
		string result = Encoding.GetEncoding("Unicode").GetString(ChoiceText);
		GC.KeepAlive(this);
		return result;
	}

	public void SetText(string Value)
	{
		Encoding encoding = Encoding.GetEncoding("Unicode");
		byte[] array = new byte[132];
		byte[] bytes = encoding.GetBytes(Value);
		int num = bytes.Length;
		int num2 = array.Length;
		if (num2 > num)
		{
			Array.Copy(bytes, array, num);
		}
		else
		{
			Array.Copy(bytes, array, num2);
		}
		ChoiceText = array;
	}
}
