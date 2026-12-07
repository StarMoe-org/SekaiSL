using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserAreaFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserArea>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserAreaFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "areaId", 0 },
				{ "actionSets", 1 },
				{ "areaItems", 2 },
				{ "userAreaStatus", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("actionSets"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("areaItems"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userAreaStatus")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserArea value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.areaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserActionSet[]>().Serialize(ref bytes, num, value.actionSets, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserAreaItem[]>().Serialize(ref bytes, num, value.areaItems, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserAreaStatus>().Serialize(ref bytes, num, value.userAreaStatus, formatterResolver);
		}

		public global::Sekai.UserArea Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserArea userArea;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userArea = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int areaId;
				global::Sekai.UserActionSet[] actionSets;
				global::Sekai.UserAreaItem[] areaItems;
				global::Sekai.UserAreaStatus userAreaStatus;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					areaId = 0;
					actionSets = null;
					areaItems = null;
					userAreaStatus = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								userAreaStatus = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAreaStatus>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								areaItems = formatterResolver.GetFormatterWithVerify<global::Sekai.UserAreaItem[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								actionSets = formatterResolver.GetFormatterWithVerify<global::Sekai.UserActionSet[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								areaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					areaId = 0;
					actionSets = null;
					areaItems = null;
					userAreaStatus = null;
				}
				readSize = num7 - offset;
				userArea = new global::Sekai.UserArea();
				userArea.areaId = areaId;
				userArea.actionSets = actionSets;
				userArea.areaItems = areaItems;
				userArea.userAreaStatus = userAreaStatus;
			}
			return userArea;
		}
	}
}
