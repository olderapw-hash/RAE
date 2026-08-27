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
}
