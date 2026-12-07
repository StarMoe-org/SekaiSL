using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class RectFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.Rect>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.Rect value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.x);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.y);
			num += global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.width);
			return num - offset + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num, value.height);
		}

		public global::UnityEngine.Rect Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::UnityEngine.Rect result;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					result = default;
					float x = 0f;
					float height = 0f;
					float width = 0f;
					float y = 0f;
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
								height = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								result = new global::UnityEngine.Rect(x, y, width, height);
								break;
							case 2:
								width = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								result = new global::UnityEngine.Rect(x, y, width, height);
								break;
							case 1:
								y = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								result = new global::UnityEngine.Rect(x, y, width, height);
								break;
							default:
								x = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
								result = new global::UnityEngine.Rect(x, y, width, height);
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
