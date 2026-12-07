using System;
using System.Runtime.CompilerServices;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class LayerMaskFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.LayerMask>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.LayerMask value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 1);
			return num + global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, num + offset, ((global::UnityEngine.LayerMask)value).value);
		}

		public global::UnityEngine.LayerMask Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				int value;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					value = 0;
					int num5;
					while (true)
					{
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
						if (num3 != 0)
						{
							num5 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4));
						}
						else
						{
							value = global::MessagePack.MessagePackBinary.ReadInt32(bytes, num4, out readSize);
							num5 = readSize;
						}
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
					value = 0;
				}
				readSize = num6 - offset;
				return new global::UnityEngine.LayerMask
				{
					value = value
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
