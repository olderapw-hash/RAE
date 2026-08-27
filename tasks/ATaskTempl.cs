using System;
using System.IO;
using System.Windows.Forms;

namespace tasks;

public class ATaskTempl : ATaskTemplFixedData
{
	public short[] m_pwstrDescript { get; set; } = new short[0];

	public short[] m_pwstrOkText { get; set; } = new short[0];

	public short[] m_pwstrNoText { get; set; } = new short[0];

	public short[] m_pwstrTribute { get; set; } = new short[0];

	public talk_proc m_DelvTaskTalk { get; set; } = new talk_proc();

	public talk_proc m_UnqualifiedTaskTalk { get; set; } = new talk_proc();

	public talk_proc m_DelvItemTalk { get; set; } = new talk_proc();

	public talk_proc m_ExeTalk { get; set; } = new talk_proc();

	public talk_proc m_AwardTalk { get; set; } = new talk_proc();

	public int m_nSubCount { get; set; }

	public ATaskTempl[] pSub { get; set; } = new ATaskTempl[0];

	public int ID
	{
		get
		{
			return m_ID;
		}
		set
		{
			string name = base.Name;
			string signature = base.Signature;
			string descript = Descript;
			string okText = OkText;
			string noText = NoText;
			string tribute = Tribute;
			m_ID = value;
			base.Name = name;
			base.Signature = signature;
			Descript = descript;
			OkText = okText;
			NoText = noText;
			Tribute = tribute;
			Set_talk_proc_Text(m_DelvTaskTalk, value);
			Set_talk_proc_Text(m_UnqualifiedTaskTalk, value);
			Set_talk_proc_Text(m_DelvItemTalk, value);
			Set_talk_proc_Text(m_ExeTalk, value);
			Set_talk_proc_Text(m_AwardTalk, value);
		}
	}

	public string Descript
	{
		get
		{
			return tasksConvert.decrypt(m_ID, m_pwstrDescript);
		}
		set
		{
			value = value.TrimEnd(default(char));
			m_pwstrDescript = tasksConvert.encrypt(m_ID, value, value.Length, appendZero: false);
		}
	}

	public string OkText
	{
		get
		{
			return tasksConvert.decrypt(m_ID, m_pwstrOkText);
		}
		set
		{
			value = value.TrimEnd(default(char));
			m_pwstrOkText = tasksConvert.encrypt(m_ID, value, value.Length, appendZero: false);
		}
	}

	public string NoText
	{
		get
		{
			return tasksConvert.decrypt(m_ID, m_pwstrNoText);
		}
		set
		{
			value = value.TrimEnd(default(char));
			m_pwstrNoText = tasksConvert.encrypt(m_ID, value, value.Length, appendZero: false);
		}
	}

	public string Tribute
	{
		get
		{
			return tasksConvert.decrypt(m_ID, m_pwstrTribute);
		}
		set
		{
			value = value.TrimEnd(default(char));
			m_pwstrTribute = tasksConvert.encrypt(m_ID, value, value.Length, appendZero: false);
		}
	}

	private void Set_talk_proc_Text(talk_proc TP, int value)
	{
		string dialogText = TP.DialogText;
		TP.crypt_key = value;
		TP.DialogText = dialogText;
		for (int i = 0; i < TP.windows.Length; i++)
		{
			string talktext = TP.windows[i].talktext;
			TP.windows[i].crypt_key = value;
			TP.windows[i].talktext = talktext;
			for (int j = 0; j < TP.windows[i].options.Length; j++)
			{
				string optiontext = TP.windows[i].options[j].optiontext;
				TP.windows[i].options[j].crypt_key = value;
				TP.windows[i].options[j].optiontext = optiontext;
			}
		}
	}

