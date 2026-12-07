using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class CustomMusicScoreBookmarkListResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public CustomMusicScoreBookmarkListResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userCustomMusicScoreBookmarkList", 0 },
				{ "customMusicScoreOfficialCreatorBookmarkList", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScoreBookmarkList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("customMusicScoreOfficialCreatorBookmarkList")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse>>().Serialize(ref bytes, num, value.userCustomMusicScoreBookmarkList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse>>().Serialize(ref bytes, num, value.customMusicScoreOfficialCreatorBookmarkList, formatterResolver);
		}

		public global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse customMusicScoreBookmarkListResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				customMusicScoreBookmarkListResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse> userCustomMusicScoreBookmarkList;
				global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse> customMusicScoreOfficialCreatorBookmarkList;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userCustomMusicScoreBookmarkList = null;
					customMusicScoreOfficialCreatorBookmarkList = null;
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
							if (value != 1)
							{
								if (value != 0)
								{
									readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3);
									goto IL_01d9;
								}
								userCustomMusicScoreBookmarkList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedBookmarkResponse>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								customMusicScoreOfficialCreatorBookmarkList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.CustomMusicScoreOfficialCreatorPublishedBookmarkResponse>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_01d9:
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
					userCustomMusicScoreBookmarkList = null;
					customMusicScoreOfficialCreatorBookmarkList = null;
				}
				readSize = num7 - offset;
				customMusicScoreBookmarkListResponse = new global::Sekai.ApiData.CustomMusicScoreBookmarkListResponse();
				customMusicScoreBookmarkListResponse.userCustomMusicScoreBookmarkList = userCustomMusicScoreBookmarkList;
				customMusicScoreBookmarkListResponse.customMusicScoreOfficialCreatorBookmarkList = customMusicScoreOfficialCreatorBookmarkList;
			}
			return customMusicScoreBookmarkListResponse;
		}
	}
}
