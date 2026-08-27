using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using tasks;

namespace sTASKedit;

public class ChangeTaskParameters
{
	[CLSCompliant(false)]
	public static void Task(MainEditor MW, ref ATaskTempl t, object s)
	{
		if (t == null || MainEditor.LockedChange || MainEditor.Selecting)
		{
			return;
		}
		try
		{
			Control control = (Control)s;
			if (!logic_ChangeTaskParameters_01(MW, t, control, s) && !logic_ChangeTaskParameters_02(MW, t, control, s) && !logic_ChangeTaskParameters_03(MW, t, control, s) && !logic_ChangeTaskParameters_05_1(MW, t, control, s) && !logic_ChangeTaskParameters_05_2(MW, t, control, s) && !logic_ChangeTaskParameters_05_3(MW, t, control, s))
			{
			}
		}
		catch
		{
			MessageBox.Show(GlobalProgramData.TX(403));
		}
	}

	private static bool logic_ChangeTaskParameters_01(MainEditor MW, ATaskTempl t, Control control, object sender)
	{
		Dictionary<Control, Action> dictionary = new Dictionary<Control, Action>
		{
			{
				MW.comboBox_IDSpace,
				delegate
				{
					t.m_usIDSpace = Short_ComboBox(MW, t.m_usIDSpace, sender);
				}
			},
			{
				MW.textBox_m_ID,
				delegate
				{
					if (t.m_ID != Convert.ToInt32(MW.textBox_m_ID.Text))
					{
						MW.treeView_tasks.BeginUpdate();
						int iD = t.m_ID;
						int selectedIndex = MW.listBox_Talks.SelectedIndex;
						int selectedIndex2 = MW.listBox_Talk_windows.SelectedIndex;
						int selectedIndex3 = MW.listBox_Talk_windows_options.SelectedIndex;
						t.ID = Convert.ToInt32(MW.textBox_m_ID.Text);
						MW.treeView_tasks.SelectedNode.Text = t.m_ID + " - " + GlobalFunctions.ColorClean(t.Name);
						if (t.m_nSubCount != 0)
						{
							for (int i = 0; i < t.m_nSubCount; i++)
							{
								t.pSub[i].m_ulParent = t.m_ID;
							}
						}
						ArrayList arrayList = new ArrayList();
						TreeNode treeNode = MW.treeView_tasks.SelectedNode;
						if (treeNode.Parent != null)
						{
							while (treeNode.Parent != null)
							{
								arrayList.Add(treeNode.Index);
								treeNode = treeNode.Parent;
							}
							ATaskTempl aTaskTempl = GlobalProgramData.Tasks[treeNode.Index];
							for (int num = arrayList.Count - 1; num > 0; num--)
							{
								aTaskTempl = aTaskTempl.pSub[(int)arrayList[num]];
							}
							if ((int)arrayList[0] < aTaskTempl.m_nSubCount - 1)
							{
								aTaskTempl.pSub[(int)arrayList[0] + 1].m_ulPrevSibling = t.m_ID;
							}
							if ((int)arrayList[0] != 0)
							{
								aTaskTempl.pSub[(int)arrayList[0] - 1].m_ulNextSibling = t.m_ID;
							}
							if ((int)arrayList[0] == 0)
							{
								aTaskTempl.m_ulFirstChild = t.m_ID;
							}
						}
						MW.SetNewIDIntalk_procs(t, iD, t.m_ID);
						GlobalFunctions.UpdateNode(MW.treeView_tasks.SelectedNode, t, 0, GlobalProgramData.imageList2.Images.Count - 1);
						MW.listBox_Talks.SelectedIndex = -1;
						MW.listBox_Talks.SelectedIndex = selectedIndex;
						MW.listBox_Talk_windows.SelectedIndex = selectedIndex2;
						MW.listBox_Talk_windows_options.SelectedIndex = selectedIndex3;
						MW.treeView_tasks.EndUpdate();
						MW.TriggerDebug(control);
					}
				}
			},
			{
				MW.textBox_m_szName,
				delegate
				{
					if (t.Name != MW.textBox_m_szName.Text)
					{
						MW.treeView_tasks.BeginUpdate();
						t.Name = MW.textBox_m_szName.Text;
						GlobalFunctions.UpdateNode(MW.treeView_tasks.SelectedNode, t, 0, GlobalProgramData.imageList2.Images.Count - 1);
						MW.treeView_tasks.EndUpdate();
						MW.textBox_m_szName.ForeColor = MW.treeView_tasks.SelectedNode.ForeColor;
						MW.logic_select_task_02_01();
						MW.TriggerDebug(control);
					}
				}
			},
			{
				MW.textBox_m_pszSignature,
				delegate
				{
					if (t.Signature != MW.textBox_m_pszSignature.Text)
					{
						t.Signature = MW.textBox_m_pszSignature.Text;
						t.m_bHasSign = !string.IsNullOrEmpty(MW.textBox_m_pszSignature.Text);
						MW.TriggerDebug(control);
					}
				}
			},
			{
				MW.comboBox_m_ulType,
				delegate
				{
					t.m_ulType = ((MW.comboBox_m_ulType.SelectedIndex < 13) ? MW.comboBox_m_ulType.SelectedIndex : (MW.comboBox_m_ulType.SelectedIndex + 87));
					GlobalFunctions.UpdateNode(MW.treeView_tasks.SelectedNode, t, 1, GlobalProgramData.imageList2.Images.Count - 1);
					MW.textBox_m_szName.ForeColor = MW.treeView_tasks.SelectedNode.ForeColor;
					MW.TriggerDebug(control);
				}
			},
			{
				MW.textBox_m_ulDelvNPC,
				delegate
				{
					t.m_ulDelvNPC = Int_TextBox(MW, t.m_ulDelvNPC, sender);
				}
			},
			{
				MW.textBox_m_ulAwardNPC,
				delegate
				{
					t.m_ulAwardNPC = Int_TextBox(MW, t.m_ulAwardNPC, sender);
				}
			},
			{
				MW.textBox_m_ulParent,
				delegate
				{
					t.m_ulParent = Int_TextBox(MW, t.m_ulParent, sender);
				}
			},
			{
				MW.textBox_m_ulPrevSibling,
				delegate
				{
					t.m_ulPrevSibling = Int_TextBox(MW, t.m_ulPrevSibling, sender);
				}
			},
			{
				MW.textBox_m_ulNextSibling,
				delegate
				{
					t.m_ulNextSibling = Int_TextBox(MW, t.m_ulNextSibling, sender);
				}
			},
			{
				MW.textBox_m_ulFirstChild,
				delegate
				{
					t.m_ulFirstChild = Int_TextBox(MW, t.m_ulFirstChild, sender);
				}
			}
		};
		if (dictionary.TryGetValue(control, out var value))
		{
			value();
			return true;
		}
		return false;
	}

	private static bool logic_ChangeTaskParameters_02(MainEditor MW, ATaskTempl t, Control control, object s)
	{
		Dictionary<Control, Action> dictionary = new Dictionary<Control, Action>
		{
			{
				MW.checkBox_m_bOfflineFail,
				delegate
				{
					t.m_bOfflineFail = Bool_CheckBox(MW, t.m_bOfflineFail, s);
				}
			},
			{
				MW.checkBox_m_bAbsFail,
				delegate
				{
					t.m_bAbsFail = Bool_CheckBox(MW, t.m_bAbsFail, s);
				}
			},
			{
				MW.dateTimePicker_m_tmAbsFailTime,
				delegate
				{
					t.m_tmAbsFailTime = Changetask_tm(MW, t.m_tmAbsFailTime, s);
				}
			},
			{
				MW.checkBox_NextFail,
				delegate
				{
					t.m_bNextTimeFail = Bool_CheckBox(MW, t.m_bNextTimeFail, s);
				}
			},
			{
				MW.checkBox_m_bAbsTime,
				delegate
				{
					t.m_bAbsTime = Bool_CheckBox(MW, t.m_bAbsTime, s);
				}
			},
			{
				MW.comboBox_m_lAvailFrequency,
				delegate
				{
					t.m_lAvailFrequency = Int_ComboBox(MW, t.m_lAvailFrequency, s);
				}
			},
			{
				MW.numericUpDown_m_lFrequencyNum,
				delegate
				{
					t.m_lFrequencyNum = Int_NumericUpDown(MW, t.m_lFrequencyNum, s);
				}
			},
			{
				MW.numericUpDown_m_lPeriodLimit,
				delegate
				{
					t.m_lPeriodLimit = Int_NumericUpDown(MW, t.m_lPeriodLimit, s);
				}
			},
			{
				MW.checkBox_m_bAvailFrequency,
				delegate
				{
					t.m_bAvailFrequency = Bool_CheckBox(MW, t.m_bAvailFrequency, s);
				}
			},
			{
				MW.checkBox_m_bChooseOne,
				delegate
				{
					t.m_bChooseOne = Bool_CheckBox(MW, t.m_bChooseOne, s);
				}
			},
			{
				MW.checkBox_m_bRandOne,
				delegate
				{
					t.m_bRandOne = Bool_CheckBox(MW, t.m_bRandOne, s);
				}
			},
			{
				MW.checkBox_m_bExeChildInOrder,
				delegate
				{
					t.m_bExeChildInOrder = Bool_CheckBox(MW, t.m_bExeChildInOrder, s);
				}
			},
			{
				MW.checkBox_m_bParentAlsoFail,
				delegate
				{
					t.m_bParentAlsoFail = Bool_CheckBox(MW, t.m_bParentAlsoFail, s);
				}
			},
			{
				MW.checkBox_m_bParentAlsoSucc,
				delegate
				{
					t.m_bParentAlsoSucc = Bool_CheckBox(MW, t.m_bParentAlsoSucc, s);
				}
			},
			{
				MW.checkBox_m_bCanGiveUp,
				delegate
				{
					t.m_bCanGiveUp = Bool_CheckBox(MW, t.m_bCanGiveUp, s);
				}
			},
			{
				MW.checkBox_m_bCanRedo,
				delegate
				{
					t.m_bCanRedo = Bool_CheckBox(MW, t.m_bCanRedo, s);
				}
			},
			{
				MW.checkBox_m_bCanRedoAfterFailure,
				delegate
				{
					t.m_bCanRedoAfterFailure = Bool_CheckBox(MW, t.m_bCanRedoAfterFailure, s);
				}
			},
			{
				MW.checkBox_m_bClearAsGiveUp,
				delegate
				{
					t.m_bClearAsGiveUp = Bool_CheckBox(MW, t.m_bClearAsGiveUp, s);
				}
			},
			{
				MW.checkBox_m_bNeedRecord,
				delegate
				{
					t.m_bNeedRecord = Bool_CheckBox(MW, t.m_bNeedRecord, s);
				}
			},
			{
				MW.checkBox_m_bFailAsPlayerDie,
				delegate
				{
					t.m_bFailAsPlayerDie = Bool_CheckBox(MW, t.m_bFailAsPlayerDie, s);
				}
			},
			{
				MW.numericUpDown_m_ulMaxReceiver,
				delegate
				{
					t.m_ulMaxReceiver = Int_NumericUpDown(MW, t.m_ulMaxReceiver, s);
				}
			},
			{
				MW.checkBox_m_bItemNotTakeOff,
				delegate
				{
					t.m_bItemNotTakeOff = Bool_CheckBox(MW, t.m_bItemNotTakeOff, s);
				}
			},
			{
				MW.checkBox_MultiNpcTalk,
				delegate
				{
					t.m_bMultiNpcTalk = Bool_CheckBox(MW, t.m_bMultiNpcTalk, s);
				}
			},
			{
				MW.checkBox_m_bSkillTask,
				delegate
				{
					t.m_bSkillTask = Bool_CheckBox(MW, t.m_bSkillTask, s);
				}
			},
			{
				MW.checkBox_m_bCanSeekOut,
				delegate
				{
					t.m_bCanSeekOut = Bool_CheckBox(MW, t.m_bCanSeekOut, s);
				}
			},
			{
				MW.checkBox_m_bShowDirection,
				delegate
				{
					t.m_bShowDirection = Bool_CheckBox(MW, t.m_bShowDirection, s);
				}
			},
			{
				MW.checkBox_m_bMarriage,
				delegate
				{
					t.m_bMarriage = Bool_CheckBox(MW, t.m_bMarriage, s);
				}
			},
			{
				MW.checkBox_m_bSwitchSceneFail,
				delegate
				{
					t.m_bSwitchSceneFail = Bool_CheckBox(MW, t.m_bSwitchSceneFail, s);
				}
			},
			{
				MW.checkBox_m_bHidden,
				delegate
				{
					t.m_bHidden = Bool_CheckBox(MW, t.m_bHidden, s);
				}
			},
			{
				MW.checkBox_m_bShowPrompt,
				delegate
				{
					t.m_bShowPrompt = Bool_CheckBox(MW, t.m_bShowPrompt, s);
				}
			},
			{
				MW.checkBox_m_bKeyTask,
				delegate
				{
					t.m_bKeyTask = Bool_CheckBox(MW, t.m_bKeyTask, s);
					GlobalFunctions.UpdateNode(MW.treeView_tasks.SelectedNode, t, 1, GlobalProgramData.imageList2.Images.Count - 1);
					MW.textBox_m_szName.ForeColor = MW.treeView_tasks.SelectedNode.ForeColor;
				}
			},
			{
				MW.checkBox_m_bGM,
				delegate
				{
					t.m_bGM = Bool_CheckBox(MW, t.m_bGM, s);
					GlobalFunctions.UpdateNode(MW.treeView_tasks.SelectedNode, t, 1, GlobalProgramData.imageList2.Images.Count - 1);
					MW.textBox_m_szName.ForeColor = MW.treeView_tasks.SelectedNode.ForeColor;
				}
			},
			{
				MW.checkBox_m_bShieldUser,
				delegate
				{
					t.m_bShieldUser = Bool_CheckBox(MW, t.m_bShieldUser, s);
				}
			},
			{
				MW.checkBox_m_bTeamwork,
				delegate
				{
					t.m_bTeamwork = Bool_CheckBox(MW, t.m_bTeamwork, s);
				}
			},
			{
				MW.checkBox_m_bRcvByTeam,
				delegate
				{
					t.m_bRcvByTeam = Bool_CheckBox(MW, t.m_bRcvByTeam, s);
				}
			},
			{
				MW.checkBox_m_bSharedTask,
				delegate
				{
					t.m_bSharedTask = Bool_CheckBox(MW, t.m_bSharedTask, s);
				}
			},
			{
				MW.checkBox_m_bSharedAchieved,
				delegate
				{
					t.m_bSharedAchieved = Bool_CheckBox(MW, t.m_bSharedAchieved, s);
				}
			},
			{
				MW.checkBox_m_bCheckTeammate,
				delegate
				{
					t.m_bCheckTeammate = Bool_CheckBox(MW, t.m_bCheckTeammate, s);
				}
			},
			{
				MW.checkBox_m_bAllFail,
				delegate
				{
					t.m_bAllFail = Bool_CheckBox(MW, t.m_bAllFail, s);
				}
			},
			{
				MW.checkBox_m_bCapFail,
				delegate
				{
					t.m_bCapFail = Bool_CheckBox(MW, t.m_bCapFail, s);
				}
			},
			{
				MW.checkBox_m_bCapSucc,
				delegate
				{
					t.m_bCapSucc = Bool_CheckBox(MW, t.m_bCapSucc, s);
				}
			},
			{
				MW.checkBox_m_bDismAsSelfFail,
				delegate
				{
					t.m_bDismAsSelfFail = Bool_CheckBox(MW, t.m_bDismAsSelfFail, s);
				}
			},
			{
				MW.checkBox_m_bRcvChckMem,
				delegate
				{
					t.m_bRcvChckMem = Bool_CheckBox(MW, t.m_bRcvChckMem, s);
				}
			},
			{
				MW.checkBox_m_bCntByMemPos,
				delegate
				{
					t.m_bCntByMemPos = Bool_CheckBox(MW, t.m_bCntByMemPos, s);
				}
			},
			{
				MW.checkBox_m_bAllSucc,
				delegate
				{
					t.m_bAllSucc = Bool_CheckBox(MW, t.m_bAllSucc, s);
				}
			},
			{
				MW.checkBox_m_bCoupleOnly,
				delegate
				{
					t.m_bCoupleOnly = Bool_CheckBox(MW, t.m_bCoupleOnly, s);
				}
			},
			{
				MW.checkBox_m_bDistinguishedOcc,
				delegate
				{
					t.m_bDistinguishedOcc = Bool_CheckBox(MW, t.m_bDistinguishedOcc, s);
				}
			}
		};
		if (dictionary.TryGetValue(control, out var value))
		{
			value();
			return true;
		}
		return false;
	}

