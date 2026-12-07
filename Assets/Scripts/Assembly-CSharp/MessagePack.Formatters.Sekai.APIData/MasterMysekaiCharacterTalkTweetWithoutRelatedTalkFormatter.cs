using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiCharacterTalkTweetWithoutRelatedTalkFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiCharacterTalkTweetWithoutRelatedTalkFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gameCharacterUnitId", 1 },
				{ "mysekaiCharacterTalkTweetId", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkTweetId);
		}

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk masterMysekaiCharacterTalkTweetWithoutRelatedTalk;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiCharacterTalkTweetWithoutRelatedTalk = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int gameCharacterUnitId;
				int mysekaiCharacterTalkTweetId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					gameCharacterUnitId = 0;
					mysekaiCharacterTalkTweetId = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value))
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
						else
						{
							if (value != 2)
							{
								if (value != 1)
								{
									if (value != 0)
									{
										readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
										goto IL_01f6;
									}
									id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
								else
								{
									gameCharacterUnitId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
							}
							else
							{
								mysekaiCharacterTalkTweetId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01f6:
						num5 = readSize;
						if (num == 1)
						{
							break;
						}
						num3 = num5 + (num4 + num3);
						num += -1;
					}
					num6 = num5 + (num4 + num3);
				}
				else
				{
					num6 = num2 + offset;
					id = 0;
					gameCharacterUnitId = 0;
					mysekaiCharacterTalkTweetId = 0;
				}
				readSize = num6 - offset;
				masterMysekaiCharacterTalkTweetWithoutRelatedTalk = new global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetWithoutRelatedTalk();
				masterMysekaiCharacterTalkTweetWithoutRelatedTalk.id = id;
				masterMysekaiCharacterTalkTweetWithoutRelatedTalk.gameCharacterUnitId = gameCharacterUnitId;
				masterMysekaiCharacterTalkTweetWithoutRelatedTalk.mysekaiCharacterTalkTweetId = mysekaiCharacterTalkTweetId;
			}
			return masterMysekaiCharacterTalkTweetWithoutRelatedTalk;
		}
	}
}
