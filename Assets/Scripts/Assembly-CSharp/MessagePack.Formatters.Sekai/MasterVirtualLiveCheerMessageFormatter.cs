using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterVirtualLiveCheerMessageFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterVirtualLiveCheerMessage>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterVirtualLiveCheerMessageFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "virtualLiveType", 1 },
				{ "resourceType", 2 },
				{ "fromCost", 3 },
				{ "toCost", 4 },
				{ "assetbundleName", 5 },
				{ "messageLengthLimit", 6 },
				{ "displaySec", 7 },
				{ "messageSize", 8 },
				{ "colorCode", 9 },
				{ "virtualLiveCheerMessageDisplayLimitId", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fromCost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("toCost"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("messageLengthLimit"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("displaySec"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("messageSize"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorCode"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveCheerMessageDisplayLimitId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterVirtualLiveCheerMessage value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.resourceType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fromCost);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.toCost);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.messageLengthLimit);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.displaySec);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.messageSize, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.colorCode, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveCheerMessageDisplayLimitId);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.MasterVirtualLiveCheerMessage Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterVirtualLiveCheerMessage masterVirtualLiveCheerMessage;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterVirtualLiveCheerMessage = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string virtualLiveType;
				string resourceType;
				int fromCost;
				int toCost;
				string assetbundleName;
				float displaySec;
				int messageLengthLimit;
				string messageSize;
				string colorCode;
				int virtualLiveCheerMessageDisplayLimitId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					virtualLiveType = null;
					resourceType = null;
					fromCost = 0;
					toCost = 0;
					assetbundleName = null;
					displaySec = 0f;
					messageLengthLimit = 0;
					messageSize = null;
					colorCode = null;
					virtualLiveCheerMessageDisplayLimitId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								virtualLiveCheerMessageDisplayLimitId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 9:
								colorCode = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 8:
								messageSize = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 7:
								displaySec = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 6:
								messageLengthLimit = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 4:
								toCost = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								fromCost = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								resourceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								virtualLiveType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					virtualLiveType = null;
					resourceType = null;
					fromCost = 0;
					toCost = 0;
					assetbundleName = null;
					displaySec = 0f;
					messageLengthLimit = 0;
					messageSize = null;
					colorCode = null;
					virtualLiveCheerMessageDisplayLimitId = 0;
				}
				readSize = num7 - offset;
				masterVirtualLiveCheerMessage = new global::Sekai.MasterVirtualLiveCheerMessage();
				masterVirtualLiveCheerMessage.id = id;
				masterVirtualLiveCheerMessage.virtualLiveType = virtualLiveType;
				masterVirtualLiveCheerMessage.resourceType = resourceType;
				masterVirtualLiveCheerMessage.fromCost = fromCost;
				masterVirtualLiveCheerMessage.toCost = toCost;
				masterVirtualLiveCheerMessage.assetbundleName = assetbundleName;
				masterVirtualLiveCheerMessage.displaySec = displaySec;
				masterVirtualLiveCheerMessage.messageLengthLimit = messageLengthLimit;
				masterVirtualLiveCheerMessage.messageSize = messageSize;
				masterVirtualLiveCheerMessage.colorCode = colorCode;
				masterVirtualLiveCheerMessage.virtualLiveCheerMessageDisplayLimitId = virtualLiveCheerMessageDisplayLimitId;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)masterVirtualLiveCheerMessage).OnAfterDeserialize();
			}
			return masterVirtualLiveCheerMessage;
		}
	}
}
