using System.IO;

namespace tasks;

public class SPECIAL_PARAMETERS
{
	public int UseItemIDsPointer;

	public int CompleteTaskIDsPointer;

	public int CompleteTaskIDsSpacePointer;

	public int[] ParameterTypes { get; set; } = new int[0];

	public int[] unk176 { get; set; } = new int[0];

	public int FailWhenGetOffCarrier { get; set; }

	public int TimeWhenRideCarrier { get; set; }

	public int GetOffCarrierID { get; set; }

	public int RideCarrierID { get; set; }

	public int UseItemTimes { get; set; }

	public int UseItemCount { get; set; }

	public int[] UseItemIDs { get; set; } = new int[0];

	public int CompleteTaskTimes { get; set; }

	public int CompleteTaskCount { get; set; }

	public int ByCompleteTask { get; set; }

	public int[] CompleteTaskIDs { get; set; } = new int[0];

	public int[] CompleteTaskIDsSpace { get; set; } = new int[0];

	public int Parameter9 { get; set; }

	public int need_story_book_collection { get; set; }

	public int story_book_collection_count { get; set; }

	internal static void Read(int version, BinaryReader br, int ParametersCount, SPECIAL_PARAMETERS SP, int m_ID)
	{
		SP.ParameterTypes = new int[ParametersCount];
		SP.unk176 = new int[ParametersCount];
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < ParametersCount; i++)
		{
			SP.ParameterTypes[i] = br.ReadInt32();
			switch (SP.ParameterTypes[i])
			{
			case 0:
				SP.FailWhenGetOffCarrier = br.ReadInt32();
				break;
			case 1:
				SP.TimeWhenRideCarrier = br.ReadInt32();
				break;
			case 2:
				SP.UseItemTimes = br.ReadInt32();
				break;
			case 3:
				SP.UseItemCount = br.ReadInt32();
				num = SP.UseItemCount;
				break;
			case 4:
				SP.UseItemIDsPointer = br.ReadInt32();
				break;
			case 5:
				SP.CompleteTaskTimes = br.ReadInt32();
				break;
			case 6:
				SP.CompleteTaskCount = br.ReadInt32();
				num2 = SP.CompleteTaskCount;
				break;
			case 7:
				SP.CompleteTaskIDsPointer = br.ReadInt32();
				break;
			case 8:
				SP.ByCompleteTask = br.ReadInt32();
				break;
			case 9:
				SP.Parameter9 = br.ReadInt32();
				break;
			case 10:
				SP.GetOffCarrierID = br.ReadInt32();
				break;
			case 11:
				SP.RideCarrierID = br.ReadInt32();
				break;
			case 12:
				SP.need_story_book_collection = br.ReadInt32();
				break;
			case 13:
				SP.story_book_collection_count = br.ReadInt32();
				break;
			case 14:
				SP.CompleteTaskIDsSpacePointer = br.ReadInt32();
				break;
			}
			if (version >= 176)
			{
				SP.unk176[i] = br.ReadInt32();
			}
		}
		if (num > 0)
		{
			SP.UseItemIDs = new int[num];
			for (int j = 0; j < num; j++)
			{
				SP.UseItemIDs[j] = br.ReadInt32();
			}
		}
		if (num2 <= 0)
		{
			return;
		}
		SP.CompleteTaskIDs = new int[num2];
		SP.CompleteTaskIDsSpace = new int[num2];
		for (int k = 0; k < num2; k++)
		{
			SP.CompleteTaskIDs[k] = br.ReadInt32();
		}
		if (version >= 153)
		{
			for (int l = 0; l < num2; l++)
			{
				SP.CompleteTaskIDsSpace[l] = br.ReadInt32();
			}
		}
	}

	internal static void Write(int version, BinaryWriter bw, int ParametersCount, SPECIAL_PARAMETERS SP, int m_ID)
	{
		for (int i = 0; i < ParametersCount; i++)
		{
			bw.Write(SP.ParameterTypes[i]);
			switch (SP.ParameterTypes[i])
			{
			case 0:
				bw.Write(SP.FailWhenGetOffCarrier);
				break;
			case 1:
				bw.Write(SP.TimeWhenRideCarrier);
				break;
			case 2:
				bw.Write(SP.UseItemTimes);
				break;
			case 3:
				bw.Write(SP.UseItemCount);
				break;
			case 4:
				bw.Write(SP.UseItemIDsPointer);
				break;
			case 5:
				bw.Write(SP.CompleteTaskTimes);
				break;
			case 6:
				bw.Write(SP.CompleteTaskCount);
				break;
			case 7:
				bw.Write(SP.CompleteTaskIDsPointer);
				break;
			case 8:
				bw.Write(SP.ByCompleteTask);
				break;
			case 9:
				bw.Write(SP.Parameter9);
				break;
			case 10:
				bw.Write(SP.GetOffCarrierID);
				break;
			case 11:
				bw.Write(SP.RideCarrierID);
				break;
			case 12:
				bw.Write(SP.need_story_book_collection);
				break;
			case 13:
				bw.Write(SP.story_book_collection_count);
				break;
			case 14:
				bw.Write(SP.CompleteTaskIDsSpacePointer);
				break;
			}
			if (version >= 176)
			{
				bw.Write(SP.unk176[i]);
			}
		}
		if (SP.UseItemIDs != null && SP.UseItemIDs.Length != 0)
		{
			for (int j = 0; j < SP.UseItemIDs.Length; j++)
			{
				bw.Write(SP.UseItemIDs[j]);
			}
		}
		if (SP.CompleteTaskIDs == null || SP.CompleteTaskIDs.Length == 0)
		{
			return;
		}
		for (int k = 0; k < SP.CompleteTaskIDs.Length; k++)
		{
			bw.Write(SP.CompleteTaskIDs[k]);
		}
		if (version >= 153 && SP.CompleteTaskIDsSpace != null && SP.CompleteTaskIDsSpace.Length != 0)
		{
			for (int l = 0; l < SP.CompleteTaskIDsSpace.Length; l++)
			{
				bw.Write(SP.CompleteTaskIDsSpace[l]);
			}
		}
	}
}
