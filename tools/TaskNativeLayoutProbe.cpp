#include <cstddef>
#include <cstdio>
#include "TaskTempl.h"

unsigned long g_ulDelCount = 0;

#define FIELD(name) std::printf("%-36s %4zu\n", #name, offsetof(ATaskTemplFixedData, name))

int main()
{
    std::printf("sizeof(ATaskTemplFixedData)=%zu\n", sizeof(ATaskTemplFixedData));
    FIELD(m_ID);
    FIELD(m_szName);
    FIELD(m_bHasSign);
    FIELD(m_pszSignature);
    FIELD(m_ulType);
    FIELD(m_ulTimeLimit);
    FIELD(m_lAvailFrequency);
    FIELD(m_lPeriodLimit);
    FIELD(m_bSkillTask);
    FIELD(m_bCanSeekOut);
    FIELD(m_bShowDirection);
    FIELD(m_bMarriage);
    FIELD(m_ulChangeKeyCnt);
    FIELD(m_plChangeKey);
    FIELD(m_plChangeKeyValue);
    FIELD(m_pbChangeType);
    FIELD(m_bSwitchSceneFail);
    FIELD(m_bHidden);
    FIELD(m_bDeliverySkill);
    FIELD(m_iDeliveredSkillID);
    FIELD(m_iDeliveredSkillLevel);
    FIELD(m_bShowGfxFinished);
    FIELD(m_bChangePQRanking);
    FIELD(m_bCompareItemAndInventory);
    FIELD(m_ulInventorySlotNum);
    FIELD(m_bTowerTask);
    FIELD(m_bPQTask);
    FIELD(m_ulPQExpCnt);
    FIELD(m_pszPQExp);
    FIELD(m_pPQExpArr);
    FIELD(m_bPQSubTask);
    FIELD(m_bClearContrib);
    FIELD(m_ulMonsterContribCnt);
    FIELD(m_MonstersContrib);
    FIELD(m_iPremNeedRecordTasksNum);
    FIELD(m_bShowByNeedRecordTasksNum);
    FIELD(m_iPremiseFactionContrib);
    FIELD(m_bShowByFactionContrib);
    FIELD(m_bAccountTaskLimit);
    FIELD(m_bRoleTaskLimit);
    FIELD(m_ulAccountTaskLimitCnt);
    FIELD(m_bLeaveFactionFail);
    FIELD(m_bNotIncCntWhenFailed);
    FIELD(m_bNotClearItemWhenFailed);
    FIELD(m_bDisplayInTitleTaskUI);
    FIELD(m_ucPremiseTransformedForm);
    FIELD(m_bShowByTransformed);
    FIELD(m_ulPremItems);
    FIELD(m_ulPremise_Lev_Min);
    FIELD(m_ulPremise_Lev_Max);
    FIELD(m_bPremCheckMaxHistoryLevel);
    FIELD(m_bShowByLev);
    FIELD(m_bPremCheckReincarnation);
    FIELD(m_ulPremReincarnationMin);
    FIELD(m_ulPremRealmLevelMin);
    FIELD(m_ulGivenItems);
    FIELD(m_ulTeamMemsWanted);
    FIELD(m_ulPremise_Cotask);
    FIELD(m_ulCoTaskCond);
    FIELD(m_ulMutexTaskCount);
    FIELD(m_ulMutexTasks);
    FIELD(m_lSkillLev);
    FIELD(m_DynTaskType);
    FIELD(m_ulSpecialAward);
    FIELD(m_bTeamwork);
    FIELD(m_fTeammateDist);
    FIELD(m_fSuccDist);
    FIELD(m_fRcvMemDist);
    FIELD(m_bCntByMemPos);
    FIELD(m_fCntMemDist);
    FIELD(m_bAllSucc);
    FIELD(m_bCoupleOnly);
    FIELD(m_bDistinguishedOcc);
    FIELD(m_TeamMemsWanted);
    FIELD(m_bShowByTeam);
    FIELD(m_bPremNeedComp);
    FIELD(m_nPremExp1AndOrExp2);
    FIELD(m_Prem1KeyValue);
    FIELD(m_Prem2KeyValue);
    FIELD(m_bPremCheckForce);
    FIELD(m_iPremForce);
    FIELD(m_iPremForceActivityLevel);
    FIELD(m_bShowByForceActivityLevel);
    FIELD(m_bPremIsKing);
    FIELD(m_bShowByKing);
    FIELD(m_bPremNotInTeam);
    FIELD(m_bShowByNotInTeam);
    FIELD(m_iPremTitleNumTotal);
    FIELD(m_iPremTitleNumRequired);
    FIELD(m_PremTitles);
    FIELD(m_bShowByTitle);
    FIELD(m_iPremHistoryStageIndex);
    FIELD(m_ulPremGeneralCardCount);
    FIELD(m_ulPremIconStateID);
#ifdef VIP
    FIELD(m_iVIPLevelMin);
    FIELD(m_iVIPLevelMax);
    FIELD(m_bShowByVIPLevel);
#endif
    FIELD(m_enumMethod);
    FIELD(m_ulPlayerWanted);
    FIELD(m_ulMonsterWanted);
    FIELD(m_ulItemsWanted);
    FIELD(m_Award_S);
    return 0;
}
