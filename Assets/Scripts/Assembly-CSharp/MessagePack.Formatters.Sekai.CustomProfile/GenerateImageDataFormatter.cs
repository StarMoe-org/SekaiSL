using System.Runtime.CompilerServices;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class GenerateImageDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.GenerateImageData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.GenerateImageData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.assetBundleName, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.fileName, formatterResolver);
			return num - offset + formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.viewName, formatterResolver);
		}

		public global::Sekai.CustomProfile.GenerateImageData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.GenerateImageData generateImageData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				generateImageData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string assetBundleName;
				string fileName;
				string viewName;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					id = 0;
					assetBundleName = null;
					fileName = null;
					viewName = null;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								viewName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 2:
								fileName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 1:
								assetBundleName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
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
					id = 0;
					assetBundleName = null;
					fileName = null;
					viewName = null;
				}
				readSize = num6 - offset;
				generateImageData = new global::Sekai.CustomProfile.GenerateImageData();
				generateImageData.id = id;
				generateImageData.assetBundleName = assetBundleName;
				generateImageData.fileName = fileName;
				generateImageData.viewName = viewName;
			}
			return generateImageData;
		}
	}
}
