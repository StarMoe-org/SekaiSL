namespace UnityEngine.Rendering
{
	public static class BitArrayUtilities
	{
		public static bool Get8(uint index, byte data)
		{
			return (((uint)data >> (int)index) & 1) != 0;
		}

		public static bool Get16(uint index, ushort data)
		{
			return (((uint)data >> (int)index) & 1) != 0;
		}

		public static bool Get32(uint index, uint data)
		{
			return ((data >> (int)index) & 1) != 0;
		}

		public static bool Get64(uint index, ulong data)
		{
			return ((data >> (int)index) & 1L) != 0L;
		}

		public static bool Get128(uint index, ulong data1, ulong data2)
		{
			return ((((index <= 63) ? data1 : data2) >> (int)index) & 1L) != 0L;
		}

		public static bool Get256(uint index, ulong data1, ulong data2, ulong data3, ulong data4)
		{
			ulong num;
			int num2;
			if (index >= 128)
			{
				if (index >= 192)
				{
					num = data4;
					num2 = (int)(index & 0x3F);
				}
				else
				{
					num = data3;
					num2 = (int)index + -128;
				}
			}
			else
			{
				ulong num3 = ((index <= 63) ? data1 : data2);
				num2 = ((index <= 63) ? ((int)index) : ((int)index + -64));
				num = num3;
			}
			return ((num >> num2) & 1L) != 0L;
		}

		public static void Set8(uint index, ref byte data, bool value)
		{
			byte b = data;
			data = (byte)(((!value) ? (b & ~(1 << (int)index)) : ((1 << (int)index) | b)) & 0xFF);
		}

		public static void Set16(uint index, ref ushort data, bool value)
		{
			ushort num = data;
			data = (ushort)(((!value) ? (num & ~(1 << (int)index)) : ((1 << (int)index) | num)) & 0xFFFF);
		}

		public static void Set32(uint index, ref uint data, bool value)
		{
			uint num = data;
			data = ((!value) ? (num & (uint)(~(1 << (int)index))) : (num | (uint)(1 << (int)index)));
		}

		public static void Set64(uint index, ref ulong data, bool value)
		{
			ulong num = data;
			data = ((!value) ? (num & (ulong)(~(1L << (int)index))) : (num | (ulong)(1L << (int)index)));
		}

		public static void Set128(uint index, ref ulong data1, ref ulong data2, bool value)
		{
			ulong num;
			ulong referenceHolder = default;
			ref ulong reference = ref referenceHolder;
			if (index <= 63)
			{
				num = data1;
				reference = ref data1;
			}
			else
			{
				num = data2;
				reference = ref data2;
			}
			reference = ((!value) ? (num & (ulong)(~(1L << (int)index))) : (num | (ulong)(1L << (int)index)));
		}

		public static void Set256(uint index, ref ulong data1, ref ulong data2, ref ulong data3, ref ulong data4, bool value)
		{
			if (index <= 63)
			{
				ulong num = data1;
				data1 = ((!value) ? (num & (ulong)(~(1L << (int)index))) : (num | (ulong)(1L << (int)index)));
			}
			else if (index <= 127)
			{
				ulong num2 = data2;
				data2 = ((!value) ? (num2 & (ulong)(~(1L << (int)index))) : (num2 | (ulong)(1L << (int)index)));
			}
			else if (index <= 191)
			{
				ulong num3 = data3;
				data3 = ((!value) ? (num3 & (ulong)(~(1L << (int)index))) : (num3 | (ulong)(1L << (int)index)));
			}
			else
			{
				ulong num4 = data4;
				data4 = ((!value) ? (num4 & (ulong)(~(1L << (int)index))) : (num4 | (ulong)(1L << (int)index)));
			}
		}
	}
}
