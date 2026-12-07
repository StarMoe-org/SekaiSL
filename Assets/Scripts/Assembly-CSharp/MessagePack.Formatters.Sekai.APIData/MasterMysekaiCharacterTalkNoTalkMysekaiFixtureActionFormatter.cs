using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiCharacterTalkNoTalkMysekaiFixtureActionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gameCharacterUnitId", 1 },
				{ "mysekaiFixtureId", 2 },
				{ "mysekaiCharacterTalkFixtureTimelineGroupId", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiFixtureId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkFixtureTimelineGroupId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiFixtureId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkFixtureTimelineGroupId);
		}

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int gameCharacterUnitId;
				int mysekaiFixtureId;
				int mysekaiCharacterTalkFixtureTimelineGroupId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					gameCharacterUnitId = 0;
					mysekaiFixtureId = 0;
					mysekaiCharacterTalkFixtureTimelineGroupId = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								mysekaiCharacterTalkFixtureTimelineGroupId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								mysekaiFixtureId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								gameCharacterUnitId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								id = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4 + num3);
						}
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
					mysekaiFixtureId = 0;
					mysekaiCharacterTalkFixtureTimelineGroupId = 0;
				}
				readSize = num6 - offset;
				masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction = new global::Sekai.ApiData.MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction();
				masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction.id = id;
				masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction.gameCharacterUnitId = gameCharacterUnitId;
				masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction.mysekaiFixtureId = mysekaiFixtureId;
				masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction.mysekaiCharacterTalkFixtureTimelineGroupId = mysekaiCharacterTalkFixtureTimelineGroupId;
			}
			return masterMysekaiCharacterTalkNoTalkMysekaiFixtureAction;
		}
	}
}
