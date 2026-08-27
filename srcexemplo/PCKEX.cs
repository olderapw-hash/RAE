using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using RSGlobal;

public class PCKEX
{
	public class PCKDir
	{
		public string Name;

		public IDictionary<string, PCKDir> Dirs = new Dictionary<string, PCKDir>();

		public IDictionary<string, int> Files;

		public int _files_start_index = 0;

		public int FileCount
		{
			get
			{
				int num = 0;
				IDictionary<string, int> files = Files;
				if (files != null)
				{
					num = files.Count;
				}
				IDictionary<string, PCKDir> dirs = Dirs;
				if (dirs != null)
				{
					foreach (PCKDir value in dirs.Values)
					{
						num = value.FileCount + num;
					}
				}
				GC.KeepAlive(this);
				return num;
			}
		}

		public PCKDir(string Name)
		{
			this.Name = Name;
		}

		public PCKDir GetOrAddSubDir(string DirName)
		{
			PCKDir value = null;
			if (!Dirs.TryGetValue(DirName, out value))
			{
				value = new PCKDir(DirName);
				Dirs.Add(DirName, value);
			}
			GC.KeepAlive(this);
			return value;
		}

		public void AddFileToHierarchy(string path, int index)
		{
			string[] array = path.Split('\\');
			PCKDir pCKDir = this;
			int num = (int)((nint)array.LongLength - 1);
			int num2 = _files_start_index;
			if (num2 < num)
			{
				do
				{
					pCKDir = pCKDir.GetOrAddSubDir(array[num2]);
					num2++;
				}
				while (num2 < num);
			}
			string key = array[num];
			if (pCKDir.Files == null)
			{
				pCKDir.Files = new Dictionary<string, int>();
			}
			if (!pCKDir.Files.ContainsKey(key))
			{
				pCKDir.Files.Add(key, index);
			}
			GC.KeepAlive(this);
		}
	}

	public PckProgressHandler PH;

	public PCK Pck = null;

	public eListCollection eLC = null;

	private PckExtractorProgressEventArgs Progress;

	private ulong StartTime;

	public PCKDir Hierarchy;

	public string RemainingTime
	{
		get
		{
			PckExtractorProgressEventArgs progress = Progress;
			long totalSize = progress.TotalSize;
			long passedSize = progress.PassedSize;
			if (passedSize < totalSize / 10)
			{
				return null;
			}
			double num = (double)passedSize / (double)totalSize;
			ulong startTime = StartTime;
			double num2 = (double)(global::RSGlobal.RSGlobal.GetTickCount64() - startTime) / (num * 100.0) / 1000.0;
			uint num3 = (uint)Math.Round((1.0 - num) * 100.0 * num2);
			if (num3 == 0)
			{
				GC.KeepAlive(this);
				return null;
			}
			string result = CommonStorage.SecondsToString(num3, bShowSeconds: false, bZeroIsNotForever: true);
			GC.KeepAlive(this);
			return result;
		}
	}

	[SpecialName]
	public event PckProgressHandler OnExtractProgress
	{
		add
		{
			PH = (PckProgressHandler)Delegate.Combine(PH, value);
			GC.KeepAlive(this);
		}
		remove
		{
			PH = (PckProgressHandler)Delegate.Remove(PH, value);
			GC.KeepAlive(this);
		}
	}

	[SpecialName]
	public void raise_OnExtractProgress(object sender, PckExtractorProgressEventArgs e)
	{
		if (PH != null)
		{
			PH(sender, e);
		}
		GC.KeepAlive(this);
	}

	public PCKEX(PCK Pck)
	{
		this.Pck = Pck;
		CreateHierarchy();
	}

	public PCKEX(PCK Pck, eListCollection eLC)
	{
		this.Pck = Pck;
		this.eLC = eLC;
		CreateHierarchy();
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool ExtractAll(ref string Path)
	{
		bool result = false;
		try
		{
			string text = ".pck.files";
			if (Directory.Exists(Path = Path + "\\" + Pck.BaseName + text))
			{
				Directory.Delete(Path, recursive: true);
			}
			Directory.CreateDirectory(Path);
			ExtractFiles(Hierarchy, Path, bCreateDir: true);
			result = true;
		}
		catch (Exception ex)
		{
			MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		GC.KeepAlive(this);
		return result;
	}

	public void ExtractFiles(PCKDir PckDir, string Path, [MarshalAs(UnmanagedType.U1)] bool bCreateDir, [MarshalAs(UnmanagedType.U1)] bool bExtractSubdirs)
	{
		if (!Path.EndsWith("\\"))
		{
			Path += "\\";
		}
		if (bCreateDir)
		{
			Path = string.Concat(Path, PckDir.Name + "\\");
			if (!Directory.Exists(Path))
			{
				Directory.CreateDirectory(Path);
			}
		}
		if (PckDir.Files != null)
		{
			Progress.CurrentDir = PckDir.Name;
			foreach (KeyValuePair<string, int> file in PckDir.Files)
			{
				ValueType valueType = file;
				string key = ((KeyValuePair<string, int>)(object)valueType).Key;
				int value = ((KeyValuePair<string, int>)(object)valueType).Value;
				byte[] fileB = Pck.GetFileB(value);
				if (fileB != null)
				{
					File.WriteAllBytes(Path + key, fileB);
					long num = Pck.GetFileSize(value, bCompressed: false);
					Progress.PassedSize += num;
				}
				Progress.CurrentIndex++;
				PH(this, Progress);
			}
		}
		if (bExtractSubdirs && PckDir.Dirs.Count > 0)
		{
			foreach (KeyValuePair<string, PCKDir> dir in PckDir.Dirs)
			{
				PCKDir value2 = ((KeyValuePair<string, PCKDir>)(object)dir).Value;
				ExtractFiles(value2, Path, bCreateDir, bExtractSubdirs);
			}
		}
		GC.KeepAlive(this);
	}

	public void ExtractFiles(PCKDir PckDir, string Path, [MarshalAs(UnmanagedType.U1)] bool bCreateDir)
	{
		Progress = new PckExtractorProgressEventArgs(PckDir.FileCount, GetDirSize(PckDir, bCompressed: false));
		StartTime = global::RSGlobal.RSGlobal.GetTickCount64();
		Progress.Stage = PckExtractorStage.Extracting;
		ExtractFiles(PckDir, Path, bCreateDir, bExtractSubdirs: true);
	}

	public long GetDirSize(PCKDir PckDir, [MarshalAs(UnmanagedType.U1)] bool bCompressed)
	{
		long num = 0L;
		IDictionary<string, int> files = PckDir.Files;
		if (files != null)
		{
			foreach (int value in files.Values)
			{
				num += Pck.GetFileSize(value, bCompressed);
			}
		}
		IDictionary<string, PCKDir> dirs = PckDir.Dirs;
		if (dirs != null)
		{
			foreach (PCKDir value2 in dirs.Values)
			{
				num += GetDirSize(value2, bCompressed);
			}
		}
		GC.KeepAlive(this);
		return num;
	}

	public void CreateHierarchy()
	{
		PCKDir pCKDir = (Hierarchy = new PCKDir(Pck.BaseName));
		if (Pck.Game == GAMES.PW)
		{
			pCKDir._files_start_index = 1;
		}
		foreach (KeyValuePair<string, int> fileTableIndex in Pck.FileTableIndices)
		{
			ValueType valueType = fileTableIndex;
			Hierarchy.AddFileToHierarchy(((KeyValuePair<string, int>)(object)valueType).Key, ((KeyValuePair<string, int>)(object)valueType).Value);
		}
		GC.KeepAlive(this);
	}
}
