using System;
using System.Collections.Generic;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserPlayerFrameFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserPlayerFrame>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserPlayerFrameFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "playerFrameId", 0 },
				{ "playerFrameAttachStatus", 1 },
				{ "partsLayout", 2 },
				{ "editCount", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerFrameId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playerFrameAttachStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("partsLayout"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("editCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserPlayerFrame value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.playerFrameId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.playerFrameAttachStatus, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem>>().Serialize(ref bytes, num, value.partsLayout, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.editCount);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.UserPlayerFrame Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserPlayerFrame userPlayerFrame;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userPlayerFrame = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int playerFrameId;
				string playerFrameAttachStatus;
				global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem> partsLayout;
				int editCount;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					playerFrameId = 0;
					playerFrameAttachStatus = null;
					partsLayout = null;
					editCount = 0;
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
								editCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								partsLayout = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.PlayerFramePartsLayoutItem>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								playerFrameAttachStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								playerFrameId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					playerFrameId = 0;
					playerFrameAttachStatus = null;
					partsLayout = null;
					editCount = 0;
				}
				readSize = num7 - offset;
				userPlayerFrame = new global::Sekai.ApiData.UserPlayerFrame();
				userPlayerFrame.playerFrameId = playerFrameId;
				userPlayerFrame.playerFrameAttachStatus = playerFrameAttachStatus;
				userPlayerFrame.partsLayout = partsLayout;
				userPlayerFrame.editCount = editCount;
				userPlayerFrame.OnAfterDeserialize();
			}
			return userPlayerFrame;
		}
	}
}
