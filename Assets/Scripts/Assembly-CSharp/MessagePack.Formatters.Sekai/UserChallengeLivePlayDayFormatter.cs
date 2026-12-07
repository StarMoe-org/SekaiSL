using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserChallengeLivePlayDayFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserChallengeLivePlayDay>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserChallengeLivePlayDayFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "playDays", 0 },
				{ "challengeLivePlayDayRewardStatus", 1 },
				{ "playDaysResetAt", 2 },
				{ "lastPlayStartAt", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playDays"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("challengeLivePlayDayRewardStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("playDaysResetAt"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("lastPlayStartAt")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserChallengeLivePlayDay value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.playDays);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.challengeLivePlayDayRewardStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.playDaysResetAt);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.lastPlayStartAt);
		}

		public global::Sekai.UserChallengeLivePlayDay Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserChallengeLivePlayDay userChallengeLivePlayDay;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userChallengeLivePlayDay = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int playDays;
				string challengeLivePlayDayRewardStatus;
				long playDaysResetAt;
				long lastPlayStartAt;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					playDays = 0;
					challengeLivePlayDayRewardStatus = null;
					playDaysResetAt = 0L;
					lastPlayStartAt = 0L;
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
								lastPlayStartAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 2:
								playDaysResetAt = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
								break;
							case 1:
								challengeLivePlayDayRewardStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								playDays = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					playDays = 0;
					challengeLivePlayDayRewardStatus = null;
					playDaysResetAt = 0L;
					lastPlayStartAt = 0L;
				}
				readSize = num7 - offset;
				userChallengeLivePlayDay = new global::Sekai.UserChallengeLivePlayDay();
				userChallengeLivePlayDay.playDays = playDays;
				userChallengeLivePlayDay.challengeLivePlayDayRewardStatus = challengeLivePlayDayRewardStatus;
				userChallengeLivePlayDay.playDaysResetAt = playDaysResetAt;
				userChallengeLivePlayDay.lastPlayStartAt = lastPlayStartAt;
			}
			return userChallengeLivePlayDay;
		}
	}
}
