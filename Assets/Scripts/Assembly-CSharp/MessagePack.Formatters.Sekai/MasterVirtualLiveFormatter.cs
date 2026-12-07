using System;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterVirtualLiveFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterVirtualLive>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterVirtualLiveFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "seq", 1 },
				{ "name", 2 },
				{ "archiveReleaseConditionId", 3 },
				{ "assetbundleName", 4 },
				{ "startAt", 5 },
				{ "endAt", 6 },
				{ "virtualLiveType", 7 },
				{ "virtualLivePlatform", 8 },
				{ "screenMvMusicVocalId", 9 },
				{ "rankingAnnounceAt", 10 },
				{ "virtualLiveSetlists", 11 },
				{ "virtualLiveSchedules", 12 },
				{ "virtualLiveBeginnerSchedules", 13 },
				{ "virtualLiveCharacters", 14 },
				{ "virtualLiveRewards", 15 },
				{ "virtualLiveCheerPointRewards", 16 },
				{ "virtualLiveTotalCheerPointRewards", 17 },
				{ "virtualLiveTotalCheerPointSurplusReward", 18 },
				{ "virtualLiveWaitingRoom", 19 },
				{ "virtualItems", 20 },
				{ "virtualLiveVirtualItemOverrideCost", 21 },
				{ "virtualLiveAppeals", 22 },
				{ "virtualLiveBackgroundMusics", 23 },
				{ "virtualLiveInformation", 24 },
				{ "subGameCharacterPenlightColorGroupId", 25 },
				{ "virtualLiveGroupId", 26 }
			};
			____stringByteKeys = new byte[27][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("archiveReleaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLivePlatform"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("screenMvMusicVocalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rankingAnnounceAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveSetlists"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveSchedules"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveBeginnerSchedules"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCharacters"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerPointRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTotalCheerPointRewards"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTotalCheerPointSurplusReward"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveWaitingRoom"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveVirtualItemOverrideCost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveAppeals"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveBackgroundMusics"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveInformation"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("subGameCharacterPenlightColorGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveGroupId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterVirtualLive value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 27) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.archiveReleaseConditionId, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLivePlatform, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.screenMvMusicVocalId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.rankingAnnounceAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveSetlist[]>().Serialize(ref bytes, num, value.virtualLiveSetlists, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveSchedule[]>().Serialize(ref bytes, num, value.virtualLiveSchedules, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveBeginnerSchedule[]>().Serialize(ref bytes, num, value.virtualLiveBeginnerSchedules, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCharacter[]>().Serialize(ref bytes, num, value.virtualLiveCharacters, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveReward[]>().Serialize(ref bytes, num, value.virtualLiveRewards, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[16]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerPointReward[]>().Serialize(ref bytes, num, value.virtualLiveCheerPointRewards, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[17]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward[]>().Serialize(ref bytes, num, value.virtualLiveTotalCheerPointRewards, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[18]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointSurplusReward>().Serialize(ref bytes, num, value.virtualLiveTotalCheerPointSurplusReward, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[19]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.VirtualLiveWaitingRoom>().Serialize(ref bytes, num, value.virtualLiveWaitingRoom, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[20]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItem[]>().Serialize(ref bytes, num, value.virtualItems, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[21]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterVirtualLiveVirtualItemOverrideCost>().Serialize(ref bytes, num, value.virtualLiveVirtualItemOverrideCost, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[22]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveAppeal[]>().Serialize(ref bytes, num, value.virtualLiveAppeals, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[23]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveBackgroundMusic[]>().Serialize(ref bytes, num, value.virtualLiveBackgroundMusics, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[24]);
				num += formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveInformation>().Serialize(ref bytes, num, value.virtualLiveInformation, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[25]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.subGameCharacterPenlightColorGroupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[26]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveGroupId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterVirtualLive Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterVirtualLive masterVirtualLive;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterVirtualLive = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int virtualLiveGroupId;
				int subGameCharacterPenlightColorGroupId;
				global::Sekai.MasterVirtualLiveInformation virtualLiveInformation;
				global::Sekai.MasterVirtualLiveBackgroundMusic[] virtualLiveBackgroundMusics;
				global::Sekai.MasterVirtualLiveAppeal[] virtualLiveAppeals;
				global::Sekai.ApiData.MasterVirtualLiveVirtualItemOverrideCost virtualLiveVirtualItemOverrideCost;
				global::Sekai.MasterVirtualItem[] virtualItems;
				global::Sekai.VirtualLiveWaitingRoom virtualLiveWaitingRoom;
				global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointSurplusReward virtualLiveTotalCheerPointSurplusReward;
				global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward[] virtualLiveTotalCheerPointRewards;
				global::Sekai.MasterVirtualLiveCheerPointReward[] virtualLiveCheerPointRewards;
				global::Sekai.MasterVirtualLiveReward[] virtualLiveRewards;
				global::Sekai.MasterVirtualLiveCharacter[] virtualLiveCharacters;
				global::Sekai.MasterVirtualLiveBeginnerSchedule[] virtualLiveBeginnerSchedules;
				global::Sekai.MasterVirtualLiveSchedule[] virtualLiveSchedules;
				global::Sekai.MasterVirtualLiveSetlist[] virtualLiveSetlists;
				long rankingAnnounceAt;
				int screenMvMusicVocalId;
				string virtualLivePlatform;
				string virtualLiveType;
				long endAt;
				long startAt;
				string assetbundleName;
				int? archiveReleaseConditionId;
				string name;
				int seq;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					virtualLiveGroupId = 0;
					subGameCharacterPenlightColorGroupId = 0;
					virtualLiveInformation = null;
					virtualLiveBackgroundMusics = null;
					virtualLiveAppeals = null;
					virtualLiveVirtualItemOverrideCost = null;
					virtualItems = null;
					virtualLiveWaitingRoom = null;
					virtualLiveTotalCheerPointSurplusReward = null;
					virtualLiveTotalCheerPointRewards = null;
					virtualLiveCheerPointRewards = null;
					virtualLiveRewards = null;
					virtualLiveCharacters = null;
					virtualLiveBeginnerSchedules = null;
					virtualLiveSchedules = null;
					virtualLiveSetlists = null;
					rankingAnnounceAt = 0L;
					screenMvMusicVocalId = 0;
					virtualLivePlatform = null;
					virtualLiveType = null;
					endAt = 0L;
					startAt = 0L;
					assetbundleName = null;
					archiveReleaseConditionId = null;
					name = null;
					seq = 0;
					id = 0;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 26u)
						{
							switch (value)
							{
							case 26:
								virtualLiveGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 25:
								subGameCharacterPenlightColorGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 24:
								virtualLiveInformation = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveInformation>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 23:
								virtualLiveBackgroundMusics = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveBackgroundMusic[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 22:
								virtualLiveAppeals = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveAppeal[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 21:
								virtualLiveVirtualItemOverrideCost = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterVirtualLiveVirtualItemOverrideCost>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 20:
								virtualItems = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualItem[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 19:
								virtualLiveWaitingRoom = formatterResolver.GetFormatterWithVerify<global::Sekai.VirtualLiveWaitingRoom>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 18:
								virtualLiveTotalCheerPointSurplusReward = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointSurplusReward>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 17:
								virtualLiveTotalCheerPointRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterVirtualLiveTotalCheerPointReward[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 16:
								virtualLiveCheerPointRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCheerPointReward[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 15:
								virtualLiveRewards = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveReward[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 14:
								virtualLiveCharacters = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveCharacter[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 13:
								virtualLiveBeginnerSchedules = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveBeginnerSchedule[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 12:
								virtualLiveSchedules = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveSchedule[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								virtualLiveSetlists = formatterResolver.GetFormatterWithVerify<global::Sekai.MasterVirtualLiveSetlist[]>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								rankingAnnounceAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 9:
								screenMvMusicVocalId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 8:
								virtualLivePlatform = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								virtualLiveType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 5:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							case 4:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								archiveReleaseConditionId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					virtualLiveGroupId = 0;
					subGameCharacterPenlightColorGroupId = 0;
					virtualLiveInformation = null;
					virtualLiveBackgroundMusics = null;
					virtualLiveAppeals = null;
					virtualLiveVirtualItemOverrideCost = null;
					virtualItems = null;
					virtualLiveWaitingRoom = null;
					virtualLiveTotalCheerPointSurplusReward = null;
					virtualLiveTotalCheerPointRewards = null;
					virtualLiveCheerPointRewards = null;
					virtualLiveRewards = null;
					virtualLiveCharacters = null;
					virtualLiveBeginnerSchedules = null;
					virtualLiveSchedules = null;
					virtualLiveSetlists = null;
					rankingAnnounceAt = 0L;
					screenMvMusicVocalId = 0;
					virtualLivePlatform = null;
					virtualLiveType = null;
					endAt = 0L;
					startAt = 0L;
					assetbundleName = null;
					archiveReleaseConditionId = null;
					name = null;
					seq = 0;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterVirtualLive = new global::Sekai.MasterVirtualLive();
				masterVirtualLive.id = id;
				masterVirtualLive.seq = seq;
				masterVirtualLive.name = name;
				masterVirtualLive.archiveReleaseConditionId = archiveReleaseConditionId;
				masterVirtualLive.assetbundleName = assetbundleName;
				masterVirtualLive.startAt = startAt;
				masterVirtualLive.endAt = endAt;
				masterVirtualLive.virtualLiveType = virtualLiveType;
				masterVirtualLive.virtualLivePlatform = virtualLivePlatform;
				masterVirtualLive.screenMvMusicVocalId = screenMvMusicVocalId;
				masterVirtualLive.rankingAnnounceAt = rankingAnnounceAt;
				masterVirtualLive.virtualLiveSetlists = virtualLiveSetlists;
				masterVirtualLive.virtualLiveSchedules = virtualLiveSchedules;
				masterVirtualLive.virtualLiveBeginnerSchedules = virtualLiveBeginnerSchedules;
				masterVirtualLive.virtualLiveCharacters = virtualLiveCharacters;
				masterVirtualLive.virtualLiveRewards = virtualLiveRewards;
				masterVirtualLive.virtualLiveCheerPointRewards = virtualLiveCheerPointRewards;
				masterVirtualLive.virtualLiveTotalCheerPointRewards = virtualLiveTotalCheerPointRewards;
				masterVirtualLive.virtualLiveTotalCheerPointSurplusReward = virtualLiveTotalCheerPointSurplusReward;
				masterVirtualLive.virtualLiveWaitingRoom = virtualLiveWaitingRoom;
				masterVirtualLive.virtualItems = virtualItems;
				masterVirtualLive.virtualLiveVirtualItemOverrideCost = virtualLiveVirtualItemOverrideCost;
				masterVirtualLive.virtualLiveAppeals = virtualLiveAppeals;
				masterVirtualLive.virtualLiveBackgroundMusics = virtualLiveBackgroundMusics;
				masterVirtualLive.virtualLiveInformation = virtualLiveInformation;
				masterVirtualLive.subGameCharacterPenlightColorGroupId = subGameCharacterPenlightColorGroupId;
				masterVirtualLive.virtualLiveGroupId = virtualLiveGroupId;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterVirtualLive).OnAfterDeserialize();
			}
			return masterVirtualLive;
		}
	}
}
