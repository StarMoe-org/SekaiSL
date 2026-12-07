namespace Ionic.Zlib
{
	internal sealed class InflateManager
	{
		private enum InflateManagerMode
		{
			METHOD,
			FLAG,
			DICT4,
			DICT3,
			DICT2,
			DICT1,
			DICT0,
			BLOCKS,
			CHECK4,
			CHECK3,
			CHECK2,
			CHECK1,
			DONE,
			BAD
		}

		private const int PRESET_DICT = 32;

		private const int Z_DEFLATED = 8;

		private InflateManagerMode mode;

		internal ZlibCodec _codec;

		internal int method;

		internal uint computedCheck;

		internal uint expectedCheck;

		internal int marker;

		internal bool _handleRfc1950HeaderBytes = true;

		internal int wbits;

		internal InflateBlocks blocks;

		private static readonly byte[] mark;

		internal bool HandleRfc1950HeaderBytes => _handleRfc1950HeaderBytes;

		public InflateManager()
		{
		}

		public InflateManager(bool expectRfc1950HeaderBytes)
		{
			_handleRfc1950HeaderBytes = expectRfc1950HeaderBytes;
		}

		internal int Reset()
		{
			ZlibCodec codec = _codec;
			codec.Message = null;
			codec.TotalBytesIn = 0L;
			codec.TotalBytesOut = 0L;
			bool handleRfc1950HeaderBytes = _handleRfc1950HeaderBytes;
			InflateBlocks inflateBlocks = blocks;
			mode = ((!handleRfc1950HeaderBytes) ? InflateManagerMode.BLOCKS : InflateManagerMode.METHOD);
			uint num = inflateBlocks.Reset();
			return 0;
		}

		internal int End()
		{
			blocks?.Free();
			blocks = null;
			return 0;
		}

		internal int Initialize(ZlibCodec codec, int w)
		{
			_codec = codec;
			_codec.Message = null;
			blocks = null;
			if ((uint)w >> 3 << 3 == 8)
			{
				bool handleRfc1950HeaderBytes = _handleRfc1950HeaderBytes;
				wbits = w;
				blocks = new InflateBlocks(codec, handleRfc1950HeaderBytes ? this : null, 1 << w);
				int num = Reset();
				return 0;
			}
			int num2 = End();
			throw new ZlibException("Bad window size.");
		}

		internal int Inflate(FlushType flush)
		{
			string s;
			if (_codec.InputBuffer != null)
			{
				int num = -5;
				while (true)
				{
					InflateManagerMode inflateManagerMode = mode;
					if ((uint)inflateManagerMode > 13u)
					{
						break;
					}
					ZlibCodec codec2;
					string message;
					uint num8;
					long num9;
					uint num6;
					short num7;
					byte b3;
					switch (inflateManagerMode)
					{
					case InflateManagerMode.DONE:
						num = 1;
						break;
					case InflateManagerMode.BAD:
						throw new ZlibException($"Bad state ({_codec.Message})");
					case InflateManagerMode.CHECK1:
					{
						codec2 = _codec;
						int availableBytesIn2 = codec2.AvailableBytesIn;
						if (availableBytesIn2 == 0)
						{
							break;
						}
						long totalBytesIn2 = codec2.TotalBytesIn;
						codec2.AvailableBytesIn = availableBytesIn2 + -1;
						int nextIn2 = codec2.NextIn;
						codec2.TotalBytesIn = totalBytesIn2 + 1L;
						byte[] inputBuffer2 = codec2.InputBuffer;
						uint num2 = expectedCheck;
						codec2.NextIn = nextIn2 + 1;
						byte b2 = inputBuffer2[nextIn2];
						uint num3 = computedCheck;
						expectedCheck = num2 + b2;
						if (num3 != num2 + b2)
						{
							mode = InflateManagerMode.BAD;
							message = "incorrect data check";
							goto IL_0b4f;
						}
						mode = InflateManagerMode.DONE;
						num = 1;
						break;
					}
					case InflateManagerMode.CHECK2:
					{
						ZlibCodec codec7 = _codec;
						int availableBytesIn7 = codec7.AvailableBytesIn;
						if (availableBytesIn7 == 0)
						{
							break;
						}
						long totalBytesIn7 = codec7.TotalBytesIn;
						int nextIn7 = codec7.NextIn;
						codec7.AvailableBytesIn = availableBytesIn7 + -1;
						codec7.TotalBytesIn = totalBytesIn7 + 1L;
						byte[] inputBuffer7 = codec7.InputBuffer;
						num8 = expectedCheck;
						codec7.NextIn = nextIn7 + 1;
						byte b7 = inputBuffer7[nextIn7];
						mode = InflateManagerMode.CHECK1;
						num9 = b7;
						goto IL_07f1;
					}
					case InflateManagerMode.CHECK3:
					{
						ZlibCodec codec6 = _codec;
						int availableBytesIn6 = codec6.AvailableBytesIn;
						if (availableBytesIn6 == 0)
						{
							break;
						}
						long totalBytesIn6 = codec6.TotalBytesIn;
						int nextIn6 = codec6.NextIn;
						codec6.AvailableBytesIn = availableBytesIn6 + -1;
						codec6.TotalBytesIn = totalBytesIn6 + 1L;
						byte[] inputBuffer6 = codec6.InputBuffer;
						num6 = expectedCheck;
						codec6.NextIn = nextIn6 + 1;
						byte b6 = inputBuffer6[nextIn6];
						mode = InflateManagerMode.CHECK2;
						num7 = b6;
						goto IL_0907;
					}
					case InflateManagerMode.CHECK4:
					{
						ZlibCodec codec3 = _codec;
						int availableBytesIn3 = codec3.AvailableBytesIn;
						if (availableBytesIn3 == 0)
						{
							break;
						}
						long totalBytesIn3 = codec3.TotalBytesIn;
						int nextIn3 = codec3.NextIn;
						byte[] inputBuffer3 = codec3.InputBuffer;
						codec3.TotalBytesIn = totalBytesIn3 + 1L;
						codec3.NextIn = nextIn3 + 1;
						codec3.AvailableBytesIn = availableBytesIn3 + -1;
						b3 = inputBuffer3[nextIn3];
						mode = InflateManagerMode.CHECK3;
						goto IL_09fc;
					}
					case InflateManagerMode.BLOCKS:
						num = blocks.Process(num);
						switch (num)
						{
						case -3:
							mode = InflateManagerMode.BAD;
							marker = 0;
							num = -3;
							continue;
						case 1:
						{
							uint num4 = blocks.Reset();
							bool handleRfc1950HeaderBytes = _handleRfc1950HeaderBytes;
							computedCheck = num4;
							if (!handleRfc1950HeaderBytes)
							{
								mode = InflateManagerMode.DONE;
								num = 1;
								break;
							}
							mode = InflateManagerMode.CHECK4;
							num = 0;
							continue;
						}
						}
						break;
					case InflateManagerMode.DICT0:
					{
						ZlibCodec codec4 = _codec;
						mode = InflateManagerMode.BAD;
						codec4.Message = "need dictionary";
						marker = 0;
						num = -2;
						break;
					}
					case InflateManagerMode.DICT1:
					{
						ZlibCodec codec5 = _codec;
						int availableBytesIn4 = codec5.AvailableBytesIn;
						if (availableBytesIn4 != 0)
						{
							long totalBytesIn4 = codec5.TotalBytesIn;
							codec5.AvailableBytesIn = availableBytesIn4 + -1;
							int nextIn4 = codec5.NextIn;
							codec5.TotalBytesIn = totalBytesIn4 + 1L;
							byte[] inputBuffer4 = codec5.InputBuffer;
							uint num5 = expectedCheck;
							codec5.NextIn = nextIn4 + 1;
							byte b4 = inputBuffer4[nextIn4];
							expectedCheck = num5 + b4;
							codec5._Adler32 = num5 + b4;
							mode = InflateManagerMode.DICT0;
							num = 2;
						}
						break;
					}
					case InflateManagerMode.DICT2:
					{
						ZlibCodec codec10 = _codec;
						int availableBytesIn10 = codec10.AvailableBytesIn;
						if (availableBytesIn10 == 0)
						{
							break;
						}
						long totalBytesIn10 = codec10.TotalBytesIn;
						int nextIn10 = codec10.NextIn;
						codec10.AvailableBytesIn = availableBytesIn10 + -1;
						codec10.TotalBytesIn = totalBytesIn10 + 1L;
						byte[] inputBuffer10 = codec10.InputBuffer;
						num8 = expectedCheck;
						codec10.NextIn = nextIn10 + 1;
						byte b9 = inputBuffer10[nextIn10];
						mode = InflateManagerMode.DICT1;
						num9 = b9;
						goto IL_07f1;
					}
					case InflateManagerMode.DICT3:
					{
						ZlibCodec codec9 = _codec;
						int availableBytesIn9 = codec9.AvailableBytesIn;
						if (availableBytesIn9 == 0)
						{
							break;
						}
						long totalBytesIn9 = codec9.TotalBytesIn;
						int nextIn9 = codec9.NextIn;
						codec9.AvailableBytesIn = availableBytesIn9 + -1;
						codec9.TotalBytesIn = totalBytesIn9 + 1L;
						byte[] inputBuffer9 = codec9.InputBuffer;
						num6 = expectedCheck;
						codec9.NextIn = nextIn9 + 1;
						byte b8 = inputBuffer9[nextIn9];
						mode = InflateManagerMode.DICT2;
						num7 = b8;
						goto IL_0907;
					}
					case InflateManagerMode.DICT4:
					{
						ZlibCodec codec8 = _codec;
						int availableBytesIn8 = codec8.AvailableBytesIn;
						if (availableBytesIn8 == 0)
						{
							break;
						}
						long totalBytesIn8 = codec8.TotalBytesIn;
						int nextIn8 = codec8.NextIn;
						byte[] inputBuffer8 = codec8.InputBuffer;
						codec8.TotalBytesIn = totalBytesIn8 + 1L;
						codec8.NextIn = nextIn8 + 1;
						codec8.AvailableBytesIn = availableBytesIn8 + -1;
						b3 = inputBuffer8[nextIn8];
						mode = InflateManagerMode.DICT3;
						goto IL_09fc;
					}
					case InflateManagerMode.FLAG:
					{
						codec2 = _codec;
						int availableBytesIn5 = codec2.AvailableBytesIn;
						if (availableBytesIn5 == 0)
						{
							break;
						}
						long totalBytesIn5 = codec2.TotalBytesIn;
						int nextIn5 = codec2.NextIn;
						byte[] inputBuffer5 = codec2.InputBuffer;
						codec2.TotalBytesIn = totalBytesIn5 + 1L;
						codec2.NextIn = nextIn5 + 1;
						codec2.AvailableBytesIn = availableBytesIn5 + -1;
						byte b5 = inputBuffer5[nextIn5];
						if ((uint)((b5 | ((method & 0xFFFFFF) << 8)) * -1108378657 + 69273666) >= 138547333u)
						{
							mode = InflateManagerMode.BAD;
							message = "incorrect header check";
							goto IL_0b4f;
						}
						mode = (((byte)((byte)((uint)b5 >> (5 & 7)) & (byte)1) << 5 != 0) ? InflateManagerMode.DICT4 : InflateManagerMode.BLOCKS);
						num = 0;
						continue;
					}
					default:
						{
							ZlibCodec codec = _codec;
							int availableBytesIn = codec.AvailableBytesIn;
							if (availableBytesIn == 0)
							{
								break;
							}
							long totalBytesIn = codec.TotalBytesIn;
							int nextIn = codec.NextIn;
							byte[] inputBuffer = codec.InputBuffer;
							codec.TotalBytesIn = totalBytesIn + 1L;
							codec.NextIn = nextIn + 1;
							codec.AvailableBytesIn = availableBytesIn + -1;
							byte b = inputBuffer[nextIn];
							method = b;
							object arg;
							string format;
							if ((byte)(b & (byte)0xF) == 8)
							{
								if ((byte)((uint)b >> (4 & 7)) + 8 <= wbits)
								{
									mode = InflateManagerMode.FLAG;
									num = 0;
									continue;
								}
								mode = InflateManagerMode.BAD;
								arg = (byte)((uint)b >> (4 & 7)) + 8;
								format = "invalid window size ({0})";
							}
							else
							{
								mode = InflateManagerMode.BAD;
								arg = (int)b;
								format = "unknown compression method (0x{0:X2})";
							}
							codec.Message = string.Format(format, arg);
							goto IL_0d96;
						}
						IL_09fc:
						expectedCheck = (uint)(b3 << 24);
						num = 0;
						continue;
						IL_0907:
						expectedCheck = num6 + (uint)((ushort)num7 << 16);
						num = 0;
						continue;
						IL_0b4f:
						codec2.Message = message;
						goto IL_0d96;
						IL_0d96:
						marker = 5;
						num = 0;
						continue;
						IL_07f1:
						expectedCheck = num8 + (uint)((int)(num9 & 0xFFFFFFL) << 8);
						num = 0;
						continue;
					}
					return num;
				}
				s = "Stream error.";
			}
			else
			{
				s = "InputBuffer is null. ";
			}
			throw new ZlibException(s);
		}

		static InflateManager()
		{
			byte[] array = new byte[4];
			int num = array.Length;
			array[2] = byte.MaxValue;
			array[3] = byte.MaxValue;
			mark = array;
		}
	}
}
