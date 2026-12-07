using System;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterMysekaiCharacterTalkMotionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterMysekaiCharacterTalkMotionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "gameCharacterUnitId", 1 },
				{ "walkMotion", 2 },
				{ "idleMotion", 3 },
				{ "runMotion", 4 },
				{ "pauseMilliSeconds", 5 },
				{ "changeMotionMilliSeconds", 6 },
				{ "walkSpeed", 7 },
				{ "runSpeed", 8 },
				{ "runOccurRate", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gameCharacterUnitId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("walkMotion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("idleMotion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("runMotion"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("pauseMilliSeconds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("changeMotionMilliSeconds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("walkSpeed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("runSpeed"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("runOccurRate")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				value.OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gameCharacterUnitId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.walkMotion, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.idleMotion, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.runMotion, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.pauseMilliSeconds);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.changeMotionMilliSeconds);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.walkSpeed);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
				num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.runSpeed);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
				return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.runOccurRate);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion masterMysekaiCharacterTalkMotion;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterMysekaiCharacterTalkMotion = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int gameCharacterUnitId;
				string walkMotion;
				string idleMotion;
				string runMotion;
				float walkSpeed;
				float runSpeed;
				int pauseMilliSeconds;
				int changeMotionMilliSeconds;
				float runOccurRate;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					id = 0;
					gameCharacterUnitId = 0;
					walkMotion = null;
					idleMotion = null;
					runMotion = null;
					walkSpeed = 0f;
					runSpeed = 0f;
					pauseMilliSeconds = 0;
					changeMotionMilliSeconds = 0;
					runOccurRate = 0f;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								runOccurRate = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 8:
								runSpeed = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 7:
								walkSpeed = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num5 + num3, out readSize);
								break;
							case 6:
								changeMotionMilliSeconds = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 5:
								pauseMilliSeconds = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 4:
								runMotion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								idleMotion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								walkMotion = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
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
					walkMotion = null;
					idleMotion = null;
					runMotion = null;
					walkSpeed = 0f;
					runSpeed = 0f;
					pauseMilliSeconds = 0;
					changeMotionMilliSeconds = 0;
					runOccurRate = 0f;
				}
				readSize = num7 - offset;
				masterMysekaiCharacterTalkMotion = new global::Sekai.ApiData.MasterMysekaiCharacterTalkMotion();
				masterMysekaiCharacterTalkMotion.id = id;
				masterMysekaiCharacterTalkMotion.gameCharacterUnitId = gameCharacterUnitId;
				masterMysekaiCharacterTalkMotion.walkMotion = walkMotion;
				masterMysekaiCharacterTalkMotion.idleMotion = idleMotion;
				masterMysekaiCharacterTalkMotion.runMotion = runMotion;
				masterMysekaiCharacterTalkMotion.walkSpeed = walkSpeed;
				masterMysekaiCharacterTalkMotion.runSpeed = runSpeed;
				masterMysekaiCharacterTalkMotion.pauseMilliSeconds = pauseMilliSeconds;
				masterMysekaiCharacterTalkMotion.changeMotionMilliSeconds = changeMotionMilliSeconds;
				masterMysekaiCharacterTalkMotion.runOccurRate = runOccurRate;
				masterMysekaiCharacterTalkMotion.OnAfterDeserialize();
			}
			return masterMysekaiCharacterTalkMotion;
		}
	}
}