	private bool ValidateTaskStructure()
	{
		try
		{
			if (m_ID <= 0)
			{
				return false;
			}
			if (m_pwstrDescript == null || m_pwstrOkText == null || m_pwstrNoText == null || m_pwstrTribute == null)
			{
				return false;
			}
			if (m_DelvTaskTalk == null || m_UnqualifiedTaskTalk == null || m_DelvItemTalk == null || m_ExeTalk == null || m_AwardTalk == null)
			{
				return false;
			}
			if (m_nSubCount < 0)
			{
				return false;
			}
			if (pSub == null)
			{
				return false;
			}
			if (m_nSubCount != pSub.Length)
			{
				return false;
			}
			for (int i = 0; i < m_nSubCount; i++)
			{
				if (pSub[i] == null)
				{
					return false;
				}
				if (!pSub[i].ValidateTaskStructure())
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

	private bool ValidateReadData(BinaryReader br)
	{
		try
		{
			if (br.BaseStream.Position >= br.BaseStream.Length)
			{
				return false;
			}
			if (m_ID <= 0)
			{
				return false;
			}
			if (m_nSubCount < 0 || m_nSubCount > 1000)
			{
				return false;
			}
			long num = br.BaseStream.Length - br.BaseStream.Position;
			if (m_nSubCount > 0 && num < m_nSubCount * 50)
			{
				return false;
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public ATaskTempl()
	{
	}

	public ATaskTempl(int version, BinaryReader BinaryStream, int BaseStreamPosition = -1, TreeNodeCollection Nodes = null, int GMIconIndex = 12)
	{
		Read(version, BinaryStream, BaseStreamPosition, Nodes, GMIconIndex);
	}

	public ATaskTempl Clone()
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		BinaryReader binaryReader = new BinaryReader(memoryStream);
		Write(9999, binaryWriter);
		ATaskTempl result = new ATaskTempl(9999, binaryReader, 0);
		binaryWriter.Close();
		binaryReader.Close();
		memoryStream.Close();
		return result;
	}

	public void AddNode(TreeNodeCollection nodes, int GMIconIndex = 12)
	{
		if (nodes != null)
		{
			nodes.Add("");
			GlobalFunctions.UpdateNode(nodes[nodes.Count - 1], this, 0, GMIconIndex);
		}
	}

	private void Read(int version, BinaryReader br, int stream_position, TreeNodeCollection nodes, int GMIconIndex)
	{
		try
		{
			if (stream_position > -1)
			{
				br.BaseStream.Position = stream_position;
			}
			logic_read_task_data_struct(version, br);
			if (!ValidateReadData(br))
			{
				throw new InvalidDataException($"Estrutura de dados inválida detectada para task ID {m_ID}. Os dados podem estar corrompidos.");
			}
			m_pwstrDescript = GlobalFunctions.ReadChars_pwstr(br);
			m_pwstrOkText = GlobalFunctions.ReadChars_pwstr(br);
			m_pwstrNoText = GlobalFunctions.ReadChars_pwstr(br);
			m_pwstrTribute = GlobalFunctions.ReadChars_pwstr(br);
			if (m_pwstrDescript == null || m_pwstrOkText == null || m_pwstrNoText == null || m_pwstrTribute == null)
			{
				throw new InvalidDataException($"Falha ao ler dados de texto para task ID {m_ID}.");
			}
			talk_proc.Read(version, br, m_ID, m_DelvTaskTalk);
			talk_proc.Read(version, br, m_ID, m_UnqualifiedTaskTalk);
			talk_proc.Read(version, br, m_ID, m_DelvItemTalk);
			talk_proc.Read(version, br, m_ID, m_ExeTalk);
			talk_proc.Read(version, br, m_ID, m_AwardTalk);
			if (m_DelvTaskTalk == null || m_UnqualifiedTaskTalk == null || m_DelvItemTalk == null || m_ExeTalk == null || m_AwardTalk == null)
			{
				throw new InvalidDataException($"Falha ao inicializar talk_proc para task ID {m_ID}.");
			}
			AddNode(nodes, GMIconIndex);
			if (m_ID > GlobalData.NewID)
			{
				GlobalData.NewID = m_ID;
			}
			m_nSubCount = br.ReadInt32();
			if (m_nSubCount < 0 || m_nSubCount > 1000)
			{
				throw new InvalidDataException($"Número inválido de subtasks ({m_nSubCount}) para task ID {m_ID}.");
			}
			pSub = new ATaskTempl[m_nSubCount];
			for (int i = 0; i < m_nSubCount; i++)
			{
				try
				{
					if (nodes != null)
					{
						pSub[i] = new ATaskTempl(version, br, (int)br.BaseStream.Position, nodes[nodes.Count - 1].Nodes);
					}
					else
					{
						pSub[i] = new ATaskTempl(version, br, (int)br.BaseStream.Position);
					}
					if (pSub[i] == null)
					{
						throw new InvalidDataException($"Falha ao criar subtask {i} para task ID {m_ID}.");
					}
				}
				catch (Exception ex)
				{
					throw new InvalidDataException($"Erro ao ler subtask {i} para task ID {m_ID}: {ex.Message}", ex);
				}
			}
			if (!ValidateTaskStructure())
			{
				throw new InvalidDataException($"Validação final falhou para task ID {m_ID}. A estrutura está inconsistente.");
			}
		}
		catch (Exception ex2)
		{
			string message = $"Erro crítico ao ler task ID {m_ID}: {ex2.Message}";
			throw new InvalidDataException(message, ex2);
		}
	}

	private void LogTalkProc(string name, talk_proc tp, int m_ID)
	{
		for (int i = 0; i < tp.windows.Length; i++)
		{
			window window2 = tp.windows[i];
			for (int j = 0; j < window2.options.Length; j++)
			{
				option option2 = window2.options[j];
			}
		}
	}

	public void Write(int version, BinaryWriter bw, bool bSaveSubQuests = true)
	{
		try
		{
			if (!ValidateTaskStructure())
			{
				throw new InvalidDataException($"Não é possível salvar task ID {m_ID}: estrutura de dados inválida ou corrompida.");
			}
			if (bw == null || !bw.BaseStream.CanWrite)
			{
				throw new InvalidOperationException($"BinaryWriter inválido para salvar task ID {m_ID}.");
			}
			long position = bw.BaseStream.Position;
			try
			{
				logic_write_task_data_struct(version, bw);
				GlobalFunctions.WriteChars_pwstr(bw, m_pwstrDescript);
				GlobalFunctions.WriteChars_pwstr(bw, m_pwstrOkText);
				GlobalFunctions.WriteChars_pwstr(bw, m_pwstrNoText);
				GlobalFunctions.WriteChars_pwstr(bw, m_pwstrTribute);
				talk_proc.Write(version, bw, m_DelvTaskTalk);
				talk_proc.Write(version, bw, m_UnqualifiedTaskTalk);
				talk_proc.Write(version, bw, m_DelvItemTalk);
				talk_proc.Write(version, bw, m_ExeTalk);
				talk_proc.Write(version, bw, m_AwardTalk);
				if (bSaveSubQuests)
				{
					if (m_nSubCount != pSub.Length)
					{
						throw new InvalidDataException($"Inconsistência no número de subtasks para task ID {m_ID}: esperado {m_nSubCount}, encontrado {pSub.Length}.");
					}
					bw.Write(m_nSubCount);
					for (int i = 0; i < m_nSubCount; i++)
					{
						if (pSub == null || pSub.Length != m_nSubCount)
						{
							object arg = m_ID;
							ATaskTempl[] array = pSub;
							throw new InvalidDataException($"Dados inconsistentes para task ID {arg}: pSub é nulo ou seu tamanho ({((array != null) ? array.Length : 0)}) não corresponde a m_nSubCount ({m_nSubCount}).");
						}
						try
						{
							pSub[i].Write(version, bw);
						}
						catch (Exception ex)
						{
							throw new InvalidDataException($"Erro ao salvar subtask {i} para task ID {m_ID}: {ex.Message}", ex);
						}
					}
				}
				else
				{
					bw.Write(0);
				}
				bw.Flush();
			}
			catch (Exception ex2)
			{
				try
				{
					if (bw.BaseStream.CanSeek)
					{
						bw.BaseStream.Position = position;
						bw.BaseStream.SetLength(position);
					}
				}
				catch
				{
				}
				throw new InvalidDataException($"Erro ao salvar task ID {m_ID}: {ex2.Message}", ex2);
			}
		}
		catch (Exception ex3)
		{
			string message = $"Falha crítica ao salvar task ID {m_ID}: {ex3.Message}";
			throw new InvalidDataException(message, ex3);
		}
	}
}
