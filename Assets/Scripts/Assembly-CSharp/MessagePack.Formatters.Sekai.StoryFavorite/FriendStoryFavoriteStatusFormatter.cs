using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.StoryFavorite;

namespace MessagePack.Formatters.Sekai.StoryFavorite
{
	public sealed class FriendStoryFavoriteStatusFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.StoryFavorite.FriendStoryFavoriteStatus>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public FriendStoryFavoriteStatusFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "storyId", 0 },
				{ "favoriteFriendNames", 1 },
				{ "isExistComment", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("storyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("favoriteFriendNames"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isExistComment")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.StoryFavorite.FriendStoryFavoriteStatus value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.storyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string[]>().Serialize(ref bytes, num, value.favoriteFriendNames, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isExistComment);
		}

		public global::Sekai.StoryFavorite.FriendStoryFavoriteStatus Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.StoryFavorite.FriendStoryFavoriteStatus friendStoryFavoriteStatus;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				friendStoryFavoriteStatus = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int storyId;
				string[] favoriteFriendNames;
				bool isExistComment;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					storyId = 0;
					favoriteFriendNames = null;
					isExistComment = false;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
										goto IL_0210;
									}
									storyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								}
								else
								{
									favoriteFriendNames = formatterResolver.GetFormatterWithVerify<string[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								isExistComment = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
							}
						}
						IL_0210:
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
					storyId = 0;
					favoriteFriendNames = null;
					isExistComment = false;
				}
				readSize = num7 - offset;
				friendStoryFavoriteStatus = new global::Sekai.StoryFavorite.FriendStoryFavoriteStatus();
				friendStoryFavoriteStatus.storyId = storyId;
				friendStoryFavoriteStatus.favoriteFriendNames = favoriteFriendNames;
				friendStoryFavoriteStatus.isExistComment = isExistComment;
			}
			return friendStoryFavoriteStatus;
		}
	}
}
