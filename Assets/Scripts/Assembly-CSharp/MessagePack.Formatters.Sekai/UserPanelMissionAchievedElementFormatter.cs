using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserPanelMissionAchievedElementFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserPanelMissionAchievedElement>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserPanelMissionAchievedElementFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "panelMissionId", 0 },
				{ "achievedId", 1 },
				{ "progress", 2 }
			};
			____stringByteKeys = new byte[3][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("panelMissionId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("achievedId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("progress")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserPanelMissionAchievedElement value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.panelMissionId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.achievedId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.progress);
		}

		public global::Sekai.UserPanelMissionAchievedElement Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserPanelMissionAchievedElement userPanelMissionAchievedElement;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userPanelMissionAchievedElement = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int panelMissionId;
				long achievedId;
				int progress;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					panelMissionId = 0;
					achievedId = 0L;
					progress = 0;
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
										goto IL_01fa;
									}
									panelMissionId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								}
								else
								{
									achievedId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
								}
							}
							else
							{
								progress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
							}
						}
						IL_01fa:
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
					panelMissionId = 0;
					achievedId = 0L;
					progress = 0;
				}
				readSize = num6 - offset;
				userPanelMissionAchievedElement = new global::Sekai.UserPanelMissionAchievedElement();
				userPanelMissionAchievedElement.panelMissionId = panelMissionId;
				userPanelMissionAchievedElement.achievedId = achievedId;
				userPanelMissionAchievedElement.progress = progress;
			}
			return userPanelMissionAchievedElement;
		}
	}
}
