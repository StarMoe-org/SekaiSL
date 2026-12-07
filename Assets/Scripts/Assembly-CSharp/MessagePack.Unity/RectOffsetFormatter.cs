using System.Runtime.CompilerServices;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class RectOffsetFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.RectOffset>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.RectOffset value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 4) + offset;
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.left);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.right);
			num += global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.top);
			return num - offset + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num, value.bottom);
		}

		public global::UnityEngine.RectOffset Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::UnityEngine.RectOffset rectOffset;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				rectOffset = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int left;
				int right;
				int top;
				int bottom;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					left = 0;
					right = 0;
					top = 0;
					bottom = 0;
					int num5;
					while (true)
					{
						if ((uint)num3 <= 3u)
						{
							switch (num3)
							{
							case 3:
								bottom = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 2:
								top = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							case 1:
								right = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							default:
								left = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
								break;
							}
						}
						else
						{
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
						}
						num5 = readSize;
						if (num == num3 + 1)
						{
							break;
						}
						num3++;
						num4 = num5 + num4;
					}
					num6 = num5 + num4;
				}
				else
				{
					num6 = num2 + offset;
					left = 0;
					right = 0;
					top = 0;
					bottom = 0;
				}
				readSize = num6 - offset;
				rectOffset = new global::UnityEngine.RectOffset();
				rectOffset.left = left;
				rectOffset.right = right;
				rectOffset.top = top;
				rectOffset.bottom = bottom;
			}
			return rectOffset;
		}
	}
}
