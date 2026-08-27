using System;
using System.Text;

public class eQuestion
{
	public int QuestionID;

	public int Control;

	public int QuestionTextLength;

	public byte[] QuestionText;

	public int ChoiceQount;

	public eChoice[] Choices;

	public string GetText()
	{
		string result = Encoding.GetEncoding("Unicode").GetString(QuestionText);
		GC.KeepAlive(this);
		return result;
	}

	public void SetText(string Value)
	{
		QuestionTextLength = (int)((nint)(QuestionText = Encoding.GetEncoding("Unicode").GetBytes(Value + "\0")).LongLength / 2);
	}
}
