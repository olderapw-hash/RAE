using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using RSGlobal;

public class DESC_EX
{
	public string head;

	public string body;

	public string creator;

	public string suite;

	public string desc;

	public string proc;

	public string props;

	public string refs;

	public string errors;

	public string duplicates;

	public string watemark;

	public List<string> Refines;

	public bool bOnlyRefines = false;

	public ITEMPOS HighlightItem;

	public bool bBuild = false;

	public DESC_EX([MarshalAs(UnmanagedType.U1)] bool bBuild)
	{
		this.bBuild = bBuild;
		Refines = new List<string>();
	}

	public DESC_EX()
	{
	}

	public void AddRefinedProp(string Prop)
	{
		Refines?.Add(Prop);
		GC.KeepAlive(this);
	}

	public int GetLineCount()
	{
		int num = global::RSGlobal.RSGlobal.CountWords(head, "<br");
		num = global::RSGlobal.RSGlobal.CountWords(body, "<br") + num;
		num = global::RSGlobal.RSGlobal.CountWords(creator, "<br") + num;
		num = global::RSGlobal.RSGlobal.CountWords(suite, "<br") + num;
		num = global::RSGlobal.RSGlobal.CountWords(desc, "<br") + num;
		num = global::RSGlobal.RSGlobal.CountWords(proc, "<br") + num;
		num = global::RSGlobal.RSGlobal.CountWords(props, "<br") + num;
		num = global::RSGlobal.RSGlobal.CountWords(refs, "<br") + num;
		num = global::RSGlobal.RSGlobal.CountWords(errors, "<br") + num;
		num = global::RSGlobal.RSGlobal.CountWords(duplicates, "<br") + num;
		num = global::RSGlobal.RSGlobal.CountWords(watemark, "<br") + num;
		GC.KeepAlive(this);
		return num;
	}
}
