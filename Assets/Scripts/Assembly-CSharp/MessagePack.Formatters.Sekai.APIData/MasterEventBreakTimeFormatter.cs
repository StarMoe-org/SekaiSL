using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai.ApiData
{
	public sealed class MasterEventBreakTimeFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.ApiData.MasterEventBreakTime>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public MasterEventBreakTimeFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "id", 0 },
				{ "initialPoint", 1 },
				{ "maxPoint", 2 },
				{ "notificationBorderPoint", 3 },
				{ "gaugeDisplayBorderPoint", 4 },
				{ "pointsPerMusicSecond", 5 },
				{ "musicOffsetSeconds", 6 },
				{ "decreaseMinutes", 7 },
				{ "decreasePoint", 8 },
				{ "requiredIntervalMinutes", 9 }
			};
			____stringByteKeys = new byte[10][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("id"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("initialPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("maxPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("notificationBorderPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gaugeDisplayBorderPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("pointsPerMusicSecond"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("musicOffsetSeconds"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("decreaseMinutes"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("decreasePoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("requiredIntervalMinutes")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.ApiData.MasterEventBreakTime value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 10) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.id);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.initialPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.maxPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.notificationBorderPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[4]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gaugeDisplayBorderPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[5]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.pointsPerMusicSecond);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[6]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.musicOffsetSeconds);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[7]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.decreaseMinutes);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[8]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.decreasePoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[9]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.requiredIntervalMinutes);
		}

		public global::Sekai.ApiData.MasterEventBreakTime Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.ApiData.MasterEventBreakTime masterEventBreakTime;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				masterEventBreakTime = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int id;
				int initialPoint;
				int maxPoint;
				int notificationBorderPoint;
				int gaugeDisplayBorderPoint;
				int pointsPerMusicSecond;
				int musicOffsetSeconds;
				int decreaseMinutes;
				int decreasePoint;
				int requiredIntervalMinutes;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					id = 0;
					initialPoint = 0;
					maxPoint = 0;
					notificationBorderPoint = 0;
					gaugeDisplayBorderPoint = 0;
					pointsPerMusicSecond = 0;
					musicOffsetSeconds = 0;
					decreaseMinutes = 0;
					decreasePoint = 0;
					requiredIntervalMinutes = 0;
					int num4;
					int num5;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num4 = readSize;
						if (___keyMapping.TryGetValueSafe(key, out var value) && (uint)value <= 9u)
						{
							switch (value)
							{
							case 9:
								requiredIntervalMinutes = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 8:
								decreasePoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 7:
								decreaseMinutes = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 6:
								musicOffsetSeconds = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 5:
								pointsPerMusicSecond = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 4:
								gaugeDisplayBorderPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 3:
								notificationBorderPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 2:
								maxPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							case 1:
								initialPoint = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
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
					initialPoint = 0;
					maxPoint = 0;
					notificationBorderPoint = 0;
					gaugeDisplayBorderPoint = 0;
					pointsPerMusicSecond = 0;
					musicOffsetSeconds = 0;
					decreaseMinutes = 0;
					decreasePoint = 0;
					requiredIntervalMinutes = 0;
				}
				readSize = num6 - offset;
				masterEventBreakTime = new global::Sekai.ApiData.MasterEventBreakTime();
				masterEventBreakTime.id = id;
				masterEventBreakTime.initialPoint = initialPoint;
				masterEventBreakTime.maxPoint = maxPoint;
				masterEventBreakTime.notificationBorderPoint = notificationBorderPoint;
				masterEventBreakTime.gaugeDisplayBorderPoint = gaugeDisplayBorderPoint;
				masterEventBreakTime.pointsPerMusicSecond = pointsPerMusicSecond;
				masterEventBreakTime.musicOffsetSeconds = musicOffsetSeconds;
				masterEventBreakTime.decreaseMinutes = decreaseMinutes;
				masterEventBreakTime.decreasePoint = decreasePoint;
				masterEventBreakTime.requiredIntervalMinutes = requiredIntervalMinutes;
			}
			return masterEventBreakTime;
		}
	}
}
