using System.Runtime.CompilerServices;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class GenerateIconShapeDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.GenerateIconShapeData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.GenerateIconShapeData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.colorId);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.alpha);
		}

		public global::Sekai.CustomProfile.GenerateIconShapeData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.GenerateIconShapeData generateIconShapeData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				generateIconShapeData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int colorId;
				float alpha;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					id = 0;
					colorId = 0;
					alpha = 0f;
					int num5;
					while (true)
					{
						switch (num3)
						{
						case 0:
							id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
							break;
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
							colorId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
							break;
						case 2:
							alpha = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
							break;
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
					alpha = 0f;
				}
				readSize = num6 - offset;
				generateIconShapeData = new global::Sekai.CustomProfile.GenerateIconShapeData();
				generateIconShapeData.id = id;
				generateIconShapeData.colorId = colorId;
				generateIconShapeData.alpha = alpha;
			}
			return generateIconShapeData;
		}
	}
}
