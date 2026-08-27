using System;
using System.Collections.Generic;

public class IMPORT_RESULT_LIST
{
	public int l;

	public List<int> AddedItems;

	public List<int> ReplacedItems;

	public IMPORT_RESULT_LIST(int l)
	{
		this.l = l;
		AddedItems = new List<int>();
		ReplacedItems = new List<int>();
	}

	public int[] GetChangedItems()
	{
		int[] array = new int[ReplacedItems.Count + AddedItems.Count];
		AddedItems.CopyTo(array, 0);
		ReplacedItems.CopyTo(array, AddedItems.Count);
		GC.KeepAlive(this);
		return array;
	}
}
