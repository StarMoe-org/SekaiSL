using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserChallengeLiveStartRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserChallengeLiveStartRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserChallengeLiveStartRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "characterId", 0 },
				{ "musicDifficultyId", 1 },
				{ "musicVocalId", 2 },
				{ "leader", 3 },
				{ "support1", 4 },
				{ "support2", 5 },
				{ "support3", 6 },
				{ "support4", 7 },
				{ "musicCategoryName", 8 },
				{ "musicId", 9 },
				{ "isAuto", 10 }
			};
			____stringByteKeys = new byte[11][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("characterId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicDifficultyId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicVocalId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("leader"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("support1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("support2"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("support3"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("support4"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicCategoryName"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isAuto")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserChallengeLiveStartRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 11) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.characterId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicDifficultyId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicVocalId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.leader, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.support1, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.support2, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.support3, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += formatterResolver.GetFormatterWithVerify<int?>().Serialize(ref bytes, num, value.support4, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.musicCategoryName, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[10]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isAuto);
		}

		public global::Sekai.UserChallengeLiveStartRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserChallengeLiveStartRequest userChallengeLiveStartRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userChallengeLiveStartRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				bool isAuto;
				int musicId;
				string musicCategoryName;
				int? support;
				int? support2;
				int? support3;
				int? support4;
				int musicVocalId;
				int musicDifficultyId;
				int characterId;
				int? leader;
				int num8;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					isAuto = false;
					musicId = 0;
					musicCategoryName = null;
					support = null;
					support2 = null;
					support3 = null;
					support4 = null;
					musicVocalId = 0;
					musicDifficultyId = 0;
					characterId = 0;
					leader = null;
					int num4 = 0;
					int num5 = num3;
					int num6;
					int num7;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num5, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num6 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 10u)
						{
							switch (value)
							{
							case 10:
								isAuto = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num6 + num5, out readSize);
								break;
							case 9:
								musicId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 8:
								musicCategoryName = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 7:
								support = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 6:
								support2 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 5:
								support3 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 4:
								support4 = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 3:
								leader = formatterResolver.GetFormatterWithVerify<int?>().Deserialize(bytes, num6 + num5, formatterResolver, out readSize);
								break;
							case 2:
								musicVocalId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							case 1:
								musicDifficultyId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
								break;
							default:
								characterId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num6 + num5, out readSize);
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
					isAuto = false;
					musicId = 0;
					musicCategoryName = null;
					support = null;
					support2 = null;
					support3 = null;
					support4 = null;
					musicVocalId = 0;
					musicDifficultyId = 0;
					characterId = 0;
					leader = null;
					num8 = num9;
				}
				readSize = num8 - offset;
				userChallengeLiveStartRequest = new global::Sekai.UserChallengeLiveStartRequest();
				userChallengeLiveStartRequest.leader = leader;
				userChallengeLiveStartRequest.characterId = characterId;
				userChallengeLiveStartRequest.musicDifficultyId = musicDifficultyId;
				userChallengeLiveStartRequest.musicVocalId = musicVocalId;
				userChallengeLiveStartRequest.support1 = support4;
				userChallengeLiveStartRequest.support2 = support3;
				userChallengeLiveStartRequest.support3 = support2;
				userChallengeLiveStartRequest.support4 = support;
				userChallengeLiveStartRequest.musicCategoryName = musicCategoryName;
				userChallengeLiveStartRequest.musicId = musicId;
				userChallengeLiveStartRequest.isAuto = isAuto;
			}
			return userChallengeLiveStartRequest;
		}
	}
}
