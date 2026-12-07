using System.Runtime.CompilerServices;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class GenerateTextDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.GenerateTextData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.GenerateTextData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.text, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fontId);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.align);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.fontSize);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.outlineSize);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.outlineColorId);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.fontColorId);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.lineSpacing);
		}

		public global::Sekai.CustomProfile.GenerateTextData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.GenerateTextData generateTextData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				generateTextData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string text;
				float fontSize;
				float outlineSize;
				float lineSpacing;
				int fontId;
				int align;
				int outlineColorId;
				int fontColorId;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					text = null;
					fontSize = 0f;
					outlineSize = 0f;
					lineSpacing = 0f;
					fontId = 0;
					align = 0;
					outlineColorId = 0;
					fontColorId = 0;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 7u)
						{
							switch (num3)
							{
							case 7:
								lineSpacing = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 6:
								fontColorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 5:
								outlineColorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 4:
								outlineSize = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 3:
								fontSize = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 2:
								align = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 1:
								fontId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							default:
								text = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num3 + 1 == num)
						{
							break;
						}
						num3++;
						num4 = num5 + num4;
					}
					num6 = num5 + num4;
				}
				else
				{
					num6 = num2 + offset;
					text = null;
					fontSize = 0f;
					outlineSize = 0f;
					lineSpacing = 0f;
					fontId = 0;
					align = 0;
					outlineColorId = 0;
					fontColorId = 0;
				}
				readSize = num6 - offset;
				generateTextData = new global::Sekai.CustomProfile.GenerateTextData();
				generateTextData.text = text;
				generateTextData.fontSize = fontSize;
				generateTextData.outlineSize = outlineSize;
				generateTextData.lineSpacing = lineSpacing;
				generateTextData.fontId = fontId;
				generateTextData.align = align;
				generateTextData.outlineColorId = outlineColorId;
				generateTextData.fontColorId = fontColorId;
			}
			return generateTextData;
		}
	}
}
