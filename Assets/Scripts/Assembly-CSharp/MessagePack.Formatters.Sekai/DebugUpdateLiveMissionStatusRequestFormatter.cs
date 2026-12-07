using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class DebugUpdateLiveMissionStatusRequestFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.DebugUpdateLiveMissionStatusRequest>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public DebugUpdateLiveMissionStatusRequestFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "liveMissionPeriodId", 0 },
				{ "liveMissionStatus", 1 },
				{ "progress", 2 },
				{ "paidProgress", 3 },
				{ "achievedMissionIds", 4 }
			};
			____stringByteKeys = new byte[5][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionPeriodId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("liveMissionStatus"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("progress"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("paidProgress"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("achievedMissionIds")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.DebugUpdateLiveMissionStatusRequest value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 5) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.LiveMissionPeriodId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += formatterResolver.GetFormatterWithVerify<string>().Serialize(ref bytes, num, value.LiveMissionStatus, formatterResolver);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.Progress);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.PaidProgress);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Serialize(ref bytes, num, value.AchievedMissionIds, formatterResolver);
		}

		public global::Sekai.DebugUpdateLiveMissionStatusRequest Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.DebugUpdateLiveMissionStatusRequest debugUpdateLiveMissionStatusRequest;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				debugUpdateLiveMissionStatusRequest = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int liveMissionPeriodId;
				string liveMissionStatus;
				int progress;
				int paidProgress;
				global::System.Collections.Generic.List<int> achievedMissionIds;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					liveMissionPeriodId = 0;
					liveMissionStatus = null;
					progress = 0;
					paidProgress = 0;
					achievedMissionIds = null;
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
								achievedMissionIds = formatterResolver.GetFormatterWithVerify<global::System.Collections.Generic.List<int>>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							case 3:
								paidProgress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 2:
								progress = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
								break;
							case 1:
								liveMissionStatus = formatterResolver.GetFormatterWithVerify<string>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
								break;
							default:
								liveMissionPeriodId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num5 + num3, out readSize);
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
					liveMissionPeriodId = 0;
					liveMissionStatus = null;
					progress = 0;
					paidProgress = 0;
					achievedMissionIds = null;
				}
				readSize = num7 - offset;
				debugUpdateLiveMissionStatusRequest = new global::Sekai.DebugUpdateLiveMissionStatusRequest();
				debugUpdateLiveMissionStatusRequest.LiveMissionPeriodId = liveMissionPeriodId;
				debugUpdateLiveMissionStatusRequest.LiveMissionStatus = liveMissionStatus;
				debugUpdateLiveMissionStatusRequest.Progress = progress;
				debugUpdateLiveMissionStatusRequest.PaidProgress = paidProgress;
				debugUpdateLiveMissionStatusRequest.AchievedMissionIds = achievedMissionIds;
			}
			return debugUpdateLiveMissionStatusRequest;
		}
	}
}
