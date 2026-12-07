using System;
using MessagePack.Formatters;
using UnityEngine;

namespace MessagePack.Unity
{
	public sealed class BoundsIntFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::UnityEngine.BoundsInt>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::UnityEngine.BoundsInt value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			int num = global::MessagePack.MessagePackBinary.WriteFixedArrayHeaderUnsafe(ref bytes, offset, 2);
			int num2 = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3Int>().Serialize(ref bytes, num + offset, value.position, formatterResolver);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3Int>().Serialize(ref bytes, num2 + (num + offset), value.size, formatterResolver);
		}

		public global::UnityEngine.BoundsInt Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			if (!global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				int num = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::UnityEngine.BoundsInt result;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					result = default;
					int z = 0;
					int y = 0;
					int x = 0;
					int z2 = 0;
					int y2 = 0;
					int x2 = 0;
					int num4 = num3;
					int num5 = 0;
					int num6;
					while (true)
					{
						switch (num5)
						{
						case 0:
						{
							global::UnityEngine.Vector3Int position = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3Int>().Deserialize(bytes, num4, formatterResolver, out readSize);
							global::UnityEngine.BoundsInt boundsInt2 = new global::UnityEngine.BoundsInt
							{
								position = position,
								size = new global::UnityEngine.Vector3Int(x2, y2, z2)
							};
							int x4 = position.x;
							int y4 = position.y;
							z = position.z;
							y = y4;
							x = x4;
							result = boundsInt2;
							break;
						}
						default:
							readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num4);
							break;
						case 1:
						{
							global::UnityEngine.Vector3Int size = formatterResolver.GetFormatterWithVerify<global::UnityEngine.Vector3Int>().Deserialize(bytes, num4, formatterResolver, out readSize);
							global::UnityEngine.BoundsInt boundsInt = new global::UnityEngine.BoundsInt
							{
								position = new global::UnityEngine.Vector3Int(x, y, z),
								size = size
							};
							int x3 = size.x;
							int y3 = size.y;
							z2 = size.z;
							y2 = y3;
							x2 = x3;
							result = boundsInt;
							break;
						}
						}
						num6 = readSize;
						if (num5 + 1 == num)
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
