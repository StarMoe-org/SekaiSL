using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserLivePointFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserLivePoint>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserLivePointFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "addNormalProgress", 0 },
				{ "addDailyBonusProgress", 1 },
				{ "livePointBonusRemaining", 2 },
				{ "liveMissionPeriodId", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("addNormalProgress"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("addDailyBonusProgress"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("livePointBonusRemaining"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPeriodId")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserLivePoint value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.addNormalProgress);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.addDailyBonusProgress);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.livePointBonusRemaining);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.liveMissionPeriodId);
		}

		public global::Sekai.UserLivePoint Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserLivePoint userLivePoint;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userLivePoint = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int addNormalProgress;
				int addDailyBonusProgress;
				int livePointBonusRemaining;
				int liveMissionPeriodId;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					addNormalProgress = 0;
					addDailyBonusProgress = 0;
					livePointBonusRemaining = 0;
					liveMissionPeriodId = 0;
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
								liveMissionPeriodId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								livePointBonusRemaining = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								addDailyBonusProgress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								addNormalProgress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					addNormalProgress = 0;
					addDailyBonusProgress = 0;
					livePointBonusRemaining = 0;
					liveMissionPeriodId = 0;
				}
				readSize = num6 - offset;
				userLivePoint = new global::Sekai.UserLivePoint();
				userLivePoint.addNormalProgress = addNormalProgress;
				userLivePoint.addDailyBonusProgress = addDailyBonusProgress;
				userLivePoint.livePointBonusRemaining = livePointBonusRemaining;
				userLivePoint.liveMissionPeriodId = liveMissionPeriodId;
			}
			return userLivePoint;
		}
	}
}
