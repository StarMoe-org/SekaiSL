using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class UserGachaBonusPointFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.UserGachaBonusPoint>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public UserGachaBonusPointFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary
			{
				{ "userId", 0 },
				{ "gachaId", 1 },
				{ "gachaBonusPoint", 2 },
				{ "totalGachaBonusPoint", 3 }
			};
			____stringByteKeys = new byte[4][]
			{
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("userId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaId"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("gachaBonusPoint"),
				global::MessagePack.MessagePackBinary.GetEncodedStringBytes("totalGachaBonusPoint")
			};
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.UserGachaBonusPoint value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[0]);
			num += global::MessagePack.MessagePackBinary.WriteInt64(ref bytes, num, value.userId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[1]);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.gachaId);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[2]);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.gachaBonusPoint);
			num += global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num, ____stringByteKeys[3]);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.totalGachaBonusPoint);
		}

		public global::Sekai.UserGachaBonusPoint Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.UserGachaBonusPoint userGachaBonusPoint;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				userGachaBonusPoint = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int gachaId;
				long userId;
				float gachaBonusPoint;
				float totalGachaBonusPoint;
				int num6;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					gachaId = 0;
					userId = 0L;
					gachaBonusPoint = 0f;
					totalGachaBonusPoint = 0f;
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
								totalGachaBonusPoint = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 2:
								gachaBonusPoint = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4 + num3, out readSize);
								break;
							case 1:
								gachaId = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4 + num3, out readSize);
								break;
							default:
								userId = global::MessagePack.MessagePackBinary.ReadInt64(bytes, num4 + num3, out readSize);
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
					gachaId = 0;
					userId = 0L;
					gachaBonusPoint = 0f;
					totalGachaBonusPoint = 0f;
				}
				readSize = num6 - offset;
				userGachaBonusPoint = new global::Sekai.UserGachaBonusPoint(gachaId);
				userGachaBonusPoint.userId = userId;
				userGachaBonusPoint.gachaId = gachaId;
				userGachaBonusPoint.gachaBonusPoint = gachaBonusPoint;
				userGachaBonusPoint.totalGachaBonusPoint = totalGachaBonusPoint;
			}
			return userGachaBonusPoint;
		}
	}
}
