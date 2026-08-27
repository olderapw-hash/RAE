using System;
using System.Collections;
using System.IO;
using System.Windows.Forms;
using tasks;
using UdE;

namespace sTASKedit;

internal class TaskToolTip
{
	public static int MaxSaveVersionForRAE = 237;

	private static bool hint_antirecurse = false;

	public static void ShowTaskHint(object sender, ATaskTempl task, int task_id)
	{
		if (!hint_antirecurse)
		{
			hint_antirecurse = true;
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			int num = GlobalData.version;
			if (num > MaxSaveVersionForRAE)
			{
				num = MaxSaveVersionForRAE;
			}
			int task_id2 = 0;
			int id_space = 0;
			if (task != null)
			{
				task_id2 = task.m_ID;
				id_space = task.m_usIDSpace;
				task.Write(num, binaryWriter, bSaveSubQuests: false);
			}
			byte[] task_bytes = memoryStream.ToArray();
			binaryWriter.Close();
			memoryStream.Close();
			API.ShowTaskToolTip(sender, task_bytes, num, task_id2, id_space);
			hint_antirecurse = false;
		}
	}

	public static void SetTaskToolTip_treeView_tasks(ToolTip toolTip, object sender, MouseEventArgs e)
	{
		TreeNode nodeAt = ((TreeView)sender).GetNodeAt(e.X, e.Y);
		if (nodeAt != null && Settings.Fields.EnableShowInfo && MainEditor.LoadedTask)
		{
			ArrayList arrayList = new ArrayList();
			TreeNode treeNode = nodeAt;
			while (treeNode.Parent != null)
			{
				arrayList.Add(treeNode.Index);
				treeNode = treeNode.Parent;
			}
			ATaskTempl aTaskTempl = GlobalProgramData.Tasks[treeNode.Index];
			for (int num = arrayList.Count - 1; num >= 0; num--)
			{
				aTaskTempl = aTaskTempl.pSub[(int)arrayList[num]];
			}
			if (Settings.Fields.UseUdE && API.IsElementsEditorRunning)
			{
				toolTip.Hide((Control)sender);
				ShowTaskHint(sender, aTaskTempl, aTaskTempl.m_ID);
			}
			else
			{
				toolTip.Hide((Control)sender);
			}
		}
		else
		{
			toolTip.Hide((Control)sender);
			if (Settings.Fields.UseUdE && API.IsElementsEditorRunning)
			{
				ShowTaskHint(new Control(), null, 0);
			}
		}
	}

	public static void SetTaskToolTip_dataGridView_ExtendedSearchResult(ToolTip toolTip, object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.RowIndex > -1 && e.ColumnIndex > -1)
		{
			if (Settings.Fields.EnableShowInfo && MainEditor.LoadedTask)
			{
				int task_id = Convert.ToInt32(((DataGridView)sender).Rows[e.RowIndex].Cells[1].Value);
				ATaskTempl task = Extensions.GetTask(GlobalProgramData.Tasks, Convert.ToInt32(((DataGridView)sender).Rows[e.RowIndex].Cells[0].Value), task_id);
				if (Settings.Fields.UseUdE && API.IsElementsEditorRunning)
				{
					ShowTaskHint(sender, task, task_id);
					toolTip.Hide((Control)sender);
				}
				else
				{
					toolTip.Hide((Control)sender);
				}
			}
		}
		else
		{
			toolTip.Hide((Control)sender);
		}
	}
}
