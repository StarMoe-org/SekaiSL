using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.StoryFavorite;

namespace MessagePack.Formatters.Sekai.StoryFavorite
{
	public sealed class FriendStoryFavoriteCommentFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.StoryFavorite.FriendStoryFavoriteComment>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public FriendStoryFavoriteCommentFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "friendUserId", 0 },
				{ "friendName", 1 },
				{ "comment", 2 },
				{ "isSpoiler", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendUserId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("friendName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("comment"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isSpoiler")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.StoryFavorite.FriendStoryFavoriteComment value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.friendUserId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.friendName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.comment, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isSpoiler);
		}

		public global::Sekai.StoryFavorite.FriendStoryFavoriteComment Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.StoryFavorite.FriendStoryFavoriteComment friendStoryFavoriteComment;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				friendStoryFavoriteComment = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long friendUserId;
				string friendName;
				string comment;
				bool isSpoiler;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					friendUserId = 0L;
					friendName = null;
					comment = null;
					isSpoiler = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								isSpoiler = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								comment = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								friendName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								friendUserId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					friendUserId = 0L;
					friendName = null;
					comment = null;
					isSpoiler = false;
				}
				readSize = num7 - offset;
				friendStoryFavoriteComment = new global::Sekai.StoryFavorite.FriendStoryFavoriteComment();
				friendStoryFavoriteComment.friendUserId = friendUserId;
				friendStoryFavoriteComment.friendName = friendName;
				friendStoryFavoriteComment.comment = comment;
				friendStoryFavoriteComment.isSpoiler = isSpoiler;
			}
			return friendStoryFavoriteComment;
		}
	}
}
