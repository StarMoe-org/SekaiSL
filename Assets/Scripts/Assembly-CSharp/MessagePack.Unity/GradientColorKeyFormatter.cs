using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class GradientColorKeyFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.GradientColorKey>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.GradientColorKey value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
			int num2 = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Color>().Serialize(ref bytes, num + offset, value.color, formatterResolver);
			return num2 + num + global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, num2 + (num + offset), value.time);
		}

		public global::UnityEngine.GradientColorKey Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				float r;
				float g;
				float b;
				float a;
				float time;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					r = 0f;
					g = 0f;
					b = 0f;
					a = 0f;
					time = 0f;
					int num5;
					while (true)
					{
						switch (num3)
						{
						case 0:
						{
							global::UnityEngine.Color color = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Color>().Deserialize(bytes, num4, formatterResolver, out readSize);
							float r2 = color.r;
							float g2 = color.g;
							float b2 = color.b;
							a = color.a;
							b = b2;
							g = g2;
							r = r2;
							break;
						}
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
							time = global::MessagePack.MessagePackBinary.ReadSingle(bytes, num4, out readSize);
							break;
						}
						num5 = readSize;
						if (num3 + 1 == num)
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
					r = 0f;
					g = 0f;
					b = 0f;
					a = 0f;
					time = 0f;
				}
				readSize = num6 - offset;
				global::UnityEngine.GradientColorKey gradientColorKey = default;
				gradientColorKey = new global::UnityEngine.GradientColorKey(new global::UnityEngine.Color
				{
					r = r,
					g = g,
					b = b,
					a = a
				}, time);
				return new global::UnityEngine.GradientColorKey
				{
					color = 
					{
						r = r,
						g = g,
						b = b,
						a = a
					},
					time = time
				};
			}
			throw new global::System.InvalidOperationException("typecode is null, struct not supported");
		}
	}
}
