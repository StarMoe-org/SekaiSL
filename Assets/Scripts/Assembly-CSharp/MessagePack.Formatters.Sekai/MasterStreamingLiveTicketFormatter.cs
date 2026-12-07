using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterStreamingLiveTicketFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterStreamingLiveTicket>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterStreamingLiveTicketFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "virtualLiveId", 1 },
				{ "virtualLiveTicketType", 2 },
				{ "name", 3 },
				{ "flavorText", 4 },
				{ "assetbundleName", 5 },
				{ "virtualLiveScheduleId", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveTicketType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("name"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("flavorText"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("assetbundleName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveScheduleId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterStreamingLiveTicket value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.virtualLiveTicketType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.name, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.flavorText, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetbundleName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.virtualLiveScheduleId, formatterResolver);
		}

		public global::Sekai.MasterStreamingLiveTicket Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterStreamingLiveTicket masterStreamingLiveTicket;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterStreamingLiveTicket = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? virtualLiveScheduleId;
				string assetbundleName;
				string flavorText;
				string name;
				string virtualLiveTicketType;
				int virtualLiveId;
				int id;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					virtualLiveScheduleId = null;
					assetbundleName = null;
					flavorText = null;
					name = null;
					virtualLiveTicketType = null;
					virtualLiveId = 0;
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
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								virtualLiveScheduleId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								assetbundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								flavorText = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								name = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								virtualLiveTicketType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								virtualLiveId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					virtualLiveScheduleId = null;
					assetbundleName = null;
					flavorText = null;
					name = null;
					virtualLiveTicketType = null;
					virtualLiveId = 0;
					id = 0;
					num8 = num9;
				}
				readSize = num8 - offset;
				masterStreamingLiveTicket = new global::Sekai.MasterStreamingLiveTicket();
				masterStreamingLiveTicket.id = id;
				masterStreamingLiveTicket.virtualLiveId = virtualLiveId;
				masterStreamingLiveTicket.virtualLiveTicketType = virtualLiveTicketType;
				masterStreamingLiveTicket.name = name;
				masterStreamingLiveTicket.flavorText = flavorText;
				masterStreamingLiveTicket.assetbundleName = assetbundleName;
				masterStreamingLiveTicket.virtualLiveScheduleId = virtualLiveScheduleId;
			}
			return masterStreamingLiveTicket;
		}
	}
}
