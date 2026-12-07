using System;
using System.IO;
using CP;

namespace Sekai
{
	public class AssetBundleStream : global::System.IO.Stream
	{
		[global::System.ThreadStaticAttribute]
		private static byte[] _sharedByteBuffer;

		private global::System.IO.FileStream _fileStream;

		private bool _isInverted;

		public override bool CanRead => _fileStream.CanRead;

		public override bool CanSeek => _fileStream.CanSeek;

		public override bool CanWrite => _fileStream.CanWrite;

		public override long Length => _fileStream.Length + -4L;

		public override long Position
		{
			get
			{
				return _fileStream.Position + -4L;
			}
			set
			{
				_fileStream.Position = value + 4L;
			}
		}

		public AssetBundleStream(global::System.IO.FileStream fileStream)
		{
			_fileStream = fileStream;
			_isInverted = true;
		}

		public override void Flush()
		{
			_fileStream.Flush();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_fileStream.Dispose();
			}
			base.Dispose(disposing: false);
		}

		public override int ReadByte()
		{
			byte[] array = _sharedByteBuffer;
			if (array == null)
			{
				array = new byte[1];
			}
			_sharedByteBuffer = array;
			if (Read(_sharedByteBuffer, 0, 1) != 0)
			{
				return _sharedByteBuffer[0];
			}
			return -1;
		}

