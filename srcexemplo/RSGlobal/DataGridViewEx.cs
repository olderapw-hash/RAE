using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace RSGlobal;

[DefaultMember("Item")]
public class DataGridViewEx : DataGridView
{
	private EventHandler _DragStart;

	public int MouseDownTime;

	[SpecialName]
	public event EventHandler DragStart
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_DragStart = (EventHandler)Delegate.Combine(_DragStart, value);
			GC.KeepAlive(this);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_DragStart = (EventHandler)Delegate.Remove(_DragStart, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	protected void raise_DragStart(object value0, EventArgs value1)
	{
		_DragStart?.Invoke(value0, value1);
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 513 && (int)m.WParam == 1 && base.SelectedRows.Count > 1)
		{
			int num = (short)(int)m.LParam;
			int num2 = (short)((int)m.LParam >>> 16);
			HitTestInfo hitTestInfo = HitTest(num, num2);
			int num3 = -1;
			if (hitTestInfo.Type == DataGridViewHitTestType.Cell)
			{
				num3 = hitTestInfo.RowIndex;
			}
			if (MouseDownTime == 0 && num3 > -1 && base.SelectedRows.Contains(base.Rows[num3]))
			{
				MouseDownTime = (int)RSGlobal.GetTickCount();
				IntPtr result = (IntPtr)1;
				m.Result = result;
				raise_DragStart(m, null);
			}
			else
			{
				MouseDownTime = 0;
				base.WndProc(ref m);
			}
		}
		else
		{
			base.WndProc(ref m);
		}
	}
}
