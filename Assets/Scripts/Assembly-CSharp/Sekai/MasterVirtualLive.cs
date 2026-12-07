using System;
using System.Linq;
using CP;
using MessagePack;
using Sekai.ApiData;

namespace Sekai
{
	[global::MessagePack.MessagePackObjectAttribute(false)]
	public class MasterVirtualLive : global::MessagePack.IMessagePackSerializationCallbackReceiver
	{
		public const string V2_BANNER_PREFIX = "_v2";

		[global::MessagePack.KeyAttribute("id")]
		public int id;

		[global::MessagePack.KeyAttribute("seq")]
		public int seq;

		[global::MessagePack.KeyAttribute("name")]
		public string name;

		[global::MessagePack.KeyAttribute("archiveReleaseConditionId")]
		public int? archiveReleaseConditionId;

		[global::MessagePack.KeyAttribute("assetbundleName")]
		public string assetbundleName;

		[global::MessagePack.KeyAttribute("startAt")]
		public long startAt;

		[global::MessagePack.KeyAttribute("endAt")]
		public long endAt;

		[global::MessagePack.KeyAttribute("virtualLiveType")]
		public string virtualLiveType;

		[global::MessagePack.KeyAttribute("virtualLivePlatform")]
		public string virtualLivePlatform;

		[global::MessagePack.KeyAttribute("screenMvMusicVocalId")]
		public int screenMvMusicVocalId;

		[global::MessagePack.KeyAttribute("rankingAnnounceAt")]
		public long rankingAnnounceAt;

		[global::MessagePack.KeyAttribute("virtualLiveSetlists")]
		public MasterVirtualLiveSetlist[] virtualLiveSetlists;

		[global::MessagePack.KeyAttribute("virtualLiveSchedules")]
		public MasterVirtualLiveSchedule[] virtualLiveSchedules;

		[global::MessagePack.KeyAttribute("virtualLiveBeginnerSchedules")]
		public MasterVirtualLiveBeginnerSchedule[] virtualLiveBeginnerSchedules;

		[global::MessagePack.KeyAttribute("virtualLiveCharacters")]
		public MasterVirtualLiveCharacter[] virtualLiveCharacters;

		[global::MessagePack.KeyAttribute("virtualLiveRewards")]
		public MasterVirtualLiveReward[] virtualLiveRewards;

		[global::MessagePack.KeyAttribute("virtualLiveCheerPointRewards")]
		public MasterVirtualLiveCheerPointReward[] virtualLiveCheerPointRewards;

		[global::MessagePack.KeyAttribute("virtualLiveTotalCheerPointRewards")]
		public global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward[] virtualLiveTotalCheerPointRewards;

		[global::MessagePack.KeyAttribute("virtualLiveTotalCheerPointSurplusReward")]
		public global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointSurplusReward virtualLiveTotalCheerPointSurplusReward;

		[global::MessagePack.KeyAttribute("virtualLiveWaitingRoom")]
		public VirtualLiveWaitingRoom virtualLiveWaitingRoom;

		[global::MessagePack.KeyAttribute("virtualItems")]
		public MasterVirtualItem[] virtualItems;

		[global::MessagePack.KeyAttribute("virtualLiveVirtualItemOverrideCost")]
		public global::Sekai.ApiData.MasterVirtualLiveVirtualItemOverrideCost virtualLiveVirtualItemOverrideCost;

		[global::MessagePack.KeyAttribute("virtualLiveAppeals")]
		public MasterVirtualLiveAppeal[] virtualLiveAppeals;

		[global::MessagePack.KeyAttribute("virtualLiveBackgroundMusics")]
		public MasterVirtualLiveBackgroundMusic[] virtualLiveBackgroundMusics;

		[global::MessagePack.KeyAttribute("virtualLiveInformation")]
		public MasterVirtualLiveInformation virtualLiveInformation;

		[global::MessagePack.KeyAttribute("subGameCharacterPenlightColorGroupId")]
		public int subGameCharacterPenlightColorGroupId;

		[global::MessagePack.KeyAttribute("virtualLiveGroupId")]
		public int virtualLiveGroupId;

		

		

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime StartTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime EndTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::System.DateTime RankingAnnounceTime { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public MasterVirtualLiveSchedule[] SortedVirtualLiveSchedules { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward[] SortedVirtualLiveTotalCheerPointRewards { get; private set; }

		[global::MessagePack.IgnoreMemberAttribute]
		public bool IsGroupingVirtualLive => virtualLiveGroupId != 0;

		[global::MessagePack.IgnoreMemberAttribute]
		public bool HasAfterEvent => virtualLiveSchedules.Any((MasterVirtualLiveSchedule x) => x.isAfterEvent);

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
		{
			global::System.DateTime dateTime = TimeUtility.TimestampToDateTime(startAt);
			long timestamp = endAt;
			StartTime = dateTime;
			global::System.DateTime dateTime2 = TimeUtility.TimestampToDateTime(timestamp);
			long timestamp2 = rankingAnnounceAt;
			EndTime = dateTime2;
			RankingAnnounceTime = TimeUtility.TimestampToDateTime(timestamp2);
			
			SortedVirtualLiveSchedules = virtualLiveSchedules.OrderBy((MasterVirtualLiveSchedule schedule) => schedule.startAt).ToArray();
			
			global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward[] array = virtualLiveTotalCheerPointRewards;
			
			global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward[] array2 = array?.OrderBy((global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward reward) => reward.threshold).ToArray();
			if (array2 == null)
			{
				array2 = global::System.Array.Empty<global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward>();
			}
			SortedVirtualLiveTotalCheerPointRewards = array2;
		}

		public void UpdateVirtualLiveType()
		{
			
		}

		void global::MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		public string GetAppealText(string state)
		{
			MasterVirtualLiveAppeal[] array = virtualLiveAppeals;
			if (array != null)
			{
				int num = 4;
				long num2 = 4L;
				while (true)
				{
					int num3 = array.Length;
					if (num + -4 >= num3)
					{
						return string.Empty;
					}
					if ((uint)(num + -4) >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (array[(nint)(num2 + -4L)].virtualLiveStageStatus == state)
					{
						break;
					}
					array = virtualLiveAppeals;
					num++;
					num2++;
				}
				MasterVirtualLiveAppeal[] array2 = virtualLiveAppeals;
				if ((uint)(num + -4) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return array2[(nint)(num2 + -4L)].appealText;
			}
			return string.Empty;
		}
	}
}
