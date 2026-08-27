using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

internal static class OrpheaLoadDiagnostics
{
	private static readonly string SettingsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "OrpheaCore", "safe-mode.txt");
	internal static bool SafeMode { get { try { return File.Exists(SettingsFile) && File.ReadAllText(SettingsFile).Trim() == "1"; } catch { return false; } } }
	internal static void SetSafeMode(bool enabled) { Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)); File.WriteAllText(SettingsFile, enabled ? "1" : "0"); }

	internal static string CheckFiles(string elements, string tasks)
	{
		var text = new StringBuilder();
		CheckBasic(elements, "elements.data", text);
		try
		{
			if (File.Exists(tasks))
			{
				using (var stream = File.OpenRead(tasks)) using (var reader = new BinaryReader(stream))
				{
					int stamp=reader.ReadInt32(),version=reader.ReadInt32(),count=reader.ReadInt32();
					if(version!=189||count<1||12L+count*4L>=stream.Length)throw new InvalidDataException("Cabeçalho ou quantidade inválida.");
					int previous=0;for(int i=0;i<count;i++){int offset=reader.ReadInt32();if(offset<12+count*4||offset<=previous||offset>=stream.Length)throw new InvalidDataException("Offset inválido no índice "+i+".");previous=offset;}
					text.AppendLine("tasks.data: OK — versão "+version+", "+count+" missões, "+FormatSize(stream.Length));
				}
			}
			else text.AppendLine("tasks.data: não encontrado");
		}
		catch(Exception ex){text.AppendLine("tasks.data: FALHA — "+ex.Message);}
		return text.ToString().TrimEnd();
	}

	internal static void ValidateElementsAfterSave(string path)
	{
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			throw new FileNotFoundException("O elements.data salvo nao foi encontrado.", path);
		if (new FileInfo(path).Length < 32) throw new InvalidDataException("O elements.data salvo ficou pequeno demais.");
		if (Hash(path).Length != 64) throw new InvalidDataException("Nao foi possivel validar o SHA-256 do elements.data.");
	}

	internal static void ValidateTasksAfterSave(string path, int expectedVersion, int expectedCount)
	{
		if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
			throw new FileNotFoundException("O tasks.data salvo nao foi encontrado.", path);
		using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
		using (var reader = new BinaryReader(stream))
		{
			if (stream.Length < 12) throw new InvalidDataException("O tasks.data salvo ficou incompleto.");
			reader.ReadInt32();
			int version = reader.ReadInt32();
			int count = reader.ReadInt32();
			if (version != expectedVersion) throw new InvalidDataException("A versao gravada no tasks.data diverge da versao carregada.");
			if (count != expectedCount || count < 0) throw new InvalidDataException("A quantidade de missoes gravada no tasks.data diverge da memoria.");
			long indexStart = version >= 223 ? 16L : 12L;
			long indexEnd = indexStart + count * 4L;
			if (indexEnd > stream.Length) throw new InvalidDataException("O indice do tasks.data ultrapassa o fim do arquivo.");
			stream.Position = indexStart;
			int previous = 0;
			for (int i = 0; i < count; i++)
			{
				int offset = reader.ReadInt32();
				if (offset < indexEnd || offset <= previous || offset >= stream.Length)
					throw new InvalidDataException("Offset invalido no indice da missao " + i + ".");
				previous = offset;
			}
		}
	}

	private static void CheckBasic(string path,string name,StringBuilder text)
	{
		try{if(!File.Exists(path)){text.AppendLine(name+": não encontrado");return;}var info=new FileInfo(path);if(info.Length<32)throw new InvalidDataException("Arquivo pequeno demais.");text.AppendLine(name+": OK — "+FormatSize(info.Length)+" — SHA-256 "+Hash(path).Substring(0,16)+"…");}catch(Exception ex){text.AppendLine(name+": FALHA — "+ex.Message);}
	}
	private static string Hash(string path){using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,1024*1024,FileOptions.SequentialScan))using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();}
	private static string FormatSize(long bytes){return(bytes/1048576d).ToString("N1")+" MB";}
}
