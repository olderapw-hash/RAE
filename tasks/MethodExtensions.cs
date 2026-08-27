using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace tasks;

public static class MethodExtensions
{
	public static T[] Resize<T>(this T[] array, int newSize)
	{
		Array.Resize(ref array, newSize);
		return array;
	}

	public static ParallelQuery<ATaskTempl> GetAllTasks(this ParallelQuery<ATaskTempl> tasks)
	{
		return tasks.Aggregate(new ConcurrentBag<ATaskTempl>(), delegate(ConcurrentBag<ATaskTempl> acc, ATaskTempl item)
		{
			acc.Add(item);
			if (item.pSub != null && item.pSub.Length != 0)
			{
				foreach (ATaskTempl allTask in item.pSub.GetAllTasks())
				{
					acc.Add(allTask);
				}
			}
			return acc;
		}).AsParallel();
	}

	public static IEnumerable<ATaskTempl> GetAllTasks(this IEnumerable<ATaskTempl> tasks)
	{
		return tasks.Aggregate(new List<ATaskTempl>(), delegate(List<ATaskTempl> acc, ATaskTempl item)
		{
			acc.Add(item);
			if (item.pSub != null && item.pSub.Length != 0)
			{
				acc.AddRange(item.pSub.GetAllTasks());
			}
			return acc;
		});
	}
}
