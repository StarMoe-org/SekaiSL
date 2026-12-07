using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class ResourceBoxDetailFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ResourceBoxDetail>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public ResourceBoxDetailFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "resourceBoxPurpose", 0 },
				{ "resourceBoxId", 1 },
				{ "seq", 2 },
				{ "resourceType", 3 },
				{ "resourceId", 4 },
				{ "resourceLevel", 5 },
				{ "resourceQuantity", 6 }
			};
			____stringByteKeys = new byte[7][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxPurpose"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceBoxId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("seq"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceLevel"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("resourceQuantity")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ResourceBoxDetail value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 7) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.resourceBoxPurpose, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceBoxId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.seq);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.resourceType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceLevel);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceQuantity);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ResourceBoxDetail Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ResourceBoxDetail resourceBoxDetail;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				resourceBoxDetail = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string resourceBoxPurpose;
				int resourceBoxId;
				int seq;
				string resourceType;
				int resourceId;
				int resourceLevel;
				int resourceQuantity;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					resourceBoxPurpose = null;
					resourceBoxId = 0;
					seq = 0;
					resourceType = null;
					resourceId = 0;
					resourceLevel = 0;
					resourceQuantity = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 6u)
						{
							switch (value)
							{
							case 6:
								resourceQuantity = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								resourceLevel = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								resourceId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								resourceType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								seq = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								resourceBoxId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								resourceBoxPurpose = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					resourceBoxPurpose = null;
					resourceBoxId = 0;
					seq = 0;
					resourceType = null;
					resourceId = 0;
					resourceLevel = 0;
					resourceQuantity = 0;
				}
				readSize = num7 - offset;
				resourceBoxDetail = new global::Sekai.ResourceBoxDetail();
				resourceBoxDetail.resourceBoxPurpose = resourceBoxPurpose;
				resourceBoxDetail.resourceBoxId = resourceBoxId;
				resourceBoxDetail.seq = seq;
				resourceBoxDetail.resourceType = resourceType;
				resourceBoxDetail.resourceId = resourceId;
				resourceBoxDetail.resourceLevel = resourceLevel;
				resourceBoxDetail.resourceQuantity = resourceQuantity;
				resourceBoxDetail.OnAfterDeserialize();
			}
			return resourceBoxDetail;
		}
	}
}
