using System;
using System.Text;

namespace CP
{
	public static class CustomBitConverter
	{
		private static readonly bool SwappedWordsInDouble = false;

		public static readonly bool IsLittleEndian = true;

		private static BitConverterBuffer _defaultBuffer = new BitConverterBuffer();

		private static bool AmILittleEndian()
		{
			return true;
		}

		private static bool DoubleWordsAreSwapped()
		{
			return false;
		}

		public static long DoubleToInt64Bits(double value)
		{
			return global::System.BitConverter.DoubleToInt64Bits(value);
		}

		public static double Int64BitsToDouble(long value)
		{
			return global::System.BitConverter.Int64BitsToDouble(value);
		}

		internal static double InternalInt64BitsToDouble(long value)
		{
			return SwappableToDouble(GetBytes(value), 0);
		}

		public unsafe static byte[] GetBytes(bool value)
		{
			byte b = (value ? ((byte)1) : ((byte)0));
			byte[] bUFFER_ = _defaultBuffer.BUFFER_1;
			byte[] bytes = GetBytes(&b, 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(char value)
		{
			ushort num = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_1;
			byte[] bytes = GetBytes((byte*)(&num), 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(byte value)
		{
			byte b = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_1;
			byte[] bytes = GetBytes(&b, 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(short value)
		{
			ushort num = (ushort)value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_2;
			byte[] bytes = GetBytes((byte*)(&num), 2, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(int value)
		{
			uint num = (uint)value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_4;
			byte[] bytes = GetBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(long value)
		{
			ulong num = (ulong)value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_8;
			byte[] bytes = GetBytes((byte*)(&num), 8, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(ushort value)
		{
			ushort num = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_2;
			byte[] bytes = GetBytes((byte*)(&num), 2, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(uint value)
		{
			uint num = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_4;
			byte[] bytes = GetBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(ulong value)
		{
			ulong num = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_8;
			byte[] bytes = GetBytes((byte*)(&num), 8, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(float value)
		{
			uint num = (uint)global::System.BitConverter.SingleToInt32Bits(value);
			byte[] bUFFER_ = _defaultBuffer.BUFFER_4;
			byte[] bytes = GetBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(double value)
		{
			ulong num = (ulong)global::System.BitConverter.DoubleToInt64Bits(value);
			bool swappedWordsInDouble = SwappedWordsInDouble;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_8;
			if (swappedWordsInDouble)
			{
				int num2 = bUFFER_.Length;
				bUFFER_[0] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 32) & 0xFFL);
				bUFFER_[1] = (byte)(num >> 40);
				bUFFER_[2] = (byte)(num >> 48);
				bUFFER_[3] = (byte)(num >> 56);
				bUFFER_[4] = (byte)num;
				bUFFER_[5] = (byte)(num >> 8);
				bUFFER_[6] = (byte)(num >> 16);
				bUFFER_[7] = (byte)(num >> 24);
			}
			else
			{
				byte[] bytes = GetBytes((byte*)(&num), 8, bUFFER_);
			}
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(bool value, byte[] buffer)
		{
			byte b = (value ? ((byte)1) : ((byte)0));
			byte[] bytes = GetBytes(&b, 1, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(char value, byte[] buffer)
		{
			ushort num = value;
			byte[] bytes = GetBytes((byte*)(&num), 1, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(byte value, byte[] buffer)
		{
			byte b = value;
			byte[] bytes = GetBytes(&b, 1, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(short value, byte[] buffer)
		{
			ushort num = (ushort)value;
			byte[] bytes = GetBytes((byte*)(&num), 2, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(int value, byte[] buffer)
		{
			uint num = (uint)value;
			byte[] bytes = GetBytes((byte*)(&num), 4, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(long value, byte[] buffer)
		{
			ulong num = (ulong)value;
			byte[] bytes = GetBytes((byte*)(&num), 8, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(ushort value, byte[] buffer)
		{
			ushort num = value;
			byte[] bytes = GetBytes((byte*)(&num), 2, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(uint value, byte[] buffer)
		{
			uint num = value;
			byte[] bytes = GetBytes((byte*)(&num), 4, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(ulong value, byte[] buffer)
		{
			ulong num = value;
			byte[] bytes = GetBytes((byte*)(&num), 8, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(float value, byte[] buffer)
		{
			uint num = (uint)global::System.BitConverter.SingleToInt32Bits(value);
			byte[] bytes = GetBytes((byte*)(&num), 4, buffer);
			return buffer;
		}

		public unsafe static byte[] GetBytes(double value, byte[] buffer)
		{
			ulong num = (ulong)global::System.BitConverter.DoubleToInt64Bits(value);
			if (SwappedWordsInDouble)
			{
				int num2 = buffer.Length;
				buffer[0] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 32) & 0xFFL);
				if (num2 == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				buffer[1] = (byte)(num >> 40);
				if (2u >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				buffer[2] = (byte)(num >> 48);
				if (num2 == 3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				buffer[3] = (byte)(num >> 56);
				buffer[4] = (byte)(global::System.BitConverter.DoubleToInt64Bits(value) & 0xFFL);
				if (num2 == 5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				buffer[5] = (byte)(num >> 8);
				if (6u >= (uint)num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				buffer[6] = (byte)(num >> 16);
				if (num2 == 7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				buffer[7] = (byte)(num >> 24);
			}
			else
			{
				byte[] bytes = GetBytes((byte*)(&num), 8, buffer);
			}
			return buffer;
		}

		public unsafe static byte[] GetBytes(bool value, BitConverterBuffer buffer)
		{
			byte b = (value ? ((byte)1) : ((byte)0));
			byte[] bUFFER_ = buffer.BUFFER_1;
			byte[] bytes = GetBytes(&b, 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(char value, BitConverterBuffer buffer)
		{
			ushort num = value;
			byte[] bUFFER_ = buffer.BUFFER_1;
			byte[] bytes = GetBytes((byte*)(&num), 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(byte value, BitConverterBuffer buffer)
		{
			byte b = value;
			byte[] bUFFER_ = buffer.BUFFER_1;
			byte[] bytes = GetBytes(&b, 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(short value, BitConverterBuffer buffer)
		{
			ushort num = (ushort)value;
			byte[] bUFFER_ = buffer.BUFFER_2;
			byte[] bytes = GetBytes((byte*)(&num), 2, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(int value, BitConverterBuffer buffer)
		{
			uint num = (uint)value;
			byte[] bUFFER_ = buffer.BUFFER_4;
			byte[] bytes = GetBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(long value, BitConverterBuffer buffer)
		{
			ulong num = (ulong)value;
			byte[] bUFFER_ = buffer.BUFFER_8;
			byte[] bytes = GetBytes((byte*)(&num), 8, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(ushort value, BitConverterBuffer buffer)
		{
			ushort num = value;
			byte[] bUFFER_ = buffer.BUFFER_2;
			byte[] bytes = GetBytes((byte*)(&num), 2, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(uint value, BitConverterBuffer buffer)
		{
			uint num = value;
			byte[] bUFFER_ = buffer.BUFFER_4;
			byte[] bytes = GetBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(ulong value, BitConverterBuffer buffer)
		{
			ulong num = value;
			byte[] bUFFER_ = buffer.BUFFER_8;
			byte[] bytes = GetBytes((byte*)(&num), 8, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(float value, BitConverterBuffer buffer)
		{
			uint num = (uint)global::System.BitConverter.SingleToInt32Bits(value);
			byte[] bUFFER_ = buffer.BUFFER_4;
			byte[] bytes = GetBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetBytes(double value, BitConverterBuffer buffer)
		{
			ulong num = (ulong)global::System.BitConverter.DoubleToInt64Bits(value);
			byte[] bUFFER_ = buffer.BUFFER_8;
			if (SwappedWordsInDouble)
			{
				int num2 = bUFFER_.Length;
				bUFFER_[0] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 32) & 0xFFL);
				bUFFER_[1] = (byte)(num >> 40);
				bUFFER_[2] = (byte)(num >> 48);
				bUFFER_[3] = (byte)(num >> 56);
				bUFFER_[4] = (byte)num;
				bUFFER_[5] = (byte)(num >> 8);
				bUFFER_[6] = (byte)(num >> 16);
				bUFFER_[7] = (byte)(num >> 24);
			}
			else
			{
				byte[] bytes = GetBytes((byte*)(&num), 8, bUFFER_);
			}
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(bool value)
		{
			byte b = (value ? ((byte)1) : ((byte)0));
			byte[] bUFFER_ = _defaultBuffer.BUFFER_1;
			byte[] reverseBytes = GetReverseBytes(&b, 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(char value)
		{
			ushort num = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_1;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(byte value)
		{
			byte b = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_1;
			byte[] reverseBytes = GetReverseBytes(&b, 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(short value)
		{
			ushort num = (ushort)value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_2;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 2, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(int value)
		{
			uint num = (uint)value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_4;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(long value)
		{
			ulong num = (ulong)value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_8;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 8, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(ushort value)
		{
			ushort num = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_2;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 2, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(uint value)
		{
			uint num = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_4;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(ulong value)
		{
			ulong num = value;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_8;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 8, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(float value)
		{
			uint num = (uint)global::System.BitConverter.SingleToInt32Bits(value);
			byte[] bUFFER_ = _defaultBuffer.BUFFER_4;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(double value)
		{
			ulong num = (ulong)global::System.BitConverter.DoubleToInt64Bits(value);
			bool swappedWordsInDouble = SwappedWordsInDouble;
			byte[] bUFFER_ = _defaultBuffer.BUFFER_8;
			if (swappedWordsInDouble)
			{
				bUFFER_[7] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 32) & 0xFFL);
				bUFFER_[6] = (byte)(num >> 40);
				bUFFER_[5] = (byte)(num >> 48);
				bUFFER_[4] = (byte)(num >> 56);
				bUFFER_[3] = (byte)num;
				bUFFER_[2] = (byte)(num >> 8);
				bUFFER_[1] = (byte)(num >> 16);
				bUFFER_[0] = (byte)(num >> 24);
			}
			else
			{
				byte[] reverseBytes = GetReverseBytes((byte*)(&num), 8, bUFFER_);
			}
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(bool value, byte[] buffer)
		{
			byte b = (value ? ((byte)1) : ((byte)0));
			byte[] reverseBytes = GetReverseBytes(&b, 1, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(char value, byte[] buffer)
		{
			ushort num = value;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 1, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(byte value, byte[] buffer)
		{
			byte b = value;
			byte[] reverseBytes = GetReverseBytes(&b, 1, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(short value, byte[] buffer)
		{
			ushort num = (ushort)value;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 2, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(int value, byte[] buffer)
		{
			uint num = (uint)value;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 4, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(long value, byte[] buffer)
		{
			ulong num = (ulong)value;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 8, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(ushort value, byte[] buffer)
		{
			ushort num = value;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 2, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(uint value, byte[] buffer)
		{
			uint num = value;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 4, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(ulong value, byte[] buffer)
		{
			ulong num = value;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 8, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(float value, byte[] buffer)
		{
			uint num = (uint)global::System.BitConverter.SingleToInt32Bits(value);
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 4, buffer);
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(double value, byte[] buffer)
		{
			ulong num = (ulong)global::System.BitConverter.DoubleToInt64Bits(value);
			if (SwappedWordsInDouble)
			{
				buffer[7] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 32) & 0xFFL);
				buffer[6] = (byte)(num >> 40);
				buffer[5] = (byte)(num >> 48);
				sbyte b = (sbyte)(byte)(num >> 56);
				buffer[3] = (byte)(global::System.BitConverter.DoubleToInt64Bits(value) & 0xFFL);
				buffer[4] = (byte)b;
				buffer[2] = (byte)(num >> 8);
				buffer[1] = (byte)(num >> 16);
				buffer[0] = (byte)(num >> 24);
			}
			else
			{
				byte[] reverseBytes = GetReverseBytes((byte*)(&num), 8, buffer);
			}
			return buffer;
		}

		public unsafe static byte[] GetReverseBytes(bool value, BitConverterBuffer buffer)
		{
			byte b = (value ? ((byte)1) : ((byte)0));
			byte[] bUFFER_ = buffer.BUFFER_1;
			byte[] reverseBytes = GetReverseBytes(&b, 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(char value, BitConverterBuffer buffer)
		{
			ushort num = value;
			byte[] bUFFER_ = buffer.BUFFER_1;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(byte value, BitConverterBuffer buffer)
		{
			byte b = value;
			byte[] bUFFER_ = buffer.BUFFER_1;
			byte[] reverseBytes = GetReverseBytes(&b, 1, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(short value, BitConverterBuffer buffer)
		{
			ushort num = (ushort)value;
			byte[] bUFFER_ = buffer.BUFFER_2;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 2, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(int value, BitConverterBuffer buffer)
		{
			uint num = (uint)value;
			byte[] bUFFER_ = buffer.BUFFER_4;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(long value, BitConverterBuffer buffer)
		{
			ulong num = (ulong)value;
			byte[] bUFFER_ = buffer.BUFFER_8;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 8, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(ushort value, BitConverterBuffer buffer)
		{
			ushort num = value;
			byte[] bUFFER_ = buffer.BUFFER_2;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 2, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(uint value, BitConverterBuffer buffer)
		{
			uint num = value;
			byte[] bUFFER_ = buffer.BUFFER_4;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(ulong value, BitConverterBuffer buffer)
		{
			ulong num = value;
			byte[] bUFFER_ = buffer.BUFFER_8;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 8, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(float value, BitConverterBuffer buffer)
		{
			uint num = (uint)global::System.BitConverter.SingleToInt32Bits(value);
			byte[] bUFFER_ = buffer.BUFFER_4;
			byte[] reverseBytes = GetReverseBytes((byte*)(&num), 4, bUFFER_);
			return bUFFER_;
		}

		public unsafe static byte[] GetReverseBytes(double value, BitConverterBuffer buffer)
		{
			ulong num = (ulong)global::System.BitConverter.DoubleToInt64Bits(value);
			byte[] bUFFER_ = buffer.BUFFER_8;
			if (SwappedWordsInDouble)
			{
				bUFFER_[7] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 32) & 0xFFL);
				bUFFER_[6] = (byte)(num >> 40);
				bUFFER_[5] = (byte)(num >> 48);
				bUFFER_[4] = (byte)(num >> 56);
				bUFFER_[3] = (byte)num;
				bUFFER_[2] = (byte)(num >> 8);
				bUFFER_[1] = (byte)(num >> 16);
				bUFFER_[0] = (byte)(num >> 24);
			}
			else
			{
				byte[] reverseBytes = GetReverseBytes((byte*)(&num), 8, bUFFER_);
			}
			return bUFFER_;
		}

		private unsafe static byte[] GetBytes(byte* ptr, int count, byte[] buffer)
		{
			if (count >= 1)
			{
				int num = buffer.Length;
				long num2 = 0L;
				int num3 = -32;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					buffer[(nint)(num3 + 32L)] = ptr[num2];
					if ((uint)count == num2 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				return buffer;
			}
			return buffer;
		}

		private unsafe static byte[] GetReverseBytes(byte* ptr, int count, byte[] buffer)
		{
			if (count + -1 >= 0)
			{
				int num = buffer.Length;
				int num2 = count + -1;
				byte* ptr2 = ptr;
				long num3 = (uint)(count + -1);
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					buffer[(nint)num3] = *ptr2;
					if (num2 + -1 < 0)
					{
						break;
					}
					int num4 = num2 + -1;
					byte* num5 = ptr2 + 1L;
					num3 = (uint)(num2 + -1);
					ptr2 = num5;
					num2 = num4;
				}
				return buffer;
			}
			return buffer;
		}

		private unsafe static void PutBytes(byte* dst, byte[] src, int start_index, int count)
		{
			global::System.ArgumentException ex;
			if (src != null)
			{
				if ((uint)start_index >> 31 << 31 == 0)
				{
					int num = src.Length;
					if (num + -1 < start_index)
					{
						ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
					}
					else
					{
						if (num - count >= start_index)
						{
							if (count < 1)
							{
								return;
							}
							if ((uint)start_index >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int num2 = start_index;
							byte* ptr = dst;
							long num3 = (uint)count + -1L;
							long num4 = (uint)start_index;
							while (true)
							{
								*ptr = src[num2];
								if (num3 == 0L)
								{
									return;
								}
								if ((uint)(num4 + 1L) >= (uint)src.Length)
								{
									break;
								}
								int num5 = num2 + 1;
								byte* num6 = ptr + 1L;
								long num7 = num3 + -1L;
								num4++;
								num3 = num7;
								ptr = num6;
								num2 = num5;
							}
							throw new global::System.IndexOutOfRangeException();
						}
						ex = new global::System.ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.");
					}
				}
				else
				{
					ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
			}
			else
			{
				ex = new global::System.ArgumentNullException("value");
			}
			throw ex;
		}

		private unsafe static void PutReverseBytes(byte* dst, byte[] src, int start_index, int count)
		{
			global::System.ArgumentException ex;
			if (src != null)
			{
				if ((uint)start_index >> 31 << 31 == 0)
				{
					int num = src.Length;
					if (num + -1 < start_index)
					{
						ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
					}
					else
					{
						if (num - count >= start_index)
						{
							if (count + -1 < 0)
							{
								return;
							}
							if ((uint)(count + -1 + start_index) >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int num2 = count + -2;
							bool flag = (uint)(count + -2) >> 31 != 0;
							byte* ptr = dst;
							int num3 = num2;
							while (true)
							{
								*ptr = src[start_index + num3 + 1];
								if (flag)
								{
									return;
								}
								if ((uint)(start_index + (num3 + -1) + 1) >= (uint)src.Length)
								{
									break;
								}
								int num4 = num3 + -1;
								byte* num5 = ptr + 1L;
								flag = (uint)(num3 + -1) >> 31 != 0;
								ptr = num5;
								num3 = num4;
							}
							throw new global::System.IndexOutOfRangeException();
						}
						ex = new global::System.ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.");
					}
				}
				else
				{
					ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
			}
			else
			{
				ex = new global::System.ArgumentNullException("value");
			}
			throw ex;
		}

		public static bool ToBoolean(byte[] value, int startIndex)
		{
			global::System.ArgumentException ex;
			if (value != null)
			{
				if ((uint)startIndex >> 31 << 31 == 0)
				{
					if (value.Length + -1 >= startIndex)
					{
						return value[startIndex] != 0;
					}
					ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
				else
				{
					ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
			}
			else
			{
				ex = new global::System.ArgumentNullException("value");
			}
			throw ex;
		}

		public unsafe static char ToChar(byte[] value, int startIndex)
		{
			ushort result = 0;
			PutBytes((byte*)(&result), value, startIndex, 2);
			return (char)result;
		}

		public unsafe static short ToInt16(byte[] value, int startIndex)
		{
			ushort result = 0;
			PutBytes((byte*)(&result), value, startIndex, 2);
			return (short)result;
		}

		public unsafe static int ToInt32(byte[] value, int startIndex)
		{
			uint result = 0u;
			PutBytes((byte*)(&result), value, startIndex, 4);
			return (int)result;
		}

		public unsafe static long ToInt64(byte[] value, int startIndex)
		{
			ulong result = 0uL;
			PutBytes((byte*)(&result), value, startIndex, 8);
			return (long)result;
		}

		public unsafe static ushort ToUInt16(byte[] value, int startIndex)
		{
			ushort result = 0;
			PutBytes((byte*)(&result), value, startIndex, 2);
			return result;
		}

		public unsafe static uint ToUInt32(byte[] value, int startIndex)
		{
			uint result = 0u;
			PutBytes((byte*)(&result), value, startIndex, 4);
			return result;
		}

		public unsafe static ulong ToUInt64(byte[] value, int startIndex)
		{
			ulong result = 0uL;
			PutBytes((byte*)(&result), value, startIndex, 8);
			return result;
		}

		public unsafe static float ToSingle(byte[] value, int startIndex)
		{
			uint value2 = 0u;
			PutBytes((byte*)(&value2), value, startIndex, 4);
			return global::System.BitConverter.Int32BitsToSingle((int)value2);
		}

		public unsafe static double ToDouble(byte[] value, int startIndex)
		{
			ulong num = 0uL;
			if (SwappedWordsInDouble)
			{
				global::System.ArgumentException ex;
				if (value != null)
				{
					if ((uint)startIndex >> 31 << 31 == 0)
					{
						int num2 = value.Length;
						if (num2 + -1 < startIndex)
						{
							ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
						}
						else
						{
							if (num2 + -8 >= startIndex)
							{
								byte b = value[startIndex + 4];
								num = (ulong)(((long)num & -256L) | b);
								byte b2 = value[startIndex + 5];
								num = (ulong)((long)num & -65281L) | ((ulong)b2 << 8);
								byte b3 = value[startIndex + 6];
								num = (ulong)((long)num & -16711681L) | ((ulong)b3 << 16);
								byte b4 = value[startIndex + 7];
								num = (ulong)((long)num & -4278190081L) | ((ulong)b4 << 24);
								byte b5 = value[startIndex];
								num = (ulong)((long)num & -1095216660481L) | ((ulong)b5 << 32);
								byte b6 = value[startIndex + 1];
								num = (ulong)((long)num & -280375465082881L) | ((ulong)b6 << 40);
								byte b7 = value[startIndex + 2];
								num = (ulong)((long)num & -71776119061217281L) | ((ulong)b7 << 48);
								byte b8 = value[startIndex + 3];
								num = (num & 0xFFFFFFFFFFFFFFL) | ((ulong)b8 << 56);
								return global::System.BitConverter.Int64BitsToDouble((long)num);
							}
							ex = new global::System.ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.");
						}
					}
					else
					{
						ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
					}
				}
				else
				{
					ex = new global::System.ArgumentNullException("value");
				}
				throw ex;
			}
			PutBytes((byte*)(&num), value, startIndex, 8);
			return global::System.BitConverter.Int64BitsToDouble((long)num);
		}

		public unsafe static short ToReverseInt16(byte[] value, int startIndex)
		{
			ushort result = 0;
			PutReverseBytes((byte*)(&result), value, startIndex, 2);
			return (short)result;
		}

		public unsafe static int ToReverseInt32(byte[] value, int startIndex)
		{
			uint result = 0u;
			PutReverseBytes((byte*)(&result), value, startIndex, 4);
			return (int)result;
		}

		public unsafe static long ToReverseInt64(byte[] value, int startIndex)
		{
			ulong result = 0uL;
			PutReverseBytes((byte*)(&result), value, startIndex, 8);
			return (long)result;
		}

		public unsafe static ushort ToReverseUInt16(byte[] value, int startIndex)
		{
			ushort result = 0;
			PutReverseBytes((byte*)(&result), value, startIndex, 2);
			return result;
		}

		public unsafe static uint ToReverseUInt32(byte[] value, int startIndex)
		{
			uint result = 0u;
			PutReverseBytes((byte*)(&result), value, startIndex, 4);
			return result;
		}

		public unsafe static ulong ToReverseUInt64(byte[] value, int startIndex)
		{
			ulong result = 0uL;
			PutReverseBytes((byte*)(&result), value, startIndex, 8);
			return result;
		}

		public unsafe static float ToReverseSingle(byte[] value, int startIndex)
		{
			uint value2 = 0u;
			PutReverseBytes((byte*)(&value2), value, startIndex, 4);
			return global::System.BitConverter.Int32BitsToSingle((int)value2);
		}

		public unsafe static double ToReverseDouble(byte[] value, int startIndex)
		{
			ulong num = 0uL;
			if (SwappedWordsInDouble)
			{
				global::System.ArgumentException ex;
				if (value != null)
				{
					if ((uint)startIndex >> 31 << 31 == 0)
					{
						int num2 = value.Length;
						if (num2 + -1 < startIndex)
						{
							ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
						}
						else
						{
							if (num2 + -8 >= startIndex)
							{
								byte b = value[startIndex + 4];
								num = (ulong)(((long)num & -256L) | b);
								byte b2 = value[startIndex + 5];
								num = (ulong)((long)num & -65281L) | ((ulong)b2 << 8);
								byte b3 = value[startIndex + 6];
								num = (ulong)((long)num & -16711681L) | ((ulong)b3 << 16);
								byte b4 = value[startIndex + 7];
								num = (ulong)((long)num & -4278190081L) | ((ulong)b4 << 24);
								byte b5 = value[startIndex];
								num = (ulong)((long)num & -1095216660481L) | ((ulong)b5 << 32);
								byte b6 = value[startIndex + 1];
								num = (ulong)((long)num & -280375465082881L) | ((ulong)b6 << 40);
								byte b7 = value[startIndex + 2];
								num = (ulong)((long)num & -71776119061217281L) | ((ulong)b7 << 48);
								byte b8 = value[startIndex + 3];
								num = (num & 0xFFFFFFFFFFFFFFL) | ((ulong)b8 << 56);
								return global::System.BitConverter.Int64BitsToDouble((long)num);
							}
							ex = new global::System.ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.");
						}
					}
					else
					{
						ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
					}
				}
				else
				{
					ex = new global::System.ArgumentNullException("value");
				}
				throw ex;
			}
			PutReverseBytes((byte*)(&num), value, startIndex, 8);
			return global::System.BitConverter.Int64BitsToDouble((long)num);
		}

		private unsafe static double SwappableToDouble(byte[] value, int startIndex)
		{
			ulong num = 0uL;
			global::System.ArgumentException ex;
			if (SwappedWordsInDouble)
			{
				if (value == null)
				{
					ex = new global::System.ArgumentNullException("value");
					throw ex;
				}
				if ((uint)startIndex >> 31 << 31 == 0)
				{
					int num2 = value.Length;
					if (num2 + -1 >= startIndex)
					{
						if (num2 + -8 < startIndex)
						{
							ex = new global::System.ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.");
							throw ex;
						}
						byte b = value[startIndex + 4];
						num = (ulong)(((long)num & -256L) | b);
						byte b2 = value[startIndex + 5];
						num = (ulong)((long)num & -65281L) | ((ulong)b2 << 8);
						byte b3 = value[startIndex + 6];
						num = (ulong)((long)num & -16711681L) | ((ulong)b3 << 16);
						byte b4 = value[startIndex + 7];
						num = (ulong)((long)num & -4278190081L) | ((ulong)b4 << 24);
						byte b5 = value[startIndex];
						num = (ulong)((long)num & -1095216660481L) | ((ulong)b5 << 32);
						byte b6 = value[startIndex + 1];
						num = (ulong)((long)num & -280375465082881L) | ((ulong)b6 << 40);
						byte b7 = value[startIndex + 2];
						num = (ulong)((long)num & -71776119061217281L) | ((ulong)b7 << 48);
						byte b8 = value[startIndex + 3];
						num = (num & 0xFFFFFFFFFFFFFFL) | ((ulong)b8 << 56);
						return global::System.BitConverter.Int64BitsToDouble((long)num);
					}
					ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
				else
				{
					ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
			}
			else
			{
				if (IsLittleEndian)
				{
					PutBytes((byte*)(&num), value, startIndex, 8);
					return global::System.BitConverter.Int64BitsToDouble((long)num);
				}
				if (value == null)
				{
					ex = new global::System.ArgumentNullException("value");
					throw ex;
				}
				if ((uint)startIndex >> 31 << 31 != 0)
				{
					ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
				else
				{
					int num3 = value.Length;
					if (num3 + -1 >= startIndex)
					{
						if (num3 + -8 < startIndex)
						{
							ex = new global::System.ArgumentException("Destination array is not long enough to copy all the items in the collection. Check array index and length.");
							throw ex;
						}
						byte b9 = value[startIndex + 7];
						num = (ulong)(((long)num & -256L) | b9);
						byte b10 = value[startIndex + 6];
						num = (ulong)((long)num & -65281L) | ((ulong)b10 << 8);
						byte b11 = value[startIndex + 5];
						num = (ulong)((long)num & -16711681L) | ((ulong)b11 << 16);
						byte b12 = value[startIndex + 4];
						num = (ulong)((long)num & -4278190081L) | ((ulong)b12 << 24);
						byte b13 = value[startIndex + 3];
						num = (ulong)((long)num & -1095216660481L) | ((ulong)b13 << 32);
						byte b14 = value[startIndex + 2];
						num = (ulong)((long)num & -280375465082881L) | ((ulong)b14 << 40);
						byte b15 = value[startIndex + 1];
						num = (ulong)((long)num & -71776119061217281L) | ((ulong)b15 << 48);
						byte b16 = value[startIndex];
						num = (num & 0xFFFFFFFFFFFFFFL) | ((ulong)b16 << 56);
						return global::System.BitConverter.Int64BitsToDouble((long)num);
					}
					ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
			}
			throw ex;
		}

		public static string ToString(byte[] value)
		{
			if (value != null)
			{
				return ToString(value, 0, value.Length);
			}
			throw new global::System.ArgumentNullException("value");
		}

		public static string ToString(byte[] value, int startIndex)
		{
			if (value != null)
			{
				return ToString(value, startIndex, value.Length - startIndex);
			}
			throw new global::System.ArgumentNullException("value");
		}

		public static string ToString(byte[] value, int startIndex, int length)
		{
			global::System.ArgumentException ex;
			if (value != null)
			{
				if ((uint)startIndex >> 31 << 31 == 0)
				{
					int num = value.Length;
					if (num > startIndex)
					{
						if ((uint)length >> 31 << 31 == 0)
						{
							if (num - length >= startIndex)
							{
								if (length == 0)
								{
									return string.Empty;
								}
								global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder(length * 3 + -1);
								if (length + startIndex > startIndex)
								{
									long num2 = (uint)startIndex;
									int num3 = startIndex;
									int num4 = -32;
									while (true)
									{
										if ((ulong)num2 > (ulong)(uint)startIndex)
										{
											global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append('-');
										}
										if ((uint)num3 >= (uint)value.Length)
										{
											throw new global::System.IndexOutOfRangeException();
										}
										if (stringBuilder == null)
										{
											throw new global::System.NullReferenceException();
										}
										byte b = value[(nint)(num4 + 32L)];
										global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append((char)((((uint)b <= 159u) ? ((byte)((uint)b >> (4 & 7)) | 0x30) : ((byte)((uint)b >> (4 & 7)) + 55)) & 0xFFFF));
										global::System.Text.StringBuilder stringBuilder4 = stringBuilder.Append((char)((((uint)(byte)(b & (byte)0xF) <= 9u) ? ((byte)(b & (byte)0xF) | 0x30) : ((byte)(b & (byte)0xF) + 55)) & 0xFFFF));
										if (length + startIndex == num2 + 1L)
										{
											break;
										}
										num2++;
										num3++;
										num4++;
									}
								}
								return stringBuilder.ToString();
							}
							ex = new global::System.ArgumentException("startIndex + length > value.Length");
						}
						else
						{
							ex = new global::System.ArgumentOutOfRangeException("length", "Value must be positive.");
						}
					}
					else
					{
						string message;
						string paramName;
						if (startIndex != 0)
						{
							message = "Index was out of range. Must be non-negative and less than the size of the collection.";
							paramName = "startIndex";
						}
						else
						{
							if (num == 0)
							{
								return string.Empty;
							}
							message = "Index was out of range. Must be non-negative and less than the size of the collection.";
							paramName = "startIndex";
						}
						ex = new global::System.ArgumentOutOfRangeException(paramName, message);
					}
				}
				else
				{
					ex = new global::System.ArgumentOutOfRangeException("startIndex", "Index was out of range. Must be non-negative and less than the size of the collection.");
				}
			}
			else
			{
				ex = new global::System.ArgumentNullException("byteArray");
			}
			throw ex;
		}
	}
}
