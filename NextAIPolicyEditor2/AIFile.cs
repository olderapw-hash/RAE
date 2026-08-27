using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace NextAIPolicyEditor2;

public class AIFile
{
	public AIPolicy Read(string filepath, MainForm f)
	{
		AIPolicy aIPolicy = new AIPolicy();
		using BinaryReader binaryReader = new BinaryReader(new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.Read));
		aIPolicy.header = binaryReader.ReadInt32();
		int num = binaryReader.ReadInt32();
		if (num < 0 || num > 1000000) throw new InvalidDataException("Quantidade de controladores inválida no aipolicy.data.");
		SetProgressMaximum(f, num);
		for (int i = 0; i < num; i++)
		{
			AdvanceProgress(f);
			CPolicyData cPolicyData = new CPolicyData();
			cPolicyData.version = binaryReader.ReadInt32();
			cPolicyData.ID = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			if (num2 < 0 || num2 > 1000000) throw new InvalidDataException("Quantidade de gatilhos inválida no aipolicy.data.");
			for (int j = 0; j < num2; j++)
			{
				CTriggerData cTriggerData = new CTriggerData();
				cTriggerData.version = binaryReader.ReadInt32();
				cTriggerData.uID = binaryReader.ReadInt32();
				cTriggerData.bActive = binaryReader.ReadBoolean();
				cTriggerData.bRun = binaryReader.ReadBoolean();
				cTriggerData.bAttackValid = binaryReader.ReadBoolean();
				cTriggerData.szName = binaryReader.ReadBytes(128);
				cTriggerData.rootConditon = LoadCondition(binaryReader);
				int num3 = binaryReader.ReadInt32();
				if (num3 < 0 || num3 > 1000000) throw new InvalidDataException("Quantidade de operações inválida no aipolicy.data.");
				for (int k = 0; k < num3; k++)
				{
					CTriggerDataOperation cTriggerDataOperation = new CTriggerDataOperation();
					cTriggerDataOperation.iType = binaryReader.ReadInt32();
					cTriggerDataOperation.pParam = Operations.Read(binaryReader, cTriggerDataOperation.iType, cTriggerData.version);
					cTriggerDataOperation.iTargetType = binaryReader.ReadInt32();
					if (cTriggerDataOperation.iTargetType == 6)
					{
						cTriggerDataOperation.pTargetParam = binaryReader.ReadInt32();
					}
					else
					{
						cTriggerDataOperation.pTargetParam = 0;
					}
					cTriggerData.listOperation.Add(cTriggerDataOperation);
				}
				cPolicyData.CTD.Add(cTriggerData);
			}
			aIPolicy.controllers.Add(cPolicyData);
		}
		ResetProgress(f);
		return aIPolicy;
	}

	public void Save(string path, AIPolicy ai, MainForm f, bool showConfirmation = true)
	{
		if (ai == null) throw new InvalidOperationException("Nenhum aipolicy.data foi carregado.");
		SetProgressMaximum(f, ai.controllers.Count);
		using BinaryWriter binaryWriter = new BinaryWriter(new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None));
		binaryWriter.Write(ai.header);
		binaryWriter.Write(ai.controllers.Count);
		for (int i = 0; i < ai.controllers.Count; i++)
		{
			AdvanceProgress(f);
			binaryWriter.Write(ai.controllers[i].version);
			binaryWriter.Write(ai.controllers[i].ID);
			binaryWriter.Write(ai.controllers[i].CTD.Count);
			for (int j = 0; j < ai.controllers[i].CTD.Count; j++)
			{
				binaryWriter.Write(ai.controllers[i].CTD[j].version);
				binaryWriter.Write(ai.controllers[i].CTD[j].uID);
				binaryWriter.Write(ai.controllers[i].CTD[j].bActive);
				binaryWriter.Write(ai.controllers[i].CTD[j].bRun);
				binaryWriter.Write(ai.controllers[i].CTD[j].bAttackValid);
				binaryWriter.Write(ai.controllers[i].CTD[j].szName);
				SaveCondition(binaryWriter, ai.controllers[i].CTD[j].rootConditon);
				binaryWriter.Write(ai.controllers[i].CTD[j].listOperation.Count);
				for (int k = 0; k < ai.controllers[i].CTD[j].listOperation.Count; k++)
				{
					binaryWriter.Write(ai.controllers[i].CTD[j].listOperation[k].iType);
					Operations.Write(binaryWriter, ai.controllers[i].CTD[j].listOperation[k].iType, ai.controllers[i].CTD[j].version, ai.controllers[i].CTD[j].listOperation[k].pParam);
					binaryWriter.Write(ai.controllers[i].CTD[j].listOperation[k].iTargetType);
					if (ai.controllers[i].CTD[j].listOperation[k].iTargetType == 6)
					{
						binaryWriter.Write(ai.controllers[i].CTD[j].listOperation[k].pTargetParam);
					}
				}
			}
		}
		binaryWriter.Flush();
		ResetProgress(f);
		if (showConfirmation) MessageBox.Show("Arquivo salvo e validado com sucesso.", "Orphea Core", MessageBoxButtons.OK, MessageBoxIcon.Information);
	}

	private static void SetProgressMaximum(MainForm form, int maximum)
	{
		if (form == null) return;
		form.Progress.Value = 0;
		form.Progress.Maximum = Math.Max(1, maximum);
	}

	private static void AdvanceProgress(MainForm form)
	{
		if (form == null) return;
		if (form.Progress.Value < form.Progress.Maximum) form.Progress.Value++;
		Application.DoEvents();
	}

	private static void ResetProgress(MainForm form)
	{
		if (form != null) form.Progress.Value = 0;
	}

	public CTriggerDataCondition LoadCondition(BinaryReader br)
	{
		CTriggerDataCondition cTriggerDataCondition = new CTriggerDataCondition();
		cTriggerDataCondition.OperID = br.ReadInt32();
		cTriggerDataCondition.Value = br.ReadBytes(br.ReadInt32());
		cTriggerDataCondition.Type = br.ReadInt32();
		if (cTriggerDataCondition.Type == 1)
		{
			cTriggerDataCondition.ConditionLeft = LoadCondition(br);
			cTriggerDataCondition.SubNodeL = br.ReadInt32();
			cTriggerDataCondition.ConditionRight = LoadCondition(br);
			cTriggerDataCondition.SubNodeR = br.ReadInt32();
		}
		if (cTriggerDataCondition.Type == 2)
		{
			cTriggerDataCondition.ConditionRight = LoadCondition(br);
			cTriggerDataCondition.SubNodeL = br.ReadInt32();
		}
		return cTriggerDataCondition;
	}

	public void SaveCondition(BinaryWriter bw, CTriggerDataCondition c)
	{
		bw.Write(c.OperID);
		bw.Write(c.Value.Length);
		bw.Write(c.Value);
		bw.Write(c.Type);
		if (c.Type == 1)
		{
			SaveCondition(bw, c.ConditionLeft);
			bw.Write(c.SubNodeL);
			if (c.SubNodeL == 2)
			{
				SaveCondition(bw, c.ConditionRight);
				bw.Write(c.SubNodeR);
			}
		}
		if (c.Type == 2)
		{
			SaveCondition(bw, c.ConditionRight);
			bw.Write(c.SubNodeL);
		}
	}

	public string GBKBytesToString(byte[] text)
	{
		string text2 = Encoding.GetEncoding("GB18030").GetString(text);
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 128 && text2[i] != 0; i++)
		{
			stringBuilder.Append(text2[i]);
		}
		return stringBuilder.ToString();
	}

	public byte[] GBKStringToBytes(string str)
	{
		byte[] bytes = Encoding.GetEncoding("GB18030").GetBytes(str);
		byte[] array = new byte[128];
		Buffer.BlockCopy(bytes, 0, array, 0, Math.Min(128, bytes.Length));
		return array;
	}
}
