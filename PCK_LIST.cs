using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using RSGlobal;

public class PCK_LIST
{
	public static CommonStorage CStorage;

	public Dictionary<string, PCK> PCKs;

	public Dictionary<string, string> FileNames;

	public PCK Textures => this["textures"];

	public PCK Sfx => this["sfx"];

	public PCK Gfx => this["gfx"];

	public PCK Surfaces => this["surfaces"];

	public PCK Configs => this["configs"];

	public PCK Models
	{
		get
		{
			PCK result = this[CommonStorage.AParams.ModelsPckBaseName];
			GC.KeepAlive(this);
			return result;
		}
	}

	public PCK this[string pck_name]
	{
		get
		{
			PCK value = null;
			if (PCKs != null)
			{
				Dictionary<string, string> fileNames = FileNames;
				if (fileNames != null && fileNames.ContainsKey(pck_name) && (!PCKs.TryGetValue(pck_name, out value) || !value.FileLoaded))
				{
					string text = FileNames[pck_name];
					if (File.Exists(text))
					{
						GAMES game = CommonStorage.Params.Game;
						value = new PCK(text, game, PCK_PROTECTION_OPTIONS.ImportFromParams(CommonStorage.Params));
						if (PCKs.ContainsKey(pck_name))
						{
							PCKs.Remove(pck_name);
						}
						PCKs.Add(pck_name, value);
					}
				}
			}
			GC.KeepAlive(this);
			return value;
		}
	}

	public PCK_LIST(string[] PckFiles)
	{
		SetPcksList(PckFiles);
	}

	public PCK_LIST()
	{
	}

	public void SetPcksList(string[] PckFiles)
	{
		if (PckFiles != null)
		{
			int num = PckFiles.Length;
			if (num != 0)
			{
				FileNames = new Dictionary<string, string>(num);
				int num2 = 0;
				if (0 < (nint)PckFiles.LongLength)
				{
					do
					{
						string text = PckFiles[num2];
						if (!string.IsNullOrWhiteSpace(text) && File.Exists(text))
						{
							string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
							if (!FileNames.ContainsKey(fileNameWithoutExtension))
							{
								FileNames.Add(fileNameWithoutExtension, text);
							}
						}
						num2++;
					}
					while (num2 < (nint)PckFiles.LongLength);
				}
				PCKs = new Dictionary<string, PCK>(FileNames.Count);
				GC.KeepAlive(this);
				return;
			}
		}
		FileNames = null;
		PCKs?.Clear();
		PCKs = null;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool LoadPck(string pck_name)
	{
		PCK pCK = null;
		Dictionary<string, string> fileNames = FileNames;
		if (fileNames != null && fileNames.ContainsKey(pck_name) && !PCKs.ContainsKey(pck_name))
		{
			string text = FileNames[pck_name];
			if (File.Exists(text))
			{
				GAMES game = CommonStorage.Params.Game;
				pCK = new PCK(text, game, PCK_PROTECTION_OPTIONS.ImportFromParams(CommonStorage.Params));
				PCKs.Add(pck_name, pCK);
			}
		}
		GC.KeepAlive(this);
		int num = ((pCK != null && pCK.FileLoaded) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public unsafe bool IsFileExist(string path)
	{
		string text = null;
		string pathRoot = global::RSGlobal.RSGlobal.GetPathRoot(path);
		if (pathRoot == null)
		{
			GC.KeepAlive(this);
			return false;
		}
		pathRoot = pathRoot.ToLowerInvariant();
		PCK pCK = this[pathRoot];
		bool result = false;
		if (pCK != null && LoadIfNotLoaded(pathRoot))
		{
			text = path;
			int num = -1;
			result = pCK.TryGetFileIndex(ref text, &num);
		}
		GC.KeepAlive(this);
		return result;
	}

	public byte[] GetFileB(string path)
	{
		if (!CommonStorage.Params.UsePck)
		{
			return null;
		}
		string pathRoot = global::RSGlobal.RSGlobal.GetPathRoot(path);
		if (pathRoot == null)
		{
			GC.KeepAlive(this);
			return null;
		}
		pathRoot = pathRoot.ToLowerInvariant();
		PCK pCK = this[pathRoot];
		byte[] result = null;
		if (pCK != null && LoadIfNotLoaded(pathRoot))
		{
			result = pCK.GetFileB(path);
		}
		GC.KeepAlive(this);
		return result;
	}

	public string[] GetPckNames()
	{
		string[] array = new string[FileNames.Count];
		FileNames.Keys.CopyTo(array, 0);
		GC.KeepAlive(this);
		return array;
	}

	public void Reset()
	{
		Dictionary<string, PCK> pCKs = PCKs;
		if (pCKs != null)
		{
			Dictionary<string, PCK>.Enumerator enumerator = pCKs.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					((KeyValuePair<string, PCK>)(object)enumerator.Current).Value?.Close();
				}
				while (enumerator.MoveNext());
			}
		}
		PCKs = null;
		FileNames = null;
	}

	public void CloseAllFiles()
	{
		Dictionary<string, PCK> pCKs = PCKs;
		if (pCKs != null)
		{
			Dictionary<string, PCK>.Enumerator enumerator = pCKs.GetEnumerator();
			if (enumerator.MoveNext())
			{
				do
				{
					((KeyValuePair<string, PCK>)(object)enumerator.Current).Value?.Close();
				}
				while (enumerator.MoveNext());
			}
		}
		GC.KeepAlive(this);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool LoadIfNotLoaded(string pck_name)
	{
		PCK pCK = this[pck_name];
		int num = ((pCK != null && pCK.FileLoaded) ? 1 : 0);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsPckLoaded(string pck_name)
	{
		Dictionary<string, PCK> pCKs = PCKs;
		int num = ((pCKs != null && pCKs.ContainsKey(pck_name) && PCKs[pck_name].FileLoaded) ? 1 : 0);
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public bool IsPckExist(string pck_name)
	{
		int num;
		if (pck_name != null)
		{
			Dictionary<string, string> fileNames = FileNames;
			if (fileNames != null && fileNames.ContainsKey(pck_name) && File.Exists(FileNames[pck_name]))
			{
				num = 1;
				goto IL_003f;
			}
		}
		num = 0;
		goto IL_003f;
		IL_003f:
		GC.KeepAlive(this);
		return (byte)num != 0;
	}

	private void CheckAndAddPck(PCK pck, ref List<string> Names)
	{
		if (pck != null && pck.FileLoaded)
		{
			Names.Add(pck.BaseName);
		}
		GC.KeepAlive(this);
	}
}
