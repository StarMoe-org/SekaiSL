using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterGachaBehaviorFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterGachaBehavior>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterGachaBehaviorFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gachaId", 1 },
				{ "groupId", 2 },
				{ "priority", 3 },
				{ "gachaBehaviorType", 4 },
				{ "costResourceType", 5 },
				{ "costResourceId", 6 },
				{ "costResourceQuantity", 7 },
				{ "spinCount", 8 },
				{ "executeLimit", 9 },
				{ "gachaExtraId", 10 },
				{ "resourceCategory", 11 },
				{ "gachaSpinnableType", 12 }
			};
			____stringByteKeys = new byte[13][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("groupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("priority"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBehaviorType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costResourceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costResourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costResourceQuantity"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("spinCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("executeLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaExtraId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceCategory"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaSpinnableType")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterGachaBehavior value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 13) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.groupId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.priority);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gachaBehaviorType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.costResourceType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.costResourceId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.costResourceQuantity, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.spinCount);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.executeLimit);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaExtraId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[11]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.resourceCategory, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[12]);
				return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.gachaSpinnableType, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterGachaBehavior Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterGachaBehavior masterGachaBehavior;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterGachaBehavior = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string gachaSpinnableType;
				string resourceCategory;
				int gachaExtraId;
				int executeLimit;
				int spinCount;
				int? costResourceQuantity;
				int costResourceId;
				string costResourceType;
				string gachaBehaviorType;
				int priority;
				int groupId;
				int gachaId;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					gachaSpinnableType = null;
					resourceCategory = null;
					gachaExtraId = 0;
					executeLimit = 0;
					spinCount = 0;
					costResourceQuantity = null;
					costResourceId = 0;
					costResourceType = null;
					gachaBehaviorType = null;
					priority = 0;
					groupId = 0;
					gachaId = 0;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 12u)
						{
							switch (value)
							{
							case 12:
								gachaSpinnableType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 11:
								resourceCategory = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 10:
								gachaExtraId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 9:
								executeLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 8:
								spinCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 7:
								costResourceQuantity = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								costResourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 5:
								costResourceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								gachaBehaviorType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								priority = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 2:
								groupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								gachaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					gachaSpinnableType = null;
					resourceCategory = null;
					gachaExtraId = 0;
					executeLimit = 0;
					spinCount = 0;
					costResourceQuantity = null;
					costResourceId = 0;
					costResourceType = null;
					gachaBehaviorType = null;
					priority = 0;
					groupId = 0;
					gachaId = 0;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterGachaBehavior = new global::Sekai.MasterGachaBehavior();
				masterGachaBehavior.id = id;
				masterGachaBehavior.gachaId = gachaId;
				masterGachaBehavior.groupId = groupId;
				masterGachaBehavior.priority = priority;
				masterGachaBehavior.gachaBehaviorType = gachaBehaviorType;
				masterGachaBehavior.costResourceType = costResourceType;
				masterGachaBehavior.costResourceId = costResourceId;
				masterGachaBehavior.costResourceQuantity = costResourceQuantity;
				masterGachaBehavior.spinCount = spinCount;
				masterGachaBehavior.executeLimit = executeLimit;
				masterGachaBehavior.gachaExtraId = gachaExtraId;
				masterGachaBehavior.resourceCategory = resourceCategory;
				masterGachaBehavior.gachaSpinnableType = gachaSpinnableType;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterGachaBehavior).OnAfterDeserialize();
			}
			return masterGachaBehavior;
		}
	}
}
