using System;
using System.Collections.Generic;

namespace MessagePack.Formatters
{
	public sealed class EnumAsStringFormatter<T> : IMessagePackFormatter<T>, IMessagePackFormatter
	{
		private readonly global::System.Collections.Generic.Dictionary<string, T> nameValueMapping;

		private readonly global::System.Collections.Generic.Dictionary<T, string> valueNameMapping;

		public EnumAsStringFormatter()
		{
			string[] names = global::System.Enum.GetNames(typeof(T));
			global::System.Array values = global::System.Enum.GetValues(typeof(T));
			nameValueMapping = new global::System.Collections.Generic.Dictionary<string, T>(names.Length);
			valueNameMapping = new global::System.Collections.Generic.Dictionary<T, string>(names.Length);
			int num = names.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			uint num3 = (uint)num;
			int num4 = 0;
			while (true)
			{
				if ((uint)num2 >= num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (values == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::System.Collections.Generic.Dictionary<string, T> dictionary = nameValueMapping;
				string key = names[(nint)num2];
				object value = values.GetValue(num4);
				if (dictionary == null)
				{
					throw new global::System.NullReferenceException();
				}
				T val;
				if (value != null)
				{
					val = (T)((value is T) ? value : null);
					if (val == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val = default;
				}
				dictionary[key] = val;
				global::System.Collections.Generic.Dictionary<T, string> dictionary2 = valueNameMapping;
				object value2 = values.GetValue(num4);
				if ((uint)num2 >= (uint)names.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (dictionary2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				string value3 = names[(nint)num2];
				T val2;
				if (value2 != null)
				{
					val2 = (T)((value2 is T) ? value2 : null);
					if (val2 == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = default;
				}
				dictionary2[val2] = value3;
				int num5 = names.Length;
				if (num2 + 1L >= num5)
				{
					break;
				}
				num2++;
				num3 = (uint)num5;
				num4++;
			}
		}

		public int Serialize(ref byte[] bytes, int offset, T value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			string value2;
			return global::MessagePack.MessagePackBinary.WriteString(ref bytes, offset, (!valueNameMapping.TryGetValue(value, out value2)) ? value.ToString() : value2);
		}

		public T Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			string text = global::MessagePack.MessagePackBinary.ReadString(bytes, offset, out readSize);
			T val;
			if (nameValueMapping.TryGetValue(text, out var value))
			{
				val = value;
			}
			else
			{
				object obj = global::System.Enum.Parse(typeof(T), text);
				if (obj != null)
				{
					val = (T)((obj is T) ? obj : null);
					if (val == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val = default;
				}
			}
			return val;
		}
	}
}
