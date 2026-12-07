using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterSpecialSeasonFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterSpecialSeason>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterSpecialSeasonFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "specialSeasonType", 1 },
				{ "startAt", 2 },
				{ "endAt", 3 },
				{ "priority", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("specialSeasonType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("priority")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterSpecialSeason value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.specialSeasonType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.startAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.endAt);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.priority);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterSpecialSeason Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterSpecialSeason masterSpecialSeason;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterSpecialSeason = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string specialSeasonType;
				long startAt;
				long endAt;
				int priority;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					specialSeasonType = null;
					startAt = 0L;
					endAt = 0L;
					priority = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								priority = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								endAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								startAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								specialSeasonType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					specialSeasonType = null;
					startAt = 0L;
					endAt = 0L;
					priority = 0;
				}
				readSize = num7 - offset;
				masterSpecialSeason = new global::Sekai.MasterSpecialSeason();
				masterSpecialSeason.id = id;
				masterSpecialSeason.specialSeasonType = specialSeasonType;
				masterSpecialSeason.startAt = startAt;
				masterSpecialSeason.endAt = endAt;
				masterSpecialSeason.priority = priority;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterSpecialSeason).OnAfterDeserialize();
			}
			return masterSpecialSeason;
		}
	}
}
