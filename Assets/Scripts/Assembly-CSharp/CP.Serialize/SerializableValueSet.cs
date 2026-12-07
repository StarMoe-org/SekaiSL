using System;
using UnityEngine;

namespace CP.Serialize
{
	public class SerializableValueSet
	{
		private class ValueMask
		{
			private const int MASK_LENGTH_DEFAULT = 32;

			private const int MASK_LENGTH_MAX = 8192;

			private byte[] _mask;

			private short _maskPosition;

			private byte _shiftCount;

			internal int _valueCount;

			private global::CP.ExpandableByteBuffer _buffer = new global::CP.ExpandableByteBuffer(32);

			public int ValueCount => _valueCount;

			public int Length => _maskPosition + 1;

			public int ReadLength { get; private set; }

			public bool Empty
			{
				get
				{
					if ((ushort)_maskPosition != 0)
					{
						return false;
					}
					return _shiftCount == 0;
				}
			}

			public void Clear()
			{
				_mask = _buffer.Buffer;
				byte[] mask = _mask;
				_maskPosition = 0;
				_shiftCount = 0;
				ReadLength = 0;
				mask[0] = 0;
			}

			public void SetNext1(byte mask)
			{
				SetNextMask((byte)(mask & (byte)1));
				_valueCount++;
			}

			public void SetNext2(byte mask)
			{
				SetNextMask((byte)(mask & (byte)1));
				SetNextMask((byte)((byte)((uint)mask >> (1 & 7)) & (byte)1));
				_valueCount++;
			}

			public byte GetNext1()
			{
				_valueCount++;
				return GetNextMask();
			}

