using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class RectIntFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.RectInt>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.RectInt value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.x);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.y);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.width);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.height);
		}

		public global::UnityEngine.RectInt Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::UnityEngine.RectInt result;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					result = default;
					int xMin = 0;
					int height = 0;
					int width = 0;
					int yMin = 0;
					int num4 = num3;
					int num5 = 0;
					int num6;
					while (true)
					{
						if ((uint)num5 <= 3u)
						{
							switch (num5)
							{
							case 3:
								height = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								result = new global::UnityEngine.RectInt(xMin, yMin, width, height);
								break;
							case 2:
								width = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								result = new global::UnityEngine.RectInt(xMin, yMin, width, height);
								break;
							case 1:
								yMin = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								result = new global::UnityEngine.RectInt(xMin, yMin, width, height);
								break;
							default:
								xMin = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								result = new global::UnityEngine.RectInt(xMin, yMin, width, height);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num6 = readSize;
						if (num == num5 + 1)
						{
							break;
						}
						num5++;
						num4 = num6 + num4;
					}
					num7 = num6 + num4;
				}
				else
				{
					int num8 = num2 + offset;
					result = default;
					num7 = num8;
				}
				readSize = num7 - offset;
				return result;
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
