using System;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserHonorMissionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserHonorMission>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserHonorMissionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "honorMissionType", 1 },
				{ "progress", 2 },
				{ "achievedMissionIds", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("honorMissionType"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("progress"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("achievedMissionIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserHonorMission value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			if (value != null)
			{
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)value).OnBeforeSerialize();
				int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
				num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
				num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.honorMissionType, formatterResolver);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
				num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.progress);
				num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
				return num - offset + formatterResolver.GetFormatterWithVerify<int[]>().Serialize(ref bytes, num, value.achievedMissionIds, formatterResolver);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
		}

		public global::Sekai.UserHonorMission Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserHonorMission userHonorMission;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userHonorMission = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				long userId;
				string honorMissionType;
				int progress;
				int[] achievedMissionIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					userId = 0L;
					honorMissionType = null;
					progress = 0;
					achievedMissionIds = null;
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
								achievedMissionIds = formatterResolver.GetFormatterWithVerify<int[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 2:
								progress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								honorMissionType = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num5 + num3, out readSize);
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
					userId = 0L;
					honorMissionType = null;
					progress = 0;
					achievedMissionIds = null;
				}
				readSize = num7 - offset;
				userHonorMission = new global::Sekai.UserHonorMission();
				userHonorMission.userId = userId;
				userHonorMission.honorMissionType = honorMissionType;
				userHonorMission.progress = progress;
				userHonorMission.achievedMissionIds = achievedMissionIds;
				((global::MessagePack.IMessagePackSerializationCallbackReceiver)userHonorMission).OnAfterDeserialize();
			}
			return userHonorMission;
		}
	}
}
