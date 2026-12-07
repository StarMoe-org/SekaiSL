using System;
using System.Diagnostics;

namespace MessagePack.LZ4
{
	public static class LZ4Codec
	{
		internal static class HashTablePool
		{
			[global::System.ThreadStaticAttribute]
			private static ushort[] ushortPool;

			[global::System.ThreadStaticAttribute]
			private static uint[] uintPool;

			[global::System.ThreadStaticAttribute]
			private static int[] intPool;

			public static ushort[] GetUShortHashTablePool()
			{
				if (ushortPool != null)
				{
					global::System.Array.Clear(ushortPool, 0, ushortPool.Length);
				}
				else
				{
					ushortPool = new ushort[2048];
				}
				return ushortPool;
			}

			public static uint[] GetUIntHashTablePool()
			{
				if (uintPool != null)
				{
					global::System.Array.Clear(uintPool, 0, uintPool.Length);
				}
				else
				{
					uintPool = new uint[1024];
				}
				return uintPool;
			}

			public static int[] GetIntHashTablePool()
			{
				if (intPool != null)
				{
					global::System.Array.Clear(intPool, 0, intPool.Length);
				}
				else
				{
					intPool = new int[1024];
				}
				return intPool;
			}
		}

		private const int MEMORY_USAGE = 12;

		private const int NOTCOMPRESSIBLE_DETECTIONLEVEL = 6;

		private const int MINMATCH = 4;

		private const int SKIPSTRENGTH = 6;

		private const int COPYLENGTH = 8;

		private const int LASTLITERALS = 5;

		private const int MFLIMIT = 12;

		private const int MINLENGTH = 13;

		private const int MAXD_LOG = 16;

		private const int MAXD = 65536;

		private const int MAXD_MASK = 65535;

		private const int MAX_DISTANCE = 65535;

		private const int ML_BITS = 4;

		private const int ML_MASK = 15;

		private const int RUN_BITS = 4;

		private const int RUN_MASK = 15;

		private const int STEPSIZE_64 = 8;

		private const int STEPSIZE_32 = 4;

		private const int LZ4_64KLIMIT = 65547;

		private const int HASH_LOG = 10;

		private const int HASH_TABLESIZE = 1024;

		private const int HASH_ADJUST = 22;

		private const int HASH64K_LOG = 11;

		private const int HASH64K_TABLESIZE = 2048;

		private const int HASH64K_ADJUST = 21;

		private const int HASHHC_LOG = 15;

		private const int HASHHC_TABLESIZE = 32768;

		private const int HASHHC_ADJUST = 17;

		private static readonly int[] DECODER_TABLE_32 = new int[8] { 0, 3, 2, 3, 0, 0, 0, 0 };

		private static readonly int[] DECODER_TABLE_64 = new int[8] { 0, 0, 0, -1, 0, 1, 2, 3 };

		private static readonly int[] DEBRUIJN_TABLE_32 = new int[32]
		{
			0, 0, 3, 0, 3, 1, 3, 0, 3, 2,
			2, 1, 3, 2, 0, 1, 3, 3, 1, 2,
			2, 2, 2, 0, 3, 1, 2, 0, 1, 0,
			1, 1
		};

		private static readonly int[] DEBRUIJN_TABLE_64 = new int[64]
		{
			0, 0, 0, 0, 0, 1, 1, 2, 0, 3,
			1, 3, 1, 4, 2, 7, 0, 2, 3, 6,
			1, 5, 3, 5, 1, 3, 4, 4, 2, 5,
			6, 7, 7, 0, 1, 2, 3, 3, 4, 6,
			2, 6, 5, 5, 3, 4, 5, 6, 7, 1,
			2, 4, 6, 4, 4, 5, 7, 2, 6, 5,
			7, 6, 7, 7
		};

		private const int MAX_NB_ATTEMPTS = 256;

		private const int OPTIMAL_ML = 18;

		private const int BLOCK_COPY_LIMIT = 16;

		public static int MaximumOutputLength(int inputLength)
		{
			uint num = (uint)((int)((ulong)(inputLength * -2139062143L) >> 32) + inputLength);
			return inputLength + (((int)(num >> 7 << 7) >> 7) + (int)(num >> 31)) + 16;
		}

		internal static void CheckArguments(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset, int outputLength)
		{
			if (inputLength == 0)
			{
				return;
			}
			global::System.ArgumentException ex;
			if (input != null)
			{
				int num = input.Length;
				if ((uint)num >= (uint)inputOffset)
				{
					if ((uint)(num - inputOffset) >= (uint)inputLength)
					{
						if (output != null)
						{
							int num2 = output.Length;
							if ((uint)num2 >= (uint)outputOffset)
							{
								if ((uint)(num2 - outputOffset) >= (uint)outputLength)
								{
									return;
								}
								ex = new global::System.ArgumentOutOfRangeException("outputLength");
							}
							else
							{
								ex = new global::System.ArgumentOutOfRangeException("outputOffset");
							}
						}
						else
						{
							ex = new global::System.ArgumentNullException("output");
						}
					}
					else
					{
						ex = new global::System.ArgumentOutOfRangeException("inputLength");
					}
				}
				else
				{
					ex = new global::System.ArgumentOutOfRangeException("inputOffset");
				}
			}
			else
			{
				ex = new global::System.ArgumentNullException("input");
			}
			throw ex;
		}

		public static int Encode(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset, int outputLength)
		{
			if (global::System.IntPtr.Size == 4)
			{
				return Encode32Safe(input, inputOffset, inputLength, output, outputOffset, outputLength);
			}
			return Encode64Safe(input, inputOffset, inputLength, output, outputOffset, outputLength);
		}

		public static int Decode(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset, int outputLength)
		{
			if (global::System.IntPtr.Size == 4)
			{
				return Decode32Safe(input, inputOffset, inputLength, output, outputOffset, outputLength);
			}
			return Decode64Safe(input, inputOffset, inputLength, output, outputOffset, outputLength);
		}

		[global::System.Diagnostics.ConditionalAttribute("DEBUG")]
		private static void Assert(bool condition, string errorMessage)
		{
			if (condition)
			{
				return;
			}
			throw new global::System.ArgumentException(errorMessage);
		}

		internal static void Poke2(byte[] buffer, int offset, ushort value)
		{
			buffer[offset] = (byte)(ushort)(value & (ushort)0xFF);
			if ((uint)(offset + 1) >= (uint)buffer.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buffer[offset + 1] = (byte)(ushort)((uint)value >> (8 & 0xF));
		}

		internal static ushort Peek2(byte[] buffer, int offset)
		{
			int num = buffer.Length;
			if ((uint)offset >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 1) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return (ushort)(buffer[offset] | (ushort)(buffer[offset + 1] << (8 & 0xF)));
		}

		internal static uint Peek4(byte[] buffer, int offset)
		{
			int num = buffer.Length;
			if ((uint)offset >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 1) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 2) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset + 3) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return (uint)(buffer[offset] | (buffer[offset + 1] << 8) | (buffer[offset + 2] << 16) | (buffer[offset + 3] << 24));
		}

