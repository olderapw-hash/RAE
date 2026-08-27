#define private public
#include "TaskLoader.h"
#undef private
#include <cstddef>
#include <iostream>

#define FIELD(name) std::cout << #name << '=' << offsetof(TaskPreloader, task.name) << '\n'
#define SIZE(name) std::cout << "sizeof_" #name << '=' << sizeof(name) << '\n'

int main()
{
    std::cout << "task_size=" << sizeof(TaskPreloader().task) << '\n';
    FIELD(m_ID); FIELD(m_szName); FIELD(m_ulType); FIELD(m_ulTimetable);
    FIELD(m_ulChangeKeyCnt); FIELD(x_PersonChangeKeyCnt); FIELD(x_HistoryChangeKeyCnt);
    FIELD(m_ulPQExpCnt); FIELD(m_ulMonsterContribCnt); FIELD(x_PropMonsterSummonedCnt);
    FIELD(m_ulDelvRegionCnt); FIELD(m_ulEnterRegionCnt); FIELD(m_ulLeaveRegionCnt);
    FIELD(m_ulDelvNPC); FIELD(m_ulAwardNPC); FIELD(m_ulPremise_Lev_Min); FIELD(m_ulPremise_Lev_Max);
    FIELD(m_ulPremItems); FIELD(m_ulGivenItems); FIELD(m_ulTeamMemsWanted);
    FIELD(m_iPremTitleNumTotal); FIELD(m_ulMonsterWanted); FIELD(m_ulPlayerWanted); FIELD(m_ulItemsWanted);
    FIELD(m_ulExpCnt); FIELD(m_ulTaskCharCnt); FIELD(x_PersonExpCnt); FIELD(x_PersonTaskCharCnt);
    FIELD(x_HistoryExpCnt); FIELD(x_HistoryTaskCharCnt); FIELD(m_ulReachSiteCnt); FIELD(m_ulLeaveSiteCnt);
    FIELD(m_ulHomeItemsWanted); FIELD(x_TaskEventMonsterCount); FIELD(x_TaskEventMineCount);
    FIELD(x_TaskEventTaskCount); FIELD(x_TMBindCarrierId); FIELD(m_ulParent);
    FIELD(x_CombinedSwitches); FIELD(x_SpecialParametersCount);
    SIZE(task_tm); SIZE(TASK_EXPRESSION); SIZE(MONSTERS_CONTRIB); SIZE(Task_Region);
    SIZE(ITEM_WANTED); SIZE(TEAM_MEM_WANTED); SIZE(MONSTER_WANTED); SIZE(PLAYER_WANTED);
    SIZE(HOME_ITEM_WANTED); SIZE(EVENT_TASK_DATA); SIZE(MONSTERS_SUMMONED);
    return 0;
}
