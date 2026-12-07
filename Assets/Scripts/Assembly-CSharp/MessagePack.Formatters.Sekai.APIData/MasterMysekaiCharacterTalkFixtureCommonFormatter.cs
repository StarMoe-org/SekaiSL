using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiCharacterTalkFixtureCommonFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiCharacterTalkFixtureCommonFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gameCharacterUnitId", 1 },
				{ "mysekaiCharacterTalkFixtureCommonType", 2 },
				{ "mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId", 3 },
				{ "mysekaiCharacterTalkFixtureCommonTweetGroupId", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureCommonType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureCommonTweetGroupId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiCharacterTalkFixtureCommonType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkFixtureCommonTweetGroupId);
		}

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon masterMysekaiCharacterTalkFixtureCommon;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiCharacterTalkFixtureCommon = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int gameCharacterUnitId;
				string mysekaiCharacterTalkFixtureCommonType;
				int mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId;
				int mysekaiCharacterTalkFixtureCommonTweetGroupId;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					gameCharacterUnitId = 0;
					mysekaiCharacterTalkFixtureCommonType = null;
					mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId = 0;
					mysekaiCharacterTalkFixtureCommonTweetGroupId = 0;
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
								mysekaiCharacterTalkFixtureCommonTweetGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 3:
								mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								mysekaiCharacterTalkFixtureCommonType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								gameCharacterUnitId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					id = 0;
					gameCharacterUnitId = 0;
					mysekaiCharacterTalkFixtureCommonType = null;
					mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId = 0;
					mysekaiCharacterTalkFixtureCommonTweetGroupId = 0;
				}
				readSize = num7 - offset;
				masterMysekaiCharacterTalkFixtureCommon = new global::Sekai.ApiData.MasterMysekaiCharacterTalkFixtureCommon();
				masterMysekaiCharacterTalkFixtureCommon.id = id;
				masterMysekaiCharacterTalkFixtureCommon.gameCharacterUnitId = gameCharacterUnitId;
				masterMysekaiCharacterTalkFixtureCommon.mysekaiCharacterTalkFixtureCommonType = mysekaiCharacterTalkFixtureCommonType;
				masterMysekaiCharacterTalkFixtureCommon.mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId = mysekaiCharacterTalkFixtureCommonMysekaiFixtureGroupId;
				masterMysekaiCharacterTalkFixtureCommon.mysekaiCharacterTalkFixtureCommonTweetGroupId = mysekaiCharacterTalkFixtureCommonTweetGroupId;
			}
			return masterMysekaiCharacterTalkFixtureCommon;
		}
	}
}