		private static uint Xor4(byte[] buffer, int offset1, int offset2)
		{
			int num = buffer.Length;
			if ((uint)offset1 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 1) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 2) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 3) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)offset2 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 1) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 2) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 3) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			byte b = buffer[offset1];
			byte b2 = buffer[offset1 + 1];
			byte b3 = buffer[offset2];
			byte b4 = buffer[offset2 + 1];
			byte b5 = buffer[offset1 + 2];
			byte b6 = buffer[offset2 + 2];
			byte b7 = buffer[offset1 + 3];
			return (uint)((b3 | (b4 << 8) | (b6 << 16) | (buffer[offset2 + 3] << 24)) ^ (b | (b2 << 8) | (b5 << 16) | (b7 << 24)));
		}

		private static ulong Xor8(byte[] buffer, int offset1, int offset2)
		{
			int num = buffer.Length;
			if ((uint)offset1 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 1) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 2) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 3) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 4) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 5) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 6) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset1 + 7) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)offset2 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 1) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 2) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 3) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 4) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 5) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 6) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(offset2 + 7) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			byte b = buffer[offset1];
			byte b2 = buffer[offset1 + 1];
			byte b3 = buffer[offset2];
			byte b4 = buffer[offset2 + 1];
			byte b5 = buffer[offset1 + 2];
			byte b6 = buffer[offset2 + 2];
			byte b7 = buffer[offset1 + 3];
			byte b8 = buffer[offset2 + 3];
			byte b9 = buffer[offset1 + 4];
			byte b10 = buffer[offset2 + 4];
			byte b11 = buffer[offset1 + 5];
			byte b12 = buffer[offset2 + 5];
			byte b13 = buffer[offset1 + 6];
			byte b14 = buffer[offset2 + 6];
			byte b15 = buffer[offset1 + 7];
			return (b3 | ((ulong)b4 << 8) | ((ulong)b6 << 16) | ((ulong)b8 << 24) | ((ulong)b10 << 32) | ((ulong)b12 << 40) | ((ulong)b14 << 48) | ((ulong)buffer[offset2 + 7] << 56)) ^ (b | ((ulong)b2 << 8) | ((ulong)b5 << 16) | ((ulong)b7 << 24) | ((ulong)b9 << 32) | ((ulong)b11 << 40) | ((ulong)b13 << 48) | ((ulong)b15 << 56));
		}

		private static bool Equal2(byte[] buffer, int offset1, int offset2)
		{
			int num = buffer.Length;
			if ((uint)offset1 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)offset2 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (buffer[offset1] == buffer[offset2])
			{
				if ((uint)(offset1 + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(offset2 + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return buffer[offset1 + 1] == buffer[offset2 + 1];
			}
			return false;
		}

		private static bool Equal4(byte[] buffer, int offset1, int offset2)
		{
			int num = buffer.Length;
			if ((uint)offset1 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)offset2 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (buffer[offset1] == buffer[offset2])
			{
				if ((uint)(offset1 + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(offset2 + 1) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (buffer[offset1 + 1] != buffer[offset2 + 1])
				{
					return false;
				}
				if ((uint)(offset1 + 2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(offset2 + 2) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if (buffer[offset1 + 2] != buffer[offset2 + 2])
				{
					return false;
				}
				if ((uint)(offset1 + 3) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)(offset2 + 3) >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return buffer[offset1 + 3] == buffer[offset2 + 3];
			}
			return false;
		}

		private static void Copy4(byte[] buf, int src, int dst)
		{
			int num = buf.Length;
			if ((uint)(src + 3) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 3) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 3] = buf[src + 3];
			int num2 = buf.Length;
			if ((uint)(src + 2) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 2) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 2] = buf[src + 2];
			int num3 = buf.Length;
			if ((uint)(src + 1) >= (uint)num3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 1) >= (uint)num3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 1] = buf[src + 1];
			int num4 = buf.Length;
			if ((uint)src >= (uint)num4)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)dst >= (uint)num4)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst] = buf[src];
		}

		private static void Copy8(byte[] buf, int src, int dst)
		{
			int num = buf.Length;
			if ((uint)(src + 7) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 7) >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 7] = buf[src + 7];
			int num2 = buf.Length;
			if ((uint)(src + 6) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 6) >= (uint)num2)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 6] = buf[src + 6];
			int num3 = buf.Length;
			if ((uint)(src + 5) >= (uint)num3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 5) >= (uint)num3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 5] = buf[src + 5];
			int num4 = buf.Length;
			if ((uint)(src + 4) >= (uint)num4)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 4) >= (uint)num4)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 4] = buf[src + 4];
			int num5 = buf.Length;
			if ((uint)(src + 3) >= (uint)num5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 3) >= (uint)num5)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 3] = buf[src + 3];
			int num6 = buf.Length;
			if ((uint)(src + 2) >= (uint)num6)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 2) >= (uint)num6)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 2] = buf[src + 2];
			int num7 = buf.Length;
			if ((uint)(src + 1) >= (uint)num7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)(dst + 1) >= (uint)num7)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst + 1] = buf[src + 1];
			int num8 = buf.Length;
			if ((uint)src >= (uint)num8)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if ((uint)dst >= (uint)num8)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			buf[dst] = buf[src];
		}

		private static void BlockCopy(byte[] src, int src_0, byte[] dst, int dst_0, int len)
		{
			if (len <= 15)
			{
				int num;
				int num2;
				int num3;
				long num4;
				long num5;
				if (len < 8)
				{
					num = len;
					num2 = src_0;
					num3 = dst_0;
					num4 = (uint)src_0;
					num5 = (uint)dst_0;
				}
				else
				{
					int num6 = 0;
					int num7 = len + 8;
					while (true)
					{
						if ((uint)(src_0 + num6) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6] = src[src_0 + num6];
						if ((uint)(src_0 + num6 + 1) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 1) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 1] = src[src_0 + num6 + 1];
						if ((uint)(src_0 + num6 + 2) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 2) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 2] = src[src_0 + num6 + 2];
						if ((uint)(src_0 + num6 + 3) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 3) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 3] = src[src_0 + num6 + 3];
						if ((uint)(src_0 + num6 + 4) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 4) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 4] = src[src_0 + num6 + 4];
						if ((uint)(src_0 + num6 + 5) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 5) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 5] = src[src_0 + num6 + 5];
						if ((uint)(src_0 + num6 + 6) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 6) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 6] = src[src_0 + num6 + 6];
						if ((uint)(src_0 + num6 + 7) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 7) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 7] = src[src_0 + num6 + 7];
						if (num7 + -8 <= 15)
						{
							break;
						}
						num6 += 8;
						num7 += -8;
					}
					num = len - (num6 + 8);
					num2 = src_0 + (num6 + 8);
					num3 = dst_0 + (num6 + 8);
					num4 = (uint)(src_0 + (num6 + 8));
					num5 = (uint)(dst_0 + (num6 + 8));
				}
				if (num >= 4)
				{
					int num8 = 0;
					int num9 = num + 4;
					while (true)
					{
						if ((uint)(num2 + num8) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num3 + num8) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[num3 + num8] = src[num2 + num8];
						if ((uint)(num2 + num8 + 1) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num3 + num8 + 1) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[num3 + num8 + 1] = src[num2 + num8 + 1];
						if ((uint)(num2 + num8 + 2) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num3 + num8 + 2) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[num3 + num8 + 2] = src[num2 + num8 + 2];
						if ((uint)(num2 + num8 + 3) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num3 + num8 + 3) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[num3 + num8 + 3] = src[num2 + num8 + 3];
						if (num9 + -4 <= 7)
						{
							break;
						}
						num8 += 4;
						num9 += -4;
					}
					num -= num8 + 4;
					num4 = (uint)(num2 + (num8 + 4));
					num2 += num8 + 4;
					num5 = (uint)(num3 + (num8 + 4));
					num3 += num8 + 4;
				}
				if (num < 1)
				{
					return;
				}
				int num10 = num + 1;
				while (true)
				{
					if ((uint)num2 >= (uint)src.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num3 >= (uint)dst.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					dst[(nint)num5] = src[(nint)num4];
					if (num10 + -1 <= 1)
					{
						break;
					}
					num4 = (uint)(num2 + 1);
					num2++;
					num5 = (uint)(num3 + 1);
					num3++;
					num10 += -1;
				}
			}
			else
			{
				global::System.Buffer.BlockCopy(src, src_0, dst, dst_0, len);
			}
		}

		private static int WildCopy(byte[] src, int src_0, byte[] dst, int dst_0, int dst_end)
		{
			if (dst_end - dst_0 <= 15)
			{
				int num;
				int num2;
				int num3;
				long num4;
				long num5;
				if (dst_end - dst_0 < 4)
				{
					num = dst_end - dst_0;
					num2 = src_0;
					num3 = dst_0;
					num4 = (uint)src_0;
					num5 = (uint)dst_0;
				}
				else
				{
					int num6 = 0;
					int num7 = dst_end - dst_0 + 4;
					while (true)
					{
						if ((uint)(src_0 + num6) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6] = src[src_0 + num6];
						if ((uint)(src_0 + num6 + 1) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 1) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 1] = src[src_0 + num6 + 1];
						if ((uint)(src_0 + num6 + 2) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 2) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 2] = src[src_0 + num6 + 2];
						if ((uint)(src_0 + num6 + 3) >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(dst_0 + num6 + 3) >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[dst_0 + num6 + 3] = src[src_0 + num6 + 3];
						if (num7 + -4 <= 7)
						{
							break;
						}
						num6 += 4;
						num7 += -4;
					}
					num = dst_end - dst_0 - (num6 + 4);
					num2 = src_0 + (num6 + 4);
					num3 = dst_0 + (num6 + 4);
					num4 = (uint)(src_0 + (num6 + 4));
					num5 = (uint)(dst_0 + (num6 + 4));
				}
				if (num >= 1)
				{
					while (true)
					{
						if ((uint)num2 >= (uint)src.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num3 >= (uint)dst.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[(nint)num5] = src[(nint)num4];
						if (num + -1 <= 0)
						{
							break;
						}
						num4 = (uint)(num2 + 1);
						num2++;
						num5 = (uint)(num3 + 1);
						num3++;
						num += -1;
					}
					return -1;
				}
				return num + -1;
			}
			global::System.Buffer.BlockCopy(src, src_0, dst, dst_0, dst_end - dst_0);
			return dst_end - dst_0;
		}

		private static int SecureCopy(byte[] buffer, int src, int dst, int dst_end)
		{
			int num = dst - src;
			int num2;
			int num3;
			int num4;
			long num5;
			long num6;
			if (num < 16)
			{
				num2 = dst_end - dst;
				num3 = src;
				num4 = dst;
				num5 = (uint)src;
				num6 = (uint)dst;
			}
			else
			{
				if (num >= dst_end - dst)
				{
					global::System.Buffer.BlockCopy(buffer, src, buffer, dst, dst_end - dst);
					return dst_end - dst;
				}
				int num7 = 0;
				int num8 = dst_end - dst;
				int num9;
				int num10;
				while (true)
				{
					num9 = dst - src;
					num10 = num7 + num9;
					global::System.Buffer.BlockCopy(buffer, src + num7, buffer, dst + num7, num9);
					if (num8 - num9 < num9)
					{
						break;
					}
					num7 = num10;
					num8 -= num9;
				}
				int num11 = src + num10;
				num10 += dst;
				num2 = num8 - num9;
				num3 = num11;
				num4 = num10;
				num5 = (uint)num11;
				num6 = (uint)num10;
			}
			if (num2 >= 4)
			{
				int num12 = 0;
				int num13 = num2 + 4;
				while (true)
				{
					int num14 = buffer.Length;
					if ((uint)(num3 + num12) >= (uint)num14)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num4 + num12) >= (uint)num14)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					buffer[num4 + num12] = buffer[num3 + num12];
					int num15 = buffer.Length;
					if ((uint)(num3 + num12 + 1) >= (uint)num15)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num4 + num12 + 1) >= (uint)num15)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					buffer[num4 + num12 + 1] = buffer[num3 + num12 + 1];
					int num16 = buffer.Length;
					if ((uint)(num3 + num12 + 2) >= (uint)num16)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num4 + num12 + 2) >= (uint)num16)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					buffer[num4 + num12 + 2] = buffer[num3 + num12 + 2];
					int num17 = buffer.Length;
					if ((uint)(num3 + num12 + 3) >= (uint)num17)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num4 + num12 + 3) >= (uint)num17)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					buffer[num4 + num12 + 3] = buffer[num3 + num12 + 3];
					if (num13 + -4 <= 7)
					{
						break;
					}
					num12 += 4;
					num13 += -4;
				}
				num2 -= num12 + 4;
				num5 = (uint)(num3 + (num12 + 4));
				num3 += num12 + 4;
				num6 = (uint)(num4 + (num12 + 4));
				num4 += num12 + 4;
			}
			if (num2 >= 1)
			{
				int num18 = num2 + 1;
				while (true)
				{
					int num19 = buffer.Length;
					if ((uint)num3 >= (uint)num19)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num4 >= (uint)num19)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					buffer[(nint)num6] = buffer[(nint)num5];
					if (num18 + -1 <= 1)
					{
						break;
					}
					num5 = (uint)(num3 + 1);
					num3++;
					num6 = (uint)(num4 + 1);
					num4++;
					num18 += -1;
				}
			}
			return dst_end - dst;
		}

		public static int Encode32Safe(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset, int outputLength)
		{
			CheckArguments(input, inputOffset, inputLength, output, outputOffset, outputLength);
			if (outputLength != 0)
			{
				if (inputLength > 65546)
				{
					return LZ4_compressCtx_safe32(HashTablePool.GetIntHashTablePool(), input, output, inputOffset, outputOffset, inputLength, outputLength);
				}
				return LZ4_compress64kCtx_safe32(HashTablePool.GetUShortHashTablePool(), input, output, inputOffset, outputOffset, inputLength, outputLength);
			}
			return 0;
		}

		public static int Encode64Safe(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset, int outputLength)
		{
			CheckArguments(input, inputOffset, inputLength, output, outputOffset, outputLength);
			if (outputLength != 0)
			{
				if (inputLength > 65546)
				{
					return LZ4_compressCtx_safe64(HashTablePool.GetIntHashTablePool(), input, output, inputOffset, outputOffset, inputLength, outputLength);
				}
				return LZ4_compress64kCtx_safe64(HashTablePool.GetUShortHashTablePool(), input, output, inputOffset, outputOffset, inputLength, outputLength);
			}
			return 0;
		}

		public static int Decode32Safe(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset, int outputLength)
		{
			CheckArguments(input, inputOffset, inputLength, output, outputOffset, outputLength);
			if (outputLength != 0)
			{
				if (LZ4_uncompress_safe32(input, output, inputOffset, outputOffset, outputLength) == inputLength)
				{
					return outputLength;
				}
				throw new global::System.ArgumentException("LZ4 block is corrupted, or invalid length has been given.");
			}
			return outputLength;
		}

		public static int Decode64Safe(byte[] input, int inputOffset, int inputLength, byte[] output, int outputOffset, int outputLength)
		{
			CheckArguments(input, inputOffset, inputLength, output, outputOffset, outputLength);
			if (outputLength != 0)
			{
				if (LZ4_uncompress_safe64(input, output, inputOffset, outputOffset, outputLength) == inputLength)
				{
					return outputLength;
				}
				throw new global::System.ArgumentException("LZ4 block is corrupted, or invalid length has been given.");
			}
			return outputLength;
		}

		private static int LZ4_compressCtx_safe32(int[] hash_table, byte[] src, byte[] dst, int src_0, int dst_0, int src_len, int dst_maxlen)
		{
			int num4;
			int num5;
			long num6;
			long num7;
			byte b;
			if (src_len >= 13)
			{
				int num = src_len + src_0;
				int[] dEBRUIJN_TABLE_ = DEBRUIJN_TABLE_32;
				uint num2 = Peek4(src, src_0);
				if ((uint)((int)num2 * -1640531535) >> 22 >= (uint)hash_table.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				hash_table[(uint)((int)num2 * -1640531535) >> 22] = 0;
				uint num3 = Peek4(src, src_0 + 1);
				if (src_0 + 2 > num + -12)
				{
					num4 = dst_0;
					num5 = src_0;
					num6 = (uint)dst_0;
					num7 = (uint)src_0;
					b = (byte)(src_0 & 0xFF);
				}
				else
				{
					num5 = src_0;
					num4 = dst_0;
					num6 = (uint)dst_0;
					num7 = (uint)src_0;
					b = (byte)(src_0 & 0xFF);
					int num8 = src_0 + 2;
					int num9 = src_0 + 1;
					byte b2 = (byte)((byte)(src_0 & 0xFF) + (byte)1);
					byte b3 = (byte)((byte)(src_0 & 0xFF) + (byte)2);
					ushort num10 = (ushort)((ushort)(src_0 & 0xFFFF) + (ushort)1);
					ushort num11 = (ushort)((ushort)(src_0 & 0xFFFF) + (ushort)2);
					while (true)
					{
						long num12 = 68L;
						int num13 = 68;
						byte b4 = 1;
						ushort num14 = 1;
						int num16;
						while (true)
						{
							uint num15 = Peek4(src, num8);
							if ((uint)((int)num3 * -1640531535) >> 22 >= (uint)hash_table.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num16 = hash_table[(uint)((int)num3 * -1640531535) >> 22];
							hash_table[(uint)((int)num3 * -1640531535) >> 22] = num9 - src_0;
							if (num16 + src_0 >= num9 + -65535 && Equal4(src, num16 + src_0, num9))
							{
								break;
							}
							int num17 = src_len + src_0;
							int num18 = num8 + ((int)(((ulong)num12 >> 6) & 0x3FFFFFFL) << 6 >> 6);
							if (num18 > num17 + -12)
							{
								goto IL_168b;
							}
							num3 = num15;
							num9 = num8;
							num8 = num18;
							num12 = (uint)(num13 + 1);
							b2 = b3;
							b3 += b4;
							num10 = num11;
							b4 = (byte)(((uint)(num13 + 1) >> 6) & 0xFF);
							num11 += num14;
							num14 = (ushort)(((uint)(num13 + 1) >> 6) & 0xFFFF);
							num13++;
						}
						long num19 = num16 + src_0;
						long num20 = num9;
						int num21 = num16 + src_0;
						int num22 = -32;
						int num23 = -32;
						ushort num24 = (ushort)((ushort)(num16 & 0xFFFF) + (ushort)(src_0 & 0xFFFF));
						int num25 = num4 - num5 + num9 + 2;
						while (num19 > src_0 && num20 > num5)
						{
							int num26 = src.Length;
							if ((uint)(num9 + -1) >= (uint)num26)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num21 + -1) >= (uint)num26)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (src[(nint)(num22 + 31L)] != src[(nint)(num23 + 31L)])
							{
								break;
							}
							num19 += -1L;
							num20 += -1L;
							num9 += -1;
							num21 += -1;
							num22 += -1;
							num23 += -1;
							b2 += (byte)byte.MaxValue;
							num10 += (ushort)ushort.MaxValue;
							num24 += (ushort)ushort.MaxValue;
							num25 += -1;
						}
						int num27;
						if (num9 - num5 + (num4 + 1) + ((int)((uint)(num9 - num5) >> 8 << 8) >> 8) <= dst_maxlen + dst_0 + -8)
						{
							int dst_1;
							int num32;
							if (num9 - num5 < 15)
							{
								dst[(nint)num6] = (byte)((byte)(((int)(num20 & 0xFL) - (int)(num7 & 0xFL)) & 0xF) << (4 & 7));
								if (num9 - num5 >= 1)
								{
									dst_1 = num4 + 1;
									num27 = num9 - num5 + (num4 + 1);
									num32 = WildCopy(src, num5, dst, dst_1, num27);
									goto IL_08f7;
								}
								num27 = num4 + 1;
							}
							else
							{
								dst[(nint)num6] = 240;
								if (num9 - num5 < 270)
								{
									dst[num4 + 1] = (byte)((byte)(b2 - b) + (byte)241);
									dst_1 = num4 + 2;
									num27 = num4 + 2 + (num9 - num5);
									num32 = WildCopy(src, num5, dst, dst_1, num27);
									goto IL_08f7;
								}
								int num28 = num4 + 2;
								int num29 = num9 - num5 + -15;
								long num30 = (uint)(num4 + 2);
								byte b5 = (byte)((byte)(b2 - b) + (byte)241);
								while (true)
								{
									dst[num28 + -1] = byte.MaxValue;
									if (num29 + -255 <= 254)
									{
										break;
									}
									num29 += -255;
									num30 = (uint)(num28 + 1);
									num28++;
									b5++;
									num25++;
								}
								dst[(nint)num30] = (byte)(b5 + (byte)1);
								BlockCopy(src, num5, dst, num28 + 1, num9 - num5);
								num27 = num25 + 1;
							}
							goto IL_08f7;
						}
						return 0;
						IL_147b:
						int num31 = src_len + src_0;
						num3 = Peek4(src, num5 + 1);
						if (num5 + 2 > num31 + -12)
						{
							break;
						}
						num8 = num5 + 2;
						num9 = num5 + 1;
						b2 = (byte)(b + (byte)1);
						b3 = (byte)(b + (byte)2);
						num11 = (ushort)(num10 + (ushort)2);
						num10++;
						continue;
						IL_168b:
						num6 = (uint)num4;
						break;
						IL_08f7:
						while (true)
						{
							int num33 = src_len + src_0;
							Poke2(dst, num27, (ushort)(num10 - num24));
							int num39;
							long num40;
							if (num9 + 4 < num33 + -8)
							{
								int num34 = num9 + 4;
								byte b6 = (byte)(b2 + (byte)4);
								ushort num35 = (ushort)((ushort)(num9 & 0xFFFF) + (ushort)4);
								uint num36;
								while (true)
								{
									num36 = Xor4(src, num21 + 4, num34);
									if (num36 != 0)
									{
										break;
									}
									if (num34 + 4 >= src_len + src_0 + -8)
									{
										num5 = num34 + 4;
										num39 = num21 + 8;
										num40 = (uint)(num21 + 8);
										num21 += 4;
										num7 = (uint)(num34 + 4);
										b = (byte)(b6 + (byte)4);
										num10 = (ushort)(num35 + (ushort)4);
										goto IL_0c17;
									}
									num21 += 4;
									num34 += 4;
									b6 += (byte)4;
									num35 += (ushort)4;
								}
								uint num37 = (num36 & (0 - num36)) * 125613361 >> 27;
								if (num37 >= (uint)dEBRUIJN_TABLE_.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								int num38 = dEBRUIJN_TABLE_[num37];
								num5 = num38 + num34;
								b = (byte)((byte)(num38 & 0xFF) + b6);
								num7 = (uint)(num38 + num34);
								num10 = (ushort)((ushort)(num38 & 0xFFFF) + num35);
								goto IL_0e6e;
							}
							num5 = num9 + 4;
							num39 = num21 + 4;
							num40 = (uint)(num21 + 4);
							num7 = (uint)(num9 + 4);
							b = (byte)(b2 + (byte)4);
							num10 = (ushort)((ushort)(num9 & 0xFFFF) + (ushort)4);
							IL_0c17:
							if (num5 < src_len + src_0 + -6 && Equal2(src, num39, num5))
							{
								num39 = num21 + 6;
								num40 = (uint)(num21 + 6);
								num7 = (uint)(num5 + 2);
								num5 += 2;
								b += (byte)2;
								num10 += (ushort)2;
							}
							if (num5 < src_len + src_0 + -5)
							{
								int num41 = src.Length;
								if ((uint)num39 >= (uint)num41)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num5 >= (uint)num41)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								byte b7 = src[(nint)num40];
								byte b8 = src[(nint)num7];
								int num42 = ((b7 == b8) ? (num5 + 1) : num5);
								byte b9 = (byte)(((b7 == b8) ? (num5 + 1) : num5) & 0xFF);
								ulong num43 = ((b7 == b8) ? ((uint)(num5 + 1)) : ((uint)num5));
								num10 = (ushort)(((b7 == b8) ? (num5 + 1) : num5) & 0xFFFF);
								num7 = (long)num43;
								b = b9;
								num5 = num42;
							}
							IL_0e6e:
							if (num27 + 2 + ((int)((uint)(num5 - (num9 + 4)) >> 8 << 8) >> 8) > dst_maxlen + dst_0 + -6)
							{
								return 0;
							}
							byte b10 = dst[num4];
							if (num5 - (num9 + 4) < 15)
							{
								dst[num4] = (byte)(b10 + (byte)(b - (byte)(b2 + (byte)4)));
								num6 = (uint)(num27 + 2);
								num4 = num27 + 2;
							}
							else
							{
								dst[num4] = (byte)(b10 + (byte)15);
								int num47;
								long num48;
								int num49;
								byte b12;
								if (num5 - (num9 + 4) >= 525)
								{
									long num44 = (uint)(num27 + 2);
									int num45 = num27 + 2;
									int num46 = num5 - num9 + 491;
									byte b11 = (byte)((byte)(b - b2) + (byte)235);
									while (true)
									{
										dst[(nint)num44] = byte.MaxValue;
										dst[num45 + 1] = byte.MaxValue;
										if (num46 + -510 <= 1019)
										{
											break;
										}
										num44 = (uint)(num45 + 2);
										num45 += 2;
										num46 += -510;
										b11 += (byte)2;
									}
									num47 = num46 + -1020;
									num48 = (uint)(num45 + 2);
									num49 = num45 + 2;
									b12 = (byte)(b11 + (byte)4);
								}
								else
								{
									num47 = num5 - (num9 + 4) + -15;
									num48 = (uint)(num27 + 2);
									num49 = num27 + 2;
									b12 = (byte)((byte)(b - (byte)(b2 + (byte)4)) + (byte)241);
								}
								if (num47 >= 255)
								{
									dst[(nint)num48] = byte.MaxValue;
									num48 = (uint)(num49 + 1);
									b12++;
									num49++;
								}
								dst[(nint)num48] = b12;
								num6 = (uint)(num49 + 1);
								num4 = num49 + 1;
							}
							if (num5 > src_len + src_0 + -12)
							{
								break;
							}
							uint num50 = Peek4(src, num5 + -2);
							if ((uint)((int)num50 * -1640531535) >> 22 >= (uint)hash_table.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							hash_table[(uint)((int)num50 * -1640531535) >> 22] = num5 + -2 - src_0;
							uint num51 = Peek4(src, num5);
							if ((uint)((int)num51 * -1640531535) >> 22 >= (uint)hash_table.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int num52 = hash_table[(uint)((int)num51 * -1640531535) >> 22];
							hash_table[(uint)((int)num51 * -1640531535) >> 22] = num5 - src_0;
							if (num52 + src_0 <= num5 + -65536 || !Equal4(src, num52 + src_0, num5))
							{
								goto IL_147b;
							}
							dst[(nint)num6] = 0;
							num27 = num4 + 1;
							num24 = (ushort)((ushort)(num52 & 0xFFFF) + (ushort)(src_0 & 0xFFFF));
							num9 = num5;
							b2 = b;
							num21 = num52 + src_0;
							continue;
						}
						break;
					}
				}
			}
			else
			{
				num4 = dst_0;
				num5 = src_0;
				num6 = (uint)dst_0;
				num7 = (uint)src_0;
				b = (byte)(src_0 & 0xFF);
			}
			int num53 = src_len + src_0 - num5;
			int num54 = num53 + 240;
			uint num55 = (uint)((int)((ulong)(num54 * -2139062143L) >> 32) + (src_len + src_0 - num5 + 240));
			if (num4 + 1 + num53 + (((int)(num55 >> 7 << 7) >> 7) + (int)(num55 >> 31)) > dst_maxlen + dst_0)
			{
				return 0;
			}
			int num56 = dst.Length;
			long num57;
			byte b13;
			int num58;
			if (num53 < 15)
			{
				if ((uint)num4 >= (uint)num56)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num57 = num4;
				b13 = (byte)((byte)(((((src_len & 0xF) + (src_0 & 0xF)) & 0xF) - (int)(num7 & 0xFL)) & 0xF) << (4 & 7));
				num58 = num4 + 1;
			}
			else
			{
				dst[(nint)num6] = 240;
				int num59 = dst.Length;
				bool flag5;
				if (num53 >= 270)
				{
					bool flag = (uint)(num4 + 1) < (uint)num59;
					long num60 = num4 + 1;
					int num61 = num4 + 2;
					byte b14 = (byte)((byte)((byte)((byte)(src_len & 0xFF) + (byte)(src_0 & 0xFF)) - b) + (byte)240);
					int num62 = num61;
					int num63 = num54;
					long num64 = num60;
					bool flag2 = flag;
					int num65;
					while (true)
					{
						if (!flag2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[(nint)num64] = byte.MaxValue;
						num65 = dst.Length;
						if (num63 + -255 <= 509)
						{
							break;
						}
						bool flag3 = (uint)num62 < (uint)num65;
						long num66 = num62;
						int num67 = num63 + -255;
						int num68 = num62 + 1;
						b14++;
						num62 = num68;
						num63 = num67;
						num64 = num66;
						flag2 = flag3;
					}
					bool flag4 = (uint)num62 < (uint)num65;
					long num69 = num62;
					byte b15 = (byte)(b14 + (byte)2);
					num58 = num62 + 1;
					b13 = b15;
					num57 = num69;
					flag5 = flag4;
				}
				else
				{
					bool flag6 = (uint)(num4 + 1) < (uint)num59;
					long num70 = num4 + 1;
					byte b16 = (byte)((byte)((byte)((byte)(src_len & 0xFF) + (byte)(src_0 & 0xFF)) - b) + (byte)241);
					num58 = num4 + 2;
					b13 = b16;
					num57 = num70;
					flag5 = flag6;
				}
				if (!flag5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
			}
			int num71 = src_len + src_0 - num5;
			dst[(nint)num57] = b13;
			BlockCopy(src, num5, dst, num58, num71);
			return num71 - dst_0 + num58;
		}

		private static int LZ4_compress64kCtx_safe32(ushort[] hash_table, byte[] src, byte[] dst, int src_0, int dst_0, int src_len, int dst_maxlen)
		{
			int num;
			int num2;
			long num3;
			long num4;
			byte b;
			if (src_len < 13)
			{
				num = dst_0;
				num2 = src_0;
				num3 = (uint)dst_0;
				num4 = (uint)src_0;
				b = (byte)(src_0 & 0xFF);
			}
			else
			{
				int[] dEBRUIJN_TABLE_ = DEBRUIJN_TABLE_32;
				uint num5 = Peek4(src, src_0 + 1);
				num2 = src_0;
				num = dst_0;
				num3 = (uint)dst_0;
				num4 = (uint)src_0;
				b = (byte)(src_0 & 0xFF);
				int num6 = src_0 + 1;
				ushort num7 = (ushort)((ushort)(src_0 & 0xFFFF) + (ushort)1);
				byte b2 = (byte)((byte)(src_0 & 0xFF) + (byte)1);
				while (true)
				{
					long num8 = 67L;
					int num9 = 67;
					ushort num10 = 1;
					byte b3 = 1;
					ushort num14;
					while (true)
					{
						int num11 = src_len + src_0;
						int num12 = num6 + ((int)(((ulong)num8 >> 6) & 0x3FFFFFFL) << 6 >> 6);
						if (num12 > num11 + -12)
						{
							break;
						}
						uint num13 = Peek4(src, num12);
						if ((uint)((int)num5 * -1640531535) >> 21 >= (uint)hash_table.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num14 = hash_table[(uint)((int)num5 * -1640531535) >> 21];
						hash_table[(uint)((int)num5 * -1640531535) >> 21] = (ushort)(num7 - (ushort)(src_0 & 0xFFFF));
						if (Equal4(src, num14 + src_0, num6))
						{
							goto IL_0355;
						}
						num6 = num12;
						num8 = (uint)(num9 + 1);
						num5 = num13;
						num7 += num10;
						num10 = (ushort)(((uint)(num9 + 1) >> 6) & 0xFFFF);
						b2 += b3;
						b3 = (byte)(((uint)(num9 + 1) >> 6) & 0xFF);
						num9++;
					}
					break;
					IL_145b:
					num5 = Peek4(src, num2 + 1);
					num3 = (uint)num;
					num6 = num2 + 1;
					num7++;
					b2 = (byte)(b + (byte)1);
					continue;
					IL_0355:
					long num15 = num14 + src_0;
					long num16 = num6;
					int num17 = num14 + src_0;
					int num18 = -32;
					int num19 = -32;
					ushort num20 = (ushort)(num14 + (ushort)(src_0 & 0xFFFF));
					int num21 = num - num2 + num6 + 2;
					while (num15 > src_0 && num16 > num2)
					{
						int num22 = src.Length;
						if ((uint)(num6 + -1) >= (uint)num22)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num17 + -1) >= (uint)num22)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (src[(nint)(num18 + 31L)] != src[(nint)(num19 + 31L)])
						{
							break;
						}
						num15 += -1L;
						num16 += -1L;
						num6 += -1;
						num17 += -1;
						num18 += -1;
						num19 += -1;
						b2 += (byte)byte.MaxValue;
						num7 += (ushort)ushort.MaxValue;
						num20 += (ushort)ushort.MaxValue;
						num21 += -1;
					}
					int num23;
					if (num6 - num2 + (num + 1) + ((int)((uint)(num6 - num2) >> 8 << 8) >> 8) <= dst_maxlen + dst_0 + -8)
					{
						int dst_1;
						int num27;
						if (num6 - num2 < 15)
						{
							dst[(nint)num3] = (byte)((byte)(((int)(num16 & 0xFL) - (int)(num4 & 0xFL)) & 0xF) << (4 & 7));
							if (num6 - num2 >= 1)
							{
								dst_1 = num + 1;
								num23 = num6 - num2 + (num + 1);
								num27 = WildCopy(src, num2, dst, dst_1, num23);
								goto IL_0900;
							}
							num23 = num + 1;
						}
						else
						{
							dst[(nint)num3] = 240;
							if (num6 - num2 < 270)
							{
								dst[num + 1] = (byte)((byte)(b2 - b) + (byte)241);
								dst_1 = num + 2;
								num23 = num + 2 + (num6 - num2);
								num27 = WildCopy(src, num2, dst, dst_1, num23);
								goto IL_0900;
							}
							int num24 = num + 2;
							int num25 = num6 - num2 + -15;
							long num26 = (uint)(num + 2);
							byte b4 = (byte)((byte)(b2 - b) + (byte)241);
							while (true)
							{
								dst[num24 + -1] = byte.MaxValue;
								if (num25 + -255 <= 254)
								{
									break;
								}
								num25 += -255;
								num26 = (uint)(num24 + 1);
								num24++;
								b4++;
								num21++;
							}
							dst[(nint)num26] = (byte)(b4 + (byte)1);
							BlockCopy(src, num2, dst, num24 + 1, num6 - num2);
							num23 = num21 + 1;
						}
					}
					else
					{
						return 0;
					}
					IL_0900:
					while (true)
					{
						int num28 = src_len + src_0;
						Poke2(dst, num23, (ushort)(num7 - num20));
						int num34;
						long num35;
						if (num6 + 4 < num28 + -8)
						{
							int num29 = num6 + 4;
							byte b5 = (byte)(b2 + (byte)4);
							ushort num30 = (ushort)(num7 + (ushort)4);
							uint num31;
							while (true)
							{
								num31 = Xor4(src, num17 + 4, num29);
								if (num31 != 0)
								{
									break;
								}
								if (num29 + 4 >= src_len + src_0 + -8)
								{
									num2 = num29 + 4;
									num34 = num17 + 8;
									num35 = (uint)(num17 + 8);
									num17 += 4;
									num4 = (uint)(num29 + 4);
									b = (byte)(b5 + (byte)4);
									num7 = (ushort)(num30 + (ushort)4);
									goto IL_0c0a;
								}
								num17 += 4;
								num29 += 4;
								b5 += (byte)4;
								num30 += (ushort)4;
							}
							uint num32 = (num31 & (0 - num31)) * 125613361 >> 27;
							if (num32 >= (uint)dEBRUIJN_TABLE_.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int num33 = dEBRUIJN_TABLE_[num32];
							num2 = num33 + num29;
							b = (byte)((byte)(num33 & 0xFF) + b5);
							num7 = (ushort)((ushort)(num33 & 0xFFFF) + num30);
							num4 = (uint)(num33 + num29);
							goto IL_0e67;
						}
						num2 = num6 + 4;
						num34 = num17 + 4;
						num35 = (uint)(num17 + 4);
						num4 = (uint)(num6 + 4);
						b = (byte)(b2 + (byte)4);
						num7 += (ushort)4;
						IL_0c0a:
						if (num2 < src_len + src_0 + -6 && Equal2(src, num34, num2))
						{
							num34 = num17 + 6;
							num35 = (uint)(num17 + 6);
							num4 = (uint)(num2 + 2);
							num2 += 2;
							b += (byte)2;
							num7 += (ushort)2;
						}
						if (num2 < src_len + src_0 + -5)
						{
							int num36 = src.Length;
							if ((uint)num34 >= (uint)num36)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)num2 >= (uint)num36)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							byte b6 = src[(nint)num35];
							byte b7 = src[(nint)num4];
							int num37 = ((b6 == b7) ? (num2 + 1) : num2);
							byte b8 = (byte)(((b6 == b7) ? (num2 + 1) : num2) & 0xFF);
							ushort num38 = (ushort)(((b6 == b7) ? (num2 + 1) : num2) & 0xFFFF);
							num4 = ((b6 == b7) ? ((uint)(num2 + 1)) : ((uint)num2));
							num7 = num38;
							b = b8;
							num2 = num37;
						}
						IL_0e67:
						if (num23 + 2 + ((int)((uint)(num2 - (num6 + 4)) >> 8 << 8) >> 8) > dst_maxlen + dst_0 + -6)
						{
							return 0;
						}
						byte b9 = dst[(nint)num3];
						long num39;
						if (num2 - (num6 + 4) < 15)
						{
							dst[(nint)num3] = (byte)(b9 + (byte)(b - (byte)(b2 + (byte)4)));
							num39 = (uint)(num23 + 2);
							num = num23 + 2;
						}
						else
						{
							dst[(nint)num3] = (byte)(b9 + (byte)15);
							int num40;
							long num41;
							int num42;
							byte b10;
							if (num2 - (num6 + 4) < 525)
							{
								num40 = num2 - (num6 + 4) + -15;
								num41 = (uint)(num23 + 2);
								num42 = num23 + 2;
								b10 = (byte)((byte)(b - (byte)(b2 + (byte)4)) + (byte)241);
							}
							else
							{
								long num43 = (uint)(num23 + 2);
								int num44 = num23 + 2;
								int num45 = num2 - num6 + 491;
								byte b11 = (byte)((byte)(b - b2) + (byte)235);
								while (true)
								{
									dst[(nint)num43] = byte.MaxValue;
									dst[num44 + 1] = byte.MaxValue;
									if (num45 + -510 <= 1019)
									{
										break;
									}
									num43 = (uint)(num44 + 2);
									num44 += 2;
									num45 += -510;
									b11 += (byte)2;
								}
								num40 = num45 + -1020;
								num41 = (uint)(num44 + 2);
								num42 = num44 + 2;
								b10 = (byte)(b11 + (byte)4);
							}
							if (num40 >= 255)
							{
								dst[(nint)num41] = byte.MaxValue;
								num41 = (uint)(num42 + 1);
								b10++;
								num42++;
							}
							dst[(nint)num41] = b10;
							num39 = (uint)(num42 + 1);
							num = num42 + 1;
						}
						if (num2 > src_len + src_0 + -12)
						{
							break;
						}
						uint num46 = Peek4(src, num2 + -2);
						if ((uint)((int)num46 * -1640531535) >> 21 >= (uint)hash_table.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						hash_table[(uint)((int)num46 * -1640531535) >> 21] = (ushort)((ushort)(num7 + (ushort)65534) - (ushort)(src_0 & 0xFFFF));
						uint num47 = Peek4(src, num2);
						if ((uint)((int)num47 * -1640531535) >> 21 >= (uint)hash_table.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						ushort num48 = hash_table[(uint)((int)num47 * -1640531535) >> 21];
						hash_table[(uint)((int)num47 * -1640531535) >> 21] = (ushort)(num7 - (ushort)(src_0 & 0xFFFF));
						if (!Equal4(src, num48 + src_0, num2))
						{
							goto IL_145b;
						}
						dst[(nint)num39] = 0;
						num23 = num + 1;
						num20 = (ushort)(num48 + (ushort)(src_0 & 0xFFFF));
						num6 = num2;
						num3 = (uint)num;
						b2 = b;
						num17 = num48 + src_0;
						continue;
					}
					num3 = (uint)num;
					break;
				}
			}
			int num49 = src_len + src_0 - num2;
			int num50 = num49 + 240;
			uint num51 = (uint)((int)((ulong)(num50 * -2139062143L) >> 32) + (src_len + src_0 - num2 + 240));
			if (num + 1 + num49 + (((int)(num51 >> 7 << 7) >> 7) + (int)(num51 >> 31)) > dst_maxlen + dst_0)
			{
				return 0;
			}
			int num52 = dst.Length;
			long num53;
			byte b12;
			int num54;
			if (num49 < 15)
			{
				if ((uint)num >= (uint)num52)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num53 = num;
				b12 = (byte)((byte)(((((src_len & 0xF) + (src_0 & 0xF)) & 0xF) - (int)(num4 & 0xFL)) & 0xF) << (4 & 7));
				num54 = num + 1;
			}
			else
			{
				dst[(nint)num3] = 240;
				int num55 = dst.Length;
				bool flag5;
				if (num49 + -15 >= 255)
				{
					bool flag = (uint)(num + 1) < (uint)num55;
					long num56 = num + 1;
					int num57 = num + 2;
					byte b13 = (byte)((byte)((byte)((byte)(src_len & 0xFF) + (byte)(src_0 & 0xFF)) - b) + (byte)240);
					int num58 = num57;
					int num59 = num50;
					long num60 = num56;
					bool flag2 = flag;
					int num61;
					while (true)
					{
						if (!flag2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[(nint)num60] = byte.MaxValue;
						num61 = dst.Length;
						if (num59 + -255 <= 509)
						{
							break;
						}
						bool flag3 = (uint)num58 < (uint)num61;
						long num62 = num58;
						int num63 = num59 + -255;
						int num64 = num58 + 1;
						b13++;
						num58 = num64;
						num59 = num63;
						num60 = num62;
						flag2 = flag3;
					}
					bool flag4 = (uint)num58 < (uint)num61;
					long num65 = num58;
					byte b14 = (byte)(b13 + (byte)2);
					num54 = num58 + 1;
					b12 = b14;
					num53 = num65;
					flag5 = flag4;
				}
				else
				{
					bool flag6 = (uint)(num + 1) < (uint)num55;
					long num66 = num + 1;
					byte b15 = (byte)((byte)((byte)((byte)(src_len & 0xFF) + (byte)(src_0 & 0xFF)) - b) + (byte)241);
					num54 = num + 2;
					b12 = b15;
					num53 = num66;
					flag5 = flag6;
				}
				if (!flag5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
			}
			int num67 = src_len + src_0 - num2;
			dst[(nint)num53] = b12;
			BlockCopy(src, num2, dst, num54, num67);
			return num67 - dst_0 + num54;
		}

		private static int LZ4_uncompress_safe32(byte[] src, byte[] dst, int src_0, int dst_0, int dst_len)
		{
			int num = src.Length;
			if ((uint)src_0 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int[] dECODER_TABLE_ = DECODER_TABLE_32;
			long num2 = (uint)src_0;
			int num3 = src_0;
			int num4 = dst_0;
			int num5;
			int num9;
			while (true)
			{
				byte b = src[(nint)num2];
				if ((byte)((uint)b >> (4 & 7)) != 15)
				{
					num5 = (byte)((uint)b >> (4 & 7));
					num3++;
				}
				else
				{
					if ((uint)(num3 + 1) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num6 = (uint)(num3 + 1);
					int num7 = num3 + 1;
					int num8 = -15;
					byte b2;
					while (true)
					{
						b2 = src[(nint)num6];
						if (b2 != byte.MaxValue)
						{
							break;
						}
						if (num == num7 + 1)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num6 = (uint)(num7 + 1);
						num7++;
						num8 += -255;
					}
					num5 = b2 - num8;
					num3 = num7 + 1;
				}
				num9 = num5 + num4;
				if (num9 > dst_len + dst_0 + -8)
				{
					break;
				}
				int num10;
				if (num4 >= num9)
				{
					num10 = num4;
				}
				else
				{
					int num11 = WildCopy(src, num3, dst, num4, num9);
					num10 = num11 + num4;
					num3 = num11 + num3;
				}
				int num12 = num5 + num4;
				int num13 = num12 - num10 + num3;
				ushort num14 = Peek2(src, num13);
				num13 += 2;
				if (num12 - num14 < dst_0)
				{
					return src_0 - num13;
				}
				int num15;
				if ((byte)(b & (byte)0xF) != 15)
				{
					num15 = (byte)(b & (byte)0xF);
					num3 = num13;
					num2 = (uint)num13;
				}
				else
				{
					int num16 = src.Length;
					if ((uint)num13 >= (uint)num16)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num17 = (uint)num13;
					int num18 = num13;
					int num19 = 15;
					byte b3;
					while (true)
					{
						b3 = src[(nint)num17];
						if (b3 != byte.MaxValue)
						{
							break;
						}
						if ((uint)(num18 + 1) >= (uint)num16)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num17 = (uint)(num18 + 1);
						num18++;
						num19 += 255;
					}
					num15 = b3 + num19;
					num3 = num18 + 1;
					num2 = (uint)(num18 + 1);
				}
				int num23;
				long num24;
				if ((uint)num14 > 3u)
				{
					int num20 = num5 + num4;
					int num21 = num20 - num14;
					int num22 = num21 + 4;
					Copy4(dst, num21, num20);
					num23 = num22;
					num24 = (uint)num22;
				}
				else
				{
					int num25 = num5 + num4;
					int num26 = num25 - num14;
					int num27 = num26 + 2;
					int num28 = num26 + 1;
					int num29 = dst.Length;
					if ((uint)num26 >= (uint)num29)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num25 >= (uint)num29)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					dst[num25] = dst[num26];
					int num30 = dst.Length;
					if ((uint)num28 >= (uint)num30)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num25 + 1) >= (uint)num30)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					dst[num25 + 1] = dst[num28];
					int num31 = dst.Length;
					if ((uint)num27 >= (uint)num31)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num25 + 2) >= (uint)num31)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					dst[num25 + 2] = dst[num27];
					int num32 = dst.Length;
					int num33 = num26 + 3;
					num26 += 4;
					if ((uint)num33 >= (uint)num32)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num25 + 3) >= (uint)num32)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					dst[num25 + 3] = dst[num33];
					num25 += 4;
					if ((uint)num14 >= (uint)dECODER_TABLE_.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num26 -= dECODER_TABLE_[num14];
					Copy4(dst, num26, num25);
					num23 = num26;
					num24 = (uint)num26;
				}
				int num34 = num5 + num4 + 4;
				int num35 = num34 + num15;
				if (num35 > dst_len + dst_0 + -8)
				{
					if (num35 > dst_len + dst_0 + -5)
					{
						return src_0 - num3;
					}
					int num36;
					if (num34 >= dst_len + dst_0 + -8)
					{
						num36 = num34;
					}
					else
					{
						int num37 = SecureCopy(dst, num23, num34, dst_len + dst_0 + -8);
						num36 = num37 + num34;
						num24 = (uint)(num37 + num23);
						num23 = num37 + num23;
					}
					if (num36 < num5 + num4 + 4 + num15)
					{
						int num38 = num36;
						long num39 = 0L;
						while (true)
						{
							int num40 = num5 + num4 + 4 + num15;
							int num41 = dst.Length;
							if ((uint)num23 >= (uint)num41)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)num38 >= (uint)num41)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							dst[(nint)(num36 + num39)] = dst[(nint)num24];
							if (num40 == num38 + 1)
							{
								break;
							}
							num38++;
							num24 = (uint)(num23 + 1);
							num23++;
							num39++;
						}
					}
				}
				else if (num34 < num35)
				{
					int num42 = SecureCopy(dst, num23, num34, num35);
				}
				int num43 = num5 + num4 + 4 + num15;
				num = src.Length;
				if ((uint)num3 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num4 = num43;
			}
			if (num9 != dst_len + dst_0)
			{
				return src_0 - num3;
			}
			BlockCopy(src, num3, dst, num4, num5);
			return num5 - src_0 + num3;
		}

		private static int LZ4_compressCtx_safe64(int[] hash_table, byte[] src, byte[] dst, int src_0, int dst_0, int src_len, int dst_maxlen)
		{
			int num4;
			int num5;
			long num6;
			long num7;
			byte b;
			if (src_len >= 13)
			{
				int num = src_len + src_0;
				int[] dEBRUIJN_TABLE_ = DEBRUIJN_TABLE_64;
				uint num2 = Peek4(src, src_0);
				if ((uint)((int)num2 * -1640531535) >> 22 >= (uint)hash_table.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				hash_table[(uint)((int)num2 * -1640531535) >> 22] = 0;
				uint num3 = Peek4(src, src_0 + 1);
				if (src_0 + 2 > num + -12)
				{
					num4 = dst_0;
					num5 = src_0;
					num6 = (uint)dst_0;
					num7 = (uint)src_0;
					b = (byte)(src_0 & 0xFF);
				}
				else
				{
					num5 = src_0;
					num4 = dst_0;
					num6 = (uint)dst_0;
					num7 = (uint)src_0;
					b = (byte)(src_0 & 0xFF);
					int num8 = src_0 + 2;
					int num9 = src_0 + 1;
					byte b2 = (byte)((byte)(src_0 & 0xFF) + (byte)1);
					byte b3 = (byte)((byte)(src_0 & 0xFF) + (byte)2);
					ushort num10 = (ushort)((ushort)(src_0 & 0xFFFF) + (ushort)1);
					ushort num11 = (ushort)((ushort)(src_0 & 0xFFFF) + (ushort)2);
					while (true)
					{
						long num12 = 68L;
						int num13 = 68;
						byte b4 = 1;
						ushort num14 = 1;
						int num16;
						while (true)
						{
							uint num15 = Peek4(src, num8);
							if ((uint)((int)num3 * -1640531535) >> 22 >= (uint)hash_table.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num16 = hash_table[(uint)((int)num3 * -1640531535) >> 22];
							hash_table[(uint)((int)num3 * -1640531535) >> 22] = num9 - src_0;
							if (num16 + src_0 >= num9 + -65535 && Equal4(src, num16 + src_0, num9))
							{
								break;
							}
							int num17 = src_len + src_0;
							int num18 = num8 + ((int)(((ulong)num12 >> 6) & 0x3FFFFFFL) << 6 >> 6);
							if (num18 > num17 + -12)
							{
								goto IL_177d;
							}
							num3 = num15;
							num9 = num8;
							num8 = num18;
							num12 = (uint)(num13 + 1);
							b2 = b3;
							b3 += b4;
							num10 = num11;
							b4 = (byte)(((uint)(num13 + 1) >> 6) & 0xFF);
							num11 += num14;
							num14 = (ushort)(((uint)(num13 + 1) >> 6) & 0xFFFF);
							num13++;
						}
						long num19 = num16 + src_0;
						long num20 = num9;
						int num21 = num16 + src_0;
						int num22 = -32;
						int num23 = -32;
						ushort num24 = (ushort)((ushort)(num16 & 0xFFFF) + (ushort)(src_0 & 0xFFFF));
						int num25 = num4 - num5 + num9 + 2;
						while (num19 > src_0 && num20 > num5)
						{
							int num26 = src.Length;
							if ((uint)(num9 + -1) >= (uint)num26)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)(num21 + -1) >= (uint)num26)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (src[(nint)(num22 + 31L)] != src[(nint)(num23 + 31L)])
							{
								break;
							}
							num19 += -1L;
							num20 += -1L;
							num9 += -1;
							num21 += -1;
							num22 += -1;
							num23 += -1;
							b2 += (byte)byte.MaxValue;
							num10 += (ushort)ushort.MaxValue;
							num24 += (ushort)ushort.MaxValue;
							num25 += -1;
						}
						int dst_1;
						int num27;
						long num28;
						if (num9 - num5 + (num4 + 1) + ((int)((uint)(num9 - num5) >> 8 << 8) >> 8) <= dst_maxlen + dst_0 + -8)
						{
							if (num9 - num5 < 15)
							{
								dst[(nint)num6] = (byte)((byte)(((int)(num20 & 0xFL) - (int)(num7 & 0xFL)) & 0xF) << (4 & 7));
								if (num9 - num5 >= 1)
								{
									dst_1 = num4 + 1;
									num27 = num9 - num5 + (num4 + 1);
									goto IL_078f;
								}
								num27 = num4 + 1;
								num28 = (uint)num4;
							}
							else
							{
								dst[(nint)num6] = 240;
								if (num9 - num5 < 270)
								{
									dst[num4 + 1] = (byte)((byte)(b2 - b) + (byte)241);
									dst_1 = num4 + 2;
									num27 = num4 + 2 + (num9 - num5);
									goto IL_078f;
								}
								int num29 = num4 + 2;
								int num30 = num9 - num5 + -15;
								long num31 = (uint)(num4 + 2);
								byte b5 = (byte)((byte)(b2 - b) + (byte)241);
								while (true)
								{
									dst[num29 + -1] = byte.MaxValue;
									if (num30 + -255 <= 254)
									{
										break;
									}
									num30 += -255;
									num31 = (uint)(num29 + 1);
									num29++;
									b5++;
									num25++;
								}
								dst[(nint)num31] = (byte)(b5 + (byte)1);
								BlockCopy(src, num5, dst, num29 + 1, num9 - num5);
								num27 = num25 + 1;
								num28 = (uint)num4;
							}
							goto IL_0915;
						}
						return 0;
						IL_156d:
						int num32 = src_len + src_0;
						num3 = Peek4(src, num5 + 1);
						if (num5 + 2 > num32 + -12)
						{
							break;
						}
						num8 = num5 + 2;
						num9 = num5 + 1;
						b2 = (byte)(b + (byte)1);
						b3 = (byte)(b + (byte)2);
						num11 = (ushort)(num10 + (ushort)2);
						num10++;
						continue;
						IL_078f:
						int num33 = WildCopy(src, num5, dst, dst_1, num27);
						num28 = (uint)num4;
						goto IL_0915;
						IL_177d:
						num6 = (uint)num4;
						break;
						IL_0915:
						while (true)
						{
							int num34 = src_len + src_0;
							Poke2(dst, num27, (ushort)(num10 - num24));
							int num41;
							long num42;
							if (num9 + 4 < num34 + -12)
							{
								int num35 = num21 + 4;
								int num36 = num9 + 4;
								byte b6 = (byte)(b2 + (byte)4);
								ushort num37 = (ushort)((ushort)(num9 & 0xFFFF) + (ushort)4);
								ulong num38;
								while (true)
								{
									num38 = Xor8(src, num35, num36);
									if (num38 != 0L)
									{
										break;
									}
									if (num36 + 8 < src_len + src_0 + -12)
									{
										num35 += 8;
										num36 += 8;
										b6 += (byte)8;
										num37 += (ushort)8;
										continue;
									}
									num5 = num36 + 8;
									num41 = num35 + 8;
									num42 = (uint)(num35 + 8);
									num7 = (uint)(num36 + 8);
									b = (byte)(b6 + (byte)8);
									num10 = (ushort)(num37 + (ushort)8);
									goto IL_0c28;
								}
								ulong num39 = (num38 & (0L - num38)) * 151050438428048703L >> 58;
								if ((uint)num39 >= (uint)dEBRUIJN_TABLE_.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								int num40 = dEBRUIJN_TABLE_[(nuint)num39];
								num5 = num40 + num36;
								b = (byte)((byte)(num40 & 0xFF) + b6);
								num7 = (uint)(num40 + num36);
								num10 = (ushort)((ushort)(num40 & 0xFFFF) + num37);
								goto IL_0f53;
							}
							num5 = num9 + 4;
							num41 = num21 + 4;
							num42 = (uint)(num21 + 4);
							num7 = (uint)(num9 + 4);
							b = (byte)(b2 + (byte)4);
							num10 = (ushort)((ushort)(num9 & 0xFFFF) + (ushort)4);
							IL_0c28:
							if (num5 < src_len + src_0 + -8 && Equal4(src, num41, num5))
							{
								num42 = (uint)(num41 + 4);
								num41 += 4;
								num7 = (uint)(num5 + 4);
								num5 += 4;
								b += (byte)4;
								num10 += (ushort)4;
							}
							if (num5 < src_len + src_0 + -6 && Equal2(src, num41, num5))
							{
								num42 = (uint)(num41 + 2);
								num41 += 2;
								num7 = (uint)(num5 + 2);
								num5 += 2;
								b += (byte)2;
								num10 += (ushort)2;
							}
							if (num5 < src_len + src_0 + -5)
							{
								int num43 = src.Length;
								if ((uint)num41 >= (uint)num43)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								if ((uint)num5 >= (uint)num43)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								byte b7 = src[(nint)num42];
								byte b8 = src[(nint)num7];
								int num44 = ((b7 == b8) ? (num5 + 1) : num5);
								byte b9 = (byte)(((b7 == b8) ? (num5 + 1) : num5) & 0xFF);
								ulong num45 = ((b7 == b8) ? ((uint)(num5 + 1)) : ((uint)num5));
								num10 = (ushort)(((b7 == b8) ? (num5 + 1) : num5) & 0xFFFF);
								num7 = (long)num45;
								b = b9;
								num5 = num44;
							}
							IL_0f53:
							if (num27 + 2 + ((int)((uint)(num5 - (num9 + 4)) >> 8 << 8) >> 8) > dst_maxlen + dst_0 + -6)
							{
								return 0;
							}
							byte b10 = dst[(nint)num28];
							if (num5 - (num9 + 4) < 15)
							{
								dst[(nint)num28] = (byte)(b10 + (byte)(b - (byte)(b2 + (byte)4)));
								num6 = (uint)(num27 + 2);
								num4 = num27 + 2;
							}
							else
							{
								dst[(nint)num28] = (byte)(b10 + (byte)15);
								int num49;
								long num50;
								int num51;
								byte b12;
								if (num5 - (num9 + 4) >= 525)
								{
									long num46 = (uint)(num27 + 2);
									int num47 = num27 + 2;
									int num48 = num5 - num9 + 491;
									byte b11 = (byte)((byte)(b - b2) + (byte)235);
									while (true)
									{
										dst[(nint)num46] = byte.MaxValue;
										dst[num47 + 1] = byte.MaxValue;
										if (num48 + -510 <= 1019)
										{
											break;
										}
										num46 = (uint)(num47 + 2);
										num47 += 2;
										num48 += -510;
										b11 += (byte)2;
									}
									num49 = num48 + -1020;
									num50 = (uint)(num47 + 2);
									num51 = num47 + 2;
									b12 = (byte)(b11 + (byte)4);
								}
								else
								{
									num49 = num5 - (num9 + 4) + -15;
									num50 = (uint)(num27 + 2);
									num51 = num27 + 2;
									b12 = (byte)((byte)(b - (byte)(b2 + (byte)4)) + (byte)241);
								}
								if (num49 >= 255)
								{
									dst[(nint)num50] = byte.MaxValue;
									num50 = (uint)(num51 + 1);
									b12++;
									num51++;
								}
								dst[(nint)num50] = b12;
								num6 = (uint)(num51 + 1);
								num4 = num51 + 1;
							}
							if (num5 > src_len + src_0 + -12)
							{
								break;
							}
							uint num52 = Peek4(src, num5 + -2);
							if ((uint)((int)num52 * -1640531535) >> 22 >= (uint)hash_table.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							hash_table[(uint)((int)num52 * -1640531535) >> 22] = num5 + -2 - src_0;
							uint num53 = Peek4(src, num5);
							if ((uint)((int)num53 * -1640531535) >> 22 >= (uint)hash_table.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int num54 = hash_table[(uint)((int)num53 * -1640531535) >> 22];
							hash_table[(uint)((int)num53 * -1640531535) >> 22] = num5 - src_0;
							if (num54 + src_0 <= num5 + -65536 || !Equal4(src, num54 + src_0, num5))
							{
								goto IL_156d;
							}
							dst[(nint)num6] = 0;
							num27 = num4 + 1;
							num24 = (ushort)((ushort)(num54 & 0xFFFF) + (ushort)(src_0 & 0xFFFF));
							num9 = num5;
							num28 = (uint)num4;
							b2 = b;
							num21 = num54 + src_0;
							continue;
						}
						break;
					}
				}
			}
			else
			{
				num4 = dst_0;
				num5 = src_0;
				num6 = (uint)dst_0;
				num7 = (uint)src_0;
				b = (byte)(src_0 & 0xFF);
			}
			int num55 = src_len + src_0 - num5;
			int num56 = num55 + 240;
			uint num57 = (uint)((int)((ulong)(num56 * -2139062143L) >> 32) + (src_len + src_0 - num5 + 240));
			if (num4 + 1 + num55 + (((int)(num57 >> 7 << 7) >> 7) + (int)(num57 >> 31)) > dst_maxlen + dst_0)
			{
				return 0;
			}
			int num58 = dst.Length;
			long num59;
			byte b13;
			int num60;
			if (num55 < 15)
			{
				if ((uint)num4 >= (uint)num58)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num59 = num4;
				b13 = (byte)((byte)(((((src_len & 0xF) + (src_0 & 0xF)) & 0xF) - (int)(num7 & 0xFL)) & 0xF) << (4 & 7));
				num60 = num4 + 1;
			}
			else
			{
				dst[(nint)num6] = 240;
				int num61 = dst.Length;
				bool flag5;
				if (num55 >= 270)
				{
					bool flag = (uint)(num4 + 1) < (uint)num61;
					long num62 = num4 + 1;
					int num63 = num4 + 2;
					byte b14 = (byte)((byte)((byte)((byte)(src_len & 0xFF) + (byte)(src_0 & 0xFF)) - b) + (byte)240);
					int num64 = num63;
					int num65 = num56;
					long num66 = num62;
					bool flag2 = flag;
					int num67;
					while (true)
					{
						if (!flag2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[(nint)num66] = byte.MaxValue;
						num67 = dst.Length;
						if (num65 + -255 <= 509)
						{
							break;
						}
						bool flag3 = (uint)num64 < (uint)num67;
						long num68 = num64;
						int num69 = num65 + -255;
						int num70 = num64 + 1;
						b14++;
						num64 = num70;
						num65 = num69;
						num66 = num68;
						flag2 = flag3;
					}
					bool flag4 = (uint)num64 < (uint)num67;
					long num71 = num64;
					byte b15 = (byte)(b14 + (byte)2);
					num60 = num64 + 1;
					b13 = b15;
					num59 = num71;
					flag5 = flag4;
				}
				else
				{
					bool flag6 = (uint)(num4 + 1) < (uint)num61;
					long num72 = num4 + 1;
					byte b16 = (byte)((byte)((byte)((byte)(src_len & 0xFF) + (byte)(src_0 & 0xFF)) - b) + (byte)241);
					num60 = num4 + 2;
					b13 = b16;
					num59 = num72;
					flag5 = flag6;
				}
				if (!flag5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
			}
			int num73 = src_len + src_0 - num5;
			dst[(nint)num59] = b13;
			BlockCopy(src, num5, dst, num60, num73);
			return num73 - dst_0 + num60;
		}

		private static int LZ4_compress64kCtx_safe64(ushort[] hash_table, byte[] src, byte[] dst, int src_0, int dst_0, int src_len, int dst_maxlen)
		{
			int num;
			int num2;
			long num3;
			long num4;
			byte b;
			if (src_len < 13)
			{
				num = dst_0;
				num2 = src_0;
				num3 = (uint)dst_0;
				num4 = (uint)src_0;
				b = (byte)(src_0 & 0xFF);
			}
			else
			{
				int[] dEBRUIJN_TABLE_ = DEBRUIJN_TABLE_64;
				uint num5 = Peek4(src, src_0 + 1);
				num2 = src_0;
				num = dst_0;
				num3 = (uint)dst_0;
				num4 = (uint)src_0;
				b = (byte)(src_0 & 0xFF);
				int num6 = src_0 + 1;
				ushort num7 = (ushort)((ushort)(src_0 & 0xFFFF) + (ushort)1);
				byte b2 = (byte)((byte)(src_0 & 0xFF) + (byte)1);
				while (true)
				{
					long num8 = 67L;
					int num9 = 67;
					ushort num10 = 1;
					byte b3 = 1;
					ushort num14;
					while (true)
					{
						int num11 = src_len + src_0;
						int num12 = num6 + ((int)(((ulong)num8 >> 6) & 0x3FFFFFFL) << 6 >> 6);
						if (num12 > num11 + -12)
						{
							break;
						}
						uint num13 = Peek4(src, num12);
						if ((uint)((int)num5 * -1640531535) >> 21 >= (uint)hash_table.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num14 = hash_table[(uint)((int)num5 * -1640531535) >> 21];
						hash_table[(uint)((int)num5 * -1640531535) >> 21] = (ushort)(num7 - (ushort)(src_0 & 0xFFFF));
						if (Equal4(src, num14 + src_0, num6))
						{
							goto IL_0355;
						}
						num6 = num12;
						num8 = (uint)(num9 + 1);
						num5 = num13;
						num7 += num10;
						num10 = (ushort)(((uint)(num9 + 1) >> 6) & 0xFFFF);
						b2 += b3;
						b3 = (byte)(((uint)(num9 + 1) >> 6) & 0xFF);
						num9++;
					}
					break;
					IL_1528:
					num5 = Peek4(src, num2 + 1);
					num3 = (uint)num;
					num6 = num2 + 1;
					num7++;
					b2 = (byte)(b + (byte)1);
					continue;
					IL_0355:
					long num15 = num14 + src_0;
					long num16 = num6;
					int num17 = num14 + src_0;
					int num18 = -32;
					int num19 = -32;
					ushort num20 = (ushort)(num14 + (ushort)(src_0 & 0xFFFF));
					int num21 = num - num2 + num6 + 2;
					while (num15 > src_0 && num16 > num2)
					{
						int num22 = src.Length;
						if ((uint)(num6 + -1) >= (uint)num22)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num17 + -1) >= (uint)num22)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (src[(nint)(num18 + 31L)] != src[(nint)(num19 + 31L)])
						{
							break;
						}
						num15 += -1L;
						num16 += -1L;
						num6 += -1;
						num17 += -1;
						num18 += -1;
						num19 += -1;
						b2 += (byte)byte.MaxValue;
						num7 += (ushort)ushort.MaxValue;
						num20 += (ushort)ushort.MaxValue;
						num21 += -1;
					}
					int num23;
					if (num6 - num2 + (num + 1) + ((int)((uint)(num6 - num2) >> 8 << 8) >> 8) <= dst_maxlen + dst_0 + -8)
					{
						int dst_1;
						int num27;
						if (num6 - num2 < 15)
						{
							dst[(nint)num3] = (byte)((byte)(((int)(num16 & 0xFL) - (int)(num4 & 0xFL)) & 0xF) << (4 & 7));
							if (num6 - num2 >= 1)
							{
								dst_1 = num + 1;
								num23 = num6 - num2 + (num + 1);
								num27 = WildCopy(src, num2, dst, dst_1, num23);
								goto IL_0900;
							}
							num23 = num + 1;
						}
						else
						{
							dst[(nint)num3] = 240;
							if (num6 - num2 < 270)
							{
								dst[num + 1] = (byte)((byte)(b2 - b) + (byte)241);
								dst_1 = num + 2;
								num23 = num + 2 + (num6 - num2);
								num27 = WildCopy(src, num2, dst, dst_1, num23);
								goto IL_0900;
							}
							int num24 = num + 2;
							int num25 = num6 - num2 + -15;
							long num26 = (uint)(num + 2);
							byte b4 = (byte)((byte)(b2 - b) + (byte)241);
							while (true)
							{
								dst[num24 + -1] = byte.MaxValue;
								if (num25 + -255 <= 254)
								{
									break;
								}
								num25 += -255;
								num26 = (uint)(num24 + 1);
								num24++;
								b4++;
								num21++;
							}
							dst[(nint)num26] = (byte)(b4 + (byte)1);
							BlockCopy(src, num2, dst, num24 + 1, num6 - num2);
							num23 = num21 + 1;
						}
					}
					else
					{
						return 0;
					}
					IL_0900:
					while (true)
					{
						int num28 = src_len + src_0;
						Poke2(dst, num23, (ushort)(num7 - num20));
						int num35;
						long num36;
						if (num6 + 4 < num28 + -12)
						{
							int num29 = num17 + 4;
							int num30 = num6 + 4;
							byte b5 = (byte)(b2 + (byte)4);
							ushort num31 = (ushort)(num7 + (ushort)4);
							ulong num32;
							while (true)
							{
								num32 = Xor8(src, num29, num30);
								if (num32 != 0L)
								{
									break;
								}
								if (num30 + 8 < src_len + src_0 + -12)
								{
									num29 += 8;
									num30 += 8;
									b5 += (byte)8;
									num31 += (ushort)8;
									continue;
								}
								num2 = num30 + 8;
								num35 = num29 + 8;
								num36 = (uint)(num29 + 8);
								num4 = (uint)(num30 + 8);
								b = (byte)(b5 + (byte)8);
								num7 = (ushort)(num31 + (ushort)8);
								goto IL_0bfd;
							}
							ulong num33 = (num32 & (0L - num32)) * 151050438428048703L >> 58;
							if ((uint)num33 >= (uint)dEBRUIJN_TABLE_.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							int num34 = dEBRUIJN_TABLE_[(nuint)num33];
							num2 = num34 + num30;
							b = (byte)((byte)(num34 & 0xFF) + b5);
							num7 = (ushort)((ushort)(num34 & 0xFFFF) + num31);
							num4 = (uint)(num34 + num30);
							goto IL_0f2e;
						}
						num2 = num6 + 4;
						num35 = num17 + 4;
						num36 = (uint)(num17 + 4);
						num4 = (uint)(num6 + 4);
						b = (byte)(b2 + (byte)4);
						num7 += (ushort)4;
						IL_0bfd:
						if (num2 < src_len + src_0 + -8 && Equal4(src, num35, num2))
						{
							num36 = (uint)(num35 + 4);
							num35 += 4;
							num4 = (uint)(num2 + 4);
							num2 += 4;
							b += (byte)4;
							num7 += (ushort)4;
						}
						if (num2 < src_len + src_0 + -6 && Equal2(src, num35, num2))
						{
							num36 = (uint)(num35 + 2);
							num35 += 2;
							num4 = (uint)(num2 + 2);
							num2 += 2;
							b += (byte)2;
							num7 += (ushort)2;
						}
						if (num2 < src_len + src_0 + -5)
						{
							int num37 = src.Length;
							if ((uint)num35 >= (uint)num37)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)num2 >= (uint)num37)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							byte b6 = src[(nint)num36];
							byte b7 = src[(nint)num4];
							int num38 = ((b6 == b7) ? (num2 + 1) : num2);
							byte b8 = (byte)(((b6 == b7) ? (num2 + 1) : num2) & 0xFF);
							ushort num39 = (ushort)(((b6 == b7) ? (num2 + 1) : num2) & 0xFFFF);
							num4 = ((b6 == b7) ? ((uint)(num2 + 1)) : ((uint)num2));
							num7 = num39;
							b = b8;
							num2 = num38;
						}
						IL_0f2e:
						if (num23 + 2 + ((int)((uint)(num2 - (num6 + 4)) >> 8 << 8) >> 8) > dst_maxlen + dst_0 + -6)
						{
							return 0;
						}
						byte b9 = dst[(nint)num3];
						long num40;
						if (num2 - (num6 + 4) < 15)
						{
							dst[(nint)num3] = (byte)(b9 + (byte)(b - (byte)(b2 + (byte)4)));
							num40 = (uint)(num23 + 2);
							num = num23 + 2;
						}
						else
						{
							dst[(nint)num3] = (byte)(b9 + (byte)15);
							int num44;
							long num45;
							int num46;
							byte b11;
							if (num2 - (num6 + 4) >= 525)
							{
								long num41 = (uint)(num23 + 2);
								int num42 = num23 + 2;
								int num43 = num2 - num6 + 491;
								byte b10 = (byte)((byte)(b - b2) + (byte)235);
								while (true)
								{
									dst[(nint)num41] = byte.MaxValue;
									dst[num42 + 1] = byte.MaxValue;
									if (num43 + -510 <= 1019)
									{
										break;
									}
									num41 = (uint)(num42 + 2);
									num42 += 2;
									num43 += -510;
									b10 += (byte)2;
								}
								num44 = num43 + -1020;
								num45 = (uint)(num42 + 2);
								num46 = num42 + 2;
								b11 = (byte)(b10 + (byte)4);
							}
							else
							{
								num44 = num2 - (num6 + 4) + -15;
								num45 = (uint)(num23 + 2);
								num46 = num23 + 2;
								b11 = (byte)((byte)(b - (byte)(b2 + (byte)4)) + (byte)241);
							}
							if (num44 >= 255)
							{
								dst[(nint)num45] = byte.MaxValue;
								num45 = (uint)(num46 + 1);
								b11++;
								num46++;
							}
							dst[(nint)num45] = b11;
							num40 = (uint)(num46 + 1);
							num = num46 + 1;
						}
						if (num2 > src_len + src_0 + -12)
						{
							break;
						}
						uint num47 = Peek4(src, num2 + -2);
						if ((uint)((int)num47 * -1640531535) >> 21 >= (uint)hash_table.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						hash_table[(uint)((int)num47 * -1640531535) >> 21] = (ushort)((ushort)(num7 + (ushort)65534) - (ushort)(src_0 & 0xFFFF));
						uint num48 = Peek4(src, num2);
						if ((uint)((int)num48 * -1640531535) >> 21 >= (uint)hash_table.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						ushort num49 = hash_table[(uint)((int)num48 * -1640531535) >> 21];
						hash_table[(uint)((int)num48 * -1640531535) >> 21] = (ushort)(num7 - (ushort)(src_0 & 0xFFFF));
						if (!Equal4(src, num49 + src_0, num2))
						{
							goto IL_1528;
						}
						dst[(nint)num40] = 0;
						num23 = num + 1;
						num20 = (ushort)(num49 + (ushort)(src_0 & 0xFFFF));
						num6 = num2;
						num3 = (uint)num;
						b2 = b;
						num17 = num49 + src_0;
						continue;
					}
					num3 = (uint)num;
					break;
				}
			}
			int num50 = src_len + src_0 - num2;
			int num51 = num50 + 240;
			uint num52 = (uint)((int)((ulong)(num51 * -2139062143L) >> 32) + (src_len + src_0 - num2 + 240));
			if (num + 1 + num50 + (((int)(num52 >> 7 << 7) >> 7) + (int)(num52 >> 31)) > dst_maxlen + dst_0)
			{
				return 0;
			}
			int num53 = dst.Length;
			long num54;
			byte b12;
			int num55;
			if (num50 < 15)
			{
				if ((uint)num >= (uint)num53)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num54 = num;
				b12 = (byte)((byte)(((((src_len & 0xF) + (src_0 & 0xF)) & 0xF) - (int)(num4 & 0xFL)) & 0xF) << (4 & 7));
				num55 = num + 1;
			}
			else
			{
				dst[(nint)num3] = 240;
				int num56 = dst.Length;
				bool flag5;
				if (num50 + -15 >= 255)
				{
					bool flag = (uint)(num + 1) < (uint)num56;
					long num57 = num + 1;
					int num58 = num + 2;
					byte b13 = (byte)((byte)((byte)((byte)(src_len & 0xFF) + (byte)(src_0 & 0xFF)) - b) + (byte)240);
					int num59 = num58;
					int num60 = num51;
					long num61 = num57;
					bool flag2 = flag;
					int num62;
					while (true)
					{
						if (!flag2)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						dst[(nint)num61] = byte.MaxValue;
						num62 = dst.Length;
						if (num60 + -255 <= 509)
						{
							break;
						}
						bool flag3 = (uint)num59 < (uint)num62;
						long num63 = num59;
						int num64 = num60 + -255;
						int num65 = num59 + 1;
						b13++;
						num59 = num65;
						num60 = num64;
						num61 = num63;
						flag2 = flag3;
					}
					bool flag4 = (uint)num59 < (uint)num62;
					long num66 = num59;
					byte b14 = (byte)(b13 + (byte)2);
					num55 = num59 + 1;
					b12 = b14;
					num54 = num66;
					flag5 = flag4;
				}
				else
				{
					bool flag6 = (uint)(num + 1) < (uint)num56;
					long num67 = num + 1;
					byte b15 = (byte)((byte)((byte)((byte)(src_len & 0xFF) + (byte)(src_0 & 0xFF)) - b) + (byte)241);
					num55 = num + 2;
					b12 = b15;
					num54 = num67;
					flag5 = flag6;
				}
				if (!flag5)
				{
					throw new global::System.IndexOutOfRangeException();
				}
			}
			int num68 = src_len + src_0 - num2;
			dst[(nint)num54] = b12;
			BlockCopy(src, num2, dst, num55, num68);
			return num68 - dst_0 + num55;
		}

		private static int LZ4_uncompress_safe64(byte[] src, byte[] dst, int src_0, int dst_0, int dst_len)
		{
			int num = src.Length;
			if ((uint)src_0 >= (uint)num)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int[] dECODER_TABLE_ = DECODER_TABLE_32;
			int[] dECODER_TABLE_2 = DECODER_TABLE_64;
			long num2 = (uint)src_0;
			int num3 = src_0;
			int num4 = dst_0;
			int num5;
			int num9;
			while (true)
			{
				byte b = src[(nint)num2];
				if ((byte)((uint)b >> (4 & 7)) != 15)
				{
					num5 = (byte)((uint)b >> (4 & 7));
					num3++;
				}
				else
				{
					if ((uint)(num3 + 1) >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num6 = (uint)(num3 + 1);
					int num7 = num3 + 1;
					int num8 = -15;
					byte b2;
					while (true)
					{
						b2 = src[(nint)num6];
						if (b2 != byte.MaxValue)
						{
							break;
						}
						if (num == num7 + 1)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num6 = (uint)(num7 + 1);
						num7++;
						num8 += -255;
					}
					num5 = b2 - num8;
					num3 = num7 + 1;
				}
				num9 = num5 + num4;
				if (num9 > dst_len + dst_0 + -8)
				{
					break;
				}
				int num10;
				if (num4 >= num9)
				{
					num10 = num4;
				}
				else
				{
					int num11 = WildCopy(src, num3, dst, num4, num9);
					num10 = num11 + num4;
					num3 = num11 + num3;
				}
				int num12 = num5 + num4;
				int num13 = num12 - num10 + num3;
				ushort num14 = Peek2(src, num13);
				num13 += 2;
				if (num12 - num14 < dst_0)
				{
					return src_0 - num13;
				}
				int num15;
				if ((byte)(b & (byte)0xF) != 15)
				{
					num15 = (byte)(b & (byte)0xF);
					num3 = num13;
					num2 = (uint)num13;
				}
				else
				{
					int num16 = src.Length;
					if ((uint)num13 >= (uint)num16)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					long num17 = (uint)num13;
					int num18 = num13;
					int num19 = 15;
					byte b3;
					while (true)
					{
						b3 = src[(nint)num17];
						if (b3 != byte.MaxValue)
						{
							break;
						}
						if ((uint)(num18 + 1) >= (uint)num16)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num17 = (uint)(num18 + 1);
						num18++;
						num19 += 255;
					}
					num15 = b3 + num19;
					num3 = num18 + 1;
					num2 = (uint)(num18 + 1);
				}
				int num23;
				long num24;
				if ((uint)num14 > 7u)
				{
					int num20 = num5 + num4;
					int num21 = num20 - num14;
					int num22 = num21 + 8;
					Copy8(dst, num21, num20);
					num23 = num22;
					num24 = (uint)num22;
				}
				else
				{
					int num25 = num5 + num4;
					int num26 = num25 - num14;
					int num27 = num26 + 2;
					int num28 = num26 + 1;
					if ((uint)num14 >= (uint)dECODER_TABLE_2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num29 = dst.Length;
					if ((uint)num26 >= (uint)num29)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)num25 >= (uint)num29)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b4 = dst[num26];
					int num30 = dECODER_TABLE_2[num14];
					dst[num25] = b4;
					int num31 = dst.Length;
					if ((uint)num28 >= (uint)num31)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num25 + 1) >= (uint)num31)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					dst[num25 + 1] = dst[num28];
					int num32 = dst.Length;
					if ((uint)num27 >= (uint)num32)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num25 + 2) >= (uint)num32)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					dst[num25 + 2] = dst[num27];
					int num33 = dst.Length;
					int num34 = num26 + 3;
					if ((uint)num34 >= (uint)num33)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num25 + 3) >= (uint)num33)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					dst[num25 + 3] = dst[num34];
					num25 += 4;
					if ((uint)num14 >= (uint)dECODER_TABLE_.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num35 = num26 + 4 - dECODER_TABLE_[num14];
					Copy4(dst, num35, num25);
					num35 -= num30;
					num23 = num35;
					num24 = (uint)num35;
				}
				int num36 = num5 + num4;
				int num37 = num36 + 4 + num15;
				if (num37 > dst_len + dst_0 + -12)
				{
					if (num37 > dst_len + dst_0 + -5)
					{
						return src_0 - num3;
					}
					int num38;
					if (num36 + 8 >= dst_len + dst_0 + -8)
					{
						num38 = num36 + 8;
					}
					else
					{
						int num39 = SecureCopy(dst, num23, num36 + 8, dst_len + dst_0 + -8);
						num38 = num39 + (num36 + 8);
						num24 = (uint)(num39 + num23);
						num23 = num39 + num23;
					}
					if (num38 < num5 + num4 + 4 + num15)
					{
						int num40 = -32;
						long num41 = num38;
						while (true)
						{
							int num42 = num5 + num4 + 4 + num15;
							int num43 = dst.Length;
							if ((uint)num23 >= (uint)num43)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if ((uint)num38 >= (uint)num43)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							dst[(nint)(num40 + 32L)] = dst[(nint)num24];
							if (num41 + 1L >= num42)
							{
								break;
							}
							num38++;
							num24 = (uint)(num23 + 1);
							num23++;
							num40++;
							num41++;
						}
					}
				}
				else if (num36 + 8 < num37)
				{
					int num44 = SecureCopy(dst, num23, num36 + 8, num37);
				}
				int num45 = num5 + num4 + 4 + num15;
				num = src.Length;
				if ((uint)num3 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num4 = num45;
			}
			if (num9 != dst_len + dst_0)
			{
				return src_0 - num3;
			}
			BlockCopy(src, num3, dst, num4, num5);
			return num5 - src_0 + num3;
		}
	}
}