	private static bool logic_ChangeTaskParameters_03(MainEditor MW, ATaskTempl t, Control control, object s)
	{
		Dictionary<Control, Action> dictionary = new Dictionary<Control, Action>
		{
			{
				MW.checkBox_m_bDelvInZone,
				delegate
				{
					t.m_bDelvInZone = Bool_CheckBox(MW, t.m_bDelvInZone, s);
				}
			},
			{
				MW.textBox_m_ulDelvWorld,
				delegate
				{
					t.m_ulDelvWorld = Int_TextBox(MW, t.m_ulDelvWorld, s);
				}
			},
			{
				MW.checkBox_m_bEnterRegionFail,
				delegate
				{
					t.m_bEnterRegionFail = Bool_CheckBox(MW, t.m_bEnterRegionFail, s);
				}
			},
			{
				MW.textBox_m_ulEnterRegionWorld,
				delegate
				{
					t.m_ulEnterRegionWorld = Int_TextBox(MW, t.m_ulEnterRegionWorld, s);
				}
			},
			{
				MW.checkBox_m_bLeaveRegionFail,
				delegate
				{
					t.m_bLeaveRegionFail = Bool_CheckBox(MW, t.m_bLeaveRegionFail, s);
				}
			},
			{
				MW.textBox_m_ulLeaveRegionWorld,
				delegate
				{
					t.m_ulLeaveRegionWorld = Int_TextBox(MW, t.m_ulLeaveRegionWorld, s);
				}
			},
			{
				MW.checkBox_m_bLeaveForceFail,
				delegate
				{
					t.m_bLeaveForceFail = Bool_CheckBox(MW, t.m_bLeaveForceFail, s);
				}
			},
			{
				MW.checkBox_m_bTransTo,
				delegate
				{
					t.m_bTransTo = Bool_CheckBox(MW, t.m_bTransTo, s);
				}
			},
			{
				MW.textBox_m_ulTransWldId,
				delegate
				{
					t.m_ulTransWldId = Int_TextBox(MW, t.m_ulTransWldId, s);
				}
			},
			{
				MW.textBox_m_TransPt_v_1,
				delegate
				{
					t.m_TransPt.v[0] = Float_TextBox(MW, t.m_TransPt.v[0], s);
				}
			},
			{
				MW.textBox_m_TransPt_v_2,
				delegate
				{
					t.m_TransPt.v[1] = Float_TextBox(MW, t.m_TransPt.v[1], s);
				}
			},
			{
				MW.textBox_m_TransPt_v_3,
				delegate
				{
					t.m_TransPt.v[2] = Float_TextBox(MW, t.m_TransPt.v[2], s);
				}
			},
			{
				MW.textBox_m_lMonsCtrl,
				delegate
				{
					t.m_lMonsCtrl = Int_TextBox(MW, t.m_lMonsCtrl, s);
				}
			},
			{
				MW.checkBox_m_bTrigCtrl,
				delegate
				{
					t.m_bTrigCtrl = Bool_CheckBox(MW, t.m_bTrigCtrl, s);
				}
			},
			{
				MW.checkBox_m_bAutoDeliver,
				delegate
				{
					t.m_bAutoDeliver = Bool_CheckBox(MW, t.m_bAutoDeliver, s);
				}
			},
			{
				MW.textBox_m_fTeammateDist,
				delegate
				{
					t.m_fTeammateDist = Float_TextBox(MW, t.m_fTeammateDist, s);
				}
			},
			{
				MW.textBox_m_fSuccDist,
				delegate
				{
					t.m_fSuccDist = Float_TextBox(MW, t.m_fSuccDist, s);
				}
			},
			{
				MW.textBox_m_fRcvMemDist,
				delegate
				{
					t.m_fRcvMemDist = Float_TextBox(MW, t.m_fRcvMemDist, s);
				}
			},
			{
				MW.textBox_m_fCntMemDist,
				delegate
				{
					t.m_fCntMemDist = Float_TextBox(MW, t.m_fCntMemDist, s);
				}
			},
			{
				MW.textBox_m_ulReachSiteId,
				delegate
				{
					t.m_ulReachSiteId = Int_TextBox(MW, t.m_ulReachSiteId, s);
				}
			},
			{
				MW.textBox_m_ulLeaveSiteId,
				delegate
				{
					t.m_ulLeaveSiteId = Int_TextBox(MW, t.m_ulLeaveSiteId, s);
				}
			},
			{
				MW.textBox_m_ulWaitTime,
				delegate
				{
					t.m_ulWaitTime = Int_TextBox(MW, t.m_ulWaitTime, s, 1);
				}
			},
			{
				MW.textBox_m_TreasureStartZone_v_1,
				delegate
				{
					t.m_TreasureStartZone.v[0] = Float_TextBox(MW, t.m_TreasureStartZone.v[0], s);
				}
			},
			{
				MW.textBox_m_TreasureStartZone_v_2,
				delegate
				{
					t.m_TreasureStartZone.v[1] = Float_TextBox(MW, t.m_TreasureStartZone.v[1], s);
				}
			},
			{
				MW.textBox_m_TreasureStartZone_v_3,
				delegate
				{
					t.m_TreasureStartZone.v[2] = Float_TextBox(MW, t.m_TreasureStartZone.v[2], s);
				}
			},
			{
				MW.textBox_m_ucZonesNumX,
				delegate
				{
					t.m_ucZonesNumX = Byte_TextBox(MW, t.m_ucZonesNumX, s);
				}
			},
			{
				MW.textBox_m_ucZonesNumZ,
				delegate
				{
					t.m_ucZonesNumZ = Byte_TextBox(MW, t.m_ucZonesNumZ, s);
				}
			},
			{
				MW.textBox_m_ucZoneSide,
				delegate
				{
					t.m_ucZoneSide = Byte_TextBox(MW, t.m_ucZoneSide, s);
				}
			},
			{
				MW.textBox_treasureZoneMapID,
				delegate
				{
					t.m_usZoneMapID = Short_TextBox(MW, t.m_usZoneMapID, s);
				}
			},
			{
				MW.textBox_m_ulNPCToProtect,
				delegate
				{
					t.m_ulNPCToProtect = Int_TextBox(MW, t.m_ulNPCToProtect, s);
				}
			},
			{
				MW.textBox_m_ulProtectTimeLen,
				delegate
				{
					t.m_ulProtectTimeLen = Int_TextBox(MW, t.m_ulProtectTimeLen, s, 1);
				}
			},
			{
				MW.textBox_m_ulNPCMoving,
				delegate
				{
					t.m_ulNPCMoving = Int_TextBox(MW, t.m_ulNPCMoving, s);
				}
			},
			{
				MW.textBox_m_ulNPCDestSite,
				delegate
				{
					t.m_ulNPCDestSite = Int_TextBox(MW, t.m_ulNPCDestSite, s);
				}
			},
			{
				MW.checkBox_m_bDeliverySkill,
				delegate
				{
					t.m_bDeliverySkill = Bool_CheckBox(MW, t.m_bDeliverySkill, s);
				}
			},
			{
				MW.textBox_m_iDeliveredSkillID,
				delegate
				{
					t.m_iDeliveredSkillID = Int_TextBox(MW, t.m_iDeliveredSkillID, s);
				}
			},
			{
				MW.numericUpDown_m_iDeliveredSkillLevel,
				delegate
				{
					t.m_iDeliveredSkillLevel = Int_NumericUpDown(MW, t.m_iDeliveredSkillLevel, s);
				}
			},
			{
				MW.numericUpDown_m_lSkillLev_1,
				delegate
				{
					t.m_lSkillLev[0] = Int_NumericUpDown(MW, t.m_lSkillLev[0], s);
				}
			},
			{
				MW.numericUpDown_m_lSkillLev_2,
				delegate
				{
					t.m_lSkillLev[1] = Int_NumericUpDown(MW, t.m_lSkillLev[1], s);
				}
			},
			{
				MW.numericUpDown_m_lSkillLev_3,
				delegate
				{
					t.m_lSkillLev[2] = Int_NumericUpDown(MW, t.m_lSkillLev[2], s);
				}
			},
			{
				MW.numericUpDown_m_lSkillLev_4,
				delegate
				{
					t.m_lSkillLev[3] = Int_NumericUpDown(MW, t.m_lSkillLev[3], s);
				}
			},
			{
				MW.comboBox_m_DynTaskType,
				delegate
				{
					t.m_DynTaskType = Byte_ComboBox(MW, t.m_DynTaskType, s);
				}
			},
			{
				MW.textBox_m_ulSpecialAward,
				delegate
				{
					t.m_ulSpecialAward = Int_TextBox(MW, t.m_ulSpecialAward, s);
				}
			},
			{
				MW.comboBox_m_enumMethod,
				delegate
				{
					t.m_enumMethod = Int_ComboBox(MW, t.m_enumMethod, s);
					MW.СhangeMethodUI();
					if (t.m_enumMethod == 27)
					{
						MW.tabControl1.SelectedIndex = 1;
					}
				}
			},
			{
				MW.comboBox_m_enumFinishType,
				delegate
				{
					t.m_enumFinishType = Int_ComboBox(MW, t.m_enumFinishType, s);
				}
			},
			{
				MW.checkBox_MonsterTotalCount,
				delegate
				{
					t.m_bMonsterTotalCount = Bool_CheckBox(MW, t.m_bMonsterTotalCount, s);
				}
			},
			{
				MW.textBox_m_ulGoldWanted,
				delegate
				{
					t.m_ulGoldWanted = Int_TextBox(MW, t.m_ulGoldWanted, s, 2);
				}
			},
			{
				MW.textBox_m_ulGold2Wanted,
				delegate
				{
					t.m_ulGoldWanted2 = Int_TextBox(MW, t.m_ulGoldWanted2, s, 2);
				}
			},
			{
				MW.textBox_m_iFactionContribWanted,
				delegate
				{
					t.m_iFactionContribWanted = Int_TextBox(MW, t.m_iFactionContribWanted, s, 2);
				}
			},
			{
				MW.textBox_m_iFactionExpContribWanted,
				delegate
				{
					t.m_iFactionExpContribWanted = Int_TextBox(MW, t.m_iFactionExpContribWanted, s, 2);
				}
			},
			{
				MW.textBox_Dialog,
				delegate
				{
					if (tasksConvert.ShortsToGbkString(t.m_szShowDialogName) != MW.textBox_Dialog.Text)
					{
						t.m_szShowDialogName = tasksConvert.GbkStringToShorts(MW.textBox_Dialog.Text, 20);
						MW.TriggerDebug(control);
					}
				}
			},
			{
				MW.textBox_TaskEventChar,
				delegate
				{
					if (tasksConvert.ShortsToUnicodeString(t.m_TaskEventName) != MW.textBox_TaskEventChar.Text)
					{
						t.m_TaskEventName = tasksConvert.UnicodeStringToShorts(MW.textBox_TaskEventChar.Text, 30);
						MW.TriggerDebug(control);
					}
				}
			},
			{
				MW.comboBox_TaskEventType,
				delegate
				{
					t.m_TaskEventType = Int_ComboBox(MW, t.m_TaskEventType, s);
					MW.SetUIPropsByTaskEventType();
				}
			},
			{
				MW.textBox_TaskEventTime,
				delegate
				{
					t.m_usTaskEventTimeOrScore = Short_TextBox(MW, t.m_usTaskEventTimeOrScore, s, 2);
				}
			},
			{
				MW.textBox_FactionPersonScore,
				delegate
				{
					t.m_FactionPersonScore = Short_TextBox(MW, t.m_FactionPersonScore, s, 2);
				}
			},
			{
				MW.comboBox_TMTinyGameType,
				delegate
				{
					t.m_iTinyGameType = Byte_ComboBox(MW, t.m_iTinyGameType, s);
				}
			},
			{
				MW.textBox_FailIconStateID,
				delegate
				{
					t.m_chatGroupId = Int_TextBox(MW, t.m_chatGroupId, s);
				}
			},
			{
				MW.textBox_GuessInputID,
				delegate
				{
					t.m_iGuessStringID = Int_TextBox(MW, t.m_iGuessStringID, s);
				}
			},
			{
				MW.textBox_SuccTriggerEvent,
				delegate
				{
					t.m_iTriggerEvent = Int_TextBox(MW, t.m_iTriggerEvent, s);
				}
			},
			{
				MW.textBox_VerifyStateLayer,
				delegate
				{
					t.m_iVerifyStateLayer = Int_TextBox(MW, t.m_iVerifyStateLayer, s);
				}
			},
			{
				MW.textBox_VerifyStateLayerID,
				delegate
				{
					t.m_ulVerifyStateLayerID = Int_TextBox(MW, t.m_ulVerifyStateLayerID, s);
				}
			},
			{
				MW.textBox_KeyWordIndex,
				delegate
				{
					t.m_iKeyWordIndex = Int_TextBox(MW, t.m_iKeyWordIndex, s);
				}
			}
		};
		if (dictionary.TryGetValue(control, out var value))
		{
			value();
			return true;
		}
		return false;
	}

