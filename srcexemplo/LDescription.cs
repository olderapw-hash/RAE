using System.ComponentModel;

public class LDescription : DescriptionAttribute
{
	public static TextStorage Texts;

	private string propertyName;

	public LDescription(string propertyName)
	{
		this.propertyName = propertyName;
	}
}
