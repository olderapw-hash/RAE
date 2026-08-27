namespace RAE;

public class ExportedTask
{
	public int taskId { get; set; }

	public string html { get; set; }

	public ExportedTask(int id, string name, string? color, int image, bool isSubQuest, string html, string file)
	{
		this.html = html;
	}
}
