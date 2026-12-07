using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiCharacterTalkTweetGreetingConditionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiCharacterTalkTweetGreetingConditionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "mysekaiCharacterTalkTweetGreetingConditionType", 1 },
				{ "mysekaiCharacterTalkTweetGreetingConditionValue1", 2 },
				{ "mysekaiCharacterTalkTweetGreetingConditionValue2", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetingConditionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetingConditionValue1"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("mysekaiCharacterTalkTweetGreetingConditionValue2")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition value, global::MessagePack.IFormatterResolver formatterResolver)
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
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.mysekaiCharacterTalkTweetGreetingConditionType, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkTweetGreetingConditionValue1);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.mysekaiCharacterTalkTweetGreetingConditionValue2);
		}

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition masterMysekaiCharacterTalkTweetGreetingCondition;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiCharacterTalkTweetGreetingCondition = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				string mysekaiCharacterTalkTweetGreetingConditionType;
				int mysekaiCharacterTalkTweetGreetingConditionValue;
				int mysekaiCharacterTalkTweetGreetingConditionValue2;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					mysekaiCharacterTalkTweetGreetingConditionType = null;
					mysekaiCharacterTalkTweetGreetingConditionValue = 0;
					mysekaiCharacterTalkTweetGreetingConditionValue2 = 0;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 3u)
						{
							switch (value)
							{
							case 3:
								mysekaiCharacterTalkTweetGreetingConditionValue2 = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								mysekaiCharacterTalkTweetGreetingConditionValue = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								mysekaiCharacterTalkTweetGreetingConditionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					mysekaiCharacterTalkTweetGreetingConditionType = null;
					mysekaiCharacterTalkTweetGreetingConditionValue = 0;
					mysekaiCharacterTalkTweetGreetingConditionValue2 = 0;
				}
				readSize = num7 - offset;
				masterMysekaiCharacterTalkTweetGreetingCondition = new global::Sekai.ApiData.MasterMysekaiCharacterTalkTweetGreetingCondition();
				masterMysekaiCharacterTalkTweetGreetingCondition.id = id;
				masterMysekaiCharacterTalkTweetGreetingCondition.mysekaiCharacterTalkTweetGreetingConditionType = mysekaiCharacterTalkTweetGreetingConditionType;
				masterMysekaiCharacterTalkTweetGreetingCondition.mysekaiCharacterTalkTweetGreetingConditionValue1 = mysekaiCharacterTalkTweetGreetingConditionValue;
				masterMysekaiCharacterTalkTweetGreetingCondition.mysekaiCharacterTalkTweetGreetingConditionValue2 = mysekaiCharacterTalkTweetGreetingConditionValue2;
			}
			return masterMysekaiCharacterTalkTweetGreetingCondition;
		}
	}
}
