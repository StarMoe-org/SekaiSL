using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.StoryFavorite;

namespace MessagePack.Formatters.Sekai.StoryFavorite
{
	public sealed class UserStoryFavoriteFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.StoryFavorite.UserStoryFavorite>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserStoryFavoriteFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "shareNo", 0 },
				{ "storyType", 1 },
				{ "storyId", 2 },
				{ "comment", 3 },
				{ "isSpoiler", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("shareNo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("comment"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isSpoiler")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.StoryFavorite.UserStoryFavorite value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.shareNo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.storyType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.storyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.comment, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isSpoiler);
		}

		public global::Sekai.StoryFavorite.UserStoryFavorite Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.StoryFavorite.UserStoryFavorite userStoryFavorite;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userStoryFavorite = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int shareNo;
				string storyType;
				int storyId;
				string comment;
				bool isSpoiler;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					shareNo = 0;
					storyType = null;
					storyId = 0;
					comment = null;
					isSpoiler = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 4u)
						{
							switch (value)
							{
							case 4:
								isSpoiler = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 3:
								comment = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								storyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								storyType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								shareNo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					shareNo = 0;
					storyType = null;
					storyId = 0;
					comment = null;
					isSpoiler = false;
				}
				readSize = num7 - offset;
				userStoryFavorite = new global::Sekai.StoryFavorite.UserStoryFavorite();
				userStoryFavorite.shareNo = shareNo;
				userStoryFavorite.storyType = storyType;
				userStoryFavorite.storyId = storyId;
				userStoryFavorite.comment = comment;
				userStoryFavorite.isSpoiler = isSpoiler;
			}
			return userStoryFavorite;
		}
	}
}
