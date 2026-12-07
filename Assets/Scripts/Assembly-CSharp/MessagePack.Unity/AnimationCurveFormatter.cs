using System.Runtime.CompilerServices;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class AnimationCurveFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.AnimationCurve>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.AnimationCurve value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 3) + offset;
			num += formatterResolver.GetFormatterWithVerify<global::UnityEngine.Keyframe[]>().Serialize(ref bytes, num, value.keys, formatterResolver);
			num += formatterResolver.GetFormatterWithVerify<global::UnityEngine.WrapMode>().Serialize(ref bytes, num, value.postWrapMode, formatterResolver);
			return num - offset + formatterResolver.GetFormatterWithVerify<global::UnityEngine.WrapMode>().Serialize(ref bytes, num, value.preWrapMode, formatterResolver);
		}

		public global::UnityEngine.AnimationCurve Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::UnityEngine.AnimationCurve animationCurve;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				animationCurve = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::UnityEngine.Keyframe[] keys;
				global::UnityEngine.WrapMode postWrapMode;
				global::UnityEngine.WrapMode preWrapMode;
				int num6;
				if (num >= 1)
				{
					int num3 = 0;
					int num4 = num2 + offset;
					keys = null;
					postWrapMode = global::UnityEngine.WrapMode.Default;
					preWrapMode = global::UnityEngine.WrapMode.Default;
					int num5;
					while (true)
					{
						switch (num3)
						{
						case 0:
							keys = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Keyframe[]>().Deserialize(bytes, num4, formatterResolver, out readSize);
							break;
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
							postWrapMode = formatterResolver.GetFormatterWithVerify<global::UnityEngine.WrapMode>().Deserialize(bytes, num4, formatterResolver, out readSize);
							break;
						case 2:
							preWrapMode = formatterResolver.GetFormatterWithVerify<global::UnityEngine.WrapMode>().Deserialize(bytes, num4, formatterResolver, out readSize);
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
					keys = null;
					postWrapMode = global::UnityEngine.WrapMode.Default;
					preWrapMode = global::UnityEngine.WrapMode.Default;
				}
				readSize = num6 - offset;
				animationCurve = new global::UnityEngine.AnimationCurve();
				animationCurve.keys = keys;
				animationCurve.postWrapMode = postWrapMode;
				animationCurve.preWrapMode = preWrapMode;
			}
			return animationCurve;
		}
	}
}
