using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterColorfulPassV2Formatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterColorfulPassV2>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterColorfulPassV2Formatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "name", 1 },
				{ "colorfulPassTier", 2 },
				{ "resourceBoxId", 3 },
				{ "presentSentence", 4 },
				{ "expireDays", 5 },
				{ "challengeLivePointRate", 6 },
				{ "livePointRate", 7 },
				{ "dailyPaidGachaSpinLimit", 8 },
				{ "dailyFreeGachaSpinLimit", 9 },
				{ "maxLiveBonusCount", 10 },
				{ "maxAutoPlayCount", 11 },
				{ "weeklyColorfulPassGachaSpinLimit", 12 },
				{ "isPriorityForOfflineEventEntry", 13 },
				{ "virtualItemRelationGroupId", 14 },
				{ "virtualLiveCheerMessageRelationGroupId", 15 }
			};
			____stringByteKeys = new byte[16][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorfulPassTier"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("presentSentence"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("expireDays"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLivePointRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("livePointRate"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("dailyPaidGachaSpinLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("dailyFreeGachaSpinLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("maxLiveBonusCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("maxAutoPlayCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("weeklyColorfulPassGachaSpinLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isPriorityForOfflineEventEntry"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualItemRelationGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageRelationGroupId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterColorfulPassV2 value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, 16) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.colorfulPassTier, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.presentSentence, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.expireDays);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.challengeLivePointRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.livePointRate);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.dailyPaidGachaSpinLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.dailyFreeGachaSpinLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxLiveBonusCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxAutoPlayCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.weeklyColorfulPassGachaSpinLimit);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[13]);
			num += global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isPriorityForOfflineEventEntry);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[14]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualItemRelationGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[15]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveCheerMessageRelationGroupId);
		}

		public global::Sekai.MasterColorfulPassV2 Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterColorfulPassV2 masterColorfulPassV;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterColorfulPassV = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string name;
				string colorfulPassTier;
				int resourceBoxId;
				string presentSentence;
				int expireDays;
				int challengeLivePointRate;
				int livePointRate;
				int dailyPaidGachaSpinLimit;
				int dailyFreeGachaSpinLimit;
				int maxLiveBonusCount;
				int maxAutoPlayCount;
				int weeklyColorfulPassGachaSpinLimit;
				bool isPriorityForOfflineEventEntry;
				int virtualItemRelationGroupId;
				int virtualLiveCheerMessageRelationGroupId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					name = null;
					colorfulPassTier = null;
					resourceBoxId = 0;
					presentSentence = null;
					expireDays = 0;
					challengeLivePointRate = 0;
					livePointRate = 0;
					dailyPaidGachaSpinLimit = 0;
					dailyFreeGachaSpinLimit = 0;
					maxLiveBonusCount = 0;
					maxAutoPlayCount = 0;
					weeklyColorfulPassGachaSpinLimit = 0;
					isPriorityForOfflineEventEntry = false;
					virtualItemRelationGroupId = 0;
					virtualLiveCheerMessageRelationGroupId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 15u)
						{
							switch (value)
							{
							case 15:
								virtualLiveCheerMessageRelationGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 14:
								virtualItemRelationGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 13:
								isPriorityForOfflineEventEntry = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 12:
								weeklyColorfulPassGachaSpinLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 11:
								maxAutoPlayCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 10:
								maxLiveBonusCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								dailyFreeGachaSpinLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 8:
								dailyPaidGachaSpinLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 7:
								livePointRate = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								challengeLivePointRate = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								expireDays = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								presentSentence = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								colorfulPassTier = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					name = null;
					colorfulPassTier = null;
					resourceBoxId = 0;
					presentSentence = null;
					expireDays = 0;
					challengeLivePointRate = 0;
					livePointRate = 0;
					dailyPaidGachaSpinLimit = 0;
					dailyFreeGachaSpinLimit = 0;
					maxLiveBonusCount = 0;
					maxAutoPlayCount = 0;
					weeklyColorfulPassGachaSpinLimit = 0;
					isPriorityForOfflineEventEntry = false;
					virtualItemRelationGroupId = 0;
					virtualLiveCheerMessageRelationGroupId = 0;
				}
				readSize = num7 - offset;
				masterColorfulPassV = new global::Sekai.MasterColorfulPassV2();
				masterColorfulPassV.id = id;
				masterColorfulPassV.name = name;
				masterColorfulPassV.colorfulPassTier = colorfulPassTier;
				masterColorfulPassV.resourceBoxId = resourceBoxId;
				masterColorfulPassV.presentSentence = presentSentence;
				masterColorfulPassV.expireDays = expireDays;
				masterColorfulPassV.challengeLivePointRate = challengeLivePointRate;
				masterColorfulPassV.livePointRate = livePointRate;
				masterColorfulPassV.dailyPaidGachaSpinLimit = dailyPaidGachaSpinLimit;
				masterColorfulPassV.dailyFreeGachaSpinLimit = dailyFreeGachaSpinLimit;
				masterColorfulPassV.maxLiveBonusCount = maxLiveBonusCount;
				masterColorfulPassV.maxAutoPlayCount = maxAutoPlayCount;
				masterColorfulPassV.weeklyColorfulPassGachaSpinLimit = weeklyColorfulPassGachaSpinLimit;
				masterColorfulPassV.isPriorityForOfflineEventEntry = isPriorityForOfflineEventEntry;
				masterColorfulPassV.virtualItemRelationGroupId = virtualItemRelationGroupId;
				masterColorfulPassV.virtualLiveCheerMessageRelationGroupId = virtualLiveCheerMessageRelationGroupId;
			}
			return masterColorfulPassV;
		}
	}
}
