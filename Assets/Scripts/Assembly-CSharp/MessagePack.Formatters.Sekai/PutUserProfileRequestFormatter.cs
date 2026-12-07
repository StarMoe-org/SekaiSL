using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class PutUserProfileRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.PutUserProfileRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public PutUserProfileRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "word", 1 },
				{ "honorId1", 2 },
				{ "honorId2", 3 },
				{ "honorId3", 4 },
				{ "twitterId", 5 },
				{ "profileImageType", 6 },
				{ "profileImageId", 7 }
			};
			____stringByteKeys = new byte[8][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("word"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorId1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorId2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorId3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("twitterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("profileImageType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("profileImageId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.PutUserProfileRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 8) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.word, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.honorId1, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.honorId2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.honorId3, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.twitterId, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.profileImageType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			return num - offset + formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.profileImageId, formatterResolver);
		}

		public global::Sekai.PutUserProfileRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.PutUserProfileRequest putUserProfileRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				putUserProfileRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int? profileImageId;
				string profileImageType;
				string twitterId;
				int? honorId;
				int? honorId2;
				int? honorId3;
				string word;
				long userId;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					profileImageId = null;
					profileImageType = null;
					twitterId = null;
					honorId = null;
					honorId2 = null;
					honorId3 = null;
					word = null;
					userId = 0L;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 7u)
						{
							switch (value)
							{
							case 7:
								profileImageId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								profileImageType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								twitterId = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								honorId = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								honorId2 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								honorId3 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 1:
								word = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num6 + num5, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num6 + num5);
						}
						num7 = readSize;
						if (num4 + 1 == num)
						{
							break;
						}
						num5 = num7 + (num6 + num5);
						num4++;
					}
					num8 = num7 + (num6 + num5);
				}
				else
				{
					int num9 = num2 + offset;
					profileImageId = null;
					profileImageType = null;
					twitterId = null;
					honorId = null;
					honorId2 = null;
					honorId3 = null;
					word = null;
					userId = 0L;
					num8 = num9;
				}
				readSize = num8 - offset;
				putUserProfileRequest = new global::Sekai.PutUserProfileRequest();
				putUserProfileRequest.userId = userId;
				putUserProfileRequest.word = word;
				putUserProfileRequest.honorId1 = honorId3;
				putUserProfileRequest.honorId2 = honorId2;
				putUserProfileRequest.honorId3 = honorId;
				putUserProfileRequest.twitterId = twitterId;
				putUserProfileRequest.profileImageType = profileImageType;
				putUserProfileRequest.profileImageId = profileImageId;
			}
			return putUserProfileRequest;
		}
	}
}
