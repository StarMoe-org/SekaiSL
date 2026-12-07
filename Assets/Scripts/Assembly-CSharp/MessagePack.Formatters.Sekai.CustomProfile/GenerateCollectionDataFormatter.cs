using System.Runtime.CompilerServices;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class GenerateCollectionDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.GenerateCollectionData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.GenerateCollectionData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
			int num2 = global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num + offset, value.id);
			return num2 + num + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num2 + (num + offset), value.targetId);
		}

		public global::Sekai.CustomProfile.GenerateCollectionData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.GenerateCollectionData generateCollectionData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				generateCollectionData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int targetId;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					id = 0;
					targetId = 0;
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
							targetId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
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
					targetId = 0;
				}
				readSize = num6 - offset;
				generateCollectionData = new global::Sekai.CustomProfile.GenerateCollectionData();
				generateCollectionData.id = id;
				generateCollectionData.targetId = targetId;
			}
			return generateCollectionData;
		}
	}
}
