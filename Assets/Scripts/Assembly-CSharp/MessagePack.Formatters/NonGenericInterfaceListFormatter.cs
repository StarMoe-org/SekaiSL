using System;
using System.Collections;

namespace MessagePack.Formatters
{
	public sealed class NonGenericInterfaceListFormatter : IMessagePackFormatter<global::System.Collections.IList>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<global::System.Collections.IList> Instance = new NonGenericInterfaceListFormatter();

		private NonGenericInterfaceListFormatter()
		{
		}

		public int Serialize(ref byte[] bytes, int offset, global::System.Collections.IList value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Collections.IEnumerator enumerator;
			int num2 = default;
			global::System.Exception ex2;
			if (value != null)
			{
				IMessagePackFormatter<object> formatterWithVerify = formatterResolver.GetFormatterWithVerify<object>();
				int num = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, value.Count);
				enumerator = value.GetEnumerator();
				int num3;
				try
				{
					num2 = num + offset;
					num3 = num + offset;
					while (true)
					{
						num2 = num3;
						if (!enumerator.MoveNext())
						{
							break;
						}
						num2 = num3;
						object current = enumerator.Current;
						num2 = num + offset;
						num2 = num3;
						num3 = formatterWithVerify.Serialize(ref bytes, num3, current, formatterResolver) + num3;
					}
				}
				catch (global::System.Exception ex)
				{
					ex2 = ex;
					goto IL_0150;
				}
				ex2 = null;
				num2 = num3;
			}
			else
			{
				int num4 = global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
				return 1;
			}
			IL_0150:
			if (enumerator is global::System.IDisposable disposable)
			{
				disposable.Dispose();
			}
			if (ex2 == null)
			{
				return num2 - offset;
			}
			throw ex2;
		}

		public global::System.Collections.IList Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			int num;
			object[] array;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				num = 1;
				array = null;
			}
			else
			{
				IMessagePackFormatter<object> formatterWithVerify = formatterResolver.GetFormatterWithVerify<object>();
				int num2 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
				int num3 = readSize;
				array = new object[num2];
				if (num2 >= 1)
				{
					int num4 = num3 + offset;
					long num5 = 0L;
					int num6;
					while (true)
					{
						object obj = formatterWithVerify.Deserialize(bytes, num4, formatterResolver, out readSize);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (obj != null && !(obj is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num5] = obj;
						num6 = readSize;
						if (num5 + 1L == (uint)num2)
						{
							break;
						}
						num4 = num6 + num4;
						num5++;
					}
					num = num6 + num4 - offset;
				}
				else
				{
					num = num3 + offset - offset;
				}
			}
			readSize = num;
			return array;
		}
	}
}
