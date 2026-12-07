using System.Runtime.CompilerServices;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class GradientFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.Gradient>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.Gradient value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += formatterResolver.GetFormatterWithVerify<global::UnityEngine.GradientColorKey[]>().Serialize(ref bytes, num, value.colorKeys, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<global::UnityEngine.GradientAlphaKey[]>().Serialize(ref bytes, num, value.alphaKeys, formatterResolver);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::UnityEngine.GradientMode>().Serialize(ref bytes, num, value.mode, formatterResolver);
		}

		public global::UnityEngine.Gradient Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::UnityEngine.Gradient gradient;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				gradient = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::UnityEngine.GradientColorKey[] colorKeys;
				global::UnityEngine.GradientAlphaKey[] alphaKeys;
				global::UnityEngine.GradientMode mode;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					colorKeys = null;
					alphaKeys = null;
					mode = global::UnityEngine.GradientMode.Blend;
					int num5;
					while (true)
					{
						switch (num3)
						{
						case 0:
							colorKeys = formatterResolver.GetFormatterWithVerify<global::UnityEngine.GradientColorKey[]>().Deserialize(bytes, num4, formatterResolver, out readSize);
							break;
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
							alphaKeys = formatterResolver.GetFormatterWithVerify<global::UnityEngine.GradientAlphaKey[]>().Deserialize(bytes, num4, formatterResolver, out readSize);
							break;
						case 2:
							mode = formatterResolver.GetFormatterWithVerify<global::UnityEngine.GradientMode>().Deserialize(bytes, num4, formatterResolver, out readSize);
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
					colorKeys = null;
					alphaKeys = null;
					mode = global::UnityEngine.GradientMode.Blend;
				}
				readSize = num6 - offset;
				gradient = new global::UnityEngine.Gradient();
				gradient.colorKeys = colorKeys;
				gradient.alphaKeys = alphaKeys;
				gradient.mode = mode;
			}
			return gradient;
		}
	}
}
