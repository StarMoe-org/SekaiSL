using System.Runtime.CompilerServices;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class GenerateShapeDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.GenerateShapeData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.GenerateShapeData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 6) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.colorId);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.outlineColorId);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.alpha);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.outlineAlpha);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.outlineSize);
		}

		public global::Sekai.CustomProfile.GenerateShapeData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.GenerateShapeData generateShapeData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				generateShapeData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int colorId;
				int outlineColorId;
				float alpha;
				float outlineAlpha;
				float outlineSize;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					id = 0;
					colorId = 0;
					outlineColorId = 0;
					alpha = 0f;
					outlineAlpha = 0f;
					outlineSize = 0f;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 5u)
						{
							switch (num3)
							{
							case 5:
								outlineSize = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 4:
								outlineAlpha = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 3:
								alpha = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								break;
							case 2:
								outlineColorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 1:
								colorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num == num3 + 1)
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
					id = 0;
					colorId = 0;
					outlineColorId = 0;
					alpha = 0f;
					outlineAlpha = 0f;
					outlineSize = 0f;
				}
				readSize = num6 - offset;
				generateShapeData = new global::Sekai.CustomProfile.GenerateShapeData();
				generateShapeData.id = id;
				generateShapeData.colorId = colorId;
				generateShapeData.outlineColorId = outlineColorId;
				generateShapeData.alpha = alpha;
				generateShapeData.outlineAlpha = outlineAlpha;
				generateShapeData.outlineSize = outlineSize;
			}
			return generateShapeData;
		}
	}
}
