using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace MessagePack.Formatters
{
	public sealed class PrimitiveObjectFormatter : IMessagePackFormatter<object>, IMessagePackFormatter
	{
		public static readonly IMessagePackFormatter<object> Instance = new PrimitiveObjectFormatter();

		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, int> typeToJumpCode = new global::System.Collections.Generic.Dictionary<global::System.Type, int>
		{
			{
				typeof(bool),
				0
			},
			{
				typeof(char),
				1
			},
			{
				typeof(sbyte),
				2
			},
			{
				typeof(byte),
				3
			},
			{
				typeof(short),
				4
			},
			{
				typeof(ushort),
				5
			},
			{
				typeof(int),
				6
			},
			{
				typeof(uint),
				7
			},
			{
				typeof(long),
				8
			},
			{
				typeof(ulong),
				9
			},
			{
				typeof(float),
				10
			},
			{
				typeof(double),
				11
			},
			{
				typeof(global::System.DateTime),
				12
			},
			{
				typeof(string),
				13
			},
			{
				typeof(byte[]),
				14
			}
		};

		private PrimitiveObjectFormatter()
		{
		}

		public static bool IsSupportedType(global::System.Type type, global::System.Reflection.TypeInfo typeInfo, object value)
		{
			if (value != null)
			{
				if (typeToJumpCode.ContainsKey(type))
				{
					return true;
				}
				if (typeInfo.IsEnum)
				{
					return true;
				}
				if (value is global::System.Collections.IDictionary)
				{
					return true;
				}
				return value is global::System.Collections.ICollection;
			}
			return true;
		}

		public int Serialize(ref byte[] bytes, int offset, object value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Collections.IDictionaryEnumerator enumerator;
			int num3 = default;
			global::System.Exception ex2;
			global::System.Collections.IEnumerator enumerator2;
			if (value != null)
			{
				global::System.Type type = value.GetType();
				if (typeToJumpCode.TryGetValue(type, out var value2))
				{
					if ((uint)value2 <= 14u)
					{
						switch (value2)
						{
						case 14:
							break;
						case 13:
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
							if (!(value is string))
							{
								throw new global::System.InvalidCastException();
							}
							return global::MessagePack.MessagePackBinary.WriteString(ref bytes, offset, value as string);
						case 12:
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
							return global::MessagePack.MessagePackBinary.WriteDateTime(ref bytes, offset, (global::System.DateTime)value);
						case 11:
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
							return global::MessagePack.MessagePackBinary.WriteDouble(ref bytes, offset, (double)value);
						case 10:
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
							return global::MessagePack.MessagePackBinary.WriteSingle(ref bytes, offset, (float)value);
						case 1:
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
							return global::MessagePack.MessagePackBinary.WriteChar(ref bytes, offset, (char)value);
						default:
							global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
							return global::MessagePack.MessagePackBinary.WriteBoolean(ref bytes, offset, (bool)value);
						case 9:
							goto IL_03d0;
						case 8:
							goto IL_040f;
						case 7:
							goto IL_044e;
						case 6:
							goto IL_048d;
						case 5:
							goto IL_04cc;
						case 4:
							goto IL_050b;
						case 3:
							goto IL_054a;
						case 2:
							goto IL_0589;
						}
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
						if (!(value is byte[] value3))
						{
							throw new global::System.InvalidCastException();
						}
						return global::MessagePack.MessagePackBinary.WriteBytes(ref bytes, offset, value3);
					}
				}
				else if (type.GetTypeInfo().IsEnum)
				{
					global::System.Type underlyingType = global::System.Enum.GetUnderlyingType(type);
					int num = typeToJumpCode[underlyingType];
					if ((uint)(num + -2) <= 7u)
					{
						switch (num + -2)
						{
						case 7:
							break;
						case 6:
							goto IL_040f;
						case 5:
							goto IL_044e;
						case 4:
							goto IL_048d;
						case 3:
							goto IL_04cc;
						case 2:
							goto IL_050b;
						case 1:
							goto IL_054a;
						default:
							goto IL_0589;
						}
						goto IL_03d0;
					}
				}
				else
				{
					if (value is global::System.Collections.IDictionary)
					{
						global::System.Collections.IDictionary dictionary2 = value as global::System.Collections.IDictionary;
						int num2 = global::MessagePack.MessagePackBinary.WriteMapHeader(ref bytes, offset, dictionary2.Count);
						enumerator = dictionary2.GetEnumerator();
						int num4;
						int num6;
						try
						{
							num3 = num2 + offset;
							num4 = num2 + offset;
							while (true)
							{
								num3 = num4;
								if (!enumerator.MoveNext())
								{
									break;
								}
								num3 = num4;
								object current = enumerator.Current;
								num3 = num4;
								if (current == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::System.Collections.DictionaryEntry reference = (global::System.Collections.DictionaryEntry)current;
								num3 = num4;
								object key = reference.Key;
								object value4 = reference.Value;
								num3 = num4;
								int num5 = Serialize(ref bytes, num4, key, formatterResolver);
								num3 = num5 + num4;
								num4 = Serialize(ref bytes, num5 + num4, value4, formatterResolver) + (num5 + num4);
							}
						}
						catch (global::System.Exception ex)
						{
							ex2 = ex;
							num6 = 0;
							goto IL_0795;
						}
						ex2 = null;
						num6 = 37;
						num3 = num4;
						goto IL_0795;
					}
					if (value is global::System.Collections.ICollection)
					{
						global::System.Collections.ICollection collection2 = value as global::System.Collections.ICollection;
						int num7 = global::MessagePack.MessagePackBinary.WriteArrayHeader(ref bytes, offset, collection2.Count);
						enumerator2 = collection2.GetEnumerator();
						try
						{
							num3 = num7 + offset;
							num3 = num7 + offset;
							while (enumerator2.MoveNext())
							{
								num3 = Serialize(ref bytes, num3, enumerator2.Current, formatterResolver) + num3;
							}
						}
						catch (global::System.Exception ex3)
						{
							ex2 = ex3;
							goto IL_0926;
						}
						ex2 = null;
						goto IL_0926;
					}
				}
				throw new global::System.InvalidOperationException("Not supported primitive object resolver. type:" + type.Name);
			}
			return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			IL_0589:
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			return global::MessagePack.MessagePackBinary.WriteSByteForceSByteBlock(ref bytes, offset, (sbyte)value);
			IL_054a:
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			return global::MessagePack.MessagePackBinary.WriteByteForceByteBlock(ref bytes, offset, (byte)value);
			IL_050b:
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			return global::MessagePack.MessagePackBinary.WriteInt16ForceInt16Block(ref bytes, offset, (short)value);
			IL_048d:
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			return global::MessagePack.MessagePackBinary.WriteInt32ForceInt32Block(ref bytes, offset, (int)value);
			IL_040f:
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			return global::MessagePack.MessagePackBinary.WriteInt64ForceInt64Block(ref bytes, offset, (long)value);
			IL_03d0:
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			return global::MessagePack.MessagePackBinary.WriteUInt64ForceUInt64Block(ref bytes, offset, (ulong)value);
			IL_0926:
			if (enumerator2 is global::System.IDisposable disposable)
			{
				disposable.Dispose();
			}
			if (ex2 == null)
			{
				return num3 - offset;
			}
			throw ex2;
			IL_04cc:
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			return global::MessagePack.MessagePackBinary.WriteUInt16ForceUInt16Block(ref bytes, offset, (ushort)value);
			IL_044e:
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			return global::MessagePack.MessagePackBinary.WriteUInt32ForceUInt32Block(ref bytes, offset, (uint)value);
			IL_0795:
			if (enumerator is global::System.IDisposable disposable2)
			{
				disposable2.Dispose();
			}
			if (ex2 == null)
			{
				return num3 - offset;
			}
			throw ex2;
		}

		public object Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::MessagePack.MessagePackType messagePackType = global::MessagePack.MessagePackBinary.GetMessagePackType(bytes, offset);
			if ((uint)((int)messagePackType + -1) <= 8u)
			{
				object result;
				switch ((int)messagePackType + -1)
				{
				case 8:
					if ((byte)(sbyte)(~(byte)global::MessagePack.MessagePackBinary.ReadExtensionFormatHeader(bytes, offset, out readSize).TypeCode) != 0)
					{
						throw new global::System.InvalidOperationException("Invalid primitive bytes.");
					}
					result = global::MessagePack.MessagePackBinary.ReadDateTime(bytes, offset, out readSize);
					break;
				case 7:
				{
					int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
					int num2 = readSize;
					IMessagePackFormatter<object> formatter = formatterResolver.GetFormatter<object>();
					global::System.Collections.Generic.Dictionary<object, object> dictionary = new global::System.Collections.Generic.Dictionary<object, object>(num);
					int num7;
					if (num >= 1)
					{
						int num3 = num2 + offset;
						int num4 = 0;
						int num5;
						int num6;
						while (true)
						{
							object key = formatter.Deserialize(bytes, num3, formatterResolver, out readSize);
							num5 = readSize;
							object value = formatter.Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							num6 = readSize;
							dictionary.Add(key, value);
							if (num4 + 1 == num)
							{
								break;
							}
							num3 = num6 + (num5 + num3);
							num4++;
						}
						num7 = num6 + (num5 + num3) - offset;
						result = dictionary;
					}
					else
					{
						num7 = num2 + offset - offset;
						result = dictionary;
					}
					readSize = num7;
					break;
				}
				case 6:
				{
					int num8 = global::MessagePack.MessagePackBinary.ReadArrayHeader(bytes, offset, out readSize);
					int num9 = readSize;
					IMessagePackFormatter<object> formatter2 = formatterResolver.GetFormatter<object>();
					object[] array = new object[num8];
					int num7;
					if (num8 < 1)
					{
						num7 = num9 + offset - offset;
						result = array;
						readSize = num7;
						break;
					}
					int num10 = num9 + offset;
					long num11 = 0L;
					int num12;
					while (true)
					{
						object obj = formatter2.Deserialize(bytes, num10, formatterResolver, out readSize);
						if (array == null)
						{
							throw new global::System.NullReferenceException();
						}
						if (obj != null && !(obj is object))
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						array[(nint)num11] = obj;
						num12 = readSize;
						if (num11 + 1L == (uint)num8)
						{
							break;
						}
						num10 = num12 + num10;
						num11++;
					}
					num7 = num12 + num10 - offset;
					result = array;
					readSize = num7;
					break;
				}
				case 5:
					return global::MessagePack.MessagePackBinary.ReadBytes(bytes, offset, out readSize);
				case 4:
					return global::MessagePack.MessagePackBinary.ReadString(bytes, offset, out readSize);
				case 3:
				{
					byte b2 = bytes[offset];
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
					result = ((b2 != 202) ? ((object)global::MessagePack.MessagePackBinary.ReadDouble(bytes, offset, out readSize)) : ((object)global::MessagePack.MessagePackBinary.ReadSingle(bytes, offset, out readSize)));
					break;
				}
				case 2:
					result = global::MessagePack.MessagePackBinary.ReadBoolean(bytes, offset, out readSize);
					break;
				case 1:
				{
					int num7 = 1;
					result = null;
					readSize = num7;
					break;
				}
				default:
					{
						byte b = bytes[offset];
						if ((uint)b >= 224u)
						{
							goto IL_0817;
						}
						if ((byte)((uint)b >> (7 & 7)) << 7 == 0)
						{
							goto IL_07ef;
						}
						if ((uint)(b + -204) > 7u)
						{
							throw new global::System.InvalidOperationException("Invalid primitive bytes.");
						}
						switch (b + -204)
						{
						case 7:
							break;
						case 6:
							goto IL_0727;
						case 5:
							goto IL_074f;
						case 3:
							goto IL_0777;
						case 2:
							goto IL_079f;
						case 1:
							goto IL_07c7;
						default:
							goto IL_07ef;
						case 4:
							goto IL_0817;
						}
						result = global::MessagePack.MessagePackBinary.ReadInt64(bytes, offset, out readSize);
						break;
					}
					IL_07ef:
					result = global::MessagePack.MessagePackBinary.ReadByte(bytes, offset, out readSize);
					break;
					IL_07c7:
					result = global::MessagePack.MessagePackBinary.ReadUInt16(bytes, offset, out readSize);
					break;
					IL_079f:
					result = global::MessagePack.MessagePackBinary.ReadUInt32(bytes, offset, out readSize);
					break;
					IL_0777:
					result = global::MessagePack.MessagePackBinary.ReadUInt64(bytes, offset, out readSize);
					break;
					IL_074f:
					result = global::MessagePack.MessagePackBinary.ReadInt16(bytes, offset, out readSize);
					break;
					IL_0727:
					result = global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
					break;
					IL_0817:
					result = global::MessagePack.MessagePackBinary.ReadSByte(bytes, offset, out readSize);
					break;
				}
				return result;
			}
			throw new global::System.InvalidOperationException("Invalid primitive bytes.");
		}
	}
}
