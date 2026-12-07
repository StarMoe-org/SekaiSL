using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserCharacterCostume3DRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserCharacterCostume3DRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCharacterCostume3DRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "headCostume3dId", 0 },
				{ "bodyCostume3dId", 1 },
				{ "hairCostume3dId", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("headCostume3dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bodyCostume3dId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("hairCostume3dId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserCharacterCostume3DRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.headCostume3dId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bodyCostume3dId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.hairCostume3dId);
		}

		public global::Sekai.UserCharacterCostume3DRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserCharacterCostume3DRequest userCharacterCostume3DRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCharacterCostume3DRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int headCostume3dId;
				int bodyCostume3dId;
				int hairCostume3dId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					headCostume3dId = 0;
					bodyCostume3dId = 0;
					hairCostume3dId = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
										goto IL_01f6;
									}
									headCostume3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
								else
								{
									bodyCostume3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
							}
							else
							{
								hairCostume3dId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01f6:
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
					headCostume3dId = 0;
					bodyCostume3dId = 0;
					hairCostume3dId = 0;
				}
				readSize = num6 - offset;
				userCharacterCostume3DRequest = new global::Sekai.UserCharacterCostume3DRequest();
				userCharacterCostume3DRequest.headCostume3dId = headCostume3dId;
				userCharacterCostume3DRequest.bodyCostume3dId = bodyCostume3dId;
				userCharacterCostume3DRequest.hairCostume3dId = hairCostume3dId;
			}
			return userCharacterCostume3DRequest;
		}
	}
}
