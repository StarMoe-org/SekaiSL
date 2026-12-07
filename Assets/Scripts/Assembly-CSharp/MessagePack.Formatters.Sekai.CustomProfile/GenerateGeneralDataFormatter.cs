using System.Runtime.CompilerServices;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class GenerateGeneralDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.GenerateGeneralData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.GenerateGeneralData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.resourceFolderPath, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fileName, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.viewName, formatterResolver);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.resourceID);
		}

		public global::Sekai.CustomProfile.GenerateGeneralData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.GenerateGeneralData generateGeneralData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				generateGeneralData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				string resourceFolderPath;
				string fileName;
				string viewName;
				int resourceID;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					resourceFolderPath = null;
					fileName = null;
					viewName = null;
					resourceID = 0;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								resourceID = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 2:
								viewName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 1:
								fileName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							default:
								resourceFolderPath = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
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
					resourceFolderPath = null;
					fileName = null;
					viewName = null;
					resourceID = 0;
				}
				readSize = num6 - offset;
				generateGeneralData = new global::Sekai.CustomProfile.GenerateGeneralData();
				generateGeneralData.resourceFolderPath = resourceFolderPath;
				generateGeneralData.fileName = fileName;
				generateGeneralData.viewName = viewName;
				generateGeneralData.resourceID = resourceID;
			}
			return generateGeneralData;
		}
	}
}
