using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserMultiLivePlayableCustomMusicScoreResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserMultiLivePlayableCustomMusicScoreResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "userCustomMusicScores", 1 },
				{ "officialCustomMusicScoreIds", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScores"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("officialCustomMusicScoreIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay>>().Serialize(ref bytes, num, value.userCustomMusicScores, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<string>>().Serialize(ref bytes, num, value.officialCustomMusicScoreIds, formatterResolver);
		}

		public global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponse userMultiLivePlayableCustomMusicScoreResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userMultiLivePlayableCustomMusicScoreResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay> userCustomMusicScores;
				global::System.Collections.Generic.List<string> officialCustomMusicScoreIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = 0L;
					userCustomMusicScores = null;
					officialCustomMusicScoreIds = null;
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
										goto IL_0225;
									}
									userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								}
								else
								{
									userCustomMusicScores = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScoreMiniDisplay>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								}
							}
							else
							{
								officialCustomMusicScoreIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<string>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
						}
						IL_0225:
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
					userId = 0L;
					userCustomMusicScores = null;
					officialCustomMusicScoreIds = null;
				}
				readSize = num7 - offset;
				userMultiLivePlayableCustomMusicScoreResponse = new global::Sekai.ApiData.UserMultiLivePlayableCustomMusicScoreResponse();
				userMultiLivePlayableCustomMusicScoreResponse.userId = userId;
				userMultiLivePlayableCustomMusicScoreResponse.userCustomMusicScores = userCustomMusicScores;
				userMultiLivePlayableCustomMusicScoreResponse.officialCustomMusicScoreIds = officialCustomMusicScoreIds;
			}
			return userMultiLivePlayableCustomMusicScoreResponse;
		}
	}
}
