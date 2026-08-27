using System;
using System.IO;
using tasks;

internal static class Program
{
    private static int Main(string[] args)
    {
        int wanted = -1;
        bool searchWorld = args.Length == 2 && args[1] == "world197";
        if (args.Length != 2 || !File.Exists(args[0]) || (!searchWorld && !int.TryParse(args[1], out wanted))) return 2;
        using (FileStream stream = File.OpenRead(args[0]))
        using (BinaryReader reader = new BinaryReader(stream))
        {
            reader.ReadInt32();
            int version = reader.ReadInt32();
            int count = reader.ReadInt32();
            int[] offsets = new int[count];
            for (int i = 0; i < count; i++) offsets[i] = reader.ReadInt32();
            for (int i = 0; i < count; i++)
            {
                long end = i + 1 < count ? offsets[i + 1] : stream.Length;
                stream.Position = offsets[i];
                byte[] record = reader.ReadBytes((int)(end - offsets[i]));
                using (MemoryStream memory = new MemoryStream(record, false))
                using (BinaryReader recordReader = new BinaryReader(memory))
                {
                    ATaskTempl task = Task174ReferenceReader.Read(recordReader, version);
                    if (searchWorld)
                    {
                        Search(task, i, offsets[i], end, "ROOT");
                    }
                    else if (task.ID == wanted)
                    {
                        Print(task, i, offsets[i], end);
                        return 0;
                    }
                }
            }
            if (searchWorld) return 0;
            Console.Error.WriteLine("NOT_FOUND {0}", wanted);
            return 4;
        }
    }

    private static void Search(ATaskTempl t, int index, long start, long end, string scope)
    {
        if (t == null) return;
        string name = Clean(t.Name);
        bool textMatch = name.IndexOf("Crep", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Bibli", StringComparison.OrdinalIgnoreCase) >= 0;
        bool worldMatch = t.m_ulTransWldId == 197 || t.m_ulDelvWorld == 197 || t.m_ulEnterRegionWorld == 197 ||
            (t.m_Award_S != null && t.m_Award_S.m_ulTransWldId == 197) || (t.m_Award_F != null && t.m_Award_F.m_ulTransWldId == 197);
        if (textMatch || worldMatch)
        {
            Console.WriteLine("SEARCH index={0} scope={1} id={2} name=\"{3}\" world_match={4} premise_trans={5} award_s_trans={6} teamwork={7} prem_not_in_team={8} delv_npc={9}",
                index, scope, t.ID, name, worldMatch, t.m_ulTransWldId, t.m_Award_S == null ? -1 : t.m_Award_S.m_ulTransWldId,
                t.m_bTeamwork, t.m_bPremNotInTeam, t.m_ulDelvNPC);
        }
        if (t.pSub != null)
            for (int i = 0; i < t.pSub.Length; i++) Search(t.pSub[i], index, start, end, scope + "/SUB" + i);
    }

    private static void Print(ATaskTempl t, int index, long start, long end)
    {
        Console.WriteLine("TASK index={0} start={1} end={2} size={3} id={4} name=\"{5}\"", index, start, end, end - start, t.ID, Clean(t.Name));
        Console.WriteLine("FLAGS teamwork={0} rcv_by_team={1} check_teammate={2} prem_not_in_team={3} show_by_team={4} show_by_not_in_team={5} trans_to={6}",
            t.m_bTeamwork, t.m_bRcvByTeam, t.m_bCheckTeammate, t.m_bPremNotInTeam, t.m_bShowByTeam, t.m_bShowByNotInTeam, t.m_bTransTo);
        Console.WriteLine("REPEAT can_redo={0} avail_frequency={1} frequency_num={2} period_limit={3} account_limit={4}:{5} role_limit={6}",
            t.m_bCanRedo, t.m_bAvailFrequency, t.m_lFrequencyNum, t.m_lPeriodLimit, t.m_bAccountTaskLimit, t.m_ulAccountTaskLimitCnt, t.m_bRoleTaskLimit);
        Console.WriteLine("LEVEL min={0} max={1} reinc_min={2} reinc_max={3} realm_min={4} realm_max={5}",
            t.m_ulPremise_Lev_Min, t.m_ulPremise_Lev_Max, t.m_ulPremReincarnationMin, t.m_ulPremReincarnationMax, t.m_ulPremRealmLevelMin, t.m_ulPremRealmLevelMax);
        Console.WriteLine("WORLD delv={0} enter={1} trans={2} pos={3},{4},{5}", t.m_ulDelvWorld, t.m_ulEnterRegionWorld, t.m_ulTransWldId,
            t.m_TransPt.v[0], t.m_TransPt.v[1], t.m_TransPt.v[2]);
        Console.WriteLine("NPC delv={0} award={1} max_receiver={2} team_wanted_count={3} given_count={4} prem_count={5}",
            t.m_ulDelvNPC, t.m_ulAwardNPC, t.m_ulMaxReceiver, t.m_TeamMemsWanted == null ? 0 : t.m_TeamMemsWanted.Length,
            t.m_GivenItems == null ? 0 : t.m_GivenItems.Length, t.m_PremItems == null ? 0 : t.m_PremItems.Length);
        if (t.m_Award_S != null)
            Console.WriteLine("AWARD_S trans_world={0} trans_pos={1},{2},{3} gold={4} exp={5}", t.m_Award_S.m_ulTransWldId,
                t.m_Award_S.m_TransPt.v[0], t.m_Award_S.m_TransPt.v[1], t.m_Award_S.m_TransPt.v[2], t.m_Award_S.m_ulGoldNum, t.m_Award_S.m_ulExp);
    }

    private static string Clean(string value)
    {
        return (value ?? string.Empty).Replace("\r", " ").Replace("\n", " ").Replace("\"", "'");
    }
}
