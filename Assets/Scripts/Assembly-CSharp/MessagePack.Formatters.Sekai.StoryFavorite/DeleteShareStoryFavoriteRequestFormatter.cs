using System.Runtime.CompilerServices;
using Sekai.StoryFavorite;

namespace MessagePack.Formatters.Sekai.StoryFavorite
{
	public sealed class DeleteShareStoryFavoriteRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value != null)
			{
				return global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 0);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				return null;
			}
			int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
			int num2 = readSize;
			if (num >= 1)
			{
				int num3 = num2 + offset;
				int num4;
				while (true)
				{
					num4 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num3));
					if (num == 1)
					{
						break;
					}
					num3 = num4 + num3;
					num += -1;
				}
				readSize = num4 + num3 - offset;
				return new global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest();
			}
			readSize = num2 + offset - offset;
			return new global::Sekai.StoryFavorite.DeleteShareStoryFavoriteRequest();
		}
	}
}
