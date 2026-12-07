using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserPanelMissionFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserPanelMission>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserPanelMissionFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "panelMissionId", 0 },
				{ "progress", 1 },
				{ "userPanelMissionAchievedElements", 2 },
				{ "isRecievedReward", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("progress"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userPanelMissionAchievedElements"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("isRecievedReward")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserPanelMission value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.panelMissionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.progress);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionAchievedElement[]>().Serialize(ref bytes, num, value.userPanelMissionAchievedElements, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, num, value.isRecievedReward);
		}

		public global::Sekai.UserPanelMission Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserPanelMission userPanelMission;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userPanelMission = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int panelMissionId;
				int progress;
				global::Sekai.UserPanelMissionAchievedElement[] userPanelMissionAchievedElements;
				bool isRecievedReward;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					panelMissionId = 0;
					progress = 0;
					userPanelMissionAchievedElements = null;
					isRecievedReward = false;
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
								isRecievedReward = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, num5 + num3, out readSize);
								break;
							case 2:
								userPanelMissionAchievedElements = formatterResolver.GetFormatterWithVerify<global::Sekai.UserPanelMissionAchievedElement[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 1:
								progress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							default:
								panelMissionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					panelMissionId = 0;
					progress = 0;
					userPanelMissionAchievedElements = null;
					isRecievedReward = false;
				}
				readSize = num7 - offset;
				userPanelMission = new global::Sekai.UserPanelMission();
				userPanelMission.panelMissionId = panelMissionId;
				userPanelMission.progress = progress;
				userPanelMission.userPanelMissionAchievedElements = userPanelMissionAchievedElements;
				userPanelMission.isRecievedReward = isRecievedReward;
			}
			return userPanelMission;
		}
	}
}
