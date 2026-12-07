using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterCardEpisodeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterCardEpisode>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterCardEpisodeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "cardId", 1 },
				{ "title", 2 },
				{ "scenarioId", 3 },
				{ "assetbundleName", 4 },
				{ "releaseConditionId", 5 },
				{ "power1BonusFixed", 6 },
				{ "power2BonusFixed", 7 },
				{ "power3BonusFixed", 8 },
				{ "rewarewardResourceBoxIdsrds", 9 },
				{ "costs", 10 },
				{ "cardEpisodePartType", 11 }
			};
			____stringByteKeys = new byte[12][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("title"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("scenarioId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("releaseConditionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power1BonusFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power2BonusFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("power3BonusFixed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("rewarewardResourceBoxIdsrds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costs"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("cardEpisodePartType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterCardEpisode value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.cardId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.title, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.scenarioId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.releaseConditionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.power1BonusFixed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.power2BonusFixed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.power3BonusFixed);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.rewardResourceBoxIds, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Serialize(ref bytes, num, value.costs, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.cardEpisodePartType, formatterResolver);
		}

		public global::Sekai.MasterCardEpisode Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterCardEpisode masterCardEpisode;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterCardEpisode = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int cardId;
				string title;
				string scenarioId;
				string assetbundleName;
				int releaseConditionId;
				int power1BonusFixed;
				int power2BonusFixed;
				int power3BonusFixed;
				int[] rewardResourceBoxIds;
				global::Sekai.UserResource[] costs;
				string cardEpisodePartType;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					cardId = 0;
					title = null;
					scenarioId = null;
					assetbundleName = null;
					releaseConditionId = 0;
					power1BonusFixed = 0;
					power2BonusFixed = 0;
					power3BonusFixed = 0;
					rewardResourceBoxIds = null;
					costs = null;
					cardEpisodePartType = null;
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
								cardEpisodePartType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 10:
								costs = formatterResolver.GetFormatterWithVerify<global::Sekai.UserResource[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 9:
								rewardResourceBoxIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								power3BonusFixed = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								power2BonusFixed = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								power1BonusFixed = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								releaseConditionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								scenarioId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								title = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								cardId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					cardId = 0;
					title = null;
					scenarioId = null;
					assetbundleName = null;
					releaseConditionId = 0;
					power1BonusFixed = 0;
					power2BonusFixed = 0;
					power3BonusFixed = 0;
					rewardResourceBoxIds = null;
					costs = null;
					cardEpisodePartType = null;
				}
				readSize = num7 - offset;
				masterCardEpisode = new global::Sekai.MasterCardEpisode();
				masterCardEpisode.id = id;
				masterCardEpisode.cardId = cardId;
				masterCardEpisode.title = title;
				masterCardEpisode.scenarioId = scenarioId;
				masterCardEpisode.assetbundleName = assetbundleName;
				masterCardEpisode.releaseConditionId = releaseConditionId;
				masterCardEpisode.power1BonusFixed = power1BonusFixed;
				masterCardEpisode.power2BonusFixed = power2BonusFixed;
				masterCardEpisode.power3BonusFixed = power3BonusFixed;
				masterCardEpisode.rewardResourceBoxIds = rewardResourceBoxIds;
				masterCardEpisode.costs = costs;
				masterCardEpisode.cardEpisodePartType = cardEpisodePartType;
			}
			return masterCardEpisode;
		}
	}
}