		public unsafe override int Read(byte[] buffer, int offset, int count)
		{
			//The blocks IL_01d4, IL_020d, IL_022e, IL_0242, IL_0290, IL_02ca, IL_02eb, IL_02ff, IL_034d, IL_036e, IL_0373, IL_03ae, IL_03cf, IL_03e3, IL_0435, IL_0456, IL_045b, IL_0496, IL_04b7, IL_04cb, IL_0535, IL_0547, IL_0553, IL_059f, IL_0602, IL_0623, IL_0637, IL_0682, IL_069d, IL_06d7, IL_06f8, IL_070c, IL_075a, IL_077b, IL_0780, IL_07bb, IL_07dc, IL_07f0, IL_0842, IL_0863, IL_0868, IL_08a3, IL_08c4, IL_08d8, IL_0c48, IL_0c6c, IL_0c77, IL_0c96 are reachable both inside and outside the pinned region starting at IL_0563. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			long position = Position;
			int num = _fileStream.Read(buffer, offset, count);
			int result2;
			if (position > 127L)
			{
				result2 = num;
				return result2;
			}
			if (!_isInverted)
			{
				return num;
			}
			long num2;
			ulong num3;
			uint num4;
			uint num5;
			uint num6;
			uint num7;
			uint num8;
			uint num28;
			uint num29;
			uint num30;
			int num31;
			int num32;
			uint num33;
			uint num34;
			uint num35;
			uint num36;
			uint num37;
			int num38;
			uint num39;
			uint num40;
			uint num41;
			uint num42;
			uint num9;
			uint num10;
			uint num11;
			int num12;
			int num13;
			uint num14;
			uint num15;
			uint num16;
			uint num17;
			uint num18;
			int num19;
			uint num20;
			uint num21;
			uint num22;
			uint num23;
			int num24;
			int num25;
			if ((uint)(position & 0xFFFFFFFFL) != (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7)) >> 3 << 3)
			{
				if ((int)(position & 0xFFFFFFFFL) - (int)((uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7)) >> 3 << 3) <= 4)
				{
					num2 = 0L;
					while (true)
					{
						num3 = (ulong)position;
						num4 = (uint)(position & 0xFFFFFFFFL);
						num5 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
						if ((long)num3 + (long)(int)(num4 - (num5 >> 3 << 3)) + num2 > 128L)
						{
							break;
						}
						if (buffer != null)
						{
							goto IL_0553;
						}
						byte* ptr = null;
						ptr[num2] = (byte)(~ptr[num2]);
						num6 = 5u;
						num7 = (uint)(position & 0xFFFFFFFFL);
						num8 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
						if (num6 - (num7 - (num8 >> 3 << 3)) == num2 + 1L)
						{
							num28 = 8u;
							num29 = (uint)(position & 0xFFFFFFFFL);
							num30 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							num31 = (int)(num28 - (num29 - (num30 >> 3 << 3)));
							num32 = ((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL)));
							num33 = (uint)num32;
							num34 = 8u;
							num35 = (uint)(position & 0xFFFFFFFFL);
							num36 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							num37 = num33 - (num34 - (num35 - (num36 >> 3 << 3)));
							num38 = ((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL)));
							num39 = (uint)num38;
							num40 = 8u;
							num41 = (uint)(position & 0xFFFFFFFFL);
							num42 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							num24 = (int)num37 & ((int)(num39 - (num40 - (num41 - (num42 >> 3 << 3))) >> 31 << 31) >> 31);
							num25 = num31;
							goto IL_0c48;
						}
						num2++;
					}
					num9 = 8u;
					num10 = (uint)(position & 0xFFFFFFFFL);
					num11 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
					num12 = (int)(num9 - (num10 - (num11 >> 3 << 3)));
					num13 = ((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL)));
					num14 = (uint)num13;
					num15 = 8u;
					num16 = (uint)(position & 0xFFFFFFFFL);
					num17 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
					num18 = num14 - (num15 - (num16 - (num17 >> 3 << 3)));
					num19 = ((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL)));
					num20 = (uint)num19;
					num21 = 8u;
					num22 = (uint)(position & 0xFFFFFFFFL);
					num23 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
					num24 = (int)num18 & ((int)(num20 - (num21 - (num22 - (num23 >> 3 << 3))) >> 31 << 31) >> 31);
					num25 = num12;
				}
				else
				{
					int num26 = 8 - ((int)(position & 0xFFFFFFFFL) - (int)((uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7)) >> 3 << 3));
					num24 = (((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL))) - (8 - ((int)(position & 0xFFFFFFFFL) - (int)((uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7)) >> 3 << 3)))) & ((int)((uint)(((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL))) - (8 - ((int)(position & 0xFFFFFFFFL) - (int)((uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7)) >> 3 << 3)))) >> 31 << 31) >> 31);
					num25 = num26;
				}
			}
			else
			{
				num24 = ((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL)));
				num25 = 0;
			}
			IL_0c48:
			int result;
			if (num25 + 8 > num24)
			{
				result = num;
				return result;
			}
			byte[] bytes = buffer;
			global::CP.SystemUtility.InvertedBytesAB(ref bytes, num24, num25);
			result2 = num;
			return result2;
			IL_0553:
			int num27 = buffer.Length;
			byte[] array = buffer;
			while (true)
			{
				fixed (byte* ptr2 = array)
				{
					byte* ptr = ptr2;
					while (true)
					{
						ptr[num2] = (byte)(~ptr[num2]);
						num6 = 5u;
						num7 = (uint)(position & 0xFFFFFFFFL);
						num8 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
						if (num6 - (num7 - (num8 >> 3 << 3)) != num2 + 1L)
						{
							num2++;
							num3 = (ulong)position;
							num4 = (uint)(position & 0xFFFFFFFFL);
							num5 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							if ((long)num3 + (long)(int)(num4 - (num5 >> 3 << 3)) + num2 <= 128L)
							{
								if (buffer == null)
								{
									ptr = null;
									continue;
								}
								num27 = buffer.Length;
								array = buffer;
								break;
							}
							num9 = 8u;
							num10 = (uint)(position & 0xFFFFFFFFL);
							num11 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							num12 = (int)(num9 - (num10 - (num11 >> 3 << 3)));
							num13 = ((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL)));
							num14 = (uint)num13;
							num15 = 8u;
							num16 = (uint)(position & 0xFFFFFFFFL);
							num17 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							num18 = num14 - (num15 - (num16 - (num17 >> 3 << 3)));
							num19 = ((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL)));
							num20 = (uint)num19;
							num21 = 8u;
							num22 = (uint)(position & 0xFFFFFFFFL);
							num23 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							num24 = (int)num18 & ((int)(num20 - (num21 - (num22 - (num23 >> 3 << 3))) >> 31 << 31) >> 31);
							num25 = num12;
						}
						else
						{
							num28 = 8u;
							num29 = (uint)(position & 0xFFFFFFFFL);
							num30 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							num31 = (int)(num28 - (num29 - (num30 >> 3 << 3)));
							num32 = ((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL)));
							num33 = (uint)num32;
							num34 = 8u;
							num35 = (uint)(position & 0xFFFFFFFFL);
							num36 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							num37 = num33 - (num34 - (num35 - (num36 >> 3 << 3)));
							num38 = ((128 - (int)(position & 0xFFFFFFFFL) >= count) ? count : (128 - (int)(position & 0xFFFFFFFFL)));
							num39 = (uint)num38;
							num40 = 8u;
							num41 = (uint)(position & 0xFFFFFFFFL);
							num42 = (uint)(((int)(position & 0xFFFFFFFFL) >= 0) ? (position & 0xFFFFFFFFL) : ((int)(position & 0xFFFFFFFFL) + 7));
							num24 = (int)num37 & ((int)(num39 - (num40 - (num41 - (num42 >> 3 << 3))) >> 31 << 31) >> 31);
							num25 = num31;
						}
						if (num25 + 8 > num24)
						{
							result = num;
							goto IL_0c76;
						}
						bytes = buffer;
						global::CP.SystemUtility.InvertedBytesAB(ref bytes, num24, num25);
						result2 = num;
						goto end_IL_0563;
					}
				}
				continue;
				end_IL_0563:
				break;
			}
			return result2;
			IL_0c76:
			return result;
		}

		public override long Seek(long offset, global::System.IO.SeekOrigin origin)
		{
			global::System.IO.FileStream fileStream = _fileStream;
			if (origin != global::System.IO.SeekOrigin.Begin)
			{
				return fileStream.Seek(offset, origin);
			}
			long num = fileStream.Seek(offset + 4L, origin);
			return (num <= 3L) ? num : (num + -4L);
		}

		public override void SetLength(long value)
		{
			_fileStream.SetLength(value);
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			_fileStream.Write(buffer, offset, count);
		}
	}
}
