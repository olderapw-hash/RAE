using System;
using System.IO;
using System.Linq;
using tasks;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        int id;
        if (args.Length != 2 || !File.Exists(args[0]) || !int.TryParse(args[1], out id))
        {
            Console.Error.WriteLine("Uso: TasksInspector <tasks.data> <task_id>");
            return 2;
        }

        new CommonStorage(new string[0]);
        TASKS.LoadImageList();
        TASKS.InitTaskTypes();
        TASKS_PROPS.LoadHints();
        TASKS all = new TASKS(args[0], false, new ELEMENTS_REFERENCES());
        if (!all.FileLoaded)
        {
            Console.Error.WriteLine("LOAD_FAILED version={0} count={1}", all.version, all.Count);
            return 3;
        }

        ATaskTempl task = all.QuestsArray.FirstOrDefault(q => q != null && q.ID == id);
        if (task == null)
        {
            Console.Error.WriteLine("NOT_FOUND id={0}", id);
            return 4;
        }

        Print(task, "ROOT");
        if (task.pSub != null)
        {
            for (int i = 0; i < task.pSub.Length; i++)
                if (task.pSub[i] != null) Print(task.pSub[i], "SUB" + i);
        }
        return 0;
    }

    private static void Print(ATaskTempl t, string scope)
    {
        Console.WriteLine("{0} id={1} name=\"{2}\"", scope, t.ID, Clean(t.Name));
        Console.WriteLine("FLAGS teamwork={0} rcv_by_team={1} check_teammate={2} prem_not_in_team={3} show_by_team={4} show_by_not_in_team={5} trans_to={6}",
            t.m_bTeamwork, t.m_bRcvByTeam, t.m_bCheckTeammate, t.m_bPremNotInTeam, t.m_bShowByTeam, t.m_bShowByNotInTeam, t.m_bTransTo);
        Console.WriteLine("LEVEL min={0} max={1} reinc_min={2} reinc_max={3} realm_min={4} realm_max={5}",
            t.m_ulPremise_Lev_Min, t.m_ulPremise_Lev_Max, t.m_ulPremReincarnationMin, t.m_ulPremReincarnationMax, t.m_ulPremRealmLevelMin, t.m_ulPremRealmLevelMax);
        Console.WriteLine("WORLD delv={0} enter={1} trans={2} trans_pos={3},{4},{5}",
            t.m_ulDelvWorld, t.m_ulEnterRegionWorld, t.m_ulTransWldId, t.m_TransPt.v[0], t.m_TransPt.v[1], t.m_TransPt.v[2]);
        Console.WriteLine("NPC delv={0} award={1} max_receiver={2} team_wanted_count={3}",
            t.m_ulDelvNPC, t.m_ulAwardNPC, t.m_ulMaxReceiver, t.m_TeamMemsWanted == null ? 0 : t.m_TeamMemsWanted.Length);
        if (t.m_TeamMemsWanted != null)
        {
            for (int i = 0; i < t.m_TeamMemsWanted.Length; i++)
            {
                TEAM_MEM_WANTED m = t.m_TeamMemsWanted[i];
                Console.WriteLine("TEAM[{0}] level={1}-{2} count={3}-{4} race={5} occ={6} gender={7} task={8}", i,
                    m.m_ulLevelMin, m.m_ulLevelMax, m.m_ulMinCount, m.m_ulMaxCount, m.m_ulRace, m.m_ulOccupation, m.m_ulGender, m.m_ulTask);
            }
        }
    }

    private static string Clean(string value)
    {
        return (value ?? string.Empty).Replace("\r", " ").Replace("\n", " ").Replace("\"", "'");
    }
}
