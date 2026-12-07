using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.APIData;

namespace MessagePack.Formatters.Sekai.APIData
{
	public sealed class UserRetrySoloLiveRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.APIData.UserRetrySoloLiveRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserRetrySoloLiveRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "score", 0 },
				{ "perfectCount", 1 },
				{ "greatCount", 2 },
				{ "goodCount", 3 },
				{ "badCount", 4 },
				{ "missCount", 5 },
				{ "maxCombo", 6 },
				{ "life", 7 },
				{ "tapCount", 8 }
			};
			____stringByteKeys = new byte[9][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("score"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("perfectCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("greatCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("goodCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("badCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("missCount"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("maxCombo"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("life"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("tapCount")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.APIData.UserRetrySoloLiveRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 9) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.score);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.perfectCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.greatCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.goodCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.badCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.missCount);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxCombo);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.life);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.tapCount);
		}

		public global::Sekai.APIData.UserRetrySoloLiveRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.APIData.UserRetrySoloLiveRequest userRetrySoloLiveRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userRetrySoloLiveRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int score;
				int perfectCount;
				int greatCount;
				int goodCount;
				int badCount;
				int missCount;
				int maxCombo;
				int life;
				int tapCount;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					score = 0;
					perfectCount = 0;
					greatCount = 0;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					maxCombo = 0;
					life = 0;
					tapCount = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 8u)
						{
							switch (value)
							{
							case 8:
								tapCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 7:
								life = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 6:
								maxCombo = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 5:
								missCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								badCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								goodCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								greatCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								perfectCount = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								score = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					score = 0;
					perfectCount = 0;
					greatCount = 0;
					goodCount = 0;
					badCount = 0;
					missCount = 0;
					maxCombo = 0;
					life = 0;
					tapCount = 0;
				}
				readSize = num6 - offset;
				userRetrySoloLiveRequest = new global::Sekai.APIData.UserRetrySoloLiveRequest();
				userRetrySoloLiveRequest.score = score;
				userRetrySoloLiveRequest.perfectCount = perfectCount;
				userRetrySoloLiveRequest.greatCount = greatCount;
				userRetrySoloLiveRequest.goodCount = goodCount;
				userRetrySoloLiveRequest.badCount = badCount;
				userRetrySoloLiveRequest.missCount = missCount;
				userRetrySoloLiveRequest.maxCombo = maxCombo;
				userRetrySoloLiveRequest.life = life;
				userRetrySoloLiveRequest.tapCount = tapCount;
			}
			return userRetrySoloLiveRequest;
		}
	}
}
