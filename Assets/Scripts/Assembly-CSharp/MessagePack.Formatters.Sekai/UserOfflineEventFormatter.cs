using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserOfflineEventFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserOfflineEvent>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserOfflineEventFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "offlineEventId", 0 },
				{ "name", 1 },
				{ "displayStartAt", 2 },
				{ "entryEvaluationStartAt", 3 },
				{ "entryEvaluationEndAt", 4 },
				{ "entryStartAt", 5 },
				{ "entryEndAt", 6 },
				{ "conditionContinuousBuyHighTierCount", 7 },
				{ "url", 8 },
				{ "offlineEventEntryStatus", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("offlineEventId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displayStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("entryEvaluationStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("entryEvaluationEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("entryStartAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("entryEndAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("conditionContinuousBuyHighTierCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("url"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("offlineEventEntryStatus")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserOfflineEvent value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.offlineEventId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.displayStartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.entryEvaluationStartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.entryEvaluationEndAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.entryStartAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.entryEndAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.conditionContinuousBuyHighTierCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.url, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.offlineEventEntryStatus, formatterResolver);
		}

		public global::Sekai.UserOfflineEvent Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserOfflineEvent userOfflineEvent;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userOfflineEvent = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int offlineEventId;
				string name;
				long displayStartAt;
				long entryEvaluationStartAt;
				long entryEvaluationEndAt;
				long entryStartAt;
				long entryEndAt;
				int conditionContinuousBuyHighTierCount;
				string url;
				string offlineEventEntryStatus;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					offlineEventId = 0;
					name = null;
					displayStartAt = 0L;
					entryEvaluationStartAt = 0L;
					entryEvaluationEndAt = 0L;
					entryStartAt = 0L;
					entryEndAt = 0L;
					conditionContinuousBuyHighTierCount = 0;
					url = null;
					offlineEventEntryStatus = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								offlineEventEntryStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								url = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								conditionContinuousBuyHighTierCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 6:
								entryEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 5:
								entryStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 4:
								entryEvaluationEndAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 3:
								entryEvaluationStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								displayStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								offlineEventId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					offlineEventId = 0;
					name = null;
					displayStartAt = 0L;
					entryEvaluationStartAt = 0L;
					entryEvaluationEndAt = 0L;
					entryStartAt = 0L;
					entryEndAt = 0L;
					conditionContinuousBuyHighTierCount = 0;
					url = null;
					offlineEventEntryStatus = null;
				}
				readSize = num7 - offset;
				userOfflineEvent = new global::Sekai.UserOfflineEvent();
				userOfflineEvent.offlineEventId = offlineEventId;
				userOfflineEvent.name = name;
				userOfflineEvent.displayStartAt = displayStartAt;
				userOfflineEvent.entryEvaluationStartAt = entryEvaluationStartAt;
				userOfflineEvent.entryEvaluationEndAt = entryEvaluationEndAt;
				userOfflineEvent.entryStartAt = entryStartAt;
				userOfflineEvent.entryEndAt = entryEndAt;
				userOfflineEvent.conditionContinuousBuyHighTierCount = conditionContinuousBuyHighTierCount;
				userOfflineEvent.url = url;
				userOfflineEvent.offlineEventEntryStatus = offlineEventEntryStatus;
			}
			return userOfflineEvent;
		}
	}
}
