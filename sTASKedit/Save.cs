using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

internal class Save
{
	private static bool ValidateTaskStructure()
	{
		try
		{
			if (GlobalProgramData.Tasks == null)
			{
				return false;
			}
			if (GlobalProgramData.Tasks.Length == 0)
			{
				return false;
			}
			for (int i = 0; i < GlobalProgramData.Tasks.Length; i++)
			{
				ATaskTempl aTaskTempl = GlobalProgramData.Tasks[i];
				if (aTaskTempl == null)
				{
					return false;
				}
				if (aTaskTempl.ID <= 0)
				{
					return false;
				}
				if (aTaskTempl.m_pwstrDescript == null || aTaskTempl.m_pwstrOkText == null || aTaskTempl.m_pwstrNoText == null || aTaskTempl.m_pwstrTribute == null)
				{
					return false;
				}
				if (aTaskTempl.m_DelvTaskTalk == null || aTaskTempl.m_UnqualifiedTaskTalk == null || aTaskTempl.m_DelvItemTalk == null || aTaskTempl.m_ExeTalk == null || aTaskTempl.m_AwardTalk == null)
				{
					return false;
				}
				if (aTaskTempl.m_nSubCount < 0 || aTaskTempl.pSub == null || aTaskTempl.pSub.Length != aTaskTempl.m_nSubCount)
				{
					return false;
				}
				try
				{
					MethodInfo method = typeof(ATaskTempl).GetMethod("ValidateTaskStructure", BindingFlags.Instance | BindingFlags.NonPublic);
					if (method != null)
					{
						if (!(bool)method.Invoke(aTaskTempl, null))
						{
							return false;
						}
					}
					else
					{
						if (aTaskTempl.m_nSubCount <= 0)
						{
							continue;
						}
						for (int j = 0; j < aTaskTempl.m_nSubCount; j++)
						{
							if (aTaskTempl.pSub[j] == null)
							{
								return false;
							}
							if (aTaskTempl.pSub[j].ID <= 0)
							{
								return false;
							}
						}
						continue;
					}
				}
				catch (Exception)
				{
					return false;
				}
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static void logic_SaveTasks(ref ToolStripStatusLabel toolStripStatusLabel_Message, ref ToolStripProgressBar toolStripProgressBar_Progress, Cursor Cursor, string fileName, int version, bool makeBackup)
	{
		toolStripStatusLabel_Message.Text = GlobalProgramData.TX(501);
		if (version == 125)
		{
			Save125(ref toolStripStatusLabel_Message, ref toolStripProgressBar_Progress, fileName, makeBackup);
			return;
		}
		if (version == 189 || Task174LosslessStore.Active)
		{
			Save174(ref toolStripStatusLabel_Message, ref toolStripProgressBar_Progress, fileName, makeBackup);
			return;
		}
		if (!ValidateTaskStructure())
		{
			Cursor = Cursors.Default;
			toolStripProgressBar_Progress.Value = 0;
			string text = GlobalProgramData.TX(493) ?? "Não foi possível salvar: estrutura de dados quebrada ou corrompida.";
			MessageBox.Show(text, "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			string text2 = GlobalProgramData.TX(494) ?? "Falha ao salvar - estrutura inválida";
			toolStripStatusLabel_Message.Text = text2;
			return;
		}
		FileStream fileStream = null;
		BinaryWriter binaryWriter = null;
		string text3 = null;
		bool flag = false;
		bool flag2 = false;
		try
		{
			Cursor = Cursors.WaitCursor;
			if (makeBackup && File.Exists(fileName))
			{
				try
				{
					text3 = fileName + ".bak";
					File.Copy(fileName, text3, overwrite: true);
					flag2 = true;
				}
				catch (Exception ex)
				{
					Cursor = Cursors.Default;
					MessageBox.Show("Erro ao criar backup: " + ex.Message, "Erro de Backup", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					toolStripStatusLabel_Message.Text = "Falha ao criar backup";
					return;
				}
			}
			try
			{
				fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
				flag = true;
				binaryWriter = new BinaryWriter(fileStream);
			}
			catch (Exception ex2)
			{
				throw new IOException("Não foi possível criar o arquivo de saída: " + ex2.Message, ex2);
			}
			try
			{
				binaryWriter.Write(-1819966623);
				binaryWriter.Write(version);
				binaryWriter.Write(GlobalProgramData.Tasks.Length);
				if (version >= 223)
				{
					binaryWriter.Write(GlobalData.unknow_v223);
				}
			}
			catch (Exception ex3)
			{
				throw new IOException("Erro ao escrever cabeçalho do arquivo: " + ex3.Message, ex3);
			}
			int[] array = new int[GlobalProgramData.Tasks.Length];
			try
			{
				binaryWriter.Write(new byte[GlobalProgramData.Tasks.Length * 4]);
			}
			catch (Exception ex4)
			{
				throw new IOException("Erro ao escrever tabela de offsets: " + ex4.Message, ex4);
			}
			toolStripProgressBar_Progress.Maximum = GlobalProgramData.Tasks.Length;
			toolStripProgressBar_Progress.Value = 0;
			for (int i = 0; i < GlobalProgramData.Tasks.Length; i++)
			{
				try
				{
					Application.DoEvents();
					array[i] = (int)binaryWriter.BaseStream.Position;
					ATaskTempl aTaskTempl = GlobalProgramData.Tasks[i];
					if (aTaskTempl == null)
					{
						throw new InvalidDataException($"Task {i} é nula durante o salvamento.");
					}
					aTaskTempl.Write(version, binaryWriter);
					toolStripProgressBar_Progress.Value++;
				}
				catch (Exception ex5)
				{
					throw new InvalidDataException($"Erro ao salvar task {i}: {ex5.Message}", ex5);
				}
			}
			try
			{
				if (version >= 223)
				{
					binaryWriter.BaseStream.Position = 16L;
				}
				else
				{
					binaryWriter.BaseStream.Position = 12L;
				}
				for (int j = 0; j < array.Length; j++)
				{
					binaryWriter.Write(array[j]);
				}
			}
			catch (Exception ex6)
			{
				throw new IOException("Erro ao escrever offsets finais: " + ex6.Message, ex6);
			}
			binaryWriter.Close();
			fileStream.Close();
			binaryWriter = null;
			fileStream = null;
			toolStripProgressBar_Progress.Value = 0;
			Cursor = Cursors.Default;
			toolStripStatusLabel_Message.Text = GlobalProgramData.TX(499);
		}
		catch (Exception ex7)
		{
			Cursor = Cursors.Default;
			toolStripProgressBar_Progress.Value = 0;
			try
			{
				binaryWriter?.Close();
				fileStream?.Close();
			}
			catch
			{
			}
			if (flag && File.Exists(fileName))
			{
				try
				{
					File.Delete(fileName);
				}
				catch
				{
				}
			}
			if (flag2 && File.Exists(text3))
			{
				try
				{
					File.Copy(text3, fileName, overwrite: true);
				}
				catch
				{
				}
			}
			string text4 = string.Format(GlobalProgramData.TX(492) ?? "Erro ao salvar: {0}", ex7.Message);
			MessageBox.Show(text4, "Erro de Salvamento", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			toolStripStatusLabel_Message.Text = "Erro ao salvar arquivo";
		}
	}

	private static void Save125(ref ToolStripStatusLabel status, ref ToolStripProgressBar progress, string fileName, bool makeBackup)
	{
		string temporary = fileName + ".orphea.tmp";
		string rollback = fileName + ".orphea.rollback";
		string backup = fileName + ".bak";
		bool destinationReplaced = false;
		try
		{
			if (!ValidateTaskStructure())
			{
				throw new InvalidDataException("A estrutura das missões em memória é inválida.");
			}

			try { if (File.Exists(temporary)) File.Delete(temporary); } catch { }
			try { if (File.Exists(rollback)) File.Delete(rollback); } catch { }
			if (File.Exists(fileName)) OrpheaBackupManager.CreateSnapshot(fileName, "tasks.data");

			int count = GlobalProgramData.Tasks.Length;
			int[] offsets = new int[count];
			int[] expectedIds = new int[count];
			progress.Maximum = count;
			progress.Value = 0;
			status.Text = "Salvando tasks.data 1.5.3 em área segura...";

			using (FileStream stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
			using (BinaryWriter writer = new BinaryWriter(stream))
			{
				writer.Write(-1819966623);
				writer.Write(125);
				writer.Write(count);
				writer.Write(new byte[checked(count * 4)]);

				for (int i = 0; i < count; i++)
				{
					ATaskTempl task = GlobalProgramData.Tasks[i] ?? throw new InvalidDataException("Task raiz " + i + " é nula.");
					expectedIds[i] = task.ID;
					offsets[i] = checked((int)writer.BaseStream.Position);
					try
					{
						task.Write(125, writer);
					}
					catch (Exception ex)
					{
						throw new InvalidDataException($"Falha ao serializar a Task raiz {i}, ID {task.ID}: {ex.Message}", ex);
					}
					if ((i & 127) == 0) progress.Value = i;
				}

				writer.BaseStream.Position = 12;
				for (int i = 0; i < offsets.Length; i++) writer.Write(offsets[i]);
			}

			status.Text = "Validando integralmente " + count.ToString("N0") + " missões...";
			Validate125(temporary, expectedIds);

			if (File.Exists(fileName))
			{
				File.Replace(temporary, fileName, rollback, true);
				destinationReplaced = true;
			}
			else
			{
				File.Move(temporary, fileName);
				destinationReplaced = true;
			}

			// Confirma também o arquivo em seu caminho definitivo. A cópia de
			// rollback só é removida depois desta segunda validação.
			Validate125(fileName, expectedIds);
			if (makeBackup && File.Exists(rollback)) File.Copy(rollback, backup, true);
			try { if (File.Exists(rollback)) File.Delete(rollback); } catch { }

			progress.Value = 0;
			status.Text = "Pronto — tasks.data 1.5.3 salvo e validado";
		}
		catch (Exception ex)
		{
			progress.Value = 0;
			try { if (File.Exists(temporary)) File.Delete(temporary); } catch { }
			if (destinationReplaced && File.Exists(rollback))
			{
				try { File.Copy(rollback, fileName, true); } catch { }
			}
			try { if (File.Exists(rollback)) File.Delete(rollback); } catch { }
			MessageBox.Show(
				"O arquivo original foi preservado.\r\n\r\n" + ex.Message,
				"Orphea Core — falha ao salvar Task 1.5.3",
				MessageBoxButtons.OK,
				MessageBoxIcon.Error);
			status.Text = "Falha ao salvar — original preservado";
		}
	}

	private static void Validate125(string fileName, int[] expectedIds)
	{
		using (FileStream stream = File.OpenRead(fileName))
		using (BinaryReader reader = new BinaryReader(stream))
		{
			if (reader.ReadInt32() != -1819966623 || reader.ReadInt32() != 125)
				throw new InvalidDataException("Cabeçalho do tasks.data 1.5.3 inválido.");

			int count = reader.ReadInt32();
			if (count != expectedIds.Length)
				throw new InvalidDataException($"Quantidade de Tasks divergente: esperado {expectedIds.Length}, encontrado {count}.");

			long headerEnd = 12L + count * 4L;
			int[] offsets = new int[count];
			for (int i = 0; i < count; i++) offsets[i] = reader.ReadInt32();
			for (int i = 0; i < count; i++)
			{
				long start = offsets[i];
				long end = i + 1 < count ? offsets[i + 1] : stream.Length;
				if (start < headerEnd || end <= start || end > stream.Length || end - start > int.MaxValue)
					throw new InvalidDataException($"Intervalo inválido na Task raiz {i}: {start}..{end}.");

				stream.Position = start;
				byte[] record = reader.ReadBytes(checked((int)(end - start)));
				using (MemoryStream memory = new MemoryStream(record, false))
				using (BinaryReader recordReader = new BinaryReader(memory))
				{
					ATaskTempl task;
					try
					{
						task = new ATaskTempl(125, recordReader);
					}
					catch (Exception ex)
					{
						throw new InvalidDataException($"Task raiz {i}, ID esperado {expectedIds[i]}, inválida na posição relativa {recordReader.BaseStream.Position}: {ex.Message}", ex);
					}
					if (task.ID != expectedIds[i])
						throw new InvalidDataException($"ID divergente na Task raiz {i}: esperado {expectedIds[i]}, encontrado {task.ID}.");
					if (recordReader.BaseStream.Position != recordReader.BaseStream.Length)
						throw new InvalidDataException($"Task raiz {i}, ID {task.ID}, consumiu {recordReader.BaseStream.Position}/{recordReader.BaseStream.Length} bytes.");
				}
			}
		}
	}

	private static void Save174(ref ToolStripStatusLabel status, ref ToolStripProgressBar progress, string fileName, bool makeBackup)
	{
		string temporary = fileName + ".orphea.tmp";
		string backup = fileName + ".bak";
		try
		{
			OrpheaBackupManager.CreateSnapshot(fileName, "tasks.data");
			progress.Maximum = GlobalProgramData.Tasks.Length;
			progress.Value = 0;
			int[] offsets = new int[GlobalProgramData.Tasks.Length];
			using (FileStream stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
			using (BinaryWriter writer = new BinaryWriter(stream))
			{
				writer.Write(-1819966623);
				writer.Write(189);
				writer.Write(GlobalProgramData.Tasks.Length);
				writer.Write(new byte[GlobalProgramData.Tasks.Length * 4]);
				for (int i = 0; i < GlobalProgramData.Tasks.Length; i++)
				{
					offsets[i] = checked((int)writer.BaseStream.Position);
					writer.Write(Task174NativeWriter.Build(GlobalProgramData.Tasks[i]));
					if ((i & 255) == 0) progress.Value = i;
				}
				writer.BaseStream.Position = 12;
				foreach (int offset in offsets) writer.Write(offset);
			}
			Validate174(temporary, GlobalProgramData.Tasks.Length);
			if (makeBackup && File.Exists(fileName)) File.Copy(fileName, backup, true);
			File.Copy(temporary, fileName, true);
			File.Delete(temporary);
			progress.Value = 0;
			status.Text = "Ready — tasks.data 1.7.4 salvo e validado";
		}
		catch (Exception ex)
		{
			progress.Value = 0;
			try { if (File.Exists(temporary)) File.Delete(temporary); } catch { }
			MessageBox.Show("O arquivo original não foi alterado.\r\n\r\n" + ex.Message, "Orphea Core — falha na validação 1.7.4", MessageBoxButtons.OK, MessageBoxIcon.Error);
			status.Text = "Falha ao salvar — original preservado";
		}
	}

	private static void Validate174(string fileName, int expectedCount)
	{
		using (FileStream stream = File.OpenRead(fileName))
		using (BinaryReader reader = new BinaryReader(stream))
		{
			if (reader.ReadInt32() != -1819966623 || reader.ReadInt32() != 189) throw new InvalidDataException("Cabeçalho 1.7.4 inválido.");
			int count = reader.ReadInt32();
			if (count != expectedCount) throw new InvalidDataException("Quantidade de Tasks divergente.");
			int[] offsets = new int[count];
			for (int i = 0; i < count; i++) offsets[i] = reader.ReadInt32();
			for (int i = 0; i < count; i++)
			{
				long end = i + 1 < count ? offsets[i + 1] : stream.Length;
				if (offsets[i] < 12 + count * 4 || end <= offsets[i] || end > stream.Length) throw new InvalidDataException("Offset inválido na Task " + i + ".");
				stream.Position = offsets[i];
				byte[] record = reader.ReadBytes(checked((int)(end - offsets[i])));
				Task174LosslessStore.BeginRoot();
				using (MemoryStream memory = new MemoryStream(record, false))
				using (BinaryReader recordReader = new BinaryReader(memory))
				{
					Task174ReferenceReader.Read(recordReader, 189);
					if (recordReader.BaseStream.Position != recordReader.BaseStream.Length) throw new InvalidDataException("Estrutura divergente na Task " + i + ".");
				}
			}
		}
	}
}
