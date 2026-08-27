using System.Windows.Forms;

namespace RSGlobal;

public class NumericUpDownEx : NumericUpDown
{
	public bool bDisableMouseWheel = true;

	public bool IsPercent = false;

	protected override void WndProc(ref Message m)
	{
		if (!bDisableMouseWheel || m.Msg != 522)
		{
			base.WndProc(ref m);
		}
	}

	protected override void UpdateEditText()
	{
		if (RSGlobal.UpdateEditText || base.ChangingText)
		{
			return;
		}
		base.ChangingText = true;
		string universalFloated = Text;
		if (string.IsNullOrWhiteSpace(universalFloated))
		{
			return;
		}
		RSGlobal.UpdateEditText = true;
		int num;
		if (IsPercent)
		{
			string text = universalFloated;
			if (text[text.Length - 1] == '%' || base.UserEdit)
			{
				num = 1;
				goto IL_007f;
			}
		}
		num = 0;
		goto IL_007f;
		IL_007f:
		bool flag = (byte)num != 0;
		if (flag || base.DecimalPlaces > 0)
		{
			universalFloated = NumberConverter.GetUniversalFloated(universalFloated, flag);
		}
		if (universalFloated != Text)
		{
			Text = universalFloated;
		}
		base.ChangingText = false;
		base.UpdateEditText();
		if (IsPercent)
		{
			base.ChangingText = true;
			decimal value = base.Value;
			int num2 = 2;
			decimal num3 = 0.0001m;
			num2 = ((value < num3) ? 4 : num2);
			string text2 = RSGlobal.ToPercent(value, num2);
			Text = text2;
		}
		RSGlobal.UpdateEditText = false;
	}
}
