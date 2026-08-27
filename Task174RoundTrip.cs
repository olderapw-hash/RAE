using System;
using System.IO;
using tasks;

internal static class Task174RoundTrip
{
	public static int Run(string input, string output, int patchId = 0, string patchName = null, int itemId = 0, int itemCount = 0)
	{
		using(var source=File.OpenRead(input)) using(var reader=new BinaryReader(source))
		{
			int magic=reader.ReadInt32(),version=reader.ReadInt32(),count=reader.ReadInt32();
			if(magic!=-1819966623||version!=189) return 2;
			int[] oldOffsets=new int[count];for(int i=0;i<count;i++)oldOffsets[i]=reader.ReadInt32();
			ATaskTempl[] roots=new ATaskTempl[count];
			for(int i=0;i<count;i++)
			{
				long end=i+1<count?oldOffsets[i+1]:source.Length;source.Position=oldOffsets[i];byte[] raw=reader.ReadBytes(checked((int)(end-oldOffsets[i])));
				Task174LosslessStore.BeginRoot();using(var memory=new MemoryStream(raw,false))using(var rr=new BinaryReader(memory)){roots[i]=Task174ReferenceReader.Read(rr,189);if(rr.BaseStream.Position!=rr.BaseStream.Length)return 3;}Task174LosslessStore.CompleteRoot(raw);
			}
			if(patchId>0 && !Patch(roots,patchId,patchName,itemId,itemCount)) return 4;
			using(var target=File.Create(output))using(var writer=new BinaryWriter(target))
			{
				writer.Write(magic);writer.Write(version);writer.Write(count);writer.Write(new byte[count*4]);int[] offsets=new int[count];
				for(int i=0;i<count;i++){offsets[i]=checked((int)target.Position);writer.Write(Task174NativeWriter.Build(roots[i]));}
				target.Position=12;foreach(int offset in offsets)writer.Write(offset);
			}
		}
		return 0;
	}
	private static bool Patch(ATaskTempl[] tasks,int id,string name,int itemId,int itemCount){foreach(var task in tasks){if(task.m_ID==id){if(name!="-")task.Name=name;if(itemId>0){var old=task.m_PremItems??new ITEM_WANTED[0];Array.Resize(ref old,old.Length+1);old[old.Length-1]=new ITEM_WANTED{m_ulItemTemplId=itemId,m_bCommonItem=true,m_ulItemNum=itemCount,m_fProb=1f};task.m_PremItems=old;}return true;}if(task.pSub!=null&&Patch(task.pSub,id,name,itemId,itemCount))return true;}return false;}
}
