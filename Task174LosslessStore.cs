using System;
using System.Collections.Generic;
using tasks;

internal static class Task174LosslessStore
{
	private sealed class RootRecord { public byte[] Bytes; }
	private sealed class TaskRecord { public RootRecord Root; public int FixedOffset; public byte[] BaselineFixed; public Dictionary<string,byte[]> Segments; }
	private static readonly Dictionary<ATaskTempl, TaskRecord> Records = new Dictionary<ATaskTempl, TaskRecord>();
	public static bool Active { get; private set; }
	private sealed class PendingTask { public ATaskTempl Task; public int Offset; public Dictionary<string,byte[]> Segments=new Dictionary<string,byte[]>(); }
	[ThreadStatic] private static List<PendingTask> pending;
	[ThreadStatic] private static PendingTask current;
	public static void Reset(){Records.Clear();pending=null;current=null;Active=false;}

	public static void BeginRoot() { pending = new List<PendingTask>(); current=null; }
	public static void Register(ATaskTempl task, int fixedOffset) { current=new PendingTask{Task=task,Offset=fixedOffset}; pending?.Add(current); }
	public static void Capture(string name, byte[] bytes) { if(current!=null) current.Segments[name]=bytes??new byte[0]; }
	public static void CompleteRoot(byte[] bytes)
	{
		Active = true;
		var root=new RootRecord{Bytes=bytes};
		if(pending!=null) foreach(var item in pending)
		{
			byte[] baseline=new byte[1625];
			Buffer.BlockCopy(bytes,item.Offset,baseline,0,baseline.Length);
			Task174FixedCodec.Write(baseline,item.Task);
			Records[item.Task]=new TaskRecord{Root=root,FixedOffset=item.Offset,BaselineFixed=baseline,Segments=item.Segments};
		}
		pending=null;current=null;
	}
	public static byte[] Fixed(ATaskTempl task)
	{
		TaskRecord record;if(!Records.TryGetValue(task,out record)) throw new InvalidOperationException("Task 1.7.4 sem bloco nativo original.");
		byte[] data=new byte[1625];Buffer.BlockCopy(record.Root.Bytes,record.FixedOffset,data,0,data.Length);return data;
	}
	public static byte[] Segment(ATaskTempl task,string name)
	{
		TaskRecord record;byte[] data;if(!Records.TryGetValue(task,out record)||record.Segments==null||!record.Segments.TryGetValue(name,out data)) return new byte[0];return data;
	}
	public static byte[] Build(ATaskTempl rootTask)
	{
		TaskRecord record;
		if(!Records.TryGetValue(rootTask,out record)) throw new InvalidOperationException("Task 1.7.4 sem registro binário original. Reabra o tasks.data antes de salvar.");
		byte[] output=(byte[])record.Root.Bytes.Clone();
		PatchTree(rootTask,output);
		return output;
	}
	private static void PatchTree(ATaskTempl task,byte[] output)
	{
		TaskRecord record;
		if(!Records.TryGetValue(task,out record)) throw new InvalidOperationException("Subtask 1.7.4 sem posição nativa.");
		byte[] current=new byte[1625];
		Buffer.BlockCopy(output,record.FixedOffset,current,0,current.Length);
		Task174FixedCodec.Write(current,task);
		for(int i=0;i<current.Length;i++)
			if(current[i]!=record.BaselineFixed[i]) output[record.FixedOffset+i]=current[i];
		if(task.pSub!=null) foreach(ATaskTempl child in task.pSub) PatchTree(child,output);
	}
}
