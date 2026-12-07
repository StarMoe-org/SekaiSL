using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterSpecialStoryEpisodeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterSpecialStoryEpisode>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterSpecialStoryEpisodeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "specialStoryId", 1 },
				{ "episodeNo", 2 },
				{ "title", 3 },
				{ "assetbundleName", 4 },
				{ "scenarioId", 5 },
				{ "releaseConditionId", 6 },
				{ "rewardResourceBoxIds", 7 },
				{ "isAbleSkip", 8 },
				{ "specialStoryEpisodeType", 9 },
				{ "specialStoryEpisodeTypeId", 10 },
				{ "isActionSetRefresh", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialStoryId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("episodeNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scenarioId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewardResourceBoxIds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isAbleSkip"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialStoryEpisodeType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialStoryEpisodeTypeId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isActionSetRefresh")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterSpecialStoryEpisode value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 12) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.specialStoryId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.episodeNo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scenarioId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.rewardResourceBoxIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isAbleSkip);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.specialStoryEpisodeType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.specialStoryEpisodeTypeId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isActionSetRefresh);
		}

		public global::Sekai.MasterSpecialStoryEpisode Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterSpecialStoryEpisode masterSpecialStoryEpisode;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterSpecialStoryEpisode = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int specialStoryId;
				int episodeNo;
				string title;
				string assetbundleName;
				string scenarioId;
				int releaseConditionId;
				int[] rewardResourceBoxIds;
				bool isAbleSkip;
				string specialStoryEpisodeType;
				int specialStoryEpisodeTypeId;
				bool isActionSetRefresh;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					specialStoryId = 0;
					episodeNo = 0;
					title = null;
					assetbundleName = null;
					scenarioId = null;
					releaseConditionId = 0;
					rewardResourceBoxIds = null;
					isAbleSkip = false;
					specialStoryEpisodeType = null;
					specialStoryEpisodeTypeId = 0;
					isActionSetRefresh = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 11u)
						{
							switch (value)
							{
							case 11:
								isActionSetRefresh = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 10:
								specialStoryEpisodeTypeId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								specialStoryEpisodeType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								isAbleSkip = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 7:
								rewardResourceBoxIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 6:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								scenarioId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								episodeNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								specialStoryId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					id = 0;
					specialStoryId = 0;
					episodeNo = 0;
					title = null;
					assetbundleName = null;
					scenarioId = null;
					releaseConditionId = 0;
					rewardResourceBoxIds = null;
					isAbleSkip = false;
					specialStoryEpisodeType = null;
					specialStoryEpisodeTypeId = 0;
					isActionSetRefresh = false;
				}
				readSize = num7 - offset;
				masterSpecialStoryEpisode = new global::Sekai.MasterSpecialStoryEpisode();
				masterSpecialStoryEpisode.id = id;
				masterSpecialStoryEpisode.specialStoryId = specialStoryId;
				masterSpecialStoryEpisode.episodeNo = episodeNo;
				masterSpecialStoryEpisode.title = title;
				masterSpecialStoryEpisode.assetbundleName = assetbundleName;
				masterSpecialStoryEpisode.scenarioId = scenarioId;
				masterSpecialStoryEpisode.releaseConditionId = releaseConditionId;
				masterSpecialStoryEpisode.rewardResourceBoxIds = rewardResourceBoxIds;
				masterSpecialStoryEpisode.isAbleSkip = isAbleSkip;
				masterSpecialStoryEpisode.specialStoryEpisodeType = specialStoryEpisodeType;
				masterSpecialStoryEpisode.specialStoryEpisodeTypeId = specialStoryEpisodeTypeId;
				masterSpecialStoryEpisode.isActionSetRefresh = isActionSetRefresh;
			}
			return masterSpecialStoryEpisode;
		}
	}
}