	private static bool logic_ChangeTaskParameters_05_1(MainEditor MW, ATaskTempl t, Control control, object s)
	{
		Dictionary<Control, Action> dictionary = new Dictionary<Control, Action>
		{
			{
				MW.checkBox_m_bDisplayInExclusiveUI,
				delegate
				{
					t.m_bDisplayInExclusiveUI = Bool_CheckBox(MW, t.m_bDisplayInExclusiveUI, s);
				}
			},
			{
				MW.checkBox_m_bDisplayInTitleTaskUI,
				delegate
				{
					t.m_bDisplayInTitleTaskUI = Bool_CheckBox(MW, t.m_bDisplayInTitleTaskUI, s);
				}
			},
			{
				MW.checkBox_m_bReadyToNotifyServer,
				delegate
				{
					t.m_bReadyToNotifyServer = Bool_CheckBox(MW, t.m_bReadyToNotifyServer, s);
				}
			},
			{
				MW.checkBox_m_bUsedInTokenShop,
				delegate
				{
					t.m_bUsedInTokenShop = Bool_CheckBox(MW, t.m_bUsedInTokenShop, s);
				}
			},
			{
				MW.checkBox_m_bDeathTrig,
				delegate
				{
					t.m_bDeathTrig = Bool_CheckBox(MW, t.m_bDeathTrig, s);
				}
			},
			{
				MW.checkBox_m_bClearAcquired,
				delegate
				{
					t.m_bClearAcquired = Bool_CheckBox(MW, t.m_bClearAcquired, s);
				}
			},
			{
				MW.checkBox_m_bShowGfxFinished,
				delegate
				{
					t.m_bShowGfxFinished = Bool_CheckBox(MW, t.m_bShowGfxFinished, s);
				}
			},
			{
				MW.checkBox_m_bChangePQRanking,
				delegate
				{
					t.m_bChangePQRanking = Bool_CheckBox(MW, t.m_bChangePQRanking, s);
				}
			},
			{
				MW.checkBox_m_bCompareItemAndInventory,
				delegate
				{
					t.m_bCompareItemAndInventory = Bool_CheckBox(MW, t.m_bCompareItemAndInventory, s);
				}
			},
			{
				MW.numericUpDown_m_ulInventorySlotNum,
				delegate
				{
					t.m_ulInventorySlotNum = Int_NumericUpDown(MW, t.m_ulInventorySlotNum, s);
				}
			},
			{
				MW.checkBox_ShowMethod,
				delegate
				{
					t.m_bShowMethod = Bool_CheckBox(MW, t.m_bShowMethod, s);
				}
			},
			{
				MW.comboBox_GfxType,
				delegate
				{
					t.m_iGfxType = Int_ComboBox(MW, t.m_iGfxType, s);
				}
			},
			{
				MW.checkBox_m_bTowerTask,
				delegate
				{
					t.m_bTowerTask = Bool_CheckBox(MW, t.m_bTowerTask, s);
				}
			},
			{
				MW.checkBox_m_bHomeTask,
				delegate
				{
					t.m_bHomeTask = Bool_CheckBox(MW, t.m_bHomeTask, s);
				}
			},
			{
				MW.checkBox_m_bDeliverInHostHome,
				delegate
				{
					t.m_bDeliverInHostHome = Bool_CheckBox(MW, t.m_bDeliverInHostHome, s);
				}
			},
			{
				MW.checkBox_m_bFinishInHostHome,
				delegate
				{
					t.m_bFinishInHostHome = Bool_CheckBox(MW, t.m_bFinishInHostHome, s);
				}
			},
			{
				MW.checkBox_m_bPQTask,
				delegate
				{
					t.m_bPQTask = Bool_CheckBox(MW, t.m_bPQTask, s);
				}
			},
			{
				MW.checkBox_m_bPQSubTask,
				delegate
				{
					t.m_bPQSubTask = Bool_CheckBox(MW, t.m_bPQSubTask, s);
				}
			},
			{
				MW.checkBox_m_bClearContrib,
				delegate
				{
					t.m_bClearContrib = Bool_CheckBox(MW, t.m_bClearContrib, s);
				}
			},
			{
				MW.checkBox_m_bAccountTaskLimit,
				delegate
				{
					t.m_bAccountTaskLimit = Bool_CheckBox(MW, t.m_bAccountTaskLimit, s);
				}
			},
			{
				MW.checkBox_m_bRoleTaskLimit,
				delegate
				{
					t.m_bRoleTaskLimit = Bool_CheckBox(MW, t.m_bRoleTaskLimit, s);
				}
			},
			{
				MW.numericUpDown_m_ulAccountTaskLimitCnt,
				delegate
				{
					t.m_ulAccountTaskLimitCnt = Int_NumericUpDown(MW, t.m_ulAccountTaskLimitCnt, s);
				}
			},
			{
				MW.checkBox_m_bLeaveFactionFail,
				delegate
				{
					t.m_bLeaveFactionFail = Bool_CheckBox(MW, t.m_bLeaveFactionFail, s);
				}
			},
			{
				MW.checkBox_m_bNotIncCntWhenFailed,
				delegate
				{
					t.m_bNotIncCntWhenFailed = Bool_CheckBox(MW, t.m_bNotIncCntWhenFailed, s);
				}
			},
			{
				MW.checkBox_m_bNotClearItemWhenFailed,
				delegate
				{
					t.m_bNotClearItemWhenFailed = Bool_CheckBox(MW, t.m_bNotClearItemWhenFailed, s);
				}
			},
			{
				MW.numericUpDown_m_ulSuitableLevel,
				delegate
				{
					t.m_ulSuitableLevel = Int_NumericUpDown(MW, t.m_ulSuitableLevel, s);
				}
			},
			{
				MW.numericUpDown_m_iPremNeedRecordTasksNum,
				delegate
				{
					t.m_iPremNeedRecordTasksNum = Int_NumericUpDown(MW, t.m_iPremNeedRecordTasksNum, s);
				}
			},
			{
				MW.checkBox_m_bShowByNeedRecordTasksNum,
				delegate
				{
					t.m_bShowByNeedRecordTasksNum = Bool_CheckBox(MW, t.m_bShowByNeedRecordTasksNum, s);
				}
			},
			{
				MW.textBox_m_iPremiseFactionContrib,
				delegate
				{
					t.m_iPremiseFactionContrib = Int_TextBox(MW, t.m_iPremiseFactionContrib, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByFactionContrib,
				delegate
				{
					t.m_bShowByFactionContrib = Bool_CheckBox(MW, t.m_bShowByFactionContrib, s);
				}
			},
			{
				MW.textBox_m_ucPremiseTransformedForm,
				delegate
				{
					t.m_ucPremiseTransformedForm = Byte_TextBox(MW, t.m_ucPremiseTransformedForm, s);
				}
			},
			{
				MW.textBox_m_cEffectiveGameServer,
				delegate
				{
					t.m_cEffectiveGameServer = Byte_TextBox(MW, t.m_cEffectiveGameServer, s);
				}
			},
			{
				MW.textBox_m_cPremInventorySizeMax,
				delegate
				{
					t.m_cPremInventorySizeMax = Byte_TextBox(MW, t.m_cPremInventorySizeMax, s);
				}
			},
			{
				MW.textBox_m_cPremInventorySizeMin,
				delegate
				{
					t.m_cPremInventorySizeMin = Byte_TextBox(MW, t.m_cPremInventorySizeMin, s);
				}
			},
			{
				MW.textBox_m_cPremStorageSizeMax,
				delegate
				{
					t.m_cPremStorageSizeMax = Byte_TextBox(MW, t.m_cPremStorageSizeMax, s);
				}
			},
			{
				MW.textBox_m_cPremStorageSizeMin,
				delegate
				{
					t.m_cPremStorageSizeMin = Byte_TextBox(MW, t.m_cPremStorageSizeMin, s);
				}
			},
			{
				MW.textBox_m_iSlotMachineType,
				delegate
				{
					t.m_iSlotMachineType = Byte_TextBox(MW, t.m_iSlotMachineType, s);
				}
			},
			{
				MW.checkBox_m_bShowByTransformed,
				delegate
				{
					t.m_bShowByTransformed = Bool_CheckBox(MW, t.m_bShowByTransformed, s);
				}
			},
			{
				MW.numericUpDown_m_ulPremise_Lev_Min,
				delegate
				{
					t.m_ulPremise_Lev_Min = Int_NumericUpDown(MW, t.m_ulPremise_Lev_Min, s);
				}
			},
			{
				MW.numericUpDown_m_ulPremise_Lev_Max,
				delegate
				{
					t.m_ulPremise_Lev_Max = Int_NumericUpDown(MW, t.m_ulPremise_Lev_Max, s);
				}
			},
			{
				MW.checkBox_m_bPremCheckMaxHistoryLevel,
				delegate
				{
					t.m_bPremCheckMaxHistoryLevel = Convert.ToInt32(Bool_CheckBox(MW, Convert.ToBoolean(t.m_bPremCheckMaxHistoryLevel), s));
				}
			},
			{
				MW.checkBox_m_bShowByLev,
				delegate
				{
					t.m_bShowByLev = Bool_CheckBox(MW, t.m_bShowByLev, s);
				}
			},
			{
				MW.checkBox_m_bPremCheckReincarnation,
				delegate
				{
					t.m_bPremCheckReincarnation = Bool_CheckBox(MW, t.m_bPremCheckReincarnation, s);
				}
			},
			{
				MW.numericUpDown_m_ulPremReincarnationMin,
				delegate
				{
					t.m_ulPremReincarnationMin = Int_NumericUpDown(MW, t.m_ulPremReincarnationMin, s);
				}
			},
			{
				MW.numericUpDown_m_ulPremReincarnationMax,
				delegate
				{
					t.m_ulPremReincarnationMax = Int_NumericUpDown(MW, t.m_ulPremReincarnationMax, s);
				}
			},
			{
				MW.checkBox_m_bShowByReincarnation,
				delegate
				{
					t.m_bShowByReincarnation = Bool_CheckBox(MW, t.m_bShowByReincarnation, s);
				}
			},
			{
				MW.checkBox_m_bPremCheckRealmLevel,
				delegate
				{
					t.m_bPremCheckRealmLevel = Bool_CheckBox(MW, t.m_bPremCheckRealmLevel, s);
				}
			},
			{
				MW.numericUpDown_m_ulPremRealmLevelMin,
				delegate
				{
					t.m_ulPremRealmLevelMin = Int_NumericUpDown(MW, t.m_ulPremRealmLevelMin, s);
					MW.ShowRealmLevelName(control, t.m_ulPremRealmLevelMin);
				}
			},
			{
				MW.numericUpDown_m_ulPremRealmLevelMax,
				delegate
				{
					t.m_ulPremRealmLevelMax = Int_NumericUpDown(MW, t.m_ulPremRealmLevelMax, s);
					MW.ShowRealmLevelName(control, t.m_ulPremRealmLevelMax);
				}
			},
			{
				MW.checkBox_m_bPremCheckRealmExpFull,
				delegate
				{
					t.m_bPremCheckRealmExpFull = Bool_CheckBox(MW, t.m_bPremCheckRealmExpFull, s);
				}
			},
			{
				MW.checkBox_m_bShowByRealmLevel,
				delegate
				{
					t.m_bShowByRealmLevel = Bool_CheckBox(MW, t.m_bShowByRealmLevel, s);
				}
			},
			{
				MW.checkBox_RecordDeliverTime,
				delegate
				{
					t.m_bRecordDeliverTime = Bool_CheckBox(MW, t.m_bRecordDeliverTime, s);
				}
			},
			{
				MW.checkBox_m_bAllowBatchAward,
				delegate
				{
					t.m_bAllowBatchAward = Bool_CheckBox(MW, t.m_bAllowBatchAward, s);
				}
			},
			{
				MW.checkBox_m_bCheckExp,
				delegate
				{
					t.m_bCheckExp = Bool_CheckBox(MW, t.m_bCheckExp, s);
				}
			},
			{
				MW.checkBox_m_bCheckInventorySize,
				delegate
				{
					t.m_bCheckInventorySize = Bool_CheckBox(MW, t.m_bCheckInventorySize, s);
				}
			},
			{
				MW.checkBox_m_bCheckStorageSize,
				delegate
				{
					t.m_bCheckStorageSize = Bool_CheckBox(MW, t.m_bCheckStorageSize, s);
				}
			},
			{
				MW.checkBox_m_bMethodItemsRandOne,
				delegate
				{
					t.m_bMethodItemsRandOne = Bool_CheckBox(MW, t.m_bMethodItemsRandOne, s);
				}
			},
			{
				MW.checkBox_m_bCheckYuMoLevel,
				delegate
				{
					t.m_bCheckYuMoLevel = Bool_CheckBox(MW, t.m_bCheckYuMoLevel, s);
				}
			},
			{
				MW.checkBox_m_bPremCheckPanguLevel,
				delegate
				{
					t.m_bPremCheckPanguLevel = Bool_CheckBox(MW, t.m_bPremCheckPanguLevel, s);
				}
			},
			{
				MW.checkBox_m_bRecordReset,
				delegate
				{
					t.m_bRecordReset = Bool_CheckBox(MW, t.m_bRecordReset, s);
				}
			},
			{
				MW.checkBox_m_bShowAchievementSeriesId,
				delegate
				{
					t.m_bShowAchievementSeriesId = Bool_CheckBox(MW, t.m_bShowAchievementSeriesId, s);
				}
			},
			{
				MW.checkBox_m_bShowByRealmExpNotFull,
				delegate
				{
					t.m_bShowByRealmExpNotFull = Bool_CheckBox(MW, t.m_bShowByRealmExpNotFull, s);
				}
			},
			{
				MW.checkBox_m_bShowByTradeTime,
				delegate
				{
					t.m_bShowByTradeTime = Bool_CheckBox(MW, t.m_bShowByTradeTime, s);
				}
			},
			{
				MW.checkBox_m_bShowDailyActivityPremise,
				delegate
				{
					t.m_bShowDailyActivityPremise = Bool_CheckBox(MW, t.m_bShowDailyActivityPremise, s);
				}
			},
			{
				MW.checkBox_m_bShowPanguEquipPremise,
				delegate
				{
					t.m_bShowPanguEquipPremise = Bool_CheckBox(MW, t.m_bShowPanguEquipPremise, s);
				}
			},
			{
				MW.checkBox_m_bShowPropertyPremis,
				delegate
				{
					t.m_bShowPropertyPremis = Bool_CheckBox(MW, t.m_bShowPropertyPremis, s);
				}
			},
			{
				MW.checkBox_m_bVaguePromptingMode,
				delegate
				{
					t.m_bVaguePromptingMode = Bool_CheckBox(MW, t.m_bVaguePromptingMode, s);
				}
			},
			{
				MW.checkBox_m_bShowPackSizePremise,
				delegate
				{
					t.m_bShowPackSizePremise = Bool_CheckBox(MW, t.m_bShowPackSizePremise, s);
				}
			},
			{
				MW.checkBox_m_bShowExploreIcon,
				delegate
				{
					t.m_bShowExploreIcon = Bool_CheckBox(MW, t.m_bShowExploreIcon, s);
				}
			},
			{
				MW.checkBox_m_bShowByExpNotFull,
				delegate
				{
					t.m_bShowByExpNotFull = Bool_CheckBox(MW, t.m_bShowByExpNotFull, s);
				}
			},
			{
				MW.checkBox_m_bDoNotShowGfx,
				delegate
				{
					t.m_bDoNotShowGfx = Bool_CheckBox(MW, t.m_bDoNotShowGfx, s);
				}
			},
			{
				MW.checkBox_m_bCheckTradeTime,
				delegate
				{
					t.m_bCheckTradeTime = Bool_CheckBox(MW, t.m_bCheckTradeTime, s);
				}
			},
			{
				MW.checkBox_m_bCheckPanguEquip,
				delegate
				{
					t.m_bCheckPanguEquip = Bool_CheckBox(MW, t.m_bCheckPanguEquip, s);
				}
			},
			{
				MW.checkBox_m_bCheckRealmExp,
				delegate
				{
					t.m_bCheckRealmExp = Bool_CheckBox(MW, t.m_bCheckRealmExp, s);
				}
			},
			{
				MW.checkBox_m_bCheckLieMoLevel,
				delegate
				{
					t.m_bCheckLieMoLevel = Bool_CheckBox(MW, t.m_bCheckLieMoLevel, s);
				}
			},
			{
				MW.checkBox_m_bFailIconStateID,
				delegate
				{
					t.m_bFailIconStateID = Bool_CheckBox(MW, t.m_bFailIconStateID, s);
				}
			},
			{
				MW.checkBox_CanAwardOnCarrier,
				delegate
				{
					t.m_bCanAwardOnCarrier = Bool_CheckBox(MW, t.m_bCanAwardOnCarrier, s);
				}
			},
			{
				MW.checkBox_CheckFactionMem,
				delegate
				{
					t.m_bCheckFactionMember = Bool_CheckBox(MW, t.m_bCheckFactionMember, s);
				}
			},
			{
				MW.textBox_FactionMem,
				delegate
				{
					t.m_iFactionMember = Int_TextBox(MW, t.m_iFactionMember, s, 2);
				}
			},
			{
				MW.checkBox_SpecailLogicTask,
				delegate
				{
					t.m_bSpecialLogic = Bool_CheckBox(MW, t.m_bSpecialLogic, s);
				}
			},
			{
				MW.checkBox_DiscardedTask,
				delegate
				{
					t.m_bDiscardedTask = Bool_CheckBox(MW, t.m_bDiscardedTask, s);
				}
			},
			{
				MW.checkBox_NoCheckTitleGot,
				delegate
				{
					t.m_bNoCheckTitleGot = Bool_CheckBox(MW, t.m_bNoCheckTitleGot, s);
				}
			},
			{
				MW.numericUpDown_CrossServer,
				delegate
				{
					t.m_ulCrossServerId = Int_NumericUpDown(MW, t.m_ulCrossServerId, s);
				}
			},
			{
				MW.checkBox_CrossServer,
				delegate
				{
					t.m_bCrossServer = Bool_CheckBox(MW, t.m_bCrossServer, s);
				}
			},
			{
				MW.textBox_IconStateIDForAwardVar,
				delegate
				{
					t.m_ulIconStateIDForAwardVar = Int_TextBox(MW, t.m_ulIconStateIDForAwardVar, s);
				}
			},
			{
				MW.textBox_GlobalKeyForAwardVar,
				delegate
				{
					t.m_lGlobalKeyForAwardVar = Int_TextBox(MW, t.m_lGlobalKeyForAwardVar, s);
				}
			},
			{
				MW.textBox_PersonKeyForAwardVar,
				delegate
				{
					t.m_lPersonKeyForAwardVar = Int_TextBox(MW, t.m_lPersonKeyForAwardVar, s);
				}
			},
			{
				MW.textBox_HistoryKeyForAwardVar,
				delegate
				{
					t.m_lHistoryKeyForAwardVar = Int_TextBox(MW, t.m_lHistoryKeyForAwardVar, s);
				}
			},
			{
				MW.checkBox_RecordFinishCount,
				delegate
				{
					t.m_bRecordFnshCnt = Bool_CheckBox(MW, t.m_bRecordFnshCnt, s);
				}
			},
			{
				MW.checkBox_TeamHaveRecaller,
				delegate
				{
					t.m_bTeamHaveRecaller = Bool_CheckBox(MW, t.m_bTeamHaveRecaller, s);
				}
			},
			{
				MW.checkBox_BindedRecaller,
				delegate
				{
					t.m_bBindedRecaller = Bool_CheckBox(MW, t.m_bBindedRecaller, s);
				}
			},
			{
				MW.checkBox_HistoryVarTask,
				delegate
				{
					t.m_bHistoryVarTask = Bool_CheckBox(MW, t.m_bHistoryVarTask, s);
				}
			}
		};
		if (dictionary.TryGetValue(control, out var value))
		{
			value();
			return true;
		}
		return false;
	}

	private static bool logic_ChangeTaskParameters_05_2(MainEditor MW, ATaskTempl t, Control control, object s)
	{
		Dictionary<Control, Action> dictionary = new Dictionary<Control, Action>
		{
			{
				MW.textBox_camera_rotate_axis,
				delegate
				{
					t.camera_rotate_axis = Int_TextBox(MW, t.camera_rotate_axis, s);
				}
			},
			{
				MW.textBox_camera_rotate_angle,
				delegate
				{
					t.camera_rotate_angle = Float_TextBox(MW, t.camera_rotate_angle, s);
				}
			},
			{
				MW.textBox_camera_take_seconds,
				delegate
				{
					t.camera_take_seconds = Float_TextBox(MW, t.camera_take_seconds, s);
				}
			},
			{
				MW.textBox_camera_start_pos_x,
				delegate
				{
					t.camera_pos_x = Float_TextBox(MW, t.camera_pos_x, s);
				}
			},
			{
				MW.textBox_camera_start_pos_y,
				delegate
				{
					t.camera_pos_y = Float_TextBox(MW, t.camera_pos_y, s);
				}
			},
			{
				MW.textBox_camera_start_pos_z,
				delegate
				{
					t.camera_pos_z = Float_TextBox(MW, t.camera_pos_z, s);
				}
			},
			{
				MW.textBox_camera_start_quat_x,
				delegate
				{
					t.camera_quat_x = Float_TextBox(MW, t.camera_quat_x, s);
				}
			},
			{
				MW.textBox_camera_start_quat_y,
				delegate
				{
					t.camera_quat_y = Float_TextBox(MW, t.camera_quat_y, s);
				}
			},
			{
				MW.textBox_camera_start_quat_z,
				delegate
				{
					t.camera_quat_z = Float_TextBox(MW, t.camera_quat_z, s);
				}
			},
			{
				MW.textBox_camera_start_quat_w,
				delegate
				{
					t.camera_quat_a = Float_TextBox(MW, t.camera_quat_a, s);
				}
			},
			{
				MW.textBox_camera_target_pos_x,
				delegate
				{
					t.camera_target_pos_x = Float_TextBox(MW, t.camera_target_pos_x, s);
				}
			},
			{
				MW.textBox_camera_target_pos_y,
				delegate
				{
					t.camera_target_pos_y = Float_TextBox(MW, t.camera_target_pos_y, s);
				}
			},
			{
				MW.textBox_camera_target_pos_z,
				delegate
				{
					t.camera_target_pos_z = Float_TextBox(MW, t.camera_target_pos_z, s);
				}
			},
			{
				MW.textBox_camera_target_quat_x,
				delegate
				{
					t.camera_target_quat_x = Float_TextBox(MW, t.camera_target_quat_x, s);
				}
			},
			{
				MW.textBox_camera_target_quat_y,
				delegate
				{
					t.camera_target_quat_y = Float_TextBox(MW, t.camera_target_quat_y, s);
				}
			},
			{
				MW.textBox_camera_target_quat_z,
				delegate
				{
					t.camera_target_quat_z = Float_TextBox(MW, t.camera_target_quat_z, s);
				}
			},
			{
				MW.textBox_camera_target_quat_w,
				delegate
				{
					t.camera_target_quat_a = Float_TextBox(MW, t.camera_target_quat_a, s);
				}
			},
			{
				MW.checkBox_FailNeedComp,
				delegate
				{
					t.m_bPropNeedComp = Bool_CheckBox(MW, t.m_bPropNeedComp, s);
				}
			},
			{
				MW.comboBox_FailExp1AndOrExp2,
				delegate
				{
					t.m_nPropExp1AndOrExp2 = Int_ComboBox(MW, t.m_nPropExp1AndOrExp2, s);
				}
			},
			{
				MW.checkBox_FailPersonNeedComp,
				delegate
				{
					t.m_bPropNeedComp_personal = Bool_CheckBox(MW, t.m_bPropNeedComp_personal, s);
				}
			},
			{
				MW.comboBox_FailPersonExp1AndOrExp2,
				delegate
				{
					t.m_nPropExp1AndOrExp2_personal = Int_ComboBox(MW, t.m_nPropExp1AndOrExp2_personal, s);
				}
			},
			{
				MW.checkBox_m_bFinNeedComp,
				delegate
				{
					t.m_bFinNeedComp = Bool_CheckBox(MW, t.m_bFinNeedComp, s);
				}
			},
			{
				MW.comboBox_m_nFinExp1AndOrExp2,
				delegate
				{
					t.m_nFinExp1AndOrExp2 = Int_ComboBox(MW, t.m_nFinExp1AndOrExp2, s);
				}
			},
			{
				MW.checkBox_FinNeedCompPerson,
				delegate
				{
					t.m_bFinPersonNeedComp = Bool_CheckBox(MW, t.m_bFinPersonNeedComp, s);
				}
			},
			{
				MW.comboBox_FinPersonExp1AndOrExp2,
				delegate
				{
					t.m_nFinPersonExp1AndOrExp2 = Int_ComboBox(MW, t.m_nFinPersonExp1AndOrExp2, s);
				}
			},
			{
				MW.checkBox_FinNeedCompHistory,
				delegate
				{
					t.m_bFinHistoryNeedComp = Bool_CheckBox(MW, t.m_bFinHistoryNeedComp, s);
				}
			},
			{
				MW.comboBox_FinHistoryExp1AndOrExp2,
				delegate
				{
					t.m_nFinHistoryExp1AndOrExp2 = Int_ComboBox(MW, t.m_nFinHistoryExp1AndOrExp2, s);
				}
			},
			{
				MW.textBox_m_ucTransformedForm,
				delegate
				{
					t.m_ucTransformedForm = Byte_TextBox(MW, t.m_ucTransformedForm, s);
				}
			},
			{
				MW.textBox_TransformedDescID,
				delegate
				{
					t.TransformedDescID = Int_TextBox(MW, t.TransformedDescID, s);
				}
			},
			{
				MW.textBox_m_HintConfigId,
				delegate
				{
					t.m_HintConfigId = Int_TextBox(MW, t.m_HintConfigId, s);
				}
			},
			{
				MW.textBox_m_iAchievementSeriesId,
				delegate
				{
					t.m_iAchievementSeriesId = Int_TextBox(MW, t.m_iAchievementSeriesId, s);
				}
			},
			{
				MW.comboBox_m_iPremHomeResourceLevelType,
				delegate
				{
					t.m_iPremHomeResourceLevelType = Int_ComboBox(MW, t.m_iPremHomeResourceLevelType, s);
				}
			},
			{
				MW.textBox_m_uSpecialMethodNpcServicesLeastLeastCount,
				delegate
				{
					t.m_uSpecialMethodNpcServicesLeastLeastCount = (uint)UInt_TextBox(MW, (int)t.m_uSpecialMethodNpcServicesLeastLeastCount, s);
				}
			},
			{
				MW.textBox_m_uSpecialMethodParm1,
				delegate
				{
					t.m_uSpecialMethodParm1 = (uint)UInt_TextBox(MW, (int)t.m_uSpecialMethodParm1, s);
				}
			},
			{
				MW.textBox_m_uSpecialMethodParm2,
				delegate
				{
					t.m_uSpecialMethodParm2 = (uint)UInt_TextBox(MW, (int)t.m_uSpecialMethodParm2, s);
				}
			},
			{
				MW.textBox_m_uSpecialMethodParm3,
				delegate
				{
					t.m_uSpecialMethodParm3 = (uint)UInt_TextBox(MW, (int)t.m_uSpecialMethodParm3, s);
				}
			},
			{
				MW.textBox_m_uSpecialMethodTargetTaskLeastCount,
				delegate
				{
					t.m_uSpecialMethodTargetTaskLeastCount = (uint)UInt_TextBox(MW, (int)t.m_uSpecialMethodTargetTaskLeastCount, s);
				}
			},
			{
				MW.textBox_m_uSpecialMethodType,
				delegate
				{
					t.m_uSpecialMethodType = (uint)UInt_TextBox(MW, (int)t.m_uSpecialMethodType, s);
				}
			},
			{
				MW.textBox_m_ulDailyActivityValue,
				delegate
				{
					t.m_ulDailyActivityValue = (uint)UInt_TextBox(MW, (int)t.m_ulDailyActivityValue, s);
				}
			},
			{
				MW.textBox_m_ulGivenDongluCmnCount,
				delegate
				{
					t.m_ulGivenDongluCmnCount = (uint)UInt_TextBox(MW, (int)t.m_ulGivenDongluCmnCount, s);
				}
			},
			{
				MW.textBox_m_ulGivenRelicCount,
				delegate
				{
					t.m_ulGivenRelicCount = (uint)UInt_TextBox(MW, (int)t.m_ulGivenRelicCount, s);
				}
			},
			{
				MW.textBox_m_ulMonsterShapeID,
				delegate
				{
					t.m_ulMonsterShapeID = (uint)UInt_TextBox(MW, (int)t.m_ulMonsterShapeID, s);
				}
			},
			{
				MW.textBox_m_ulPremPanguLevelMax,
				delegate
				{
					t.m_ulPremPanguLevelMax = (uint)UInt_TextBox(MW, (int)t.m_ulPremPanguLevelMax, s);
				}
			},
			{
				MW.textBox_m_ulPremPanguLevelMin,
				delegate
				{
					t.m_ulPremPanguLevelMin = (uint)UInt_TextBox(MW, (int)t.m_ulPremPanguLevelMin, s);
				}
			},
			{
				MW.textBox_m_ulPremPanguLevelYear,
				delegate
				{
					t.m_ulPremPanguLevelYear = (uint)UInt_TextBox(MW, (int)t.m_ulPremPanguLevelYear, s);
				}
			},
			{
				MW.textBox_m_ulTransmitPointID,
				delegate
				{
					t.m_ulTransmitPointID = (uint)UInt_TextBox(MW, (int)t.m_ulTransmitPointID, s);
				}
			},
			{
				MW.textBox_m_iPanguEquipLevel,
				delegate
				{
					t.m_iPanguEquipLevel = Int_TextBox(MW, t.m_iPanguEquipLevel, s);
				}
			},
			{
				MW.textBox_m_iPanguEquipQuality,
				delegate
				{
					t.m_iPanguEquipQuality = Int_TextBox(MW, t.m_iPanguEquipQuality, s);
				}
			},
			{
				MW.textBox_m_iPanguEquipSlot,
				delegate
				{
					t.m_iPanguEquipSlot = Int_TextBox(MW, t.m_iPanguEquipSlot, s);
				}
			},
			{
				MW.textBox_m_iPanguEquipYear,
				delegate
				{
					t.m_iPanguEquipYear = Int_TextBox(MW, t.m_iPanguEquipYear, s);
				}
			},
			{
				MW.textBox_m_iPremYuMoLevelMin,
				delegate
				{
					t.m_iPremYuMoLevelMin = Int_TextBox(MW, t.m_iPremYuMoLevelMin, s);
				}
			},
			{
				MW.textBox_m_iPremYuMoLevelMax,
				delegate
				{
					t.m_iPremYuMoLevelMax = Int_TextBox(MW, t.m_iPremYuMoLevelMax, s);
				}
			},
			{
				MW.numericUpDown_m_ulReachLevel,
				delegate
				{
					t.m_ulReachLevel = Int_NumericUpDown(MW, t.m_ulReachLevel, s);
				}
			},
			{
				MW.numericUpDown_m_ulReachReincarnationCount,
				delegate
				{
					t.m_ulReachReincarnationCount = Int_NumericUpDown(MW, t.m_ulReachReincarnationCount, s);
				}
			},
			{
				MW.numericUpDown_m_ulReachRealmLevel,
				delegate
				{
					t.m_ulReachRealmLevel = Int_NumericUpDown(MW, t.m_ulReachRealmLevel, s);
					MW.ShowRealmLevelName(control, t.m_ulReachRealmLevel);
				}
			},
			{
				MW.comboBox_m_uiEmotion,
				delegate
				{
					t.m_uiEmotion = Extensions.GetDictionaryElementKeyByIndex(GlobalProgramData.emotionslist, MW.comboBox_m_uiEmotion.SelectedIndex);
					MW.TriggerDebug(control);
				}
			},
			{
				MW.textBox_GrowthTarget,
				delegate
				{
					t.m_ulGrowthTarget = UInt_TextBox(MW, t.m_ulGrowthTarget, s);
				}
			},
			{
				MW.textBox_m_ulTMIconStateID,
				delegate
				{
					t.m_ulTMIconStateID = Int_TextBox(MW, t.m_ulTMIconStateID, s);
				}
			},
			{
				MW.textBox_TMIconStateDescID,
				delegate
				{
					t.TMIconStateDescID = Int_TextBox(MW, t.TMIconStateDescID, s);
				}
			},
			{
				MW.comboBox_m_ulTMHomeLevelType,
				delegate
				{
					t.m_ulTMHomeLevelType = Int_ComboBox(MW, t.m_ulTMHomeLevelType, s);
				}
			},
			{
				MW.numericUpDown_m_ulTMReachHomeLevel,
				delegate
				{
					t.m_ulTMReachHomeLevel = Int_NumericUpDown(MW, t.m_ulTMReachHomeLevel, s);
				}
			},
			{
				MW.textBox_TMBindCarrierId,
				delegate
				{
					t.m_ulBindOnCarrierId = Int_TextBox(MW, t.m_ulBindOnCarrierId, s);
				}
			},
			{
				MW.textBox_m_ulTMReachHomeFlourish,
				delegate
				{
					t.m_ulTMReachHomeFlourish = Int_TextBox(MW, t.m_ulTMReachHomeFlourish, s, 2);
				}
			},
			{
				MW.textBox_TMReachArenaTime,
				delegate
				{
					t.m_ulTMReachArenaCount = Int_TextBox(MW, t.m_ulTMReachArenaCount, s, 2);
				}
			},
			{
				MW.textBox_ReachArenaWinCount,
				delegate
				{
					t.m_ulTMReachArenaWinCount = Int_TextBox(MW, t.m_ulTMReachArenaWinCount, s, 2);
				}
			},
			{
				MW.comboBox_TMTinyGameType,
				delegate
				{
					t.m_iTinyGameType = Byte_ComboBox(MW, t.m_iTinyGameType, s);
				}
			},
			{
				MW.checkBox_DeliverByUI,
				delegate
				{
					t.m_bDeliverByUI = Bool_CheckBox(MW, t.m_bDeliverByUI, s);
				}
			},
			{
				MW.checkBox_WarTaskAward,
				delegate
				{
					t.m_bWarTaskAward = Bool_CheckBox(MW, t.m_bWarTaskAward, s);
				}
			},
			{
				MW.checkBox_HideOtherPlayer,
				delegate
				{
					t.m_bHideOtherPlayer = Bool_CheckBox(MW, t.m_bHideOtherPlayer, s);
				}
			},
			{
				MW.textBox_HideOtherPlayerTime,
				delegate
				{
					t.m_iHideOtherPlayerTime = Int_TextBox(MW, t.m_iHideOtherPlayerTime, s, 1);
				}
			},
			{
				MW.checkBox_PropMonsterSummoned_m_bRandChoose,
				delegate
				{
					t.PropMonsterSummoned.m_bRandChoose = Bool_CheckBox(MW, t.PropMonsterSummoned.m_bRandChoose, s);
				}
			},
			{
				MW.textBox_PropMonsterSummoned_m_ulSummonRadius,
				delegate
				{
					t.PropMonsterSummoned.m_ulSummonRadius = Int_TextBox(MW, t.PropMonsterSummoned.m_ulSummonRadius, s, 2);
				}
			},
			{
				MW.checkBox_PropMonsterSummoned_m_bDeathDisappear,
				delegate
				{
					t.PropMonsterSummoned.m_bDeathDisappear = Bool_CheckBox(MW, t.PropMonsterSummoned.m_bDeathDisappear, s);
				}
			}
		};
		if (dictionary.TryGetValue(control, out var value))
		{
			value();
			return true;
		}
		return false;
	}

	private static bool logic_ChangeTaskParameters_05_3(MainEditor MW, ATaskTempl t, Control control, object s)
	{
		if (control == MW.comboBox_m_ulAwardType_S_m_ulAwardType_F)
		{
			if (MW.radioButton_AwardSuccess.Checked)
			{
				t.m_ulAwardType_S = Int_ComboBox(MW, t.m_ulAwardType_S, s);
			}
			else
			{
				t.m_ulAwardType_F = Int_ComboBox(MW, t.m_ulAwardType_F, s);
			}
			MW.CalculationExpAndSPDependingOnLvlAndNum(null, null);
			MW.ShowHide();
			return true;
		}
		return ProcessExtendedPremiseSettings(MW, t, control, s);
	}

	private static bool ProcessExtendedPremiseSettings(MainEditor MW, ATaskTempl t, Control control, object s)
	{
		Dictionary<Control, Action> dictionary = new Dictionary<Control, Action>
		{
			{
				MW.checkBox_m_bShowByItems,
				delegate
				{
					t.m_bShowByItems = Bool_CheckBox(MW, t.m_bShowByItems, s);
				}
			},
			{
				MW.checkBox_m_bPremItemsAnyOne,
				delegate
				{
					t.m_bPremItemsAnyOne = Bool_CheckBox(MW, t.m_bPremItemsAnyOne, s);
				}
			},
			{
				MW.checkBox_NotOpenWithItem,
				delegate
				{
					t.m_bNotOpenWithItem = Bool_CheckBox(MW, t.m_bNotOpenWithItem, s);
				}
			},
			{
				MW.textBox_m_ulGivenCmnCount,
				delegate
				{
					t.m_ulGivenCmnCount = Int_TextBox(MW, t.m_ulGivenCmnCount, s);
				}
			},
			{
				MW.textBox_m_ulGivenTskCount,
				delegate
				{
					t.m_ulGivenTskCount = Int_TextBox(MW, t.m_ulGivenTskCount, s);
				}
			},
			{
				MW.textBox_m_ulPremise_Deposit,
				delegate
				{
					t.m_ulPremise_Deposit = Int_TextBox(MW, t.m_ulPremise_Deposit, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByDeposit,
				delegate
				{
					t.m_bShowByDeposit = Bool_CheckBox(MW, t.m_bShowByDeposit, s);
				}
			},
			{
				MW.textBox_m_lPremise_Reputation,
				delegate
				{
					t.m_lPremise_Reputation = Int_TextBox(MW, t.m_lPremise_Reputation, s, 2);
				}
			},
			{
				MW.textBox_m_lPremise_RepuMax,
				delegate
				{
					t.m_lPremise_RepuMax = Int_TextBox(MW, t.m_lPremise_RepuMax, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByRepu,
				delegate
				{
					t.m_bShowByRepu = Bool_CheckBox(MW, t.m_bShowByRepu, s);
				}
			},
			{
				MW.checkBox_m_bShowByPreTask,
				delegate
				{
					t.m_bShowByPreTask = Bool_CheckBox(MW, t.m_bShowByPreTask, s);
				}
			},
			{
				MW.numericUpDown_m_ulPremise_Task_Least_Num,
				delegate
				{
					t.m_ulPremise_Task_Least_Num = Int_NumericUpDown(MW, t.m_ulPremise_Task_Least_Num, s);
				}
			},
			{
				MW.comboBox_m_ulPremise_Period,
				delegate
				{
					if (MW.comboBox_m_ulPremise_Period.SelectedIndex < 9)
					{
						t.m_ulPremise_Period = MW.comboBox_m_ulPremise_Period.SelectedIndex;
					}
					else
					{
						switch (MW.comboBox_m_ulPremise_Period.SelectedIndex)
						{
						case 9:
							t.m_ulPremise_Period = 20;
							break;
						case 10:
							t.m_ulPremise_Period = 30;
							break;
						case 11:
							t.m_ulPremise_Period = 21;
							break;
						case 12:
							t.m_ulPremise_Period = 31;
							break;
						case 13:
							t.m_ulPremise_Period = 22;
							break;
						case 14:
							t.m_ulPremise_Period = 32;
							break;
						case 15:
							t.m_ulPremise_Period = 40;
							break;
						case 16:
							t.m_ulPremise_Period = 41;
							break;
						}
					}
					MW.TriggerDebug(control);
				}
			},
			{
				MW.checkBox_m_bShowByPeriod,
				delegate
				{
					t.m_bShowByPeriod = Bool_CheckBox(MW, t.m_bShowByPeriod, s);
				}
			},
			{
				MW.checkBox_m_ulPremise_Faction,
				delegate
				{
					t.m_ulPremise_Faction = Convert.ToInt32(Bool_CheckBox(MW, Convert.ToBoolean(t.m_ulPremise_Faction), s));
				}
			},
			{
				MW.comboBox_m_iPremise_FactionRole,
				delegate
				{
					t.m_iPremise_FactionRole = 6 - Int_ComboBox(MW, 6 - t.m_iPremise_FactionRole, s);
				}
			},
			{
				MW.checkBox_m_bShowByFaction,
				delegate
				{
					t.m_bShowByFaction = Bool_CheckBox(MW, t.m_bShowByFaction, s);
				}
			},
			{
				MW.comboBox_m_ulGender,
				delegate
				{
					t.m_ulGender = Int_ComboBox(MW, t.m_ulGender, s);
				}
			},
			{
				MW.checkBox_m_bShowByGender,
				delegate
				{
					t.m_bShowByGender = Bool_CheckBox(MW, t.m_bShowByGender, s);
				}
			},
			{
				MW.checkBox_m_bShowByOccup,
				delegate
				{
					t.m_bShowByOccup = Bool_CheckBox(MW, t.m_bShowByOccup, s);
				}
			},
			{
				MW.checkBox_m_bPremise_Spouse,
				delegate
				{
					t.m_bPremise_Spouse = Bool_CheckBox(MW, t.m_bPremise_Spouse, s);
				}
			},
			{
				MW.checkBox_m_bShowBySpouse,
				delegate
				{
					t.m_bShowBySpouse = Bool_CheckBox(MW, t.m_bShowBySpouse, s);
				}
			},
			{
				MW.checkBox_m_bPremiseWeddingOwner,
				delegate
				{
					t.m_bPremiseWeddingOwner = Bool_CheckBox(MW, t.m_bPremiseWeddingOwner, s);
				}
			},
			{
				MW.checkBox_m_bShowByWeddingOwner,
				delegate
				{
					t.m_bShowByWeddingOwner = Bool_CheckBox(MW, t.m_bShowByWeddingOwner, s);
				}
			},
			{
				MW.checkBox_m_bShowByRMB,
				delegate
				{
					t.m_bShowByRMB = Bool_CheckBox(MW, t.m_bShowByRMB, s);
				}
			},
			{
				MW.textBox_m_ulPremRMBMin,
				delegate
				{
					t.m_ulPremRMBMin = Int_TextBox(MW, t.m_ulPremRMBMin, s, 3);
				}
			},
			{
				MW.textBox_m_ulPremRMBMax,
				delegate
				{
					t.m_ulPremRMBMax = Int_TextBox(MW, t.m_ulPremRMBMax, s, 3);
				}
			},
			{
				MW.checkBox_m_bCharTime,
				delegate
				{
					t.m_bCharTime = Bool_CheckBox(MW, t.m_bCharTime, s);
				}
			},
			{
				MW.checkBox_m_bShowByCharTime,
				delegate
				{
					t.m_bShowByCharTime = Bool_CheckBox(MW, t.m_bShowByCharTime, s);
				}
			},
			{
				MW.comboBox_m_iCharStartTime,
				delegate
				{
					t.m_iCharStartTime = Int_ComboBox(MW, t.m_iCharStartTime, s);
				}
			},
			{
				MW.comboBox_m_iCharEndTime,
				delegate
				{
					t.m_iCharEndTime = Int_ComboBox(MW, t.m_iCharEndTime, s);
				}
			},
			{
				MW.dateTimePicker_m_tmCharEndTime,
				delegate
				{
					t.m_tmCharEndTime = Changetask_tm(MW, t.m_tmCharEndTime, s);
				}
			},
			{
				MW.numericUpDown_m_ulCharTimeGreaterThan,
				delegate
				{
					t.m_ulCharTimeGreaterThan = Int_NumericUpDown(MW, t.m_ulCharTimeGreaterThan, s);
				}
			},
			{
				MW.comboBox_PremiseCotaskSpace,
				delegate
				{
					t.m_usPremise_Cotask_Space = Short_ComboBox(MW, t.m_usPremise_Cotask_Space, s);
				}
			},
			{
				MW.textBox_m_ulPremise_Cotask,
				delegate
				{
					t.m_ulPremise_Cotask = Int_TextBox(MW, t.m_ulPremise_Cotask, s);
				}
			},
			{
				MW.comboBox_m_ulCoTaskCond,
				delegate
				{
					t.m_ulCoTaskCond = Int_ComboBox(MW, t.m_ulCoTaskCond, s);
				}
			},
			{
				MW.checkBox_m_bShowByTeam,
				delegate
				{
					t.m_bShowByTeam = Bool_CheckBox(MW, t.m_bShowByTeam, s);
				}
			},
			{
				MW.checkBox_m_bPremNeedComp,
				delegate
				{
					t.m_bPremNeedComp = Bool_CheckBox(MW, t.m_bPremNeedComp, s);
				}
			},
			{
				MW.comboBox_m_nPremExp1AndOrExp2,
				delegate
				{
					t.m_nPremExp1AndOrExp2 = Int_ComboBox(MW, t.m_nPremExp1AndOrExp2, s);
				}
			},
			{
				MW.checkBox_PremNeedCompPerson,
				delegate
				{
					t.m_bPremHistoryNeedComp = Bool_CheckBox(MW, t.m_bPremHistoryNeedComp, s);
				}
			},
			{
				MW.comboBox_PremPersonExp1AndOrExp2,
				delegate
				{
					t.m_nPremPersonExp1AndOrExp2 = Int_ComboBox(MW, t.m_nPremPersonExp1AndOrExp2, s);
				}
			},
			{
				MW.checkBox_PremNeedCompHistory,
				delegate
				{
					t.m_bPremNeedCompHistory = Bool_CheckBox(MW, t.m_bPremNeedCompHistory, s);
				}
			},
			{
				MW.comboBox_PremHistoryExp1AndOrExp2,
				delegate
				{
					t.m_nPremHistoryExp1AndOrExp2 = Int_ComboBox(MW, t.m_nPremHistoryExp1AndOrExp2, s);
				}
			},
			{
				MW.checkBox_m_bIsLibraryTask,
				delegate
				{
					t.m_bIsLibraryTask = Bool_CheckBox(MW, t.m_bIsLibraryTask, s);
				}
			},
			{
				MW.textBox_m_fLibraryTasksProbability,
				delegate
				{
					t.m_fLibraryTasksProbability = Float_TextBox(MW, t.m_fLibraryTasksProbability, s, 1);
				}
			},
			{
				MW.checkBox_m_bIsUniqueStorageTask,
				delegate
				{
					t.m_bIsUniqueStorageTask = Bool_CheckBox(MW, t.m_bIsUniqueStorageTask, s);
				}
			},
			{
				MW.textBox_m_iWorldContribution,
				delegate
				{
					t.m_iWorldContribution = Int_TextBox(MW, t.m_iWorldContribution, s, 2);
				}
			},
			{
				MW.checkBox_WriteSpecialLog,
				delegate
				{
					t.m_bWriteSpecialLog = Bool_CheckBox(MW, t.m_bWriteSpecialLog, s);
				}
			},
			{
				MW.checkBox_m_bPremCheckForce,
				delegate
				{
					t.m_bPremCheckForce = Bool_CheckBox(MW, t.m_bPremCheckForce, s);
				}
			},
			{
				MW.textBox_m_iPremForce,
				delegate
				{
					t.m_iPremForce = Int_TextBox(MW, t.m_iPremForce, s);
				}
			},
			{
				MW.checkBox_m_bShowByForce,
				delegate
				{
					t.m_bShowByForce = Bool_CheckBox(MW, t.m_bShowByForce, s);
				}
			},
			{
				MW.textBox_m_iPremForceReputation,
				delegate
				{
					t.m_iPremForceReputation = Int_TextBox(MW, t.m_iPremForceReputation, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByForceReputation,
				delegate
				{
					t.m_bShowByForceReputation = Bool_CheckBox(MW, t.m_bShowByForceReputation, s);
				}
			},
			{
				MW.textBox_m_iPremForceContribution,
				delegate
				{
					t.m_iPremForceContribution = Int_TextBox(MW, t.m_iPremForceContribution, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByForceContribution,
				delegate
				{
					t.m_bShowByForceContribution = Bool_CheckBox(MW, t.m_bShowByForceContribution, s);
				}
			},
			{
				MW.textBox_m_iPremForceExp,
				delegate
				{
					t.m_iPremForceExp = Int_TextBox(MW, t.m_iPremForceExp, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByForceExp,
				delegate
				{
					t.m_bShowByForceExp = Bool_CheckBox(MW, t.m_bShowByForceExp, s);
				}
			},
			{
				MW.textBox_m_iPremForceSP,
				delegate
				{
					t.m_iPremForceSP = Int_TextBox(MW, t.m_iPremForceSP, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByForceSP,
				delegate
				{
					t.m_bShowByForceSP = Bool_CheckBox(MW, t.m_bShowByForceSP, s);
				}
			},
			{
				MW.textBox_m_iPremForceActivityLevel,
				delegate
				{
					t.m_iPremForceActivityLevel = Int_TextBox(MW, t.m_iPremForceActivityLevel, s);
				}
			},
			{
				MW.checkBox_m_bShowByForceActivityLevel,
				delegate
				{
					t.m_bShowByForceActivityLevel = Bool_CheckBox(MW, t.m_bShowByForceActivityLevel, s);
				}
			},
			{
				MW.checkBox_m_bPremIsKing,
				delegate
				{
					t.m_bPremIsKing = Bool_CheckBox(MW, t.m_bPremIsKing, s);
				}
			},
			{
				MW.checkBox_m_bShowByKing,
				delegate
				{
					t.m_bShowByKing = Bool_CheckBox(MW, t.m_bShowByKing, s);
				}
			},
			{
				MW.checkBox_m_bPremNotInTeam,
				delegate
				{
					t.m_bPremNotInTeam = Bool_CheckBox(MW, t.m_bPremNotInTeam, s);
				}
			},
			{
				MW.checkBox_m_bShowByNotInTeam,
				delegate
				{
					t.m_bShowByNotInTeam = Bool_CheckBox(MW, t.m_bShowByNotInTeam, s);
				}
			},
			{
				MW.textBox_m_iPremTitleNumRequired,
				delegate
				{
					t.m_iPremTitleNumRequired = Int_TextBox(MW, t.m_iPremTitleNumRequired, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByTitle,
				delegate
				{
					t.m_bShowByTitle = Bool_CheckBox(MW, t.m_bShowByTitle, s);
				}
			},
			{
				MW.textBox_m_iPremHistoryStageIndex_1,
				delegate
				{
					t.m_iPremHistoryStageIndex[0] = Int_TextBox(MW, t.m_iPremHistoryStageIndex[0], s);
				}
			},
			{
				MW.textBox_m_iPremHistoryStageIndex_2,
				delegate
				{
					t.m_iPremHistoryStageIndex[1] = Int_TextBox(MW, t.m_iPremHistoryStageIndex[1], s);
				}
			},
			{
				MW.checkBox_m_bShowByHistoryStage,
				delegate
				{
					t.m_bShowByHistoryStage = Bool_CheckBox(MW, t.m_bShowByHistoryStage, s);
				}
			},
			{
				MW.textBox_m_ulPremGeneralCardCount,
				delegate
				{
					t.m_ulPremGeneralCardCount = Int_TextBox(MW, t.m_ulPremGeneralCardCount, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByGeneralCard,
				delegate
				{
					t.m_bShowByGeneralCard = Bool_CheckBox(MW, t.m_bShowByGeneralCard, s);
				}
			},
			{
				MW.comboBox_m_iPremGeneralCardRank,
				delegate
				{
					t.m_iPremGeneralCardRank = Int_ComboBox(MW, t.m_iPremGeneralCardRank + 1, s) - 1;
				}
			},
			{
				MW.textBox_m_ulPremGeneralCardRankCount,
				delegate
				{
					t.m_ulPremGeneralCardRankCount = Int_TextBox(MW, t.m_ulPremGeneralCardRankCount, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByGeneralCardRank,
				delegate
				{
					t.m_bShowByGeneralCardRank = Bool_CheckBox(MW, t.m_bShowByGeneralCardRank, s);
				}
			},
			{
				MW.textBox_m_ulPremIconStateID,
				delegate
				{
					t.m_ulPremIconStateID = Int_TextBox(MW, t.m_ulPremIconStateID, s);
				}
			},
			{
				MW.checkBox_m_bShowByIconStateID,
				delegate
				{
					t.m_bShowByIconStateID = Bool_CheckBox(MW, t.m_bShowByIconStateID, s);
				}
			},
			{
				MW.textBox_m_iVIPLevelMin,
				delegate
				{
					t.m_iVIPLevelMin = Int_TextBox(MW, t.m_iVIPLevelMin, s);
				}
			},
			{
				MW.textBox_m_iVIPLevelMax,
				delegate
				{
					t.m_iVIPLevelMax = Int_TextBox(MW, t.m_iVIPLevelMax, s);
				}
			},
			{
				MW.textBox_m_ulFailIconStateID,
				delegate
				{
					t.m_ulFailIconStateID = Int_TextBox(MW, t.m_ulFailIconStateID, s);
				}
			},
			{
				MW.checkBox_m_bShowByVIPLevel,
				delegate
				{
					t.m_bShowByVIPLevel = Bool_CheckBox(MW, t.m_bShowByVIPLevel, s);
				}
			},
			{
				MW.checkBox_PremNoHome,
				delegate
				{
					t.m_bPremNoHome = Bool_CheckBox(MW, t.m_bPremNoHome, s);
				}
			},
			{
				MW.numericUpDown_m_iPremHomeLevelMin,
				delegate
				{
					t.m_iPremHomeLevelMin = Int_NumericUpDown(MW, t.m_iPremHomeLevelMin, s);
				}
			},
			{
				MW.numericUpDown_m_iPremHomeLevelMax,
				delegate
				{
					t.m_iPremHomeLevelMax = Int_NumericUpDown(MW, t.m_iPremHomeLevelMax, s);
				}
			},
			{
				MW.checkBox_m_bShowByHomeLevel,
				delegate
				{
					t.m_bShowByHomeLevel = Bool_CheckBox(MW, t.m_bShowByHomeLevel, s);
				}
			},
			{
				MW.numericUpDown_m_iPremHomeResourceLevelMin,
				delegate
				{
					t.m_iPremHomeResourceLevelMin = Int_NumericUpDown(MW, t.m_iPremHomeResourceLevelMin, s);
				}
			},
			{
				MW.numericUpDown_m_iPremHomeResourceLevelMax,
				delegate
				{
					t.m_iPremHomeResourceLevelMax = Int_NumericUpDown(MW, t.m_iPremHomeResourceLevelMax, s);
				}
			},
			{
				MW.checkBox_m_bShowByHomeResourceLevel,
				delegate
				{
					t.m_bShowByHomeResourceLevel = Bool_CheckBox(MW, t.m_bShowByHomeResourceLevel, s);
				}
			},
			{
				MW.comboBox_m_iPremHomeFactoryLevelType,
				delegate
				{
					t.m_iPremHomeFactoryLevelType = Int_ComboBox(MW, t.m_iPremHomeFactoryLevelType, s);
				}
			},
			{
				MW.numericUpDown_m_iPremHomeFactoryLevelMin,
				delegate
				{
					t.m_iPremHomeFactoryLevelMin = Int_NumericUpDown(MW, t.m_iPremHomeFactoryLevelMin, s);
				}
			},
			{
				MW.numericUpDown_m_iPremHomeFactoryLevelMax,
				delegate
				{
					t.m_iPremHomeFactoryLevelMax = Int_NumericUpDown(MW, t.m_iPremHomeFactoryLevelMax, s);
				}
			},
			{
				MW.checkBox_m_bShowByHomeFactoryLevel,
				delegate
				{
					t.m_bShowByHomeFactoryLevel = Bool_CheckBox(MW, t.m_bShowByHomeFactoryLevel, s);
				}
			},
			{
				MW.textBox_m_iPremHomeFlourishMin,
				delegate
				{
					t.m_iPremHomeFlourishMin = Int_TextBox(MW, t.m_iPremHomeFlourishMin, s, 2);
				}
			},
			{
				MW.textBox_m_iPremHomeFlourishMax,
				delegate
				{
					t.m_iPremHomeFlourishMax = Int_TextBox(MW, t.m_iPremHomeFlourishMax, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByHomeFlourish,
				delegate
				{
					t.m_bShowByHomeFlourish = Bool_CheckBox(MW, t.m_bShowByHomeFlourish, s);
				}
			},
			{
				MW.checkBox_m_bPremHomeStorageTask,
				delegate
				{
					t.m_bPremHomeStorageTask = Bool_CheckBox(MW, t.m_bPremHomeStorageTask, s);
				}
			},
			{
				MW.checkBox_m_bShowByHomeStorageTask,
				delegate
				{
					t.m_bShowByHomeStorageTask = Bool_CheckBox(MW, t.m_bShowByHomeStorageTask, s);
				}
			},
			{
				MW.textBox_ArenaWinCount,
				delegate
				{
					t.m_iPremArenaWinCount = Int_TextBox(MW, t.m_iPremArenaWinCount, s, 2);
				}
			},
			{
				MW.checkBox_PreReachArenaWinCount,
				delegate
				{
					t.m_bPremReachArenaWinCount = Bool_CheckBox(MW, t.m_bPremReachArenaWinCount, s);
				}
			},
			{
				MW.checkBox_ShowByReachArenaWinCount,
				delegate
				{
					t.m_bShowByReachArenaWinCount = Bool_CheckBox(MW, t.m_bShowByReachArenaWinCount, s);
				}
			},
			{
				MW.checkBox_ByFactionScore,
				delegate
				{
					t.m_bPremFaction = Bool_CheckBox(MW, t.m_bPremFaction, s);
				}
			},
			{
				MW.textBox_PreFactionScore,
				delegate
				{
					t.m_iPremFactionScore = Int_TextBox(MW, t.m_iPremFactionScore, s, 2);
				}
			},
			{
				MW.checkBox_ShowByPreFactionScore,
				delegate
				{
					t.m_bShowByFactionScore = Bool_CheckBox(MW, t.m_bShowByFactionScore, s);
				}
			},
			{
				MW.textBox_PreFactionMoney,
				delegate
				{
					t.m_iPremFactionMoney = Int_TextBox(MW, t.m_iPremFactionMoney, s, 2);
				}
			},
			{
				MW.checkBox_ShowByPreFactionMoney,
				delegate
				{
					t.m_bShowByFactionMoney = Bool_CheckBox(MW, t.m_bShowByFactionMoney, s);
				}
			},
			{
				MW.textBox_PreFactionPersonScore,
				delegate
				{
					t.m_iPremFactionPersonScore = Int_TextBox(MW, t.m_iPremFactionPersonScore, s, 2);
				}
			},
			{
				MW.checkBox_ShowByPreFactionPersonScore,
				delegate
				{
					t.m_bShowByFactionPersonScore = Bool_CheckBox(MW, t.m_bShowByFactionPersonScore, s);
				}
			},
			{
				MW.checkBox_BecomeMentor,
				delegate
				{
					t.m_bBecomeMentor = Bool_CheckBox(MW, t.m_bBecomeMentor, s);
				}
			},
			{
				MW.textBox_PremMentorMorality,
				delegate
				{
					t.m_iPremMentorMorality = Int_TextBox(MW, t.m_iPremMentorMorality, s, 2);
				}
			},
			{
				MW.checkBox_ShowMentorMorality,
				delegate
				{
					t.m_bShowMentorMorality = Bool_CheckBox(MW, t.m_bShowMentorMorality, s);
				}
			},
			{
				MW.textBox_PremMentorStudent,
				delegate
				{
					t.m_iPremMentorStudentValue = Int_TextBox(MW, t.m_iPremMentorStudentValue, s, 2);
				}
			},
			{
				MW.checkBox_ShowMentorStudent,
				delegate
				{
					t.m_bShowMentorStudentValue = Bool_CheckBox(MW, t.m_bShowMentorStudentValue, s);
				}
			},
			{
				MW.textBox_PremCoupleIntimacy,
				delegate
				{
					t.m_iPremCoupleIntimacy = Int_TextBox(MW, t.m_iPremCoupleIntimacy, s, 2);
				}
			},
			{
				MW.checkBox_ShowCoupleIntimacy,
				delegate
				{
					t.m_bShowCoupleIntimacy = Bool_CheckBox(MW, t.m_bShowCoupleIntimacy, s);
				}
			},
			{
				MW.textBox_m_ulPremise_Deposit2,
				delegate
				{
					t.m_ulPremDeposit2 = Int_TextBox(MW, t.m_ulPremDeposit2, s, 2);
				}
			},
			{
				MW.checkBox_m_bShowByDeposit2,
				delegate
				{
					t.m_bShowDeposit2 = Bool_CheckBox(MW, t.m_bShowDeposit2, s);
				}
			},
			{
				MW.numericUpDown_NeededTaskLeast,
				delegate
				{
					t.m_iNeededTasksLeastNum = Byte_NumericUpDown(MW, t.m_iNeededTasksLeastNum, s);
				}
			},
			{
				MW.checkBox_ShowCamp,
				delegate
				{
					t.m_bShowCamp = Bool_CheckBox(MW, t.m_bShowCamp, s);
				}
			},
			{
				MW.textBox_PremCampPower,
				delegate
				{
					t.m_iCampPower = Int_TextBox(MW, t.m_iCampPower, s, 2);
				}
			},
			{
				MW.comboBox_PremCamp,
				delegate
				{
					t.m_iCamp = Int_ComboBox(MW, t.m_iCamp, s);
				}
			},
			{
				MW.checkBox_ShowCampPower,
				delegate
				{
					t.m_bShowCampPower = Bool_CheckBox(MW, t.m_bShowCampPower, s);
				}
			},
			{
				MW.checkBox_ReturnCampPower,
				delegate
				{
					t.m_bReturnCampPower = Bool_CheckBox(MW, t.m_bReturnCampPower, s);
				}
			},
			{
				MW.textBox_NeedFriendPoint,
				delegate
				{
					t.m_iNeedFriendPoint = Int_TextBox(MW, t.m_iNeedFriendPoint, s, 2);
				}
			},
			{
				MW.checkBox_ShowNeedFriendPoint,
				delegate
				{
					t.m_bShowNeedFriendPoint = Bool_CheckBox(MW, t.m_bShowNeedFriendPoint, s);
				}
			},
			{
				MW.checkBox_PremRank,
				delegate
				{
					t.m_bRankPre = Bool_CheckBox(MW, t.m_bRankPre, s);
				}
			},
			{
				MW.comboBox_RankType,
				delegate
				{
					t.m_iRankType = Int_ComboBox(MW, t.m_iRankType, s);
				}
			},
			{
				MW.textBox_RankGradeMin,
				delegate
				{
					t.m_iRankGradeMin = Int_TextBox(MW, t.m_iRankGradeMin, s);
				}
			},
			{
				MW.textBox_RankGradeMax,
				delegate
				{
					t.m_iRankGradeMax = Int_TextBox(MW, t.m_iRankGradeMax, s);
				}
			}
		};
		if (dictionary.TryGetValue(control, out var value))
		{
			value();
			return true;
		}
		return false;
	}

	[CLSCompliant(false)]
	public static void SpecialParameters(MainEditor MW, in SPECIAL_PARAMETERS special_parameters, object s)
	{
		if (special_parameters == null || MainEditor.LockedChange || MainEditor.Selecting || MainEditor.SelectingSpecialParameters)
		{
			return;
		}
		try
		{
			if ((Control)s == MW.textBox_SpecialParameters_FailWhenGetOffCarrier)
			{
				special_parameters.FailWhenGetOffCarrier = Int_TextBox(MW, special_parameters.FailWhenGetOffCarrier, s);
			}
			if ((Control)s == MW.textBox_SpecialParameters_GetOffCarrierID)
			{
				special_parameters.GetOffCarrierID = Int_TextBox(MW, special_parameters.GetOffCarrierID, s);
			}
			if ((Control)s == MW.textBox_SpecialParameters_TimeWhenRideCarrier)
			{
				special_parameters.TimeWhenRideCarrier = Int_TextBox(MW, special_parameters.TimeWhenRideCarrier, s);
			}
			if ((Control)s == MW.textBox_SpecialParameters_RideCarrierID)
			{
				special_parameters.RideCarrierID = Int_TextBox(MW, special_parameters.RideCarrierID, s);
			}
			if ((Control)s == MW.textBox_SpecialParameters_UseItemTimes)
			{
				special_parameters.UseItemTimes = Int_TextBox(MW, special_parameters.UseItemTimes, s, 2);
			}
			if ((Control)s == MW.textBox_SpecialParameters_CompleteTaskTimes)
			{
				special_parameters.CompleteTaskTimes = Int_TextBox(MW, special_parameters.CompleteTaskTimes, s, 2);
			}
			if ((Control)s == MW.textBox_SpecialParameters_Parameter9)
			{
				special_parameters.Parameter9 = Int_TextBox(MW, special_parameters.Parameter9, s);
			}
			if ((Control)s == MW.textBox_SpecialParameters_need_story_book_collection)
			{
				special_parameters.need_story_book_collection = Int_TextBox(MW, special_parameters.need_story_book_collection, s);
			}
			if ((Control)s == MW.textBox_SpecialParameters_story_book_collection_count)
			{
				special_parameters.story_book_collection_count = Int_TextBox(MW, special_parameters.story_book_collection_count, s, 2);
			}
		}
		catch
		{
			MessageBox.Show(GlobalProgramData.TX(403));
		}
	}

	[CLSCompliant(false)]
	public static void Award(MainEditor MW, ref AWARD_DATA award, object s)
	{
		if (award == null || MainEditor.LockedChange || MainEditor.Selecting || MainEditor.SelectingAward)
		{
			return;
		}
		try
		{
			Control control = (Control)s;
			AWARD_DATA a = award;
			Dictionary<Control, Action> dictionary = new Dictionary<Control, Action>
			{
				{
					MW.textBox_Award_m_ulGoldNum,
					delegate
					{
						a.m_ulGoldNum = Int_TextBox(MW, a.m_ulGoldNum, s, 2);
					}
				},
				{
					MW.numericUpDown_Award_m_uiGroupNum,
					delegate
					{
						a.m_uiGroupNum = Int_NumericUpDown(MW, a.m_uiGroupNum, s);
						MW.UpdatenumericUpDown_Award_m_uiGroupNum(MW.numericUpDown_Award_m_uiGroupNum.Value);
					}
				},
				{
					MW.numericUpDown_Award_m_uiNumPerGroup,
					delegate
					{
						a.m_uiNumPerGroup = Int_NumericUpDown(MW, a.m_uiNumPerGroup, s);
						MW.UpdatenumericUpDown_Award_m_uiNumPerGroup(MW.numericUpDown_Award_m_uiNumPerGroup.Value);
					}
				},
				{
					MW.textBox_Award_m_ulExp,
					delegate
					{
						a.m_ulExp = Int_TextBox(MW, a.m_ulExp, s, 2);
						MW.CalculationExpAndSPDependingOnLvlAndNum(null, null);
					}
				},
				{
					MW.textBox_Award_m_ulRealmExp,
					delegate
					{
						a.m_ulRealmExp = Int_TextBox(MW, a.m_ulRealmExp, s, 2);
					}
				},
				{
					MW.checkBox_Award_m_bExpandRealmLevelMax,
					delegate
					{
						a.m_bExpandRealmLevelMax = Bool_CheckBox(MW, a.m_bExpandRealmLevelMax, s);
					}
				},
				{
					MW.comboBox_Award_NewTaskSpace,
					delegate
					{
						a.NewTaskSpace = Int_ComboBox(MW, a.NewTaskSpace, s);
					}
				},
				{
					MW.textBox_Award_m_ulNewTask,
					delegate
					{
						a.m_ulNewTask = Int_TextBox(MW, a.m_ulNewTask, s);
					}
				},
				{
					MW.textBox_Award_m_ulSP,
					delegate
					{
						a.m_ulSP = Int_TextBox(MW, a.m_ulSP, s, 2);
						MW.CalculationExpAndSPDependingOnLvlAndNum(null, null);
					}
				},
				{
					MW.textBox_Award_m_lReputation,
					delegate
					{
						a.m_lReputation = Int_TextBox(MW, a.m_lReputation, s, 2);
					}
				},
				{
					MW.comboBox_Award_m_ulNewPeriod,
					delegate
					{
						if (MW.comboBox_Award_m_ulNewPeriod.SelectedIndex < 9)
						{
							a.m_ulNewPeriod = MW.comboBox_Award_m_ulNewPeriod.SelectedIndex;
						}
						else
						{
							switch (MW.comboBox_Award_m_ulNewPeriod.SelectedIndex)
							{
							case 9:
								a.m_ulNewPeriod = 20;
								break;
							case 10:
								a.m_ulNewPeriod = 30;
								break;
							case 11:
								a.m_ulNewPeriod = 21;
								break;
							case 12:
								a.m_ulNewPeriod = 31;
								break;
							case 13:
								a.m_ulNewPeriod = 22;
								break;
							case 14:
								a.m_ulNewPeriod = 32;
								break;
							case 15:
								a.m_ulNewPeriod = 40;
								break;
							case 16:
								a.m_ulNewPeriod = 41;
								break;
							}
						}
						MW.TriggerDebug(control);
					}
				},
				{
					MW.textBox_Award_m_ulNewRelayStation,
					delegate
					{
						a.m_ulNewRelayStation = Int_TextBox(MW, a.m_ulNewRelayStation, s);
					}
				},
				{
					MW.textBox_Award_m_ulStorehouseSize,
					delegate
					{
						a.m_ulStorehouseSize = Int_TextBox(MW, a.m_ulStorehouseSize, s, 2);
					}
				},
				{
					MW.textBox_Award_m_ulStorehouseSize2,
					delegate
					{
						a.m_ulStorehouseSize2 = Int_TextBox(MW, a.m_ulStorehouseSize2, s, 2);
					}
				},
				{
					MW.textBox_Award_m_ulStorehouseSize3,
					delegate
					{
						a.m_ulStorehouseSize3 = Int_TextBox(MW, a.m_ulStorehouseSize3, s, 2);
					}
				},
				{
					MW.textBox_Award_m_ulStorehouseSize4,
					delegate
					{
						a.m_ulStorehouseSize4 = Int_TextBox(MW, a.m_ulStorehouseSize4, s, 2);
					}
				},
				{
					MW.textBox_Award_m_lInventorySize,
					delegate
					{
						a.m_lInventorySize = Int_TextBox(MW, a.m_lInventorySize, s, 2);
					}
				},
				{
					MW.textBox_Award_m_ulPetInventorySize,
					delegate
					{
						a.m_ulPetInventorySize = Int_TextBox(MW, a.m_ulPetInventorySize, s, 2);
					}
				},
				{
					MW.textBox_Award_m_ulFuryULimit,
					delegate
					{
						a.m_ulFuryULimit = Int_TextBox(MW, a.m_ulFuryULimit, s, 2);
					}
				},
				{
					MW.textBox_Award_m_ulTransWldId,
					delegate
					{
						a.m_ulTransWldId = Int_TextBox(MW, a.m_ulTransWldId, s);
					}
				},
				{
					MW.textBox_Award_CrossServerID,
					delegate
					{
						a.m_ulCrossServerWldId = Int_TextBox(MW, a.m_ulCrossServerWldId, s);
					}
				},
				{
					MW.textBox_Award_m_TransPt_v_1,
					delegate
					{
						a.m_TransPt.v[0] = Float_TextBox(MW, a.m_TransPt.v[0], s);
					}
				},
				{
					MW.textBox_Award_m_TransPt_v_2,
					delegate
					{
						a.m_TransPt.v[1] = Float_TextBox(MW, a.m_TransPt.v[1], s);
					}
				},
				{
					MW.textBox_Award_m_TransPt_v_3,
					delegate
					{
						a.m_TransPt.v[2] = Float_TextBox(MW, a.m_TransPt.v[2], s);
					}
				},
				{
					MW.textBox_Award_m_lMonsCtrl,
					delegate
					{
						a.m_lMonsCtrl = Int_TextBox(MW, a.m_lMonsCtrl, s);
					}
				},
				{
					MW.checkBox_Award_m_bTrigCtrl,
					delegate
					{
						a.m_bTrigCtrl = Bool_CheckBox(MW, a.m_bTrigCtrl, s);
					}
				},
				{
					MW.checkBox_Award_m_bUseLevCo,
					delegate
					{
						a.m_bUseLevCo = Bool_CheckBox(MW, a.m_bUseLevCo, s);
						MW.CalculationExpAndSPDependingOnLvlAndNum(null, null);
						MW.ShowHide();
					}
				},
				{
					MW.checkBox_Award_m_bDivorce,
					delegate
					{
						a.m_bDivorce = Bool_CheckBox(MW, a.m_bDivorce, s);
					}
				},
				{
					MW.checkBox_Award_m_bSendMsg,
					delegate
					{
						a.m_bSendMsg = Bool_CheckBox(MW, a.m_bSendMsg, s);
					}
				},
				{
					MW.comboBox_Award_m_nMsgChannel,
					delegate
					{
						a.m_nMsgChannel = Int_ComboBox(MW, a.m_nMsgChannel, s);
						MW.FormatingString(2);
					}
				},
				{
					MW.checkBox_Award_m_SummonedMonsters_m_bRandChoose,
					delegate
					{
						a.m_SummonedMonsters.m_bRandChoose = Bool_CheckBox(MW, a.m_SummonedMonsters.m_bRandChoose, s);
					}
				},
				{
					MW.textBox_Award_m_SummonedMonsters_m_ulSummonRadius,
					delegate
					{
						a.m_SummonedMonsters.m_ulSummonRadius = Int_TextBox(MW, a.m_SummonedMonsters.m_ulSummonRadius, s, 2);
					}
				},
				{
					MW.checkBox_Award_m_SummonedMonsters_m_bDeathDisappear,
					delegate
					{
						a.m_SummonedMonsters.m_bDeathDisappear = Bool_CheckBox(MW, a.m_SummonedMonsters.m_bDeathDisappear, s);
					}
				},
				{
					MW.checkBox_Award_m_bAwardDeath,
					delegate
					{
						a.m_bAwardDeath = Bool_CheckBox(MW, a.m_bAwardDeath, s);
					}
				},
				{
					MW.checkBox_Award_m_bAwardDeathWithLoss,
					delegate
					{
						a.m_bAwardDeathWithLoss = Bool_CheckBox(MW, a.m_bAwardDeathWithLoss, s);
					}
				},
				{
					MW.textBox_Award_m_ulDividend,
					delegate
					{
						a.m_ulDividend = Int_TextBox(MW, a.m_ulDividend, s, 3);
					}
				},
				{
					MW.checkBox_Award_m_bAwardSkill,
					delegate
					{
						a.m_bAwardSkill = Bool_CheckBox(MW, a.m_bAwardSkill, s);
					}
				},
				{
					MW.textBox_Award_m_iAwardSkillID,
					delegate
					{
						a.m_iAwardSkillID = Int_TextBox(MW, a.m_iAwardSkillID, s);
					}
				},
				{
					MW.numericUpDown_Award_m_iAwardSkillLevel,
					delegate
					{
						a.m_iAwardSkillLevel = Int_NumericUpDown(MW, a.m_iAwardSkillLevel, s);
					}
				},
				{
					MW.textBox_Award_m_iSoloTowerChallengeScore,
					delegate
					{
						a.m_iSoloTowerChallengeScore = Int_TextBox(MW, a.m_iSoloTowerChallengeScore, s, 2);
					}
				},
				{
					MW.comboBox_Award_AwardOpenSystem,
					delegate
					{
						a.m_iOpenSystem = Int_ComboBox(MW, a.m_iOpenSystem, s);
					}
				},
				{
					MW.textBox_Award_m_ulSpecifyContribTaskID,
					delegate
					{
						a.m_ulSpecifyContribTaskID = Int_TextBox(MW, a.m_ulSpecifyContribTaskID, s);
					}
				},
				{
					MW.textBox_Award_m_ulSpecifyContribSubTaskID,
					delegate
					{
						a.m_ulSpecifyContribSubTaskID = Int_TextBox(MW, a.m_ulSpecifyContribSubTaskID, s);
					}
				},
				{
					MW.textBox_Award_m_ulSpecifyContrib,
					delegate
					{
						a.m_ulSpecifyContrib = Int_TextBox(MW, a.m_ulSpecifyContrib, s, 2);
					}
				},
				{
					MW.textBox_Award_m_ulContrib,
					delegate
					{
						a.m_ulContrib = Int_TextBox(MW, a.m_ulContrib, s, 2);
					}
				},
				{
					MW.textBox_Award_m_ulRandContrib,
					delegate
					{
						a.m_ulRandContrib = Int_TextBox(MW, a.m_ulRandContrib, s, 2);
					}
				},
				{
					MW.textBox_Award_m_ulLowestcontrib,
					delegate
					{
						a.m_ulLowestcontrib = Int_TextBox(MW, a.m_ulLowestcontrib, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iFactionContrib,
					delegate
					{
						a.m_iFactionContrib = Int_TextBox(MW, a.m_iFactionContrib, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iFactionExpContrib,
					delegate
					{
						a.m_iFactionExpContrib = Int_TextBox(MW, a.m_iFactionExpContrib, s, 2);
					}
				},
				{
					MW.checkBox_Award_m_PQRankingAward_m_bAwardByProf,
					delegate
					{
						a.m_PQRankingAward.m_bAwardByProf = Bool_CheckBox(MW, a.m_PQRankingAward.m_bAwardByProf, s);
					}
				},
				{
					MW.checkBox_Award_m_bMulti,
					delegate
					{
						a.m_bMulti = Bool_CheckBox(MW, a.m_bMulti, s);
					}
				},
				{
					MW.comboBox_Award_m_nNumType,
					delegate
					{
						a.m_nNumType = Int_ComboBox(MW, a.m_nNumType, s);
					}
				},
				{
					MW.textBox_Award_m_lNum,
					delegate
					{
						a.m_lNum = Int_TextBox(MW, a.m_lNum, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iForceContribution,
					delegate
					{
						a.m_iForceContribution = Int_TextBox(MW, a.m_iForceContribution, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iForceReputation,
					delegate
					{
						a.m_iForceReputation = Int_TextBox(MW, a.m_iForceReputation, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iForceActivity,
					delegate
					{
						a.m_iForceActivity = Int_TextBox(MW, a.m_iForceActivity, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iForceSetRepu,
					delegate
					{
						a.m_iForceSetRepu = Int_TextBox(MW, a.m_iForceSetRepu, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iTaskLimit,
					delegate
					{
						a.m_iTaskLimit = Int_TextBox(MW, a.m_iTaskLimit, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iLeaderShip,
					delegate
					{
						a.m_iLeaderShip = Int_TextBox(MW, a.m_iLeaderShip, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iWorldContribution,
					delegate
					{
						a.m_iWorldContribution = Int_TextBox(MW, a.m_iWorldContribution, s, 2);
					}
				},
				{
					MW.textBox_Award_m_iHomeResource_1,
					delegate
					{
						a.m_iHomeResource[0] = Int_TextBox(MW, a.m_iHomeResource[0], s, 2);
					}
				},
				{
					MW.textBox_Award_m_iHomeResource_2,
					delegate
					{
						a.m_iHomeResource[1] = Int_TextBox(MW, a.m_iHomeResource[1], s, 2);
					}
				},
				{
					MW.textBox_Award_m_iHomeResource_3,
					delegate
					{
						a.m_iHomeResource[2] = Int_TextBox(MW, a.m_iHomeResource[2], s, 2);
					}
				},
				{
					MW.textBox_Award_m_iHomeResource_4,
					delegate
					{
						a.m_iHomeResource[3] = Int_TextBox(MW, a.m_iHomeResource[3], s, 2);
					}
				},
				{
					MW.textBox_Award_m_iHomeResource_5,
					delegate
					{
						a.m_iHomeResource[4] = Int_TextBox(MW, a.m_iHomeResource[4], s, 2);
					}
				},
				{
					MW.checkBox_Award_m_bCreateHome,
					delegate
					{
						a.m_bCreateHome = Bool_CheckBox(MW, a.m_bCreateHome, s);
					}
				},
				{
					MW.checkBox_Award_AwardLeaveCarrier,
					delegate
					{
						a.m_bLeaveCarrier = Bool_CheckBox(MW, a.m_bLeaveCarrier, s);
					}
				},
				{
					MW.textBox_Award_AwardFactionMoney,
					delegate
					{
						a.m_faction_money = Int_TextBox(MW, a.m_faction_money, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardFactionPersonScore,
					delegate
					{
						a.m_faction_person_score = Int_TextBox(MW, a.m_faction_person_score, s, 2);
					}
				},
				{
					MW.checkBox_Award_SubmitRankScore,
					delegate
					{
						a.m_bSubmitRankScore = Bool_CheckBox(MW, a.m_bSubmitRankScore, s);
					}
				},
				{
					MW.comboBox_Award_submit_rank_Param1,
					delegate
					{
						a.submit_rank.m_iSubmitType = Int_ComboBox(MW, a.submit_rank.m_iSubmitType, s);
					}
				},
				{
					MW.comboBox_Award_submit_rank_Param2,
					delegate
					{
						a.submit_rank.m_iRankID = Int_ComboBox(MW, a.submit_rank.m_iRankID + 1, s) - 1;
					}
				},
				{
					MW.textBox_Award_submit_rank_Param3,
					delegate
					{
						a.submit_rank.m_iTempRankID = Int_TextBox(MW, a.submit_rank.m_iTempRankID, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardMentorStudent,
					delegate
					{
						a.m_iMentorStudentValue = Int_TextBox(MW, a.m_iMentorStudentValue, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardCoupleIntimacy,
					delegate
					{
						a.m_iCoupleIntimacy = Int_TextBox(MW, a.m_iCoupleIntimacy, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardRedBookExp,
					delegate
					{
						a.m_ulRedBookExp = Int_TextBox(MW, a.m_ulRedBookExp, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardCampScore,
					delegate
					{
						a.m_iCampScore = Int_TextBox(MW, a.m_iCampScore, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardCrossServerMoney,
					delegate
					{
						a.m_iCrossServerMoney = Int_TextBox(MW, a.m_iCrossServerMoney, s, 2);
					}
				},
				{
					MW.checkBox_Award_m_iAwardRedBookKey,
					delegate
					{
						a.m_iAwardRedBookKey = Bool_CheckBox(MW, a.m_iAwardRedBookKey, s);
					}
				},
				{
					MW.textBox_Award_AwardRedBookKeyCount,
					delegate
					{
						a.m_iAwardRedBookKeyCount = Int_TextBox(MW, a.m_iAwardRedBookKeyCount, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardRedBookKeyType,
					delegate
					{
						a.m_iAwardRedBookKeyType = Int_TextBox(MW, a.m_iAwardRedBookKeyType, s);
					}
				},
				{
					MW.textBox_Award_m_ulPanguExpYear,
					delegate
					{
						a.m_ulPanguExpYear = (uint)Int_TextBox(MW, (int)a.m_ulPanguExpYear, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardPanguExp,
					delegate
					{
						a.m_ulPanguExp = (uint)Int_TextBox(MW, (int)a.m_ulPanguExp, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardFactionAwardConfig,
					delegate
					{
						a.m_iFactionAwardConfig = Int_TextBox(MW, a.m_iFactionAwardConfig, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardNewPlayerEvent,
					delegate
					{
						a.m_iNewPlayerEvent = Int_TextBox(MW, a.m_iNewPlayerEvent, s, 2);
					}
				},
				{
					MW.textBox_Award_RepairShentongSearchBug,
					delegate
					{
						a.m_bRepairShentongSearchBug = Byte_TextBox(MW, a.m_bRepairShentongSearchBug, s);
					}
				},
				{
					MW.textBox_Award_InviterAward,
					delegate
					{
						a.m_iInviterAwardItem = Int_TextBox(MW, a.m_iInviterAwardItem, s);
					}
				},
				{
					MW.textBox_Award_AwardFriendPoint,
					delegate
					{
						a.m_iRewardFriendPoint = Int_TextBox(MW, a.m_iRewardFriendPoint, s, 2);
					}
				},
				{
					MW.textBox_Award_InviterAwardCount,
					delegate
					{
						a.m_iInviterAwardNum = Int_TextBox(MW, a.m_iInviterAwardNum, s, 2);
					}
				},
				{
					MW.textBox_Award_AwardPerceptionValue,
					delegate
					{
						a.m_iPerceptionVal = Int_TextBox(MW, a.m_iPerceptionVal, s, 2);
					}
				}
			};
			if (dictionary.TryGetValue(control, out var value))
			{
				value();
			}
		}
		catch
		{
			MessageBox.Show(GlobalProgramData.TX(403));
		}
	}

	private static bool Bool_CheckBox(MainEditor MW, bool value, object sender)
	{
		bool flag = ((CheckBox)sender).Checked;
		if (value != flag)
		{
			value = flag;
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static byte Byte_TextBox(MainEditor MW, byte value, object sender)
	{
		byte b = Convert.ToByte(((TextBox)sender).Text);
		if (value != b)
		{
			value = b;
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static byte Byte_NumericUpDown(MainEditor MW, byte value, object sender)
	{
		byte b = Convert.ToByte(((NumericUpDown)sender).Value);
		if (value != b)
		{
			value = b;
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static byte Byte_ComboBox(MainEditor MW, byte value, object sender)
	{
		byte b = Convert.ToByte(((ComboBox)sender).SelectedIndex);
		if (value != b)
		{
			value = b;
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static short Short_TextBox(MainEditor MW, short value, object s, int settexttype = 0)
	{
		short num = 0;
		num = ((settexttype != 1) ? ((short)mConvert.DigitNumberToInt32(((TextBox)s).Text)) : ((short)mConvert.StringToSeconds(((TextBox)s).Text)));
		if (value != num)
		{
			value = num;
			switch (settexttype)
			{
			case 1:
				((TextBox)s).Text = mConvert.SecondsToString(value);
				break;
			case 2:
				((TextBox)s).Text = mConvert.Int32ToString(value);
				break;
			case 3:
				((TextBox)s).Text = mConvert.Int32ToSilver(value);
				break;
			}
			MW.TriggerDebug((Control)s);
		}
		return value;
	}

	private static short Short_ComboBox(MainEditor MW, short value, object sender)
	{
		short num = Convert.ToInt16(((ComboBox)sender).SelectedIndex);
		if (value != num)
		{
			value = num;
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static int Int_TextBox(MainEditor MW, int value, object sender, int settexttype = 0)
	{
		int num = 0;
		num = ((settexttype != 1) ? mConvert.DigitNumberToInt32(((TextBox)sender).Text) : mConvert.StringToSeconds(((TextBox)sender).Text));
		if (value != num)
		{
			value = num;
			switch (settexttype)
			{
			case 1:
				((TextBox)sender).Text = mConvert.SecondsToString(value);
				break;
			case 2:
				((TextBox)sender).Text = mConvert.Int32ToString(value);
				break;
			case 3:
				((TextBox)sender).Text = mConvert.Int32ToSilver(value);
				break;
			}
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static int Int_NumericUpDown(MainEditor MW, int value, object sender)
	{
		int num = Convert.ToInt32(((NumericUpDown)sender).Value);
		if (value != num)
		{
			value = num;
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static int Int_ComboBox(MainEditor MW, int value, object sender)
	{
		int selectedIndex = ((ComboBox)sender).SelectedIndex;
		if (value != selectedIndex)
		{
			value = selectedIndex;
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static int UInt_TextBox(MainEditor MW, int value, object sender, int settexttype = 0)
	{
		int num = 0;
		num = ((settexttype != 1) ? mConvert.DigitNumberToUInt32(((TextBox)sender).Text) : mConvert.StringToSeconds(((TextBox)sender).Text));
		if (value != num)
		{
			value = num;
			switch (settexttype)
			{
			case 1:
				((TextBox)sender).Text = mConvert.SecondsToString(value);
				break;
			case 2:
				((TextBox)sender).Text = mConvert.UInt32ToString(value);
				break;
			case 3:
				((TextBox)sender).Text = mConvert.UInt32ToSilver(value);
				break;
			}
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static float Float_TextBox(MainEditor MW, float value, object sender, int settexttype = 0)
	{
		float num = 0f;
		num = ((settexttype != 1) ? Convert.ToSingle(((TextBox)sender).Text) : mConvert.PercentNumberToSingle(((TextBox)sender).Text, Settings.Fields.EnableShowPercents));
		if (value != num)
		{
			value = num;
			if (settexttype == 1)
			{
				((TextBox)sender).Text = num.ToString(GlobalProgramData.ProbValueFormat);
			}
			MW.TriggerDebug((Control)sender);
		}
		return value;
	}

	private static task_tm Changetask_tm(MainEditor MW, task_tm value, object s)
	{
		task_tm task_tm2 = new task_tm();
		task_tm2.year = ((DateTimePicker)s).Value.Year;
		task_tm2.month = ((DateTimePicker)s).Value.Month;
		task_tm2.day = ((DateTimePicker)s).Value.Day;
		task_tm2.hour = ((DateTimePicker)s).Value.Hour;
		task_tm2.min = ((DateTimePicker)s).Value.Minute;
		if (value != task_tm2)
		{
			value = task_tm2;
			MW.TriggerDebug((Control)s);
		}
		return value;
	}
}
