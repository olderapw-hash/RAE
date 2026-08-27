using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace tasks;

public class TasksFile
{
	public List<ATaskTempl> Tasks { get; private set; }

	public TASK_PACK_HEADER Header { get; private set; }

	public TasksFile(string fileName, bool loadParallel = true, bool skipBrokenTasks = false, IProgress<int> progress = null)
	{
		if (!File.Exists(fileName))
		{
			throw new FileNotFoundException(fileName);
		}
		using FileStream input = File.OpenRead(fileName);
		BinaryReader fileReader = new BinaryReader(input);
		try
		{
			Header = new TASK_PACK_HEADER(fileReader);
			if (Header.magic != -1819966623 && Header.magic != 0)
			{
				throw new NotSupportedException($"Unknown file signature: {Header.magic}");
			}
			if (!GlobalData.Versions.Contains(Header.version))
			{
				throw new NotSupportedException($"Version {Header.version} is not supported!");
			}
			if (Header.version >= 223)
			{
				GlobalData.unknow_v223 = fileReader.ReadInt32();
			}
			int[] pOffs = (from _ in Enumerable.Repeat(0, Header.item_count)
				select fileReader.ReadInt32()).ToArray();
			Tasks = Header.version == 125
				? LoadTasks125(progress, fileReader, pOffs)
				: (loadParallel ? LoadTasksParallel(skipBrokenTasks, progress, fileReader, pOffs) : LoadTasks(progress, fileReader, pOffs));
		}
		finally
		{
			if (fileReader != null)
			{
				((IDisposable)fileReader).Dispose();
			}
		}
	}

	private List<ATaskTempl> LoadTasks125(IProgress<int> progress, BinaryReader fileReader, int[] pOffs)
	{
		ATaskTempl[] result = new ATaskTempl[Header.item_count];
		for (int i = 0; i < Header.item_count; i++)
		{
			long start = pOffs[i];
			long end = i < pOffs.Length - 1 ? pOffs[i + 1] : fileReader.BaseStream.Length;
			if (start < 0 || end <= start || end > fileReader.BaseStream.Length || end - start > int.MaxValue)
				throw new InvalidDataException($"Task v125 com intervalo inválido no índice {i} ({start}..{end}).");

			fileReader.BaseStream.Position = start;
			byte[] record = fileReader.ReadBytes((int)(end - start));
			if (record.Length != end - start)
				throw new EndOfStreamException($"Leitura incompleta da task v125 no índice {i}.");

			using (MemoryStream memory = new MemoryStream(record, false))
			using (BinaryReader recordReader = new BinaryReader(memory))
			{
				try
				{
					result[i] = new ATaskTempl(Header.version, recordReader);
					if (recordReader.BaseStream.Position != recordReader.BaseStream.Length)
						throw new InvalidDataException($"foram consumidos {recordReader.BaseStream.Position} de {recordReader.BaseStream.Length} bytes");
				}
				catch (Exception ex)
				{
					throw new InvalidDataException($"Falha ao carregar task v125 no índice {i}, offset {start}, posição relativa {recordReader.BaseStream.Position}: {ex.Message}", ex);
				}
			}

			if (i % 100 == 0) progress?.Report(i / 2);
		}
		return result.ToList();
	}

	private List<ATaskTempl> LoadTasks(IProgress<int> progress, BinaryReader fileReader, int[] pOffs)
	{
		List<ATaskTempl> list = new List<ATaskTempl>(Header.item_count);
		for (int i = 0; i < Header.item_count; i++)
		{
			list.Add(new ATaskTempl(Header.version, fileReader, pOffs[i]));
			if (i % 100 == 0)
			{
				progress?.Report(i / 2);
			}
		}
		return list;
	}

	private List<ATaskTempl> LoadTasksParallel(bool skipBrokenTasks, IProgress<int> progress, BinaryReader fileReader, int[] pOffs)
	{
		int p = 0;
		ConcurrentBag<ATaskTempl> tasksBag = new ConcurrentBag<ATaskTempl>();
		Parallel.For(0, Header.item_count, delegate(int i)
		{
			byte[] buffer;
			lock (fileReader)
			{
				fileReader.BaseStream.Seek(pOffs[i], SeekOrigin.Begin);
				int count = (int)((i < pOffs.Length - 1) ? pOffs[i + 1] : fileReader.BaseStream.Length) - pOffs[i];
				buffer = fileReader.ReadBytes(count);
			}
			using MemoryStream input = new MemoryStream(buffer);
			using BinaryReader binaryStream = new BinaryReader(input);
			if (skipBrokenTasks)
			{
				try
				{
					tasksBag.Add(new ATaskTempl(Header.version, binaryStream));
				}
				catch (Exception)
				{
				}
			}
			else
			{
				tasksBag.Add(new ATaskTempl(Header.version, binaryStream));
			}
			Interlocked.Increment(ref p);
			if (p % 100 == 0)
			{
				progress?.Report(p / 2);
			}
		});
		return tasksBag.ToList();
	}

	public static void JoinTasks(IEnumerable<ATaskTempl> fromTasks, IEnumerable<ATaskTempl> toTasks, Action<(ATaskTempl from, ATaskTempl to)> mutation)
	{
		(from to in toTasks.AsParallel().GetAllTasks()
			join @from in fromTasks.AsParallel().GetAllTasks() on to.ID equals @from.ID
			select (@from: @from, to: to)).ForAll(mutation);
	}

	public static List<int> GetNotIntersectTasks(IEnumerable<ATaskTempl> source, IEnumerable<ATaskTempl> compareWith)
	{
		return (from it in source.AsParallel().GetAllTasks()
			select it.ID).Except(from it in compareWith.AsParallel().GetAllTasks()
			select it.ID).ToList();
	}
}
