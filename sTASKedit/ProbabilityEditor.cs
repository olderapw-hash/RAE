using System;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

internal class ProbabilityEditor
{
	private static void EditProbabilities<T>(T[] elements, Func<T, ElementProbability> elementMapper, Action<ElementProbability, T> elementUpdater, DataGridView dgv, int columnIndex, int editorType)
	{
		if (elements == null || elements.Length == 0)
		{
			return;
		}
		ElementProbability[] array = new ElementProbability[elements.Length];
		for (int i = 0; i < elements.Length; i++)
		{
			array[i] = elementMapper(elements[i]);
		}
		ProbabilityEditorWindow probabilityEditorWindow = new ProbabilityEditorWindow(array, editorType);
		if (probabilityEditorWindow.ShowDialog() == DialogResult.OK)
		{
			for (int j = 0; j < elements.Length; j++)
			{
				elementUpdater(probabilityEditorWindow.Elements[j], elements[j]);
				dgv.Rows[j].Cells[columnIndex].Value = probabilityEditorWindow.Elements[j].Probability.ToString(GlobalProgramData.ProbValueFormat);
			}
		}
	}

	public static void PropMonsterSummoned_m_Monsters_EditProbabilities(ATaskTempl selectedTask, DataGridView dgv)
	{
		if (selectedTask != null && selectedTask.m_ulPropSummonedMonsters != 0)
		{
			EditProbabilities(selectedTask.PropMonsterSummoned.m_Monsters, (MONSTERS_SUMMONED monster) => new ElementProbability
			{
				Id = monster.m_ulMonsterTemplId,
				Probability = monster.m_fSummonProb
			}, delegate(ElementProbability updated, MONSTERS_SUMMONED monster)
			{
				monster.m_fSummonProb = updated.Probability;
			}, dgv, 3, 1);
		}
	}

	public static void m_PremItems_EditProbabilities(ATaskTempl selectedTask, DataGridView dgv)
	{
		if (selectedTask != null && selectedTask.m_PremItems.Length != 0)
		{
			EditProbabilities(selectedTask.m_PremItems, (ITEM_WANTED item) => new ElementProbability
			{
				Id = item.m_ulItemTemplId,
				Probability = item.m_fProb
			}, delegate(ElementProbability updated, ITEM_WANTED item)
			{
				item.m_fProb = updated.Probability;
			}, dgv, 5, 0);
		}
	}

	public static void m_GivenItems_EditProbabilities(ATaskTempl selectedTask, DataGridView dgv)
	{
		if (selectedTask != null && selectedTask.m_GivenItems.Length != 0)
		{
			EditProbabilities(selectedTask.m_GivenItems, (ITEM_WANTED item) => new ElementProbability
			{
				Id = item.m_ulItemTemplId,
				Probability = item.m_fProb
			}, delegate(ElementProbability updated, ITEM_WANTED item)
			{
				item.m_fProb = updated.Probability;
			}, dgv, 5, 0);
		}
	}

	public static void m_PlayerWanted_EditProbabilities(ATaskTempl selectedTask, DataGridView dgv)
	{
		if (selectedTask != null && selectedTask.m_PlayerWanted.Length != 0)
		{
			EditProbabilities(selectedTask.m_PlayerWanted, (PLAYER_WANTED wanted) => new ElementProbability
			{
				Id = wanted.m_ulDropItemId,
				Probability = wanted.m_fDropProb
			}, delegate(ElementProbability updated, PLAYER_WANTED wanted)
			{
				wanted.m_fDropProb = updated.Probability;
			}, dgv, 6, 0);
		}
	}

	public static void m_MonsterWanted_EditProbabilities(ATaskTempl selectedTask, DataGridView dgv)
	{
		if (selectedTask != null && selectedTask.m_MonsterWanted.Length != 0)
		{
			EditProbabilities(selectedTask.m_MonsterWanted, (MONSTER_WANTED wanted) => new ElementProbability
			{
				Id = wanted.m_ulDropItemId,
				Probability = wanted.m_fDropProb
			}, delegate(ElementProbability updated, MONSTER_WANTED wanted)
			{
				wanted.m_fDropProb = updated.Probability;
			}, dgv, 8, 0);
		}
	}

	public static void m_MonsterUnwanted_EditProbabilities(ATaskTempl selectedTask, DataGridView dgv)
	{
		if (selectedTask != null && selectedTask.m_MonsterUnwanted.Length != 0)
		{
			EditProbabilities(selectedTask.m_MonsterUnwanted, (MONSTER_WANTED unwanted) => new ElementProbability
			{
				Id = unwanted.m_ulDropItemId,
				Probability = unwanted.m_fDropProb
			}, delegate(ElementProbability updated, MONSTER_WANTED unwanted)
			{
				unwanted.m_fDropProb = updated.Probability;
			}, dgv, 8, 0);
		}
	}

	public static void m_ItemsWanted_EditProbabilities(ATaskTempl selectedTask, DataGridView dgv)
	{
		if (selectedTask != null && selectedTask.m_ItemsWanted.Length != 0)
		{
			EditProbabilities(selectedTask.m_ItemsWanted, (ITEM_WANTED item) => new ElementProbability
			{
				Id = item.m_ulItemTemplId,
				Probability = item.m_fProb
			}, delegate(ElementProbability updated, ITEM_WANTED item)
			{
				item.m_fProb = updated.Probability;
			}, dgv, 5, 0);
		}
	}

	public static void Award_m_CandItems_m_AwardItems_EditProbabilities(AWARD_DATA selectedAward, DataGridView dgv, CheckedListBox clb)
	{
		if (selectedAward == null || selectedAward.m_CandItems.Length == 0)
		{
			return;
		}
		int selectedIndex = clb.SelectedIndex;
		if (selectedIndex >= 0 && selectedAward.m_CandItems[selectedIndex].m_AwardItems.Length != 0)
		{
			EditProbabilities(selectedAward.m_CandItems[selectedIndex].m_AwardItems, (ITEM_WANTED item) => new ElementProbability
			{
				Id = item.m_ulItemTemplId,
				Probability = item.m_fProb
			}, delegate(ElementProbability updated, ITEM_WANTED item)
			{
				item.m_fProb = updated.Probability;
			}, dgv, 5, 0);
		}
	}

	public static void Award_m_SummonedMonsters_m_Monsters_EditProbabilities(AWARD_DATA selectedAward, DataGridView dgv)
	{
		if (selectedAward != null && selectedAward.m_SummonedMonsters.m_Monsters.Length != 0)
		{
			EditProbabilities(selectedAward.m_SummonedMonsters.m_Monsters, (MONSTERS_SUMMONED monster) => new ElementProbability
			{
				Id = monster.m_ulMonsterTemplId,
				Probability = monster.m_fSummonProb
			}, delegate(ElementProbability updated, MONSTERS_SUMMONED monster)
			{
				monster.m_fSummonProb = updated.Probability;
			}, dgv, 3, 1);
		}
	}
}
