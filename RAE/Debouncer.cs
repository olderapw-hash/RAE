using System;
using System.Threading;

namespace RAE;

public class Debouncer : IDisposable
{
	private readonly Action _action;

	private readonly TimeSpan _delay;

	private readonly object _lock = new object();

	private readonly Timer _timer;

	private bool _disposed;

	private DateTime _lastTimeScheduled;

	public Debouncer(Action action, TimeSpan delay)
	{
		_action = action ?? throw new ArgumentNullException("action");
		_delay = delay;
		_timer = new Timer(OnTimerElapsed, null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
	}

	public void Schedule()
	{
		lock (_lock)
		{
			if (!_disposed)
			{
				DateTime utcNow = DateTime.UtcNow;
				if (!(utcNow - _lastTimeScheduled < TimeSpan.FromMilliseconds(50.0)))
				{
					_lastTimeScheduled = utcNow;
					_timer.Change(_delay, Timeout.InfiniteTimeSpan);
				}
			}
		}
	}

	private void OnTimerElapsed(object state)
	{
		lock (_lock)
		{
			if (!_disposed)
			{
				try
				{
					_action();
					return;
				}
				catch
				{
					return;
				}
			}
		}
	}

	public void Dispose()
	{
		lock (_lock)
		{
			if (!_disposed)
			{
				_disposed = true;
				_timer?.Dispose();
			}
		}
	}
}
