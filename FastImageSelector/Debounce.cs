using System;
using System.Windows.Forms;

namespace FastImageSelector;

public class Debounce
{
	private readonly Action _action;

	private readonly int _interval;

	private long _version;

	public bool IsScheduled { get; private set; }

	public Debounce(Action action, int interval)
	{
		_action = action;
		_interval = interval;
	}

	public void CancelSchedule()
	{
		_version++;
		IsScheduled = false;
	}

	public void Launch()
	{
		long v = ++_version;
		IsScheduled = true;
		Timer timer = new Timer
		{
			Interval = _interval,
			Enabled = true
		};
		timer.Tick += delegate
		{
			timer.Stop();
			if (_version == v)
			{
				_action();
				IsScheduled = false;
			}
		};
	}
}