			public byte GetNext2()
			{
				byte nextMask = GetNextMask();
				byte nextMask2 = GetNextMask();
				_valueCount++;
				return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7)));
			}

			public void Write(SerializableBuffer buffer)
			{
				SerializableBuffer serializableBuffer = buffer.Write((ushort)((ushort)_maskPosition + (ushort)1));
				short maskPosition = _maskPosition;
				if ((ushort)(short)((uint)(ushort)maskPosition >> (0xF & 0xF)) << 15 == 0)
				{
					buffer.Write(_mask, (ushort)maskPosition + 1);
				}
			}

			public ushort Read(SerializableBuffer buffer)
			{
				Clear();
				ushort num = buffer.ReadUShort(0);
				if (num != 0)
				{
					_buffer.Length = num;
					_mask = _buffer.Buffer;
					if (buffer.ReadByteArray(_mask, num) == null)
					{
						num = 0;
					}
					else
					{
						ReadLength = num;
					}
				}
				else
				{
					num = 0;
				}
				return num;
			}

			internal void SetNextMask(byte mask)
			{
				byte[] mask2 = _mask;
				short maskPosition = _maskPosition;
				byte shiftCount = _shiftCount;
				mask2[maskPosition] |= (byte)((mask << (int)shiftCount) & 0xFF);
				byte shiftCount2 = _shiftCount;
				_shiftCount = (byte)(shiftCount2 + (byte)1);
				if ((((uint)(shiftCount2 + 1) >> 3) & 0x1F) << 3 != 0)
				{
					AddMaskPosition(clearNext: true);
				}
			}

			internal byte GetNextMask()
			{
				byte[] mask = _mask;
				short maskPosition = _maskPosition;
				byte shiftCount = _shiftCount;
				byte b = mask[maskPosition];
				_shiftCount = (byte)(shiftCount + (byte)1);
				if ((((uint)(shiftCount + 1) >> 3) & 0x1F) << 3 != 0)
				{
					AddMaskPosition(clearNext: false);
				}
				return (byte)(((uint)b >> (int)shiftCount) & 1);
			}

			private void AddMaskPosition(bool clearNext)
			{
				short maskPosition = _maskPosition;
				global::CP.ExpandableByteBuffer buffer = _buffer;
				_maskPosition = (short)((ushort)maskPosition + (ushort)1);
				buffer.Length = (short)((ushort)maskPosition + (ushort)1) + 1;
				_mask = _buffer.Buffer;
				_shiftCount = 0;
				if (clearNext)
				{
					_mask[_maskPosition] = 0;
				}
			}
		}

		private SerializableBuffer _buffer;

		private int _bufferHeadPosition;

		private ValueMask _valueMask = new ValueMask();

		private int _endPosition;

		public string DataVersion { get; set; }

		public SerializableBuffer Buffer => _buffer;

		public SerializableValueSet StartWrite(SerializableBuffer buffer)
		{
			_buffer = buffer;
			SerializableBuffer buffer2 = _buffer;
			_bufferHeadPosition = buffer2.Position;
			SerializableBuffer serializableBuffer = buffer2.Write(0);
			_valueMask.Clear();
			return this;
		}

		public SerializableBuffer EndWrite()
		{
			SerializableBuffer buffer = _buffer;
			ValueMask valueMask = _valueMask;
			int position = buffer.Position;
			valueMask.Write(buffer);
			byte[] bytes = global::CP.CustomBitConverter.GetBytes(position);
			SerializableBuffer buffer2 = _buffer;
			System.Buffer.BlockCopy(dstOffset: _bufferHeadPosition, src: bytes, srcOffset: 0, dst: buffer2.Buffer, count: bytes.Length);
			SerializableBuffer buffer3 = _buffer;
			_buffer = null;
			return buffer3;
		}

		public SerializableValueSet WriteByte(byte value)
		{
			byte next;
			if ((uint)(byte)(value + (byte)1) < 3u)
			{
				next = (byte)((65538u >> ((byte)(value + (byte)1) << 3)) & 0xFF);
			}
			else
			{
				SerializableBuffer serializableBuffer = _buffer.Write(value);
				next = 3;
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteBool(bool value)
		{
			ValueMask valueMask = _valueMask;
			valueMask.SetNextMask(value ? ((byte)1) : ((byte)0));
			valueMask._valueCount = valueMask.ValueCount + 1;
			return this;
		}

		public SerializableValueSet WriteShort(short value)
		{
			byte next;
			if ((ushort)value != 0)
			{
				if ((ushort)value == ushort.MaxValue)
				{
					next = 1;
				}
				else
				{
					SerializableBuffer buffer = _buffer;
					if (((sbyte)(byte)(ushort)(short)((ushort)value & (ushort)0xFF) & 0xFFFF) != (ushort)value)
					{
						SerializableBuffer serializableBuffer = buffer.WriteShortValue(value);
						next = 3;
					}
					else
					{
						SerializableBuffer serializableBuffer2 = buffer.WriteSByteValue((sbyte)(byte)(ushort)(short)((ushort)value & (ushort)0xFF));
						next = 2;
					}
				}
			}
			else
			{
				next = 0;
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteUShort(ushort value)
		{
			byte next;
			if (value != 0)
			{
				if (value == ushort.MaxValue)
				{
					next = 1;
				}
				else
				{
					SerializableBuffer buffer = _buffer;
					if ((uint)value > 255u)
					{
						SerializableBuffer serializableBuffer = buffer.WriteUShortValue(value);
						next = 3;
					}
					else
					{
						SerializableBuffer serializableBuffer2 = buffer.WriteByteValue((byte)(ushort)(value & (ushort)0xFF));
						next = 2;
					}
				}
			}
			else
			{
				next = 0;
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteInt(int value)
		{
			byte next;
			if (value == 0)
			{
				next = (byte)(value & 0xFF);
			}
			else
			{
				SerializableBuffer buffer = _buffer;
				if ((uint)value > 255u)
				{
					if (value != (sbyte)(byte)(value & 0xFF))
					{
						SerializableBuffer serializableBuffer = buffer.WriteIntValue(value);
						next = 3;
					}
					else
					{
						SerializableBuffer serializableBuffer2 = buffer.WriteSByteValue((sbyte)(byte)(value & 0xFF));
						next = 2;
					}
				}
				else
				{
					SerializableBuffer serializableBuffer3 = buffer.WriteByteValue((byte)(value & 0xFF));
					next = 1;
				}
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteMaskedInt(int value, int maskedValue)
		{
			byte next;
			if (value == 0)
			{
				next = (byte)(value & 0xFF);
			}
			else if (value == maskedValue)
			{
				next = 1;
			}
			else
			{
				SerializableBuffer buffer = _buffer;
				if (value != (short)(ushort)(value & 0xFFFF))
				{
					SerializableBuffer serializableBuffer = buffer.WriteIntValue(value);
					next = 3;
				}
				else
				{
					SerializableBuffer serializableBuffer2 = buffer.WriteShortValue((short)(ushort)(value & 0xFFFF));
					next = 2;
				}
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteLong(long value)
		{
			byte next;
			if (value == 0L)
			{
				next = 0;
			}
			else
			{
				SerializableBuffer buffer = _buffer;
				if ((ulong)value > 255uL)
				{
					if (value != (short)(ushort)(value & 0xFFFFL))
					{
						SerializableBuffer serializableBuffer = buffer.WriteLongValue(value);
						next = 3;
					}
					else
					{
						SerializableBuffer serializableBuffer2 = buffer.WriteShortValue((short)(ushort)(value & 0xFFFFL));
						next = 2;
					}
				}
				else
				{
					SerializableBuffer serializableBuffer3 = buffer.WriteByteValue((byte)(value & 0xFFL));
					next = 1;
				}
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteMaskedLong(long value, long maskedValue)
		{
			byte next;
			if (value == 0L)
			{
				next = 0;
			}
			else if (value == maskedValue)
			{
				next = 1;
			}
			else
			{
				SerializableBuffer buffer = _buffer;
				if (value != (short)(ushort)(value & 0xFFFFL))
				{
					SerializableBuffer serializableBuffer = buffer.WriteLongValue(value);
					next = 3;
				}
				else
				{
					SerializableBuffer serializableBuffer2 = buffer.WriteShortValue((short)(ushort)(value & 0xFFFFL));
					next = 2;
				}
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteSingle(float value)
		{
			byte next;
			if (value == 0f)
			{
				next = 0;
			}
			else if (value == 1f)
			{
				next = 1;
			}
			else if (value == float.MaxValue)
			{
				next = 2;
			}
			else
			{
				SerializableBuffer serializableBuffer = _buffer.Write(value);
				next = 3;
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteMaskedSingle(float value, float maskedValue)
		{
			byte next;
			if (value == 0f)
			{
				next = 0;
			}
			else if (value == 1f)
			{
				next = 1;
			}
			else if (value == maskedValue)
			{
				next = 2;
			}
			else
			{
				SerializableBuffer serializableBuffer = _buffer.Write(value);
				next = 3;
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteDouble(double value)
		{
			byte next;
			if (value == 0.0)
			{
				next = 0;
			}
			else if (value == 1.0)
			{
				next = 1;
			}
			else if (value == double.MaxValue)
			{
				next = 2;
			}
			else
			{
				SerializableBuffer serializableBuffer = _buffer.Write(value);
				next = 3;
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteVector3(global::UnityEngine.Vector3 value)
		{
			return WriteSingle(value.x).WriteSingle(value.y).WriteSingle(value.z);
		}

		public SerializableValueSet WriteUShortVector3(global::UnityEngine.Vector3 value)
		{
			SerializableValueSet serializableValueSet = WriteUShort(ConvertAngle(value.x));
			SerializableValueSet serializableValueSet2 = WriteUShort(ConvertAngle(value.y));
			return WriteUShort(ConvertAngle(value.z));
		}

		public SerializableValueSet WriteQuaternion(global::UnityEngine.Quaternion value)
		{
			return WriteSingle(value.x).WriteSingle(value.y).WriteSingle(value.z).WriteSingle(value.w);
		}

		public SerializableValueSet WriteString(string value)
		{
			byte next;
			if (value.Length >= 1)
			{
				SerializableBuffer serializableBuffer = _buffer.WriteStringValue(value);
				next = 1;
			}
			else
			{
				next = 0;
			}
			_valueMask.SetNext2(next);
			return this;
		}

		public SerializableValueSet WriteIntArray(int[] value)
		{
			int num3;
			sbyte next;
			if (value != null)
			{
				int num = value.Length;
				int num2 = ((num == 0) ? 1 : 2);
				num3 = ((num != 0) ? 1 : 0) & 1;
				next = (sbyte)num2;
			}
			else
			{
				next = 0;
				num3 = 0;
			}
			_valueMask.SetNext2((byte)next);
			if (num3 != 0)
			{
				SerializableValueSet serializableValueSet = WriteInt(value.Length);
				if (value.Length < 1)
				{
					return this;
				}
				long num4 = 0L;
				while (true)
				{
					SerializableValueSet serializableValueSet2 = WriteInt(value[(nint)num4]);
					if (num4 + 1L >= value.Length)
					{
						break;
					}
					num4++;
				}
				return this;
			}
			return this;
		}

		public SerializableValueSet WriteLongArray(long[] value)
		{
			int num3;
			sbyte next;
			if (value != null)
			{
				int num = value.Length;
				int num2 = ((num == 0) ? 1 : 2);
				num3 = ((num != 0) ? 1 : 0) & 1;
				next = (sbyte)num2;
			}
			else
			{
				next = 0;
				num3 = 0;
			}
			_valueMask.SetNext2((byte)next);
			if (num3 != 0)
			{
				SerializableValueSet serializableValueSet = WriteInt(value.Length);
				if (value.Length < 1)
				{
					return this;
				}
				long num4 = 0L;
				while (true)
				{
					SerializableValueSet serializableValueSet2 = WriteLong(value[(nint)num4]);
					if (num4 + 1L >= value.Length)
					{
						break;
					}
					num4++;
				}
				return this;
			}
			return this;
		}

		public void StartRead(SerializableBuffer buffer)
		{
			_buffer = buffer;
			ReadMask();
		}

		public void EndRead()
		{
			int num = _buffer.Seek(_endPosition);
			_buffer = null;
		}

		public byte ReadByte(byte defaultValue = 0)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) <= 3u)
			{
				return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
				{
					1 => (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))), 
					3 => _buffer.ReadByte(0), 
					2 => byte.MaxValue, 
					_ => (byte)0, 
				};
			}
			return defaultValue;
		}

		public void ReadByte(ref byte value)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) < 2u)
			{
				value = (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7)));
			}
			else if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) != 3)
			{
				if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) == 2)
				{
					value = byte.MaxValue;
				}
			}
			else
			{
				value = _buffer.ReadByte(0);
			}
		}

		public void ReadBool(ref bool value)
		{
			ValueMask valueMask = _valueMask;
			int valueCount = valueMask.ValueCount;
			value = valueMask.GetNext1() == 1;
		}

		public bool ReadBool()
		{
			ValueMask valueMask = _valueMask;
			int valueCount = valueMask.ValueCount;
			return valueMask.GetNext1() == 1;
		}

		public void ReadBool(global::System.Action<bool> action)
		{
			bool value = false;
			ReadBool(ref value);
			action(value);
		}

		public short ReadShort(short defaultValue = 0)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) > 3u)
			{
				return defaultValue;
			}
			return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
			{
				1 => (short)(-1), 
				3 => _buffer.ReadShort(0), 
				2 => (short)(ushort)(_buffer.ReadSByte(0) & 0xFFFF), 
				_ => (short)0, 
			};
		}

		public ushort ReadUShort(ushort defaultValue = 0)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) > 3u)
			{
				return defaultValue;
			}
			return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
			{
				1 => ushort.MaxValue, 
				3 => _buffer.ReadUShort(0), 
				2 => (ushort)_buffer.ReadByte(0), 
				_ => (ushort)0, 
			};
		}

		public void ReadShort(ref short value)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) <= 3u)
			{
				value = (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
				{
					0 => (short)0, 
					3 => _buffer.ReadShort(0), 
					2 => (short)(ushort)(_buffer.ReadSByte(0) & 0xFFFF), 
					1 => (short)(-1), 
					_ => (short)0, 
				};
			}
		}

		public int ReadInt(int defaultValue = 0)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) > 3u)
			{
				return defaultValue;
			}
			return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
			{
				3 => _buffer.ReadInt(), 
				2 => _buffer.ReadSByte(0), 
				1 => _buffer.ReadByte(0), 
				_ => 0, 
			};
		}

		public int ReadMaskedInt(int maskedValue, int defaultValue = 0)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) <= 3u)
			{
				return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
				{
					1 => maskedValue, 
					3 => _buffer.ReadInt(), 
					2 => _buffer.ReadShort(0), 
					_ => 0, 
				};
			}
			return defaultValue;
		}

		public void ReadInt(ref int value)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) <= 3u)
			{
				value = (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
				{
					0 => 0, 
					3 => _buffer.ReadInt(), 
					2 => _buffer.ReadSByte(0), 
					1 => _buffer.ReadByte(0), 
					_ => 0, 
				};
			}
		}

		public void ReadInt(global::System.Action<int> action)
		{
			int value = 0;
			ReadInt(ref value);
			action(value);
		}

		public long ReadLong(long defaultValue = 0L)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) > 3u)
			{
				return defaultValue;
			}
			return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
			{
				3 => _buffer.ReadLong(), 
				2 => _buffer.ReadShort(0), 
				1 => _buffer.ReadByte(0), 
				_ => 0L, 
			};
		}

		public long ReadMaskedLong(long maskedValue, long defaultValue = 0L)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) <= 3u)
			{
				return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
				{
					1 => maskedValue, 
					3 => _buffer.ReadLong(), 
					2 => _buffer.ReadShort(0), 
					_ => 0L, 
				};
			}
			return defaultValue;
		}

		public void ReadLong(ref long value)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) <= 3u)
			{
				value = (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
				{
					0 => 0L, 
					3 => _buffer.ReadLong(), 
					2 => _buffer.ReadShort(0), 
					1 => _buffer.ReadByte(0), 
					_ => 0L, 
				};
			}
		}

		public void ReadLong(global::System.Action<long> action)
		{
			long value = 0L;
			ReadLong(ref value);
			action(value);
		}

		public float ReadSingle(float defaultValue = 0f)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) > 3u)
			{
				return defaultValue;
			}
			return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
			{
				1 => 1f, 
				3 => _buffer.ReadFloat(), 
				2 => float.MaxValue, 
				_ => 0f, 
			};
		}

		public float ReadMaskedSingle(float maskedValue, float defaultValue = 0f)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) > 3u)
			{
				return defaultValue;
			}
			return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
			{
				1 => 1f, 
				3 => _buffer.ReadFloat(), 
				2 => maskedValue, 
				_ => 0f, 
			};
		}

		public void ReadSingle(ref float value)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) <= 3u)
			{
				value = (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
				{
					0 => 0f, 
					3 => _buffer.ReadFloat(), 
					2 => float.MaxValue, 
					1 => 1f, 
					_ => 0f, 
				};
			}
		}

		public void ReadSingle(global::System.Action<float> action)
		{
			float value = 0f;
			ReadSingle(ref value);
			action(value);
		}

		public double ReadDouble(double defaultValue = 0.0)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) > 3u)
			{
				return defaultValue;
			}
			return (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
			{
				1 => 1.0, 
				3 => _buffer.ReadDouble(), 
				2 => double.MaxValue, 
				_ => 0.0, 
			};
		}

		public void ReadDouble(ref double value)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((uint)(byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) <= 3u)
			{
				value = (byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) switch
				{
					0 => 0.0, 
					3 => _buffer.ReadDouble(), 
					2 => double.MaxValue, 
					1 => 1.0, 
					_ => 0.0, 
				};
			}
		}

		public void ReadDouble(global::System.Action<double> action)
		{
			double value = 0.0;
			ReadDouble(ref value);
			action(value);
		}

		public global::UnityEngine.Vector3 ReadVector3()
		{
			float x = ReadSingle();
			float y = ReadSingle();
			float z = ReadSingle();
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		public global::UnityEngine.Vector3 ReadUShortVector3()
		{
			ushort num = ReadUShort(0);
			ushort num2 = ReadUShort(0);
			ushort num3 = ReadUShort(0);
			return new global::UnityEngine.Vector3
			{
				x = (float)num * 0.01f,
				y = (float)num2 * 0.01f,
				z = (float)num3 * 0.01f
			};
		}

		public void ReadVector3(ref global::UnityEngine.Vector3 value)
		{
			ReadSingle(ref value.x);
			ReadSingle(ref value.y);
			ReadSingle(ref value.z);
		}

		public void ReadVector3(global::System.Action<global::UnityEngine.Vector3> action)
		{
			global::UnityEngine.Vector3 value = SerializableBuffer.VECTOR3_ZERO;
			ReadVector3(ref value);
			action(value);
		}

		public global::UnityEngine.Quaternion ReadQuaternion()
		{
			float x = ReadSingle();
			float y = ReadSingle();
			float z = ReadSingle();
			float w = ReadSingle();
			return new global::UnityEngine.Quaternion
			{
				x = x,
				y = y,
				z = z,
				w = w
			};
		}

		public void ReadQuaternion(ref global::UnityEngine.Quaternion value)
		{
			ReadSingle(ref value.x);
			ReadSingle(ref value.y);
			ReadSingle(ref value.z);
			ReadSingle(ref value.w);
		}

		public string ReadString()
		{
			if (_valueMask.GetNext2() != (byte)0)
			{
				return _buffer.ReadString();
			}
			return "";
		}

		public void ReadString(ref string value)
		{
			if (_valueMask.GetNext2() != (byte)0)
			{
				value = _buffer.ReadString();
			}
			else
			{
				value = "";
			}
		}

		public void ReadString(global::System.Action<string> action)
		{
			string value = "";
			ReadString(ref value);
			action(value);
		}

		public int[] ReadIntArray()
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			int[] array;
			if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) != 2)
			{
				if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) == 1)
				{
					return new int[0];
				}
				array = null;
			}
			else
			{
				int num = ReadInt();
				array = new int[num];
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						array[(nint)num2] = ReadInt();
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
			}
			return array;
		}

		public void ReadIntArray(ref int[] value)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) != 2)
			{
				if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) != 1)
				{
					if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) == 0)
					{
						value = null;
					}
					return;
				}
				int[] array = value;
				if (array != null)
				{
					if (array.Length != 0)
					{
						value = new int[0];
					}
				}
				else
				{
					value = new int[0];
				}
				return;
			}
			int value2 = 0;
			ReadInt(ref value2);
			int[] array2 = value;
			if (array2 != null)
			{
				if (value2 != array2.Length)
				{
					value = new int[value2];
				}
			}
			else
			{
				value = new int[value2];
			}
			if (value2 < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				int[] array3 = value;
				if ((uint)num >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ReadInt(ref array3[(nint)num]);
				if ((uint)value2 == num + 1L)
				{
					break;
				}
				num++;
			}
		}

		public void ReadIntArray(global::System.Action<int[]> action)
		{
			int[] value = null;
			ReadIntArray(ref value);
			action(value);
		}

		public long[] ReadLongArray()
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			long[] array;
			if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) != 2)
			{
				if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) == 1)
				{
					return new long[0];
				}
				array = null;
			}
			else
			{
				int num = ReadInt();
				array = new long[num];
				if (num >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						array[(nint)num2] = ReadLong();
						if ((uint)num == num2 + 1L)
						{
							break;
						}
						num2++;
					}
				}
			}
			return array;
		}

		public void ReadLongArray(ref long[] value)
		{
			ValueMask valueMask = _valueMask;
			byte nextMask = valueMask.GetNextMask();
			byte nextMask2 = valueMask.GetNextMask();
			valueMask._valueCount = valueMask.ValueCount + 1;
			if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) != 2)
			{
				if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) != 1)
				{
					if ((byte)(nextMask | (byte)((byte)(nextMask2 & (byte)0x7F) << (1 & 7))) == 0)
					{
						value = null;
					}
					return;
				}
				long[] array = value;
				if (array != null)
				{
					if (array.Length != 0)
					{
						value = new long[0];
					}
				}
				else
				{
					value = new long[0];
				}
				return;
			}
			int value2 = 0;
			ReadInt(ref value2);
			long[] array2 = value;
			if (array2 != null)
			{
				if (value2 != array2.Length)
				{
					value = new long[value2];
				}
			}
			else
			{
				value = new long[value2];
			}
			if (value2 < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				long[] array3 = value;
				if ((uint)num >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				ReadLong(ref array3[(nint)num]);
				if ((uint)value2 == num + 1L)
				{
					break;
				}
				num++;
			}
		}

		public void ReadLongArray(global::System.Action<long[]> action)
		{
			long[] value = null;
			ReadLongArray(ref value);
			action(value);
		}

		private void ReadMask()
		{
			SerializableBuffer buffer = _buffer;
			_endPosition = 0;
			int position = buffer.Position;
			int num = buffer.ReadInt();
			SerializableBuffer buffer2 = _buffer;
			int position2 = buffer2.Position;
			if (buffer2.Seek(num + position) != -1)
			{
				ushort num2 = _valueMask.Read(_buffer);
				SerializableBuffer buffer3 = _buffer;
				_endPosition = buffer3.Position;
				buffer3.Seek(position2);
			}
		}

		public static ushort ConvertAngle(float from)
		{
			float num;
			if (!(from < 0f))
			{
				num = from;
			}
			else
			{
				float num2 = from;
				while (num2 + 360f < 0f)
				{
					num2 += 360f;
				}
				num = num2 + 360f;
			}
			if (num > 360f)
			{
				while (num + -360f > 360f)
				{
					num += -360f;
				}
				num += -360f;
			}
			int num3;
			if (num * 100f == float.PositiveInfinity)
			{
				num3 = int.MinValue;
			}
			else
			{
				float num4 = num * 100f;
				num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
			}
			if ((uint)num3 >= 65536u)
			{
				object[] array = new object[1];
				object obj = num;
				if (obj != null)
				{
					array[0] = obj;
					global::UnityEngine.Debug.LogErrorFormat("Assertion failed: FloatToUShort({0}): Range error", array);
				}
				else
				{
					array[0] = obj;
					global::UnityEngine.Debug.LogErrorFormat("Assertion failed: FloatToUShort({0}): Range error", array);
				}
			}
			int num5;
			if (num * 100f == float.PositiveInfinity)
			{
				num5 = int.MinValue;
			}
			else
			{
				float num6 = num * 100f;
				num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
			}
			return (ushort)(num5 & 0xFFFF);
		}

		public static float ConvertAngle(ushort from)
		{
			return (float)from * 0.01f;
		}
	}
}
