using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class BoundsFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.Bounds>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.Bounds value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
			int num2 = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3>().Serialize(ref bytes, num + offset, value.center, formatterResolver);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3>().Serialize(ref bytes, num2 + (num + offset), new global::UnityEngine.Vector3
			{
				x = value.extents.x + value.extents.x,
				y = value.extents.y + value.extents.y,
				z = value.extents.z + value.extents.z
			}, formatterResolver);
		}

		public global::UnityEngine.Bounds Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float x;
				float y;
				float z;
				float num5;
				float num6;
				float num7;
				int num9;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					x = 0f;
					y = 0f;
					z = 0f;
					num5 = 0f;
					num6 = 0f;
					num7 = 0f;
					int num8;
					while (true)
					{
						switch (num3)
						{
						case 0:
						{
							global::UnityEngine.Vector3 vector2 = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3>().Deserialize(bytes, num4, formatterResolver, out readSize);
							float x3 = vector2.x;
							float y3 = vector2.y;
							z = vector2.z;
							y = y3;
							x = x3;
							break;
						}
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
						{
							global::UnityEngine.Vector3 vector = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3>().Deserialize(bytes, num4, formatterResolver, out readSize);
							float x2 = vector.x;
							float y2 = vector.y;
							num7 = vector.z;
							num6 = y2;
							num5 = x2;
							break;
						}
						}
						num8 = readSize;
						if (num3 + 1 == num)
						{
							break;
						}
						num3++;
						num4 = num8 + num4;
					}
					num9 = num8 + num4;
				}
				else
				{
					num9 = num2 + offset;
					x = 0f;
					y = 0f;
					z = 0f;
					num5 = 0f;
					num6 = 0f;
					num7 = 0f;
				}
				readSize = num9 - offset;
				return new global::UnityEngine.Bounds
				{
					center = new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					},
					extents = new global::UnityEngine.Vector3
					{
						x = num5 * 0.5f,
						y = num6 * 0.5f,
						z = num7 * 0.5f
					}
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
