using System.Runtime.CompilerServices;
using Sekai.CustomProfile;

namespace MessagePack.Formatters.Sekai.CustomProfile
{
	public sealed class GenerateStoryFavoriteDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.CustomProfile.GenerateStoryFavoriteData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.CustomProfile.GenerateStoryFavoriteData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.shareNo);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.storyType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.storyId);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.comment, formatterResolver);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isSpoiler);
		}

		public global::Sekai.CustomProfile.GenerateStoryFavoriteData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.CustomProfile.GenerateStoryFavoriteData generateStoryFavoriteData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				generateStoryFavoriteData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int shareNo;
				string storyType;
				int storyId;
				string comment;
				bool isSpoiler;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					shareNo = 0;
					storyType = null;
					storyId = 0;
					comment = null;
					isSpoiler = false;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 4u)
						{
							switch (num3)
							{
							case 4:
								isSpoiler = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num4, out readSize);
								break;
							case 3:
								comment = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							case 2:
								storyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 1:
								storyType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num4, formatterResolver, out readSize);
								break;
							default:
								shareNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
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
					shareNo = 0;
					storyType = null;
					storyId = 0;
					comment = null;
					isSpoiler = false;
				}
				readSize = num6 - offset;
				generateStoryFavoriteData = new global::Sekai.CustomProfile.GenerateStoryFavoriteData();
				generateStoryFavoriteData.shareNo = shareNo;
				generateStoryFavoriteData.storyType = storyType;
				generateStoryFavoriteData.storyId = storyId;
				generateStoryFavoriteData.comment = comment;
				generateStoryFavoriteData.isSpoiler = isSpoiler;
			}
			return generateStoryFavoriteData;
		}
	}
}
