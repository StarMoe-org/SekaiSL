using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class CustomMusicScoreOfficialCreatorPublishedBookmarkResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public CustomMusicScoreOfficialCreatorPublishedBookmarkResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "customMusicScoreOfficialCreatorPublished", 0 },
				{ "bookmarkedAt", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreOfficialCreatorPublished"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("bookmarkedAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse>().Serialize(ref bytes, num, value.customMusicScoreOfficialCreatorPublished, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.bookmarkedAt);
		}

		public global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse customMusicScoreOfficialCreatorPublishedBookmarkResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				customMusicScoreOfficialCreatorPublishedBookmarkResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse customMusicScoreOfficialCreatorPublished;
				long bookmarkedAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					customMusicScoreOfficialCreatorPublished = null;
					bookmarkedAt = 0L;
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
							if (value != 0)
							{
								global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
								if (value != 1)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01dc;
								}
								bookmarkedAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
							}
							else
							{
								customMusicScoreOfficialCreatorPublished = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedResponse>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01dc:
						num6 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
						continue;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					customMusicScoreOfficialCreatorPublished = null;
					bookmarkedAt = 0L;
				}
				readSize = num7 - offset;
				customMusicScoreOfficialCreatorPublishedBookmarkResponse = new global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse();
				customMusicScoreOfficialCreatorPublishedBookmarkResponse.customMusicScoreOfficialCreatorPublished = customMusicScoreOfficialCreatorPublished;
				customMusicScoreOfficialCreatorPublishedBookmarkResponse.bookmarkedAt = bookmarkedAt;
			}
			return customMusicScoreOfficialCreatorPublishedBookmarkResponse;
		}
	}
}
