using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MasterVirtualLiveCheerPointRewardFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MasterVirtualLiveCheerPointReward>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterVirtualLiveCheerPointRewardFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "virtualLiveId", 1 },
				{ "startThreshold", 2 },
				{ "endThreshold", 3 },
				{ "resourceBoxId", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("virtualLiveId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("startThreshold"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("endThreshold"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MasterVirtualLiveCheerPointReward value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.virtualLiveId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.startThreshold);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.endThreshold);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
		}

		public global::Sekai.MasterVirtualLiveCheerPointReward Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.MasterVirtualLiveCheerPointReward masterVirtualLiveCheerPointReward;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterVirtualLiveCheerPointReward = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int virtualLiveId;
				int startThreshold;
				int endThreshold;
				int resourceBoxId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					virtualLiveId = 0;
					startThreshold = 0;
					endThreshold = 0;
					resourceBoxId = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								endThreshold = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								startThreshold = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								virtualLiveId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					id = 0;
					virtualLiveId = 0;
					startThreshold = 0;
					endThreshold = 0;
					resourceBoxId = 0;
				}
				readSize = num6 - offset;
				masterVirtualLiveCheerPointReward = new global::Sekai.MasterVirtualLiveCheerPointReward();
				masterVirtualLiveCheerPointReward.id = id;
				masterVirtualLiveCheerPointReward.virtualLiveId = virtualLiveId;
				masterVirtualLiveCheerPointReward.startThreshold = startThreshold;
				masterVirtualLiveCheerPointReward.endThreshold = endThreshold;
				masterVirtualLiveCheerPointReward.resourceBoxId = resourceBoxId;
			}
			return masterVirtualLiveCheerPointReward;
		}
	}
}
