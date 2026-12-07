using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class UserCustomMusicScorePublishedListAuthorResponseFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserCustomMusicScorePublishedListAuthorResponseFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userCustomMusicScorePublishedList", 0 },
				{ "userCustomMusicScoreAuthorProfile", 1 }
			};
			____stringByteKeys = new byte[2][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScorePublishedList"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userCustomMusicScoreAuthorProfile")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 2) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>>().Serialize(ref bytes, num, value.userCustomMusicScorePublishedList, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendProfile>().Serialize(ref bytes, num, value.userCustomMusicScoreAuthorProfile, formatterResolver);
		}

		public global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse userCustomMusicScorePublishedListAuthorResponse;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userCustomMusicScorePublishedListAuthorResponse = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse> userCustomMusicScorePublishedList;
				global::Sekai.UserFriendProfile userCustomMusicScoreAuthorProfile;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userCustomMusicScorePublishedList = null;
					userCustomMusicScoreAuthorProfile = null;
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
								userCustomMusicScorePublishedList = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<global::Sekai.ApiData.UserCustomMusicScorePublishedResponse>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							}
							else
							{
								userCustomMusicScoreAuthorProfile = formatterResolver.GetFormatterWithVerify<global::Sekai.UserFriendProfile>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					userCustomMusicScorePublishedList = null;
					userCustomMusicScoreAuthorProfile = null;
				}
				readSize = num7 - offset;
				userCustomMusicScorePublishedListAuthorResponse = new global::Sekai.ApiData.UserCustomMusicScorePublishedListAuthorResponse();
				userCustomMusicScorePublishedListAuthorResponse.userCustomMusicScorePublishedList = userCustomMusicScorePublishedList;
				userCustomMusicScorePublishedListAuthorResponse.userCustomMusicScoreAuthorProfile = userCustomMusicScoreAuthorProfile;
			}
			return userCustomMusicScorePublishedListAuthorResponse;
		}
	}
}
