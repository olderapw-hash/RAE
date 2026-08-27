using System.Windows.Forms;

namespace NpcGenDataEditor;

public class LLKHEventArgs
{
	private Keys keys;

	private bool pressed;

	private uint scCode;

	private uint time;

	public bool Hooked { get; set; }

	public bool IsPressed => pressed;

	public Keys Keys => keys;

	public uint ScanCode => scCode;

	public uint Time => time;

	public LLKHEventArgs(Keys keys, bool pressed, uint time, uint scanCode)
	{
		this.keys = keys;
		this.pressed = pressed;
		this.time = time;
		scCode = scanCode;
	}
}
