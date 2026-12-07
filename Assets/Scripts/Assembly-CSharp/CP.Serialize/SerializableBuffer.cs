using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace CP.Serialize
{
	public class SerializableBuffer
	{
		private const int DEFAULT_CAPACITY = 512;

		public static readonly global::UnityEngine.Vector2 VECTOR2_ZERO = global::UnityEngine.Vector2.zero;

		public static readonly global::UnityEngine.Vector3 VECTOR3_ZERO = global::UnityEngine.Vector3.zero;

		public static readonly global::UnityEngine.Quaternion QUATERNION_IDENTITY = global::UnityEngine.Quaternion.identity;

		private byte[] _buffer;

		private int _expandSize = 512;

		private global::CP.BitConverterBuffer _converterBuffer = new global::CP.BitConverterBuffer();

		public int Length
		{
			get
			{
				return _buffer.Length;
			}
			set
			{
				int num = _buffer.Length;
				if (num < value)
				{
					Buffer = new byte[global::System.Math.Max(value, _expandSize + num)];
				}
			}
		}

		public int WriteLength { get; private set; }

		public int Position { get; private set; }

		public byte[] Buffer
		{
			get
			{
				return _buffer;
			}
			private set
			{
				byte[] buffer = _buffer;
				if (value != null && buffer != null)
				{
					int num = value.Length;
					int num2 = buffer.Length;
					System.Buffer.BlockCopy(buffer, 0, value, 0, (num >= num2) ? num2 : num);
				}
				_buffer = value;
			}
		}

		public SerializableBuffer()
			: this(512)
		{
		}

		public SerializableBuffer(int capacity, int expandSize = -1)
		{
			_buffer = new byte[capacity];
			_expandSize = ((expandSize != -1) ? expandSize : capacity);
		}

		public int Seek(int position)
		{
			int result;
			if (_buffer.Length > position)
			{
				result = Position;
				Position = position;
			}
			else
			{
				result = -1;
			}
			return result;
		}

		public SerializableBuffer Rewind()
		{
			Position = 0;
			return this;
		}

		public SerializableBuffer CopyFrom(byte[] src, int offset, int length)
		{
			Length = Position + length;
			System.Buffer.BlockCopy(src, offset, _buffer, Position, length);
			Position += length;
			return this;
		}

		public SerializableBuffer CopyFrom(float[] src, int offset, int length)
		{
			Length = Position + ((length & 0x3FFFFFFF) << 2);
			System.Buffer.BlockCopy(src, (offset & 0x3FFFFFFF) << 2, _buffer, Position, (length & 0x3FFFFFFF) << 2);
			Position += (length & 0x3FFFFFFF) << 2;
			return this;
		}

		public SerializableBuffer CopyFrom(SerializableBuffer src, int offset, int length)
		{
			Length = Position + length;
			System.Buffer.BlockCopy(src._buffer, offset, _buffer, Position, length);
			Position += length;
			return this;
		}

		public SerializableBuffer CopyFrom(global::System.IO.Stream src, int offset, int length)
		{
			Length = Position + length;
			long position = src.Position;
			src.Position = offset;
			int num = src.Read(_buffer, Position, length);
			src.Position = position;
			Position += length;
			return this;
		}

		public SerializableBuffer CopyTo(byte[] dest, int offset, int length)
		{
			System.Buffer.BlockCopy(srcOffset: Position, src: _buffer, dst: dest, dstOffset: offset, count: length);
			Position += length;
			return this;
		}

		public SerializableBuffer CopyTo(float[] dest, int offset, int length)
		{
			System.Buffer.BlockCopy(_buffer, Position, dest, (offset & 0x3FFFFFFF) << 2, (length & 0x3FFFFFFF) << 2);
			Position += (length & 0x3FFFFFFF) << 2;
			return this;
		}

		public int Compress(int offset, int length)
		{
			using global::CP.CacheHolder<global::CP.Serialize.SerializableBufferCache> cacheHolder = SerializableBufferCache.GetCacheHolder();
			return global::CP.GZipUtility.Compress(((SerializableBuffer)cacheHolder.Cache).CopyFrom(_buffer, offset, length)._buffer, 0, length, _buffer);
		}

		public SerializableBuffer Decompress(int offset, int length, int decompressedLength)
		{
			global::CP.CacheHolder<global::CP.Serialize.SerializableBufferCache> cacheHolder = SerializableBufferCache.GetCacheHolder();
			int num;
			try
			{
				SerializableBuffer serializableBuffer = cacheHolder.Cache;
				SerializableBuffer serializableBuffer2 = serializableBuffer.CopyFrom(_buffer, offset, length);
				Length = decompressedLength;
				num = global::CP.GZipUtility.Decompress(serializableBuffer._buffer, 0, length, _buffer);
			}
			catch (global::System.Exception ex)
			{
				cacheHolder.Dispose();
				if (ex == null)
				{
					return this;
				}
				throw;
			}
			Position = num;
			cacheHolder.Dispose();
			return this;
		}

		public bool ReadBool(bool defaultValue = false)
		{
			byte[] buffer = _buffer;
			int num = Position;
			bool result;
			if (num + 1 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = global::CP.CustomBitConverter.ToBoolean(buffer, num);
				Position = num + 1;
			}
			return result;
		}

		public byte ReadByte(byte defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			byte result;
			if (num + 1 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = buffer[num];
				Position = num + 1;
			}
			return result;
		}

		public sbyte ReadSByte(sbyte defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			if (num + 1 > buffer.Length)
			{
				return defaultValue;
			}
			byte result = buffer[num];
			Position = num + 1;
			return (sbyte)result;
		}

		public short ReadShort(short defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			short result;
			if (num + 2 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = global::CP.CustomBitConverter.ToInt16(buffer, num);
				Position = num + 2;
			}
			return result;
		}

		public ushort ReadUShort(ushort defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			ushort result;
			if (num + 2 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = global::CP.CustomBitConverter.ToUInt16(buffer, num);
				Position = num + 2;
			}
			return result;
		}

		public int ReadInt(int defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			int result;
			if (num + 4 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = global::CP.CustomBitConverter.ToInt32(buffer, num);
				Position = num + 4;
			}
			return result;
		}

		public uint ReadUInt(uint defaultValue = 0u)
		{
			byte[] buffer = _buffer;
			int num = Position;
			uint result;
			if (num + 4 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = global::CP.CustomBitConverter.ToUInt32(buffer, num);
				Position = num + 4;
			}
			return result;
		}

		public long ReadLong(long defaultValue = 0L)
		{
			byte[] buffer = _buffer;
			int num = Position;
			long result;
			if (num + 8 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = global::CP.CustomBitConverter.ToInt64(buffer, num);
				Position = num + 8;
			}
			return result;
		}

		public ulong ReadULong(ulong defaultValue = 0uL)
		{
			byte[] buffer = _buffer;
			int num = Position;
			ulong result;
			if (num + 8 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = global::CP.CustomBitConverter.ToUInt64(buffer, num);
				Position = num + 8;
			}
			return result;
		}

		public float ReadFloat(float defaultValue = 0f)
		{
			byte[] buffer = _buffer;
			int num = Position;
			float result;
			if (num + 4 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = global::CP.CustomBitConverter.ToSingle(buffer, num);
				Position = num + 4;
			}
			return result;
		}

		public double ReadDouble(double defaultValue = 0.0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			double result;
			if (num + 8 > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = global::CP.CustomBitConverter.ToDouble(buffer, num);
				Position = num + 8;
			}
			return result;
		}

		public global::UnityEngine.Vector2 ReadVector2()
		{
			return ReadVector2(VECTOR2_ZERO);
		}

		public global::UnityEngine.Vector2 ReadVector2(global::UnityEngine.Vector2 defaultValue)
		{
			byte[] buffer = _buffer;
			int num = Position;
			float y;
			float x2;
			if (num + 8 > buffer.Length)
			{
				float x = defaultValue.x;
				y = defaultValue.y;
				x2 = x;
			}
			else
			{
				x2 = global::CP.CustomBitConverter.ToSingle(buffer, num);
				int num2 = Position;
				byte[] buffer2 = _buffer;
				Position = num2 + 4;
				y = global::CP.CustomBitConverter.ToSingle(buffer2, num2 + 4);
				Position += 4;
			}
			return new global::UnityEngine.Vector2
			{
				x = x2,
				y = y
			};
		}

		public global::UnityEngine.Vector3 ReadVector3()
		{
			return ReadVector3(VECTOR3_ZERO);
		}

		public global::UnityEngine.Vector3 ReadVector3(global::UnityEngine.Vector3 defaultValue)
		{
			byte[] buffer = _buffer;
			int num = Position;
			float z;
			float y2;
			float x2;
			if (num + 12 > buffer.Length)
			{
				float x = defaultValue.x;
				float y = defaultValue.y;
				z = defaultValue.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = global::CP.CustomBitConverter.ToSingle(buffer, num);
				int num2 = Position;
				byte[] buffer2 = _buffer;
				Position = num2 + 4;
				y2 = global::CP.CustomBitConverter.ToSingle(buffer2, num2 + 4);
				int num3 = Position;
				byte[] buffer3 = _buffer;
				Position = num3 + 4;
				z = global::CP.CustomBitConverter.ToSingle(buffer3, num3 + 4);
				Position += 4;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		public global::UnityEngine.Quaternion ReadQuaternion()
		{
			return ReadQuaternion(QUATERNION_IDENTITY);
		}

		public global::UnityEngine.Quaternion ReadQuaternion(global::UnityEngine.Quaternion defaultValue)
		{
			byte[] buffer = _buffer;
			int num = Position;
			float w;
			float z2;
			float y2;
			float x2;
			if (num + 16 > buffer.Length)
			{
				float x = defaultValue.x;
				float y = defaultValue.y;
				float z = defaultValue.z;
				w = defaultValue.w;
				z2 = z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = global::CP.CustomBitConverter.ToSingle(buffer, num);
				int num2 = Position;
				byte[] buffer2 = _buffer;
				Position = num2 + 4;
				y2 = global::CP.CustomBitConverter.ToSingle(buffer2, num2 + 4);
				int num3 = Position;
				byte[] buffer3 = _buffer;
				Position = num3 + 4;
				z2 = global::CP.CustomBitConverter.ToSingle(buffer3, num3 + 4);
				int num4 = Position;
				byte[] buffer4 = _buffer;
				Position = num4 + 4;
				w = global::CP.CustomBitConverter.ToSingle(buffer4, num4 + 4);
				Position += 4;
			}
			return new global::UnityEngine.Quaternion
			{
				x = x2,
				y = y2,
				z = z2,
				w = w
			};
		}

		public string ReadString(string defaultValue = "")
		{
			int num = ReadTinyIntValue(ReadByte(byte.MaxValue));
			byte[] buffer = _buffer;
			int num2 = Position;
			string result;
			if (num2 + num > buffer.Length)
			{
				result = defaultValue;
			}
			else
			{
				result = ((num != 0) ? global::System.Text.Encoding.UTF8.GetString(index: Position, bytes: _buffer, count: num) : defaultValue);
				Position = num2 + num;
			}
			return result;
		}

		public byte[] ReadByteArray(byte[] value, int length)
		{
			byte[] buffer = _buffer;
			int num = Position;
			if (num + length > buffer.Length)
			{
				return null;
			}
			System.Buffer.BlockCopy(buffer, num, value, 0, length);
			Position = num + length;
			return value;
		}

		public int[] ReadIntArray()
		{
			int num = ReadTinyIntValue(ReadByte(byte.MaxValue));
			int[] array = MakeArray<int>(num);
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = ReadTinyIntValue(ReadByte(byte.MaxValue));
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				return array;
			}
			return array;
		}

		public int ReadTinyInt(int defaultValue = 0)
		{
			return ReadTinyIntValue(ReadByte(byte.MaxValue), defaultValue);
		}

		private object ReadObject()
		{
			byte b = ReadByte(byte.MaxValue);
			if ((uint)b <= 46u)
			{
				switch (b)
				{
				case 3:
					return null;
				case 4:
					return null;
				case 12:
					return null;
				case 13:
					return null;
				case 15:
					return null;
				case 16:
					return null;
				case 22:
					return null;
				case 25:
					return null;
				case 27:
					return null;
				case 29:
					return null;
				case 31:
					return null;
				case 32:
					return null;
				case 33:
					return null;
				case 38:
					return false;
				case 37:
					return true;
				case 36:
					return QUATERNION_IDENTITY;
				case 35:
					return VECTOR3_ZERO;
				case 34:
					return new global::System.Collections.Generic.Dictionary<string, object>();
				case 30:
					return new int[0];
				case 28:
					return new byte[0];
				case 26:
					return "";
				case 24:
					return 0.0;
				case 23:
					return 0f;
				case 21:
					return 0u;
				case 20:
					return (short)0;
				case 19:
					return 0;
				case 18:
					return (byte)0;
				case 17:
				case 39:
				case 40:
					return ReadTinyShortValue(b, 0);
				case 14:
					return ReadIntArrayValue(14);
				case 11:
				{
					global::System.Collections.Generic.Dictionary<string, object> value = null;
					ReadDictionaryStrObj(11, ref value);
					return value;
				}
				case 10:
					return ReadTinyQuaternionValue(10);
				case 9:
					return ReadTinyVector3Value(9);
				case 8:
					return ReadByteArrayValue(8);
				case 7:
					return ReadTinyStringValue(7);
				case 6:
					return ReadDouble();
				case 5:
					return ReadFloat();
				case 2:
				case 45:
				case 46:
					return ReadTinyUIntValue(b);
				case 1:
				case 41:
				case 42:
				case 43:
				case 44:
					return ReadTinyIntValue(b);
				default:
					return ReadByte(0);
				}
			}
			if (b == 254)
			{
				return ReadEnumTypeValue();
			}
			return null;
		}

		private byte ReadByteTypeValue(byte type, byte defaultValue = 0)
		{
			if (type != 18)
			{
				if (type != 0)
				{
					return defaultValue;
				}
				return ReadByte(defaultValue);
			}
			return 0;
		}

		private short ReadShortTypeValue(byte type, short defaultValue = 0)
		{
			return ReadTinyShortValue(type, defaultValue);
		}

		private int ReadIntTypeValue(byte type, int defaultValue = 0)
		{
			return ReadTinyIntValue(type, defaultValue);
		}

		private uint ReadUIntTypeValue(byte type, uint defaultValue = 0u)
		{
			return ReadTinyUIntValue(type, defaultValue);
		}

		private bool ReadBoolTypeValue(byte type, bool defaultValue = false)
		{
			if (type != 37)
			{
				if (type != 38)
				{
					return defaultValue;
				}
				return false;
			}
			return true;
		}

		private float ReadFloatTypeValue(byte type, float defaultValue = 0f)
		{
			if (type != 23)
			{
				if (type != 5)
				{
					return defaultValue;
				}
				return ReadFloat(defaultValue);
			}
			return 0f;
		}

		private double ReadDoubleTypeValue(byte type, double defaultValue = 0.0)
		{
			if (type != 24)
			{
				if (type != 6)
				{
					return defaultValue;
				}
				return ReadDouble(defaultValue);
			}
			return 0.0;
		}

		private string ReadStringTypeValue(string defaultValue = "")
		{
			return ReadTinyStringValue(ReadByte(byte.MaxValue), defaultValue);
		}

		private string ReadStringTypeValue(byte type, string defaultValue = "")
		{
			return ReadTinyStringValue(type, defaultValue);
		}

		private byte[] ReadByteArrayTypeValue(byte type, byte[] defaultValue = null)
		{
			return ReadByteArrayValue(type, defaultValue);
		}

		private int[] ReadIntArrayTypeValue(byte type, int[] defaultValue = null)
		{
			return ReadIntArrayValue(type, defaultValue);
		}

		private global::UnityEngine.Vector3 ReadVector3TypeValue(byte type)
		{
			return ReadTinyVector3Value(type);
		}

		private global::UnityEngine.Quaternion ReadQuaternionTypeValue(byte type)
		{
			return ReadTinyQuaternionValue(type);
		}

		private global::System.Collections.Generic.Dictionary<string, object> ReadDictionaryStrObjTypeValue(byte type)
		{
			global::System.Collections.Generic.Dictionary<string, object> value = null;
			ReadDictionaryStrObj(type, ref value);
			return value;
		}

		private object ReadEnumTypeValue()
		{
			string text = ReadTinyStringValue(ReadByte(byte.MaxValue));
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			int value = ReadTinyIntValue(ReadByte(byte.MaxValue));
			try
			{
				return global::System.Enum.ToObject(global::System.Type.GetType(text), value);
			}
			catch (global::System.Exception)
			{
				return null;
			}
		}

		private byte ReadTinyByteValue(byte type, byte defaultValue = 0)
		{
			if (type != 18)
			{
				if (type != 0)
				{
					return defaultValue;
				}
				return ReadByte(defaultValue);
			}
			return 0;
		}

		private short ReadTinyShortValue(byte type, short defaultValue = 0)
		{
			if ((uint)type <= 20u)
			{
				if (type != 17)
				{
					if (type != 20)
					{
						return defaultValue;
					}
					return 0;
				}
				return ReadShort(defaultValue);
			}
			if (type != 40)
			{
				if (type != 39)
				{
					return defaultValue;
				}
				return ReadTinyShortByte(defaultValue);
			}
			return ReadTinyShortSByte(defaultValue);
		}

		private int ReadTinyIntValue(byte type, int defaultValue = 0)
		{
			if (type > 40)
			{
				if (type != 43)
				{
					if (type != 42)
					{
						if (type != 41)
						{
							return defaultValue;
						}
						return ReadTinyIntByte(defaultValue);
					}
					return ReadTinyIntSByte(defaultValue);
				}
				return ReadTinyIntShort(defaultValue);
			}
			if (type != 1)
			{
				if (type != 19)
				{
					return defaultValue;
				}
				return 0;
			}
			return ReadInt(defaultValue);
		}

		private uint ReadTinyUIntValue(byte type, uint defaultValue = 0u)
		{
			if ((uint)type <= 21u)
			{
				if (type != 2)
				{
					if (type != 21)
					{
						return defaultValue;
					}
					return 0u;
				}
				return ReadUInt(defaultValue);
			}
			if (type != 46)
			{
				if (type != 45)
				{
					return defaultValue;
				}
				return ReadTinyUIntByte(defaultValue);
			}
			return ReadTinyUIntShort(defaultValue);
		}

		private bool ReadTinyBoolValue(byte type, bool defaultValue = false)
		{
			if (type != 37)
			{
				if (type != 38)
				{
					return defaultValue;
				}
				return false;
			}
			return true;
		}

		private float ReadTinyFloatValue(byte type, float defaultValue = 0f)
		{
			if (type != 23)
			{
				if (type != 5)
				{
					return defaultValue;
				}
				return ReadFloat(defaultValue);
			}
			return 0f;
		}

		private double ReadTinyDoubleValue(byte type, double defaultValue = 0.0)
		{
			if (type != 24)
			{
				if (type != 6)
				{
					return defaultValue;
				}
				return ReadDouble(defaultValue);
			}
			return 0.0;
		}

		private string ReadTinyStringValue(byte type, string defaultValue = "")
		{
			if (type != 7)
			{
				if (type != 26)
				{
					return defaultValue;
				}
				return "";
			}
			return ReadString(defaultValue);
		}

		private byte[] ReadByteArrayValue(byte type, byte[] defaultValue = null)
		{
			if (type != 8)
			{
				if (type != 27)
				{
					if (type != 28)
					{
						return defaultValue;
					}
					return new byte[0];
				}
				return null;
			}
			return ReadByteArray(defaultValue);
		}

		private int[] ReadIntArrayValue(byte type, int[] defaultValue = null)
		{
			if (type != 14)
			{
				if (type != 29)
				{
					if (type != 30)
					{
						return defaultValue;
					}
					return new int[0];
				}
				return null;
			}
			return ReadIntArray(null);
		}

		private global::UnityEngine.Vector3 ReadTinyVector3Value(byte type)
		{
			float z;
			float y2;
			float x2;
			if (type == 9)
			{
				global::UnityEngine.Vector3 vector = ReadVector3();
				float x = vector.x;
				float y = vector.y;
				z = vector.z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = VECTOR3_ZERO.x;
				y2 = VECTOR3_ZERO.y;
				z = VECTOR3_ZERO.z;
			}
			return new global::UnityEngine.Vector3
			{
				x = x2,
				y = y2,
				z = z
			};
		}

		private global::UnityEngine.Quaternion ReadTinyQuaternionValue(byte type)
		{
			float w;
			float z2;
			float y2;
			float x2;
			if (type == 10)
			{
				global::UnityEngine.Quaternion quaternion = ReadQuaternion();
				float x = quaternion.x;
				float y = quaternion.y;
				float z = quaternion.z;
				w = quaternion.w;
				z2 = z;
				y2 = y;
				x2 = x;
			}
			else
			{
				x2 = QUATERNION_IDENTITY.x;
				y2 = QUATERNION_IDENTITY.y;
				z2 = QUATERNION_IDENTITY.z;
				w = QUATERNION_IDENTITY.w;
			}
			return new global::UnityEngine.Quaternion
			{
				x = x2,
				y = y2,
				z = z2,
				w = w
			};
		}

		public short ReadTinyShortByte(short defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			if (num + 1 > buffer.Length)
			{
				return defaultValue;
			}
			byte b = buffer[num];
			Position = num + 1;
			return b;
		}

		public short ReadTinyShortSByte(short defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			if (num + 1 > buffer.Length)
			{
				return defaultValue;
			}
			byte b = buffer[num];
			Position = num + 1;
			return (short)(ushort)((sbyte)b & 0xFFFF);
		}

		public int ReadTinyIntByte(int defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			if (num + 1 > buffer.Length)
			{
				return defaultValue;
			}
			byte b = buffer[num];
			Position = num + 1;
			return b;
		}

		public int ReadTinyIntSByte(int defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			if (num + 1 > buffer.Length)
			{
				return defaultValue;
			}
			byte b = buffer[num];
			Position = num + 1;
			return (sbyte)b;
		}

		public int ReadTinyIntShort(int defaultValue = 0)
		{
			byte[] buffer = _buffer;
			int num = Position;
			if (num + 2 > buffer.Length)
			{
				return defaultValue;
			}
			short num2 = global::CP.CustomBitConverter.ToInt16(buffer, num);
			Position = num + 2;
			return num2;
		}

		public uint ReadTinyUIntByte(uint defaultValue = 0u)
		{
			byte[] buffer = _buffer;
			int num = Position;
			if (num + 1 > buffer.Length)
			{
				return defaultValue;
			}
			byte b = buffer[num];
			Position = num + 1;
			return b;
		}

		public uint ReadTinyUIntShort(uint defaultValue = 0u)
		{
			byte[] buffer = _buffer;
			int num = Position;
			if (num + 2 > buffer.Length)
			{
				return defaultValue;
			}
			short num2 = global::CP.CustomBitConverter.ToInt16(buffer, num);
			Position = num + 2;
			return (uint)num2;
		}

		private byte[] ReadByteArray(byte[] defaultValue = null)
		{
			int num = ReadTinyIntValue(ReadByte(byte.MaxValue));
			byte[] buffer = _buffer;
			int num2 = Position;
			byte[] array;
			if (num2 + num > buffer.Length)
			{
				array = defaultValue;
			}
			else
			{
				array = new byte[num];
				System.Buffer.BlockCopy(_buffer, Position, array, 0, num);
				Position = num2 + num;
			}
			return array;
		}

		private int[] ReadIntArray(int[] defaultValue = null)
		{
			int num = ReadTinyIntValue(ReadByte(byte.MaxValue));
			int[] array = new int[num];
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					array[(nint)num2] = ReadTinyIntValue(ReadByte(byte.MaxValue));
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				return array;
			}
			return array;
		}

		public global::System.Collections.Generic.Dictionary<string, object> ReadDictionaryStrObjValue(byte type)
		{
			global::System.Collections.Generic.Dictionary<string, object> value = null;
			ReadDictionaryStrObj(type, ref value);
			return value;
		}

		public void ReadDictionaryStrObj(ref global::System.Collections.Generic.Dictionary<string, object> value)
		{
			ReadDictionaryStrObj(ReadByte(byte.MaxValue), ref value);
		}

		public void ReadDictionaryStrObj(byte type, ref global::System.Collections.Generic.Dictionary<string, object> value)
		{
			if (type != 11)
			{
				if (type != 34)
				{
					if (type == 33)
					{
						value = null;
					}
				}
				else
				{
					value = new global::System.Collections.Generic.Dictionary<string, object>();
					value.Clear();
				}
				return;
			}
			value = new global::System.Collections.Generic.Dictionary<string, object>();
			int num = ReadTinyIntValue(ReadByte(byte.MaxValue));
			if (num < 1)
			{
				return;
			}
			while (true)
			{
				string key = ReadString();
				object value2 = ReadObject();
				value[key] = value2;
				if (num == 1)
				{
					break;
				}
				num += -1;
			}
		}

		public bool ReadBuffer(global::System.IO.Stream stream, int length)
		{
			if (_buffer.Length < length)
			{
				Length = length;
			}
			int num = stream.Read(_buffer, 0, length);
			if (num == length)
			{
				WriteLength = length;
				Position = 0;
			}
			return num == length;
		}

		private byte ReadValueType()
		{
			return ReadByte(byte.MaxValue);
		}

		private static T[] MakeArray<T>(int length)
		{
			if (length > 0)
			{
				return new T[length];
			}
			if ((uint)length >> 31 << 31 == 0)
			{
				return MakeEmptyArray<T>();
			}
			return null;
		}

		private static T[] MakeEmptyArray<T>()
		{
			global::System.Collections.Generic.IEnumerable<T> enumerable = global::System.Linq.Enumerable.Empty<T>();
			T[] array;
			if (enumerable != null)
			{
				array = enumerable as T[];
				if (array == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				array = null;
			}
			return array;
		}

		public SerializableBuffer Write(bool value)
		{
			return Write(value ? ((byte)1) : ((byte)0));
		}

		public SerializableBuffer Write(byte value)
		{
			byte[] buffer = _buffer;
			int num = Position;
			long num2;
			if (num + 1 <= buffer.Length)
			{
				num2 = (uint)num;
			}
			else
			{
				Length = _expandSize + (num + 1);
				buffer = _buffer;
				num2 = (uint)Position;
			}
			buffer[(nint)num2] = value;
			WriteLength = num + 1;
			Position = num + 1;
			return this;
		}

		public SerializableBuffer Write(short value)
		{
			return WriteShortValue(value);
		}

		public SerializableBuffer Write(ushort value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer Write(int value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer Write(uint value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer Write(long value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer Write(ulong value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer Write(float value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer Write(double value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer Write(global::UnityEngine.Vector2 value)
		{
			SerializableBuffer serializableBuffer = Write(global::CP.CustomBitConverter.GetBytes(value.x, _converterBuffer));
			return Write(global::CP.CustomBitConverter.GetBytes(value.y, _converterBuffer));
		}

		public SerializableBuffer Write(global::UnityEngine.Vector3 value)
		{
			SerializableBuffer serializableBuffer = Write(global::CP.CustomBitConverter.GetBytes(value.x, _converterBuffer));
			SerializableBuffer serializableBuffer2 = Write(global::CP.CustomBitConverter.GetBytes(value.y, _converterBuffer));
			return Write(global::CP.CustomBitConverter.GetBytes(value.z, _converterBuffer));
		}

		public SerializableBuffer Write(global::UnityEngine.Quaternion value)
		{
			SerializableBuffer serializableBuffer = Write(global::CP.CustomBitConverter.GetBytes(value.x, _converterBuffer));
			SerializableBuffer serializableBuffer2 = Write(global::CP.CustomBitConverter.GetBytes(value.y, _converterBuffer));
			SerializableBuffer serializableBuffer3 = Write(global::CP.CustomBitConverter.GetBytes(value.z, _converterBuffer));
			return Write(global::CP.CustomBitConverter.GetBytes(value.w, _converterBuffer));
		}

		public SerializableBuffer Write(string value)
		{
			int byteCount = global::System.Text.Encoding.UTF8.GetByteCount(value);
			SerializableBuffer serializableBuffer = WriteTinyInt(byteCount);
			if (byteCount >= 1)
			{
				byte[] stringBuffer = _converterBuffer.GetStringBuffer(byteCount);
				int bytes = global::System.Text.Encoding.UTF8.GetBytes(value, 0, byteCount, stringBuffer, 0);
				SerializableBuffer serializableBuffer2 = Write(stringBuffer, byteCount);
			}
			return this;
		}

		public SerializableBuffer Write(int[] value)
		{
			if (value != null)
			{
				int num = value.Length;
				SerializableBuffer serializableBuffer = WriteTinyInt(num);
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						SerializableBuffer serializableBuffer2 = WriteTinyInt(value[(nint)num2]);
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
			}
			else
			{
				SerializableBuffer serializableBuffer3 = WriteTinyInt(-1);
			}
			return this;
		}

		public SerializableBuffer Write(long[] value)
		{
			if (value != null)
			{
				int num = value.Length;
				SerializableBuffer serializableBuffer = WriteTinyInt(num);
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						SerializableBuffer serializableBuffer2 = WriteTinyLong(value[(nint)num2]);
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
			}
			else
			{
				SerializableBuffer serializableBuffer3 = WriteTinyInt(-1);
			}
			return this;
		}

		public SerializableBuffer WriteByte(byte value)
		{
			if (value != 0)
			{
				return Write((byte)0).WriteByteValue(value);
			}
			return Write((byte)18);
		}

		public SerializableBuffer WriteByteValue(byte value)
		{
			byte[] buffer = _buffer;
			int num = Position;
			long num2;
			if (num + 1 <= buffer.Length)
			{
				num2 = (uint)num;
			}
			else
			{
				Length = _expandSize + (num + 1);
				buffer = _buffer;
				num2 = (uint)Position;
			}
			buffer[(nint)num2] = value;
			WriteLength = num + 1;
			Position = num + 1;
			return this;
		}

		public SerializableBuffer WriteSByteValue(sbyte value)
		{
			byte[] buffer = _buffer;
			int num = Position;
			long num2;
			if (num + 1 <= buffer.Length)
			{
				num2 = (uint)num;
			}
			else
			{
				Length = _expandSize + (num + 1);
				buffer = _buffer;
				num2 = (uint)Position;
			}
			buffer[(nint)num2] = (byte)value;
			WriteLength = num + 1;
			Position = num + 1;
			return this;
		}

		public SerializableBuffer WriteBool(bool value)
		{
			return Write((byte)((!value) ? 38 : 37));
		}

		public SerializableBuffer WriteShort(short value)
		{
			return WriteTinyShort(value);
		}

		public SerializableBuffer WriteTinyShort(short value)
		{
			if ((ushort)value != 0)
			{
				if (((sbyte)(byte)(ushort)(short)((ushort)value & (ushort)0xFF) & 0xFFFF) != (ushort)value)
				{
					if ((uint)(ushort)value > 255u)
					{
						return Write((byte)17).WriteShortValue(value);
					}
					return Write((byte)39).WriteByteValue((byte)(ushort)(short)((ushort)value & (ushort)0xFF));
				}
				return Write((byte)40).WriteSByteValue((sbyte)(byte)(ushort)(short)((ushort)value & (ushort)0xFF));
			}
			return Write((byte)20);
		}

		public SerializableBuffer WriteShortValue(short value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer WriteUShortValue(ushort value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer WriteInt(int value)
		{
			return WriteTinyInt(value);
		}

		public SerializableBuffer WriteTinyInt(int value)
		{
			if (value != 0)
			{
				if ((uint)value > 255u)
				{
					if (value != (sbyte)(byte)(value & 0xFF))
					{
						if (value != (short)(ushort)(value & 0xFFFF))
						{
							if ((uint)value >> 16 != 0)
							{
								return Write((byte)1).WriteIntValue(value);
							}
							return Write((byte)44).WriteUShortValue((ushort)(value & 0xFFFF));
						}
						return Write((byte)43).WriteShortValue((short)(ushort)(value & 0xFFFF));
					}
					return Write((byte)42).WriteSByteValue((sbyte)(byte)(value & 0xFF));
				}
				return Write((byte)41).WriteByteValue((byte)(value & 0xFF));
			}
			return Write((byte)19);
		}

		public SerializableBuffer WriteIntValue(int value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer WriteUInt(uint value)
		{
			return WriteTinyUInt(value);
		}

		public SerializableBuffer WriteTinyUInt(uint value)
		{
			if (value != 0)
			{
				if (value <= 255)
				{
					return Write((byte)45).WriteByteValue((byte)(value & 0xFF));
				}
				if (value >> 16 == 0)
				{
					return Write((byte)46).WriteShortValue((short)(ushort)(value & 0xFFFF));
				}
				return Write((byte)2).WriteUIntValue(value);
			}
			return Write((byte)21);
		}

		public SerializableBuffer WriteUIntValue(uint value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer WriteLong(long value)
		{
			return WriteTinyLong(value);
		}

		public SerializableBuffer WriteTinyLong(long value)
		{
			if (value != 0L)
			{
				if ((ulong)value > 255uL)
				{
					if (value != (sbyte)(byte)(value & 0xFFL))
					{
						if (value != (short)(ushort)(value & 0xFFFFL))
						{
							if ((ulong)value >> 16 != 0L)
							{
								return Write((byte)3).WriteLongValue(value);
							}
							return Write((byte)50).WriteUShortValue((ushort)(value & 0xFFFFL));
						}
						return Write((byte)49).WriteShortValue((short)(ushort)(value & 0xFFFFL));
					}
					return Write((byte)48).WriteSByteValue((sbyte)(byte)(value & 0xFFL));
				}
				return Write((byte)47).WriteByteValue((byte)(value & 0xFFL));
			}
			return Write((byte)22);
		}

		public SerializableBuffer WriteLongValue(long value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer WriteLongArray(long[] value)
		{
			if (value != null)
			{
				if (value.Length != 0)
				{
					return Write((byte)15).WriteLongArrayValue(value);
				}
				return Write((byte)32);
			}
			return Write((byte)31);
		}

		public SerializableBuffer WriteLongArrayValue(long[] value)
		{
			int num = value.Length;
			SerializableBuffer serializableBuffer = WriteTinyInt(num);
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					SerializableBuffer serializableBuffer2 = WriteTinyLong(value[(nint)num2]);
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				return this;
			}
			return this;
		}

		public SerializableBuffer WriteFloat(float value)
		{
			if (value == 0f)
			{
				return Write((byte)23);
			}
			return Write((byte)5).WriteFloatValue(value);
		}

		public SerializableBuffer WriteFloatValue(float value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer WriteDouble(double value)
		{
			if (value == 0.0)
			{
				return Write((byte)24);
			}
			return Write((byte)6).WriteDoubleValue(value);
		}

		public SerializableBuffer WriteDoubleValue(double value)
		{
			return Write(global::CP.CustomBitConverter.GetBytes(value, _converterBuffer));
		}

		public SerializableBuffer WriteString(string value)
		{
			if (value.Length != 0)
			{
				return Write((byte)7).WriteStringValue(value);
			}
			return Write((byte)26);
		}

		public SerializableBuffer WriteStringValue(string value)
		{
			int byteCount = global::System.Text.Encoding.UTF8.GetByteCount(value);
			SerializableBuffer serializableBuffer = WriteTinyInt(byteCount);
			byte[] stringBuffer = _converterBuffer.GetStringBuffer(byteCount);
			int bytes = global::System.Text.Encoding.UTF8.GetBytes(value, 0, byteCount, stringBuffer, 0);
			return Write(stringBuffer, byteCount);
		}

		public SerializableBuffer WriteByteArray(byte[] value)
		{
			if (value != null)
			{
				if (value.Length != 0)
				{
					SerializableBuffer serializableBuffer = Write((byte)8).WriteTinyInt(value.Length);
					SerializableBuffer serializableBuffer2 = Write(value, value.Length);
				}
				else
				{
					SerializableBuffer serializableBuffer3 = Write((byte)28);
				}
			}
			else
			{
				SerializableBuffer serializableBuffer3 = Write((byte)27);
			}
			return this;
		}

		public SerializableBuffer WriteByteArrayValue(byte[] value)
		{
			SerializableBuffer serializableBuffer = WriteTinyInt(value.Length);
			return Write(value, value.Length);
		}

		public SerializableBuffer WriteIntArray(int[] value)
		{
			if (value != null)
			{
				if (value.Length != 0)
				{
					return Write((byte)14).WriteIntArrayValue(value);
				}
				return Write((byte)30);
			}
			return Write((byte)29);
		}

		public SerializableBuffer WriteIntArrayValue(int[] value)
		{
			int num = value.Length;
			SerializableBuffer serializableBuffer = WriteTinyInt(num);
			if (num >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					SerializableBuffer serializableBuffer2 = WriteTinyInt(value[(nint)num2]);
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				return this;
			}
			return this;
		}

		public SerializableBuffer WriteVector3(global::UnityEngine.Vector3 value)
		{
			float x = VECTOR3_ZERO.x;
			float y = VECTOR3_ZERO.y;
			float z = VECTOR3_ZERO.z;
			if ((value.z - z) * (value.z - z) + ((value.x - x) * (value.x - x) + (value.y - y) * (value.y - y)) < 9.9999994E-11f)
			{
				SerializableBuffer serializableBuffer = Write((byte)35);
			}
			else
			{
				SerializableBuffer serializableBuffer2 = Write((byte)9).WriteVector3Value(value);
			}
			return this;
		}

		public SerializableBuffer WriteVector3Value(global::UnityEngine.Vector3 value)
		{
			return WriteFloatValue(value.x).WriteFloatValue(value.y).WriteFloatValue(value.z);
		}

		public SerializableBuffer WriteQuaternion(global::UnityEngine.Quaternion value)
		{
			float x = QUATERNION_IDENTITY.x;
			float y = QUATERNION_IDENTITY.y;
			float z = QUATERNION_IDENTITY.z;
			float w = QUATERNION_IDENTITY.w;
			if (value.w * w + (value.z * z + (value.x * x + value.y * y)) > 0.999999f)
			{
				SerializableBuffer serializableBuffer = Write((byte)36);
			}
			else
			{
				SerializableBuffer serializableBuffer2 = Write((byte)10).WriteQuaternionValue(value);
			}
			return this;
		}

		public SerializableBuffer WriteQuaternionValue(global::UnityEngine.Quaternion value)
		{
			return WriteFloatValue(value.x).WriteFloatValue(value.y).WriteFloatValue(value.z).WriteFloatValue(value.w);
		}

		public SerializableBuffer WriteDictionaryStrObj(global::System.Collections.Generic.Dictionary<string, object> value)
		{
			if (value != null)
			{
				if (value.Count != 0)
				{
					SerializableBuffer serializableBuffer = Write((byte)11).WriteDictionaryStrObjValue(value);
				}
				else
				{
					SerializableBuffer serializableBuffer2 = Write((byte)34);
				}
			}
			else
			{
				SerializableBuffer serializableBuffer2 = Write((byte)33);
			}
			return this;
		}

		public SerializableBuffer WriteDictionaryStrObjValue(global::System.Collections.Generic.Dictionary<string, object> value)
		{
			SerializableBuffer serializableBuffer = WriteTinyInt(value.Count);
			foreach (global::System.Collections.Generic.KeyValuePair<string, object> item in value)
			{
				SerializableBuffer serializableBuffer2 = Write(item.Key);
				SerializableBuffer serializableBuffer3 = WriteObject(item.Value);
			}
			return this;
		}

		private SerializableBuffer WriteObject(object obj)
		{
			if (obj != null)
			{
				global::System.Type type = obj.GetType();
				byte valueType = SerializableValueTypeDefinition.GetValueType(type, obj);
				if ((uint)valueType <= 17u)
				{
					switch (valueType)
					{
					case 17:
					{
						SerializableBuffer serializableBuffer5 = WriteTinyShort((short)obj);
						break;
					}
					case 14:
					{
						if (!(obj is int[] value))
						{
							throw new global::System.InvalidCastException();
						}
						SerializableBuffer serializableBuffer7 = WriteIntArray(value);
						break;
					}
					case 11:
					{
						if (!(obj is global::System.Collections.Generic.Dictionary<string, object>))
						{
							throw new global::System.InvalidCastException();
						}
						SerializableBuffer serializableBuffer12 = WriteDictionaryStrObj(obj as global::System.Collections.Generic.Dictionary<string, object>);
						break;
					}
					case 10:
					{
						SerializableBuffer serializableBuffer11 = WriteQuaternion((global::UnityEngine.Quaternion)obj);
						break;
					}
					case 9:
					{
						SerializableBuffer serializableBuffer6 = WriteVector3((global::UnityEngine.Vector3)obj);
						break;
					}
					case 8:
					{
						if (!(obj is byte[] value2))
						{
							throw new global::System.InvalidCastException();
						}
						SerializableBuffer serializableBuffer13 = WriteByteArray(value2);
						break;
					}
					case 7:
					{
						if (!(obj is string))
						{
							throw new global::System.InvalidCastException();
						}
						SerializableBuffer serializableBuffer10 = WriteString(obj as string);
						break;
					}
					case 6:
					{
						SerializableBuffer serializableBuffer9 = WriteDouble((double)obj);
						break;
					}
					case 5:
					{
						SerializableBuffer serializableBuffer8 = WriteFloat((float)obj);
						break;
					}
					case 4:
					{
						SerializableBuffer serializableBuffer4 = Write((byte)((!(bool)obj) ? 38 : 37));
						break;
					}
					case 2:
					{
						SerializableBuffer serializableBuffer3 = WriteTinyUInt((uint)obj);
						break;
					}
					case 1:
					{
						SerializableBuffer serializableBuffer2 = WriteTinyInt((int)obj);
						break;
					}
					default:
					{
						SerializableBuffer serializableBuffer = WriteByte((byte)obj);
						break;
					}
					case 3:
					case 12:
					case 13:
					case 15:
					case 16:
						break;
					}
				}
				else if (valueType == 254)
				{
					SerializableBuffer serializableBuffer14 = WriteEnum(type, obj);
				}
			}
			else
			{
				SerializableBuffer serializableBuffer4 = Write((byte)25);
			}
			return this;
		}

		private SerializableBuffer WriteEnum(global::System.Type type, object value)
		{
			SerializableBuffer serializableBuffer = Write((byte)254);
			SerializableBuffer serializableBuffer2 = WriteString(SerializableValueTypeDefinition.GetEnumTypeName(type));
			if (value == null)
			{
				throw new global::System.NullReferenceException();
			}
			return WriteTinyInt((int)value);
		}

		private SerializableBuffer WriteType(SerializableValueType type)
		{
			return Write((byte)type);
		}

		public SerializableBuffer Write(byte[] bytes)
		{
			return Write(bytes, bytes.Length);
		}

		public SerializableBuffer Write(byte[] bytes, int length)
		{
			byte[] buffer = _buffer;
			int num = Position;
			int dstOffset;
			if (num + length <= buffer.Length)
			{
				dstOffset = num;
			}
			else
			{
				Length = _expandSize + (num + length);
				buffer = _buffer;
				dstOffset = Position;
			}
			System.Buffer.BlockCopy(bytes, 0, buffer, dstOffset, length);
			WriteLength = num + length;
			Position = num + length;
			return this;
		}
	}
}
