using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using tasks;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length < 1 || !File.Exists(args[0])) return 2;
		if (args.Length == 2 && (args[1] == "first" || args[1] == "first174"))
		{
			using (var stream = File.OpenRead(args[0]))
			using (var reader = new BinaryReader(stream))
			{
				reader.ReadInt32();
				int taskVersion = reader.ReadInt32();
				int count = reader.ReadInt32();
				int[] offsets = new int[count];
				for (int i = 0; i < count; i++) offsets[i] = reader.ReadInt32();
				ATaskTempl task;
				if (args[1] == "first174")
				{
					reader.BaseStream.Position = offsets[0];
					byte[] record = reader.ReadBytes(offsets[1] - offsets[0]);
					using (var memory = new MemoryStream(record, false))
					using (var recordReader = new BinaryReader(memory))
					{
						task = Task174ReferenceReader.Read(recordReader, taskVersion);
						Console.WriteLine($"CONSUMED {recordReader.BaseStream.Position}/{recordReader.BaseStream.Length}");
					}
				}
				else task = new ATaskTempl(taskVersion, reader, offsets[0]);
				Console.WriteLine($"FIRST id={task.ID} start={offsets[0]} next={offsets[1]} end={reader.BaseStream.Position} subtasks={task.pSub?.Length ?? 0}");
				return 0;
			}
		}
		if (args.Length == 2 && args[1] == "full174")
		{
			var watch174 = Stopwatch.StartNew();
			using (var stream = File.OpenRead(args[0]))
			using (var reader = new BinaryReader(stream))
			{
				reader.ReadInt32();
				int taskVersion = reader.ReadInt32();
				int count = reader.ReadInt32();
				int[] offsets = new int[count];
				for (int i = 0; i < count; i++) offsets[i] = reader.ReadInt32();
				var loaded = new ATaskTempl[count];
				for (int i = 0; i < count; i++)
				{
					long end = i + 1 < count ? offsets[i + 1] : stream.Length;
					stream.Position = offsets[i];
					byte[] record = reader.ReadBytes((int)(end - offsets[i]));
					using (var memory = new MemoryStream(record, false))
					using (var recordReader = new BinaryReader(memory))
					{
						loaded[i] = Task174ReferenceReader.Read(recordReader, taskVersion);
						if (recordReader.BaseStream.Position != recordReader.BaseStream.Length)
							throw new InvalidDataException($"Record {i} consumed {recordReader.BaseStream.Position}/{recordReader.BaseStream.Length}");
					}
				}
				watch174.Stop();
				processRefresh();
				var process174 = Process.GetCurrentProcess();
				Console.WriteLine($"FULL174 count={loaded.Length} elapsed_ms={watch174.ElapsedMilliseconds} working_set={process174.WorkingSet64} private_bytes={process174.PrivateMemorySize64}");
				return 0;
			}
		}
		if (args.Length == 2 && args[1] == "full125")
		{
			var watch125 = Stopwatch.StartNew();
			int parsed = 0;
			using (var stream = File.OpenRead(args[0]))
			using (var reader = new BinaryReader(stream))
			{
				reader.ReadInt32();
				int taskVersion = reader.ReadInt32();
				int count = reader.ReadInt32();
				int[] offsets = new int[count];
				for (int i = 0; i < count; i++) offsets[i] = reader.ReadInt32();
				for (int i = 0; i < count; i++)
				{
					long end = i + 1 < count ? offsets[i + 1] : stream.Length;
					long length = end - offsets[i];
					if (offsets[i] < 0 || length <= 0 || length > int.MaxValue)
						throw new InvalidDataException($"Record {i} has invalid range {offsets[i]}..{end}.");
					stream.Position = offsets[i];
					byte[] record = reader.ReadBytes((int)length);
					using (var memory = new MemoryStream(record, false))
					using (var recordReader = new BinaryReader(memory))
					{
						try
						{
							var task = new ATaskTempl(taskVersion, recordReader);
							if (recordReader.BaseStream.Position != recordReader.BaseStream.Length)
								throw new InvalidDataException($"Record {i} ID {task.ID} consumed {recordReader.BaseStream.Position}/{recordReader.BaseStream.Length}.");
						}
						catch (Exception ex)
						{
							throw new InvalidDataException($"Record {i} range {offsets[i]}..{end} failed at relative offset {recordReader.BaseStream.Position}: {ex.Message}", ex);
						}
					}
					parsed++;
					if ((parsed & 1023) == 0) Console.WriteLine($"PROGRESS {parsed}/{count}");
				}
			}
			watch125.Stop();
			processRefresh();
			var process125 = Process.GetCurrentProcess();
			Console.WriteLine($"FULL125 count={parsed} elapsed_ms={watch125.ElapsedMilliseconds} working_set={process125.WorkingSet64} private_bytes={process125.PrivateMemorySize64}");
			return 0;
		}
		if (args.Length >= 2 && (args[1] == "roundtrip125" || args[1] == "roundtrip125edit"))
		{
			bool editFirstTask = args[1] == "roundtrip125edit";
			string outputPath = args.Length >= 3
				? args[2]
				: Path.Combine(Path.GetTempPath(), "orphea-tasks-v125-" + Guid.NewGuid().ToString("N") + ".data");
			bool deleteOutput = args.Length < 3;
			var watch125 = Stopwatch.StartNew();
			try
			{
				int[] sourceIds;
				string expectedFirstName = null;
				using (var input = File.OpenRead(args[0]))
				using (var reader = new BinaryReader(input))
				using (var output = new FileStream(outputPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
				using (var writer = new BinaryWriter(output))
				{
					int magic = reader.ReadInt32();
					int taskVersion = reader.ReadInt32();
					int count = reader.ReadInt32();
					if (magic != -1819966623 || taskVersion != 125 || count <= 0)
						throw new InvalidDataException($"Cabeçalho inesperado: magic={magic}, version={taskVersion}, count={count}.");

					int[] sourceOffsets = new int[count];
					int[] outputOffsets = new int[count];
					sourceIds = new int[count];
					for (int i = 0; i < count; i++) sourceOffsets[i] = reader.ReadInt32();

					writer.Write(magic);
					writer.Write(taskVersion);
					writer.Write(count);
					writer.Write(new byte[count * 4]);

					for (int i = 0; i < count; i++)
					{
						long end = i + 1 < count ? sourceOffsets[i + 1] : input.Length;
						long length = end - sourceOffsets[i];
						if (sourceOffsets[i] < 12 + count * 4 || length <= 0 || length > int.MaxValue)
							throw new InvalidDataException($"Registro de origem {i} possui intervalo inválido {sourceOffsets[i]}..{end}.");

						input.Position = sourceOffsets[i];
						byte[] record = reader.ReadBytes((int)length);
						ATaskTempl task;
						using (var memory = new MemoryStream(record, false))
						using (var recordReader = new BinaryReader(memory))
						{
							task = new ATaskTempl(taskVersion, recordReader);
							if (recordReader.BaseStream.Position != recordReader.BaseStream.Length)
								throw new InvalidDataException($"Registro de origem {i} consumiu {recordReader.BaseStream.Position}/{recordReader.BaseStream.Length} bytes.");
						}

						if (editFirstTask && i == 0)
						{
							string originalName = task.Name ?? string.Empty;
							expectedFirstName = originalName.Length == 0
								? "T"
								: (originalName[0] == 'T' ? "V" : "T") + originalName.Substring(1);
							task.Name = expectedFirstName;
						}

						sourceIds[i] = task.ID;
						outputOffsets[i] = checked((int)output.Position);
						try
						{
							task.Write(taskVersion, writer);
						}
						catch (Exception ex)
						{
							throw new InvalidDataException($"Falha ao serializar a raiz {i}, ID {task.ID}: {ex.Message}", ex);
						}
					}

					output.Position = 12;
					for (int i = 0; i < outputOffsets.Length; i++) writer.Write(outputOffsets[i]);
				}

				using (var output = File.OpenRead(outputPath))
				using (var reader = new BinaryReader(output))
				{
					int magic = reader.ReadInt32();
					int taskVersion = reader.ReadInt32();
					int count = reader.ReadInt32();
					if (magic != -1819966623 || taskVersion != 125 || count != sourceIds.Length)
						throw new InvalidDataException("O cabeçalho do arquivo regravado diverge da origem.");

					int[] offsets = new int[count];
					for (int i = 0; i < count; i++) offsets[i] = reader.ReadInt32();
					for (int i = 0; i < count; i++)
					{
						long end = i + 1 < count ? offsets[i + 1] : output.Length;
						long length = end - offsets[i];
						if (offsets[i] < 12 + count * 4 || length <= 0 || length > int.MaxValue)
							throw new InvalidDataException($"Registro regravado {i} possui intervalo inválido {offsets[i]}..{end}.");

						output.Position = offsets[i];
						byte[] record = reader.ReadBytes((int)length);
						using (var memory = new MemoryStream(record, false))
						using (var recordReader = new BinaryReader(memory))
						{
							try
							{
								var task = new ATaskTempl(taskVersion, recordReader);
								if (task.ID != sourceIds[i])
									throw new InvalidDataException($"ID mudou de {sourceIds[i]} para {task.ID}.");
								if (editFirstTask && i == 0 && task.Name != expectedFirstName)
									throw new InvalidDataException($"Nome editado não foi preservado: esperado '{expectedFirstName}', obtido '{task.Name}'.");
								if (recordReader.BaseStream.Position != recordReader.BaseStream.Length)
									throw new InvalidDataException($"Foram consumidos {recordReader.BaseStream.Position}/{recordReader.BaseStream.Length} bytes.");
							}
							catch (Exception ex)
							{
								throw new InvalidDataException($"Falha ao validar registro regravado {i}, ID original {sourceIds[i]}, faixa {offsets[i]}..{end}, posição relativa {recordReader.BaseStream.Position}: {ex.Message}", ex);
							}
						}
					}
				}

				watch125.Stop();
				Console.WriteLine($"{(editFirstTask ? "ROUNDTRIP125EDIT" : "ROUNDTRIP125")} OK count={sourceIds.Length} output_bytes={new FileInfo(outputPath).Length} elapsed_ms={watch125.ElapsedMilliseconds}" +
					(editFirstTask ? $" first_name='{expectedFirstName}'" : string.Empty));
				return 0;
			}
			finally
			{
				if (deleteOutput)
				{
					try { if (File.Exists(outputPath)) File.Delete(outputPath); } catch { }
				}
			}
		}
		// O teste de parser não inicializa a camada de licença. A aplicação real
		// continua criando CommonStorage e validando a licença normalmente.
		TASKS.Images = new List<Bitmap>();
		for (int i = 0; i < 16; i++) TASKS.Images.Add(new Bitmap(1, 1));
		var watch = Stopwatch.StartNew();
		var tasks = new TASKS(args[0]);
		tasks.GetTasksInfo();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        processRefresh();
        watch.Stop();
        var process = Process.GetCurrentProcess();
		Console.WriteLine($"OK loaded={tasks.FileLoaded} version={tasks.version} count={tasks.Count} infos={tasks.QuestsInfo?.Length ?? 0} skipped={tasks.SkippedQuestCount} elapsed_ms={watch.ElapsedMilliseconds} working_set={process.WorkingSet64} private_bytes={process.PrivateMemorySize64}");
        return tasks.FileLoaded ? 0 : 3;
    }

    private static void processRefresh()
    {
        Process.GetCurrentProcess().Refresh();
    }
}
