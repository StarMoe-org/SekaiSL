using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class DebugUserResourceFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.DebugUserResource>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DebugUserResourceFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "resourceId", 0 },
				{ "subResourceId", 1 },
				{ "resourceType", 2 },
				{ "resourceLevel", 3 },
				{ "quantity", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("subResourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("quantity")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.DebugUserResource value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.subResourceId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.resourceType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceLevel);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.quantity);
		}

		public global::Sekai.ApiData.DebugUserResource Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.DebugUserResource debugUserResource;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				debugUserResource = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int resourceId;
				int subResourceId;
				string resourceType;
				int resourceLevel;
				int quantity;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					resourceId = 0;
					subResourceId = 0;
					resourceType = null;
					resourceLevel = 0;
					quantity = 0;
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
								quantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								resourceLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								resourceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								subResourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								resourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					resourceId = 0;
					subResourceId = 0;
					resourceType = null;
					resourceLevel = 0;
					quantity = 0;
				}
				readSize = num7 - offset;
				debugUserResource = new global::Sekai.ApiData.DebugUserResource();
				debugUserResource.resourceId = resourceId;
				debugUserResource.subResourceId = subResourceId;
				debugUserResource.resourceType = resourceType;
				debugUserResource.resourceLevel = resourceLevel;
				debugUserResource.quantity = quantity;
			}
			return debugUserResource;
		}
	}
}
