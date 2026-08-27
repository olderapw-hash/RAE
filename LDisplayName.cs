using System.ComponentModel;

public class LDisplayName : DisplayNameAttribute
{
	public static TextStorage Texts;

	private string propertyName;

	public LDisplayName(string propertyName)
	{
		this.propertyName = propertyName;
	}
}
