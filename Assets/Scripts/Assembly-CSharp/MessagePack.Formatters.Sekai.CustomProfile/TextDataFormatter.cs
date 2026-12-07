using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class TextDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.TextData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public TextDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "objectData", 0 },
				{ "text", 1 },
				{ "fontId", 2 },
				{ "type", 3 },
				{ "colorId", 4 },
				{ "size", 5 },
				{ "outlineColorId", 6 },
				{ "outlineSize", 7 },
				{ "lineSpacing", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("objectData"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("text"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("fontId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("type"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("colorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("size"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("outlineColorId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("outlineSize"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lineSpacing")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.TextData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.ObjectData>().Serialize(ref bytes, num, value.objectData, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.text, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fontId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.type);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.colorId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.size);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.outlineColorId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.outlineSize);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.lineSpacing);
		}

		public global::Sekai.CustomProfile.TextData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.TextData textData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				textData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.CustomProfile.ObjectData objectData;
				string text;
				float size;
				float outlineSize;
				float lineSpacing;
				int fontId;
				int type;
				int colorId;
				int outlineColorId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					objectData = null;
					text = null;
					size = 0f;
					outlineSize = 0f;
					lineSpacing = 0f;
					fontId = 0;
					type = 0;
					colorId = 0;
					outlineColorId = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								lineSpacing = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 7:
								outlineSize = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 6:
								outlineColorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								size = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 4:
								colorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								type = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								fontId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								text = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								objectData = formatterResolver.GetFormatterWithVerify<global::Sekai.CustomProfile.ObjectData>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					objectData = null;
					text = null;
					size = 0f;
					outlineSize = 0f;
					lineSpacing = 0f;
					fontId = 0;
					type = 0;
					colorId = 0;
					outlineColorId = 0;
				}
				readSize = num7 - offset;
				textData = new global::Sekai.CustomProfile.TextData();
				textData.objectData = objectData;
				textData.text = text;
				textData.size = size;
				textData.outlineSize = outlineSize;
				textData.lineSpacing = lineSpacing;
				textData.fontId = fontId;
				textData.type = type;
				textData.colorId = colorId;
				textData.outlineColorId = outlineColorId;
			}
			return textData;
		}
	}
}
