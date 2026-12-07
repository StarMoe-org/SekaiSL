using System;
using System.IO;
using System.Runtime.CompilerServices;
using MessagePack.Decoders;

namespace MessagePack
{
	public static class MessagePackBinary
	{
		private static class StreamDecodeMemoryPool
		{
			[global::System.ThreadStaticAttribute]
			private static byte[] buffer;

			public static byte[] GetBuffer()
			{
				if (buffer == null)
				{
					buffer = new byte[65536];
				}
				return buffer;
			}
		}

		private const int MaxSize = 256;

		private const int ArrayMaxSize = 2147483591;

		private static readonly global::MessagePack.Decoders.IMapHeaderDecoder[] mapHeaderDecoders;

		private static readonly global::MessagePack.Decoders.IArrayHeaderDecoder[] arrayHeaderDecoders;

		private static readonly global::MessagePack.Decoders.IBooleanDecoder[] booleanDecoders;

		private static readonly global::MessagePack.Decoders.IByteDecoder[] byteDecoders;

		private static readonly global::MessagePack.Decoders.IBytesDecoder[] bytesDecoders;

		private static readonly global::MessagePack.Decoders.IBytesSegmentDecoder[] bytesSegmentDecoders;

		private static readonly global::MessagePack.Decoders.ISByteDecoder[] sbyteDecoders;

		private static readonly global::MessagePack.Decoders.ISingleDecoder[] singleDecoders;

		private static readonly global::MessagePack.Decoders.IDoubleDecoder[] doubleDecoders;

		private static readonly global::MessagePack.Decoders.IInt16Decoder[] int16Decoders;

		private static readonly global::MessagePack.Decoders.IInt32Decoder[] int32Decoders;

		private static readonly global::MessagePack.Decoders.IInt64Decoder[] int64Decoders;

		private static readonly global::MessagePack.Decoders.IUInt16Decoder[] uint16Decoders;

		private static readonly global::MessagePack.Decoders.IUInt32Decoder[] uint32Decoders;

		private static readonly global::MessagePack.Decoders.IUInt64Decoder[] uint64Decoders;

		private static readonly global::MessagePack.Decoders.IStringDecoder[] stringDecoders;

		private static readonly global::MessagePack.Decoders.IStringSegmentDecoder[] stringSegmentDecoders;

		private static readonly global::MessagePack.Decoders.IExtDecoder[] extDecoders;

		private static readonly global::MessagePack.Decoders.IExtHeaderDecoder[] extHeaderDecoders;

		private static readonly global::MessagePack.Decoders.IDateTimeDecoder[] dateTimeDecoders;

		private static readonly global::MessagePack.Decoders.IReadNextDecoder[] readNextDecoders;

		static MessagePackBinary()
		{
			mapHeaderDecoders = new global::MessagePack.Decoders.IMapHeaderDecoder[256];
			arrayHeaderDecoders = new global::MessagePack.Decoders.IArrayHeaderDecoder[256];
			booleanDecoders = new global::MessagePack.Decoders.IBooleanDecoder[256];
			byteDecoders = new global::MessagePack.Decoders.IByteDecoder[256];
			bytesDecoders = new global::MessagePack.Decoders.IBytesDecoder[256];
			bytesSegmentDecoders = new global::MessagePack.Decoders.IBytesSegmentDecoder[256];
			sbyteDecoders = new global::MessagePack.Decoders.ISByteDecoder[256];
			singleDecoders = new global::MessagePack.Decoders.ISingleDecoder[256];
			doubleDecoders = new global::MessagePack.Decoders.IDoubleDecoder[256];
			int16Decoders = new global::MessagePack.Decoders.IInt16Decoder[256];
			int32Decoders = new global::MessagePack.Decoders.IInt32Decoder[256];
			int64Decoders = new global::MessagePack.Decoders.IInt64Decoder[256];
			uint16Decoders = new global::MessagePack.Decoders.IUInt16Decoder[256];
			uint32Decoders = new global::MessagePack.Decoders.IUInt32Decoder[256];
			uint64Decoders = new global::MessagePack.Decoders.IUInt64Decoder[256];
			stringDecoders = new global::MessagePack.Decoders.IStringDecoder[256];
			stringSegmentDecoders = new global::MessagePack.Decoders.IStringSegmentDecoder[256];
			extDecoders = new global::MessagePack.Decoders.IExtDecoder[256];
			extHeaderDecoders = new global::MessagePack.Decoders.IExtHeaderDecoder[256];
			dateTimeDecoders = new global::MessagePack.Decoders.IDateTimeDecoder[256];
			readNextDecoders = new global::MessagePack.Decoders.IReadNextDecoder[256];
			long num = 0L;
			while (true)
			{
				global::MessagePack.Decoders.IMapHeaderDecoder[] array = mapHeaderDecoders;
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IMapHeaderDecoder instance = global::MessagePack.Decoders.InvalidMapHeader.Instance;
				if (instance != null)
				{
					object obj = instance;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						break;
					}
				}
				array[(nint)num] = instance;
				global::MessagePack.Decoders.IArrayHeaderDecoder[] array2 = arrayHeaderDecoders;
				if (array2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IArrayHeaderDecoder instance2 = global::MessagePack.Decoders.InvalidArrayHeader.Instance;
				if (instance2 != null)
				{
					object obj2 = instance2;
					if (((!array2.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						break;
					}
				}
				array2[(nint)num] = instance2;
				global::MessagePack.Decoders.IBooleanDecoder[] array3 = booleanDecoders;
				if (array3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IBooleanDecoder instance3 = global::MessagePack.Decoders.InvalidBoolean.Instance;
				if (instance3 != null)
				{
					object obj3 = instance3;
					if (((!array3.GetType().GetElementType().IsInstanceOfType(obj3)) ? null : obj3) == null)
					{
						break;
					}
				}
				array3[(nint)num] = instance3;
				global::MessagePack.Decoders.IByteDecoder[] array4 = byteDecoders;
				if (array4 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IByteDecoder instance4 = global::MessagePack.Decoders.InvalidByte.Instance;
				if (instance4 != null)
				{
					object obj4 = instance4;
					if (((!array4.GetType().GetElementType().IsInstanceOfType(obj4)) ? null : obj4) == null)
					{
						break;
					}
				}
				array4[(nint)num] = instance4;
				global::MessagePack.Decoders.IBytesDecoder[] array5 = bytesDecoders;
				if (array5 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IBytesDecoder instance5 = global::MessagePack.Decoders.InvalidBytes.Instance;
				if (instance5 != null)
				{
					object obj5 = instance5;
					if (((!array5.GetType().GetElementType().IsInstanceOfType(obj5)) ? null : obj5) == null)
					{
						break;
					}
				}
				array5[(nint)num] = instance5;
				global::MessagePack.Decoders.IBytesSegmentDecoder[] array6 = bytesSegmentDecoders;
				if (array6 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IBytesSegmentDecoder instance6 = global::MessagePack.Decoders.InvalidBytesSegment.Instance;
				if (instance6 != null)
				{
					object obj6 = instance6;
					if (((!array6.GetType().GetElementType().IsInstanceOfType(obj6)) ? null : obj6) == null)
					{
						break;
					}
				}
				array6[(nint)num] = instance6;
				global::MessagePack.Decoders.ISByteDecoder[] array7 = sbyteDecoders;
				if (array7 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.ISByteDecoder instance7 = global::MessagePack.Decoders.InvalidSByte.Instance;
				if (instance7 != null)
				{
					object obj7 = instance7;
					if (((!array7.GetType().GetElementType().IsInstanceOfType(obj7)) ? null : obj7) == null)
					{
						break;
					}
				}
				array7[(nint)num] = instance7;
				global::MessagePack.Decoders.ISingleDecoder[] array8 = singleDecoders;
				if (array8 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.ISingleDecoder instance8 = global::MessagePack.Decoders.InvalidSingle.Instance;
				if (instance8 != null)
				{
					object obj8 = instance8;
					if (((!array8.GetType().GetElementType().IsInstanceOfType(obj8)) ? null : obj8) == null)
					{
						break;
					}
				}
				array8[(nint)num] = instance8;
				global::MessagePack.Decoders.IDoubleDecoder[] array9 = doubleDecoders;
				if (array9 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IDoubleDecoder instance9 = global::MessagePack.Decoders.InvalidDouble.Instance;
				if (instance9 != null)
				{
					object obj9 = instance9;
					if (((!array9.GetType().GetElementType().IsInstanceOfType(obj9)) ? null : obj9) == null)
					{
						break;
					}
				}
				array9[(nint)num] = instance9;
				global::MessagePack.Decoders.IInt16Decoder[] array10 = int16Decoders;
				if (array10 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IInt16Decoder instance10 = global::MessagePack.Decoders.InvalidInt16.Instance;
				if (instance10 != null)
				{
					object obj10 = instance10;
					if (((!array10.GetType().GetElementType().IsInstanceOfType(obj10)) ? null : obj10) == null)
					{
						break;
					}
				}
				array10[(nint)num] = instance10;
				global::MessagePack.Decoders.IInt32Decoder[] array11 = int32Decoders;
				if (array11 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IInt32Decoder instance11 = global::MessagePack.Decoders.InvalidInt32.Instance;
				if (instance11 != null)
				{
					object obj11 = instance11;
					if (((!array11.GetType().GetElementType().IsInstanceOfType(obj11)) ? null : obj11) == null)
					{
						break;
					}
				}
				array11[(nint)num] = instance11;
				global::MessagePack.Decoders.IInt64Decoder[] array12 = int64Decoders;
				if (array12 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IInt64Decoder instance12 = global::MessagePack.Decoders.InvalidInt64.Instance;
				if (instance12 != null)
				{
					object obj12 = instance12;
					if (((!array12.GetType().GetElementType().IsInstanceOfType(obj12)) ? null : obj12) == null)
					{
						break;
					}
				}
				array12[(nint)num] = instance12;
				global::MessagePack.Decoders.IUInt16Decoder[] array13 = uint16Decoders;
				if (array13 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IUInt16Decoder instance13 = global::MessagePack.Decoders.InvalidUInt16.Instance;
				if (instance13 != null)
				{
					object obj13 = instance13;
					if (((!array13.GetType().GetElementType().IsInstanceOfType(obj13)) ? null : obj13) == null)
					{
						break;
					}
				}
				array13[(nint)num] = instance13;
				global::MessagePack.Decoders.IUInt32Decoder[] array14 = uint32Decoders;
				if (array14 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IUInt32Decoder instance14 = global::MessagePack.Decoders.InvalidUInt32.Instance;
				if (instance14 != null)
				{
					object obj14 = instance14;
					if (((!array14.GetType().GetElementType().IsInstanceOfType(obj14)) ? null : obj14) == null)
					{
						break;
					}
				}
				array14[(nint)num] = instance14;
				global::MessagePack.Decoders.IUInt64Decoder[] array15 = uint64Decoders;
				if (array15 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IUInt64Decoder instance15 = global::MessagePack.Decoders.InvalidUInt64.Instance;
				if (instance15 != null)
				{
					object obj15 = instance15;
					if (((!array15.GetType().GetElementType().IsInstanceOfType(obj15)) ? null : obj15) == null)
					{
						break;
					}
				}
				array15[(nint)num] = instance15;
				global::MessagePack.Decoders.IStringDecoder[] array16 = stringDecoders;
				if (array16 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IStringDecoder instance16 = global::MessagePack.Decoders.InvalidString.Instance;
				if (instance16 != null)
				{
					object obj16 = instance16;
					if (((!array16.GetType().GetElementType().IsInstanceOfType(obj16)) ? null : obj16) == null)
					{
						break;
					}
				}
				array16[(nint)num] = instance16;
				global::MessagePack.Decoders.IStringSegmentDecoder[] array17 = stringSegmentDecoders;
				if (array17 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IStringSegmentDecoder instance17 = global::MessagePack.Decoders.InvalidStringSegment.Instance;
				if (instance17 != null)
				{
					object obj17 = instance17;
					if (((!array17.GetType().GetElementType().IsInstanceOfType(obj17)) ? null : obj17) == null)
					{
						break;
					}
				}
				array17[(nint)num] = instance17;
				global::MessagePack.Decoders.IExtDecoder[] array18 = extDecoders;
				if (array18 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IExtDecoder instance18 = global::MessagePack.Decoders.InvalidExt.Instance;
				if (instance18 != null)
				{
					object obj18 = instance18;
					if (((!array18.GetType().GetElementType().IsInstanceOfType(obj18)) ? null : obj18) == null)
					{
						break;
					}
				}
				array18[(nint)num] = instance18;
				global::MessagePack.Decoders.IExtHeaderDecoder[] array19 = extHeaderDecoders;
				if (array19 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IExtHeaderDecoder instance19 = global::MessagePack.Decoders.InvalidExtHeader.Instance;
				if (instance19 != null)
				{
					object obj19 = instance19;
					if (((!array19.GetType().GetElementType().IsInstanceOfType(obj19)) ? null : obj19) == null)
					{
						break;
					}
				}
				array19[(nint)num] = instance19;
				global::MessagePack.Decoders.IDateTimeDecoder[] array20 = dateTimeDecoders;
				if (array20 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::MessagePack.Decoders.IDateTimeDecoder instance20 = global::MessagePack.Decoders.InvalidDateTime.Instance;
				if (instance20 != null)
				{
					object obj20 = instance20;
					if (((!array20.GetType().GetElementType().IsInstanceOfType(obj20)) ? null : obj20) == null)
					{
						break;
					}
				}
				array20[(nint)num] = instance20;
				if (num * 8L + 40L != 2080L)
				{
					num++;
					continue;
				}
				long num2 = 224L;
				long num3 = 0L;
				while (true)
				{
					global::MessagePack.Decoders.ISByteDecoder[] array21 = sbyteDecoders;
					if (array21 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::MessagePack.Decoders.ISByteDecoder instance21 = global::MessagePack.Decoders.FixSByte.Instance;
					if (instance21 != null)
					{
						object obj21 = instance21;
						if (((!array21.GetType().GetElementType().IsInstanceOfType(obj21)) ? null : obj21) == null)
						{
							break;
						}
					}
					if ((uint)num2 >= (uint)array21.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array21[(nint)(num3 + 224L)] = instance21;
					global::MessagePack.Decoders.IInt16Decoder[] array22 = int16Decoders;
					if (array22 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::MessagePack.Decoders.IInt16Decoder instance22 = global::MessagePack.Decoders.FixNegativeInt16.Instance;
					if (instance22 != null)
					{
						object obj22 = instance22;
						if (((!array22.GetType().GetElementType().IsInstanceOfType(obj22)) ? null : obj22) == null)
						{
							break;
						}
					}
					if ((uint)num2 >= (uint)array22.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array22[(nint)(num3 + 224L)] = instance22;
					global::MessagePack.Decoders.IInt32Decoder[] array23 = int32Decoders;
					if (array23 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::MessagePack.Decoders.IInt32Decoder instance23 = global::MessagePack.Decoders.FixNegativeInt32.Instance;
					if (instance23 != null)
					{
						object obj23 = instance23;
						if (((!array23.GetType().GetElementType().IsInstanceOfType(obj23)) ? null : obj23) == null)
						{
							break;
						}
					}
					if ((uint)num2 >= (uint)array23.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array23[(nint)(num3 + 224L)] = instance23;
					global::MessagePack.Decoders.IInt64Decoder[] array24 = int64Decoders;
					if (array24 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::MessagePack.Decoders.IInt64Decoder instance24 = global::MessagePack.Decoders.FixNegativeInt64.Instance;
					if (instance24 != null)
					{
						object obj24 = instance24;
						if (((!array24.GetType().GetElementType().IsInstanceOfType(obj24)) ? null : obj24) == null)
						{
							break;
						}
					}
					if ((uint)num2 >= (uint)array24.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array24[(nint)(num3 + 224L)] = instance24;
					global::MessagePack.Decoders.ISingleDecoder[] array25 = singleDecoders;
					if (array25 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::MessagePack.Decoders.ISingleDecoder instance25 = global::MessagePack.Decoders.FixNegativeFloat.Instance;
					if (instance25 != null)
					{
						object obj25 = instance25;
						if (((!array25.GetType().GetElementType().IsInstanceOfType(obj25)) ? null : obj25) == null)
						{
							break;
						}
					}
					if ((uint)num2 >= (uint)array25.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array25[(nint)(num3 + 224L)] = instance25;
					global::MessagePack.Decoders.IDoubleDecoder[] array26 = doubleDecoders;
					if (array26 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::MessagePack.Decoders.IDoubleDecoder instance26 = global::MessagePack.Decoders.FixNegativeDouble.Instance;
					if (instance26 != null)
					{
						object obj26 = instance26;
						if (((!array26.GetType().GetElementType().IsInstanceOfType(obj26)) ? null : obj26) == null)
						{
							break;
						}
					}
					if ((uint)num2 >= (uint)array26.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array26[(nint)(num3 + 224L)] = instance26;
					global::MessagePack.Decoders.IReadNextDecoder[] array27 = readNextDecoders;
					if (array27 == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::MessagePack.Decoders.IReadNextDecoder instance27 = global::MessagePack.Decoders.ReadNext1.Instance;
					if (instance27 != null)
					{
						object obj27 = instance27;
						if (((!array27.GetType().GetElementType().IsInstanceOfType(obj27)) ? null : obj27) == null)
						{
							break;
						}
					}
					if ((uint)num2 >= (uint)array27.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array27[(nint)(num3 + 224L)] = instance27;
					if (num3 * 8L + 1832L != 2080L)
					{
						num2++;
						num3++;
						continue;
					}
					global::MessagePack.Decoders.IByteDecoder[] array28 = byteDecoders;
					long num4 = 0L;
					while (true)
					{
						if (array28 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IByteDecoder instance28 = global::MessagePack.Decoders.FixByte.Instance;
						if (instance28 != null)
						{
							object obj28 = instance28;
							if (((!array28.GetType().GetElementType().IsInstanceOfType(obj28)) ? null : obj28) == null)
							{
								break;
							}
						}
						array28[(nint)num4] = instance28;
						global::MessagePack.Decoders.ISByteDecoder[] array29 = sbyteDecoders;
						if (array29 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISByteDecoder instance29 = global::MessagePack.Decoders.FixSByte.Instance;
						if (instance29 != null)
						{
							object obj29 = instance29;
							if (((!array29.GetType().GetElementType().IsInstanceOfType(obj29)) ? null : obj29) == null)
							{
								break;
							}
						}
						array29[(nint)num4] = instance29;
						global::MessagePack.Decoders.IInt16Decoder[] array30 = int16Decoders;
						if (array30 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt16Decoder instance30 = global::MessagePack.Decoders.FixInt16.Instance;
						if (instance30 != null)
						{
							object obj30 = instance30;
							if (((!array30.GetType().GetElementType().IsInstanceOfType(obj30)) ? null : obj30) == null)
							{
								break;
							}
						}
						array30[(nint)num4] = instance30;
						global::MessagePack.Decoders.IInt32Decoder[] array31 = int32Decoders;
						if (array31 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt32Decoder instance31 = global::MessagePack.Decoders.FixInt32.Instance;
						if (instance31 != null)
						{
							object obj31 = instance31;
							if (((!array31.GetType().GetElementType().IsInstanceOfType(obj31)) ? null : obj31) == null)
							{
								break;
							}
						}
						array31[(nint)num4] = instance31;
						global::MessagePack.Decoders.IInt64Decoder[] array32 = int64Decoders;
						if (array32 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt64Decoder instance32 = global::MessagePack.Decoders.FixInt64.Instance;
						if (instance32 != null)
						{
							object obj32 = instance32;
							if (((!array32.GetType().GetElementType().IsInstanceOfType(obj32)) ? null : obj32) == null)
							{
								break;
							}
						}
						array32[(nint)num4] = instance32;
						global::MessagePack.Decoders.IUInt16Decoder[] array33 = uint16Decoders;
						if (array33 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt16Decoder instance33 = global::MessagePack.Decoders.FixUInt16.Instance;
						if (instance33 != null)
						{
							object obj33 = instance33;
							if (((!array33.GetType().GetElementType().IsInstanceOfType(obj33)) ? null : obj33) == null)
							{
								break;
							}
						}
						array33[(nint)num4] = instance33;
						global::MessagePack.Decoders.IUInt32Decoder[] array34 = uint32Decoders;
						if (array34 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt32Decoder instance34 = global::MessagePack.Decoders.FixUInt32.Instance;
						if (instance34 != null)
						{
							object obj34 = instance34;
							if (((!array34.GetType().GetElementType().IsInstanceOfType(obj34)) ? null : obj34) == null)
							{
								break;
							}
						}
						array34[(nint)num4] = instance34;
						global::MessagePack.Decoders.IUInt64Decoder[] array35 = uint64Decoders;
						if (array35 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt64Decoder instance35 = global::MessagePack.Decoders.FixUInt64.Instance;
						if (instance35 != null)
						{
							object obj35 = instance35;
							if (((!array35.GetType().GetElementType().IsInstanceOfType(obj35)) ? null : obj35) == null)
							{
								break;
							}
						}
						array35[(nint)num4] = instance35;
						global::MessagePack.Decoders.ISingleDecoder[] array36 = singleDecoders;
						if (array36 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance36 = global::MessagePack.Decoders.FixFloat.Instance;
						if (instance36 != null)
						{
							object obj36 = instance36;
							if (((!array36.GetType().GetElementType().IsInstanceOfType(obj36)) ? null : obj36) == null)
							{
								break;
							}
						}
						array36[(nint)num4] = instance36;
						global::MessagePack.Decoders.IDoubleDecoder[] array37 = doubleDecoders;
						if (array37 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance37 = global::MessagePack.Decoders.FixDouble.Instance;
						if (instance37 != null)
						{
							object obj37 = instance37;
							if (((!array37.GetType().GetElementType().IsInstanceOfType(obj37)) ? null : obj37) == null)
							{
								break;
							}
						}
						array37[(nint)num4] = instance37;
						global::MessagePack.Decoders.IReadNextDecoder[] array38 = readNextDecoders;
						if (array38 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance38 = global::MessagePack.Decoders.ReadNext1.Instance;
						if (instance38 != null)
						{
							object obj38 = instance38;
							if (((!array38.GetType().GetElementType().IsInstanceOfType(obj38)) ? null : obj38) == null)
							{
								break;
							}
						}
						array38[(nint)num4] = instance38;
						array28 = byteDecoders;
						if (num4 * 8L + 40L != 1056L)
						{
							num4++;
							continue;
						}
						if (array28 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IByteDecoder instance39 = global::MessagePack.Decoders.UInt8Byte.Instance;
						if (instance39 != null)
						{
							object obj39 = instance39;
							if (((!array28.GetType().GetElementType().IsInstanceOfType(obj39)) ? null : obj39) == null)
							{
								break;
							}
						}
						array28[204] = instance39;
						global::MessagePack.Decoders.ISByteDecoder[] array39 = sbyteDecoders;
						if (array39 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISByteDecoder instance40 = global::MessagePack.Decoders.Int8SByte.Instance;
						if (instance40 != null)
						{
							object obj40 = instance40;
							if (((!array39.GetType().GetElementType().IsInstanceOfType(obj40)) ? null : obj40) == null)
							{
								break;
							}
						}
						array39[208] = instance40;
						global::MessagePack.Decoders.IInt16Decoder[] array40 = int16Decoders;
						if (array40 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt16Decoder instance41 = global::MessagePack.Decoders.UInt8Int16.Instance;
						if (instance41 != null)
						{
							object obj41 = instance41;
							if (((!array40.GetType().GetElementType().IsInstanceOfType(obj41)) ? null : obj41) == null)
							{
								break;
							}
						}
						array40[204] = instance41;
						global::MessagePack.Decoders.IInt16Decoder[] array41 = int16Decoders;
						if (array41 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt16Decoder instance42 = global::MessagePack.Decoders.UInt16Int16.Instance;
						if (instance42 != null)
						{
							object obj42 = instance42;
							if (((!array41.GetType().GetElementType().IsInstanceOfType(obj42)) ? null : obj42) == null)
							{
								break;
							}
						}
						array41[205] = instance42;
						global::MessagePack.Decoders.IInt16Decoder[] array42 = int16Decoders;
						if (array42 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt16Decoder instance43 = global::MessagePack.Decoders.Int8Int16.Instance;
						if (instance43 != null)
						{
							object obj43 = instance43;
							if (((!array42.GetType().GetElementType().IsInstanceOfType(obj43)) ? null : obj43) == null)
							{
								break;
							}
						}
						array42[208] = instance43;
						global::MessagePack.Decoders.IInt16Decoder[] array43 = int16Decoders;
						if (array43 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt16Decoder instance44 = global::MessagePack.Decoders.Int16Int16.Instance;
						if (instance44 != null)
						{
							object obj44 = instance44;
							if (((!array43.GetType().GetElementType().IsInstanceOfType(obj44)) ? null : obj44) == null)
							{
								break;
							}
						}
						array43[209] = instance44;
						global::MessagePack.Decoders.IInt32Decoder[] array44 = int32Decoders;
						if (array44 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt32Decoder instance45 = global::MessagePack.Decoders.UInt8Int32.Instance;
						if (instance45 != null)
						{
							object obj45 = instance45;
							if (((!array44.GetType().GetElementType().IsInstanceOfType(obj45)) ? null : obj45) == null)
							{
								break;
							}
						}
						array44[204] = instance45;
						global::MessagePack.Decoders.IInt32Decoder[] array45 = int32Decoders;
						if (array45 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt32Decoder instance46 = global::MessagePack.Decoders.UInt16Int32.Instance;
						if (instance46 != null)
						{
							object obj46 = instance46;
							if (((!array45.GetType().GetElementType().IsInstanceOfType(obj46)) ? null : obj46) == null)
							{
								break;
							}
						}
						array45[205] = instance46;
						global::MessagePack.Decoders.IInt32Decoder[] array46 = int32Decoders;
						if (array46 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt32Decoder instance47 = global::MessagePack.Decoders.UInt32Int32.Instance;
						if (instance47 != null)
						{
							object obj47 = instance47;
							if (((!array46.GetType().GetElementType().IsInstanceOfType(obj47)) ? null : obj47) == null)
							{
								break;
							}
						}
						array46[206] = instance47;
						global::MessagePack.Decoders.IInt32Decoder[] array47 = int32Decoders;
						if (array47 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt32Decoder instance48 = global::MessagePack.Decoders.Int8Int32.Instance;
						if (instance48 != null)
						{
							object obj48 = instance48;
							if (((!array47.GetType().GetElementType().IsInstanceOfType(obj48)) ? null : obj48) == null)
							{
								break;
							}
						}
						array47[208] = instance48;
						global::MessagePack.Decoders.IInt32Decoder[] array48 = int32Decoders;
						if (array48 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt32Decoder instance49 = global::MessagePack.Decoders.Int16Int32.Instance;
						if (instance49 != null)
						{
							object obj49 = instance49;
							if (((!array48.GetType().GetElementType().IsInstanceOfType(obj49)) ? null : obj49) == null)
							{
								break;
							}
						}
						array48[209] = instance49;
						global::MessagePack.Decoders.IInt32Decoder[] array49 = int32Decoders;
						if (array49 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt32Decoder instance50 = global::MessagePack.Decoders.Int32Int32.Instance;
						if (instance50 != null)
						{
							object obj50 = instance50;
							if (((!array49.GetType().GetElementType().IsInstanceOfType(obj50)) ? null : obj50) == null)
							{
								break;
							}
						}
						array49[210] = instance50;
						global::MessagePack.Decoders.IInt64Decoder[] array50 = int64Decoders;
						if (array50 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt64Decoder instance51 = global::MessagePack.Decoders.UInt8Int64.Instance;
						if (instance51 != null)
						{
							object obj51 = instance51;
							if (((!array50.GetType().GetElementType().IsInstanceOfType(obj51)) ? null : obj51) == null)
							{
								break;
							}
						}
						array50[204] = instance51;
						global::MessagePack.Decoders.IInt64Decoder[] array51 = int64Decoders;
						if (array51 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt64Decoder instance52 = global::MessagePack.Decoders.UInt16Int64.Instance;
						if (instance52 != null)
						{
							object obj52 = instance52;
							if (((!array51.GetType().GetElementType().IsInstanceOfType(obj52)) ? null : obj52) == null)
							{
								break;
							}
						}
						array51[205] = instance52;
						global::MessagePack.Decoders.IInt64Decoder[] array52 = int64Decoders;
						if (array52 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt64Decoder instance53 = global::MessagePack.Decoders.UInt32Int64.Instance;
						if (instance53 != null)
						{
							object obj53 = instance53;
							if (((!array52.GetType().GetElementType().IsInstanceOfType(obj53)) ? null : obj53) == null)
							{
								break;
							}
						}
						array52[206] = instance53;
						global::MessagePack.Decoders.IInt64Decoder[] array53 = int64Decoders;
						if (array53 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt64Decoder instance54 = global::MessagePack.Decoders.UInt64Int64.Instance;
						if (instance54 != null)
						{
							object obj54 = instance54;
							if (((!array53.GetType().GetElementType().IsInstanceOfType(obj54)) ? null : obj54) == null)
							{
								break;
							}
						}
						array53[207] = instance54;
						global::MessagePack.Decoders.IInt64Decoder[] array54 = int64Decoders;
						if (array54 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt64Decoder instance55 = global::MessagePack.Decoders.Int8Int64.Instance;
						if (instance55 != null)
						{
							object obj55 = instance55;
							if (((!array54.GetType().GetElementType().IsInstanceOfType(obj55)) ? null : obj55) == null)
							{
								break;
							}
						}
						array54[208] = instance55;
						global::MessagePack.Decoders.IInt64Decoder[] array55 = int64Decoders;
						if (array55 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt64Decoder instance56 = global::MessagePack.Decoders.Int16Int64.Instance;
						if (instance56 != null)
						{
							object obj56 = instance56;
							if (((!array55.GetType().GetElementType().IsInstanceOfType(obj56)) ? null : obj56) == null)
							{
								break;
							}
						}
						array55[209] = instance56;
						global::MessagePack.Decoders.IInt64Decoder[] array56 = int64Decoders;
						if (array56 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt64Decoder instance57 = global::MessagePack.Decoders.Int32Int64.Instance;
						if (instance57 != null)
						{
							object obj57 = instance57;
							if (((!array56.GetType().GetElementType().IsInstanceOfType(obj57)) ? null : obj57) == null)
							{
								break;
							}
						}
						array56[210] = instance57;
						global::MessagePack.Decoders.IInt64Decoder[] array57 = int64Decoders;
						if (array57 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IInt64Decoder instance58 = global::MessagePack.Decoders.Int64Int64.Instance;
						if (instance58 != null)
						{
							object obj58 = instance58;
							if (((!array57.GetType().GetElementType().IsInstanceOfType(obj58)) ? null : obj58) == null)
							{
								break;
							}
						}
						array57[211] = instance58;
						global::MessagePack.Decoders.IUInt16Decoder[] array58 = uint16Decoders;
						if (array58 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt16Decoder instance59 = global::MessagePack.Decoders.UInt8UInt16.Instance;
						if (instance59 != null)
						{
							object obj59 = instance59;
							if (((!array58.GetType().GetElementType().IsInstanceOfType(obj59)) ? null : obj59) == null)
							{
								break;
							}
						}
						array58[204] = instance59;
						global::MessagePack.Decoders.IUInt16Decoder[] array59 = uint16Decoders;
						if (array59 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt16Decoder instance60 = global::MessagePack.Decoders.UInt16UInt16.Instance;
						if (instance60 != null)
						{
							object obj60 = instance60;
							if (((!array59.GetType().GetElementType().IsInstanceOfType(obj60)) ? null : obj60) == null)
							{
								break;
							}
						}
						array59[205] = instance60;
						global::MessagePack.Decoders.IUInt32Decoder[] array60 = uint32Decoders;
						if (array60 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt32Decoder instance61 = global::MessagePack.Decoders.UInt8UInt32.Instance;
						if (instance61 != null)
						{
							object obj61 = instance61;
							if (((!array60.GetType().GetElementType().IsInstanceOfType(obj61)) ? null : obj61) == null)
							{
								break;
							}
						}
						array60[204] = instance61;
						global::MessagePack.Decoders.IUInt32Decoder[] array61 = uint32Decoders;
						if (array61 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt32Decoder instance62 = global::MessagePack.Decoders.UInt16UInt32.Instance;
						if (instance62 != null)
						{
							object obj62 = instance62;
							if (((!array61.GetType().GetElementType().IsInstanceOfType(obj62)) ? null : obj62) == null)
							{
								break;
							}
						}
						array61[205] = instance62;
						global::MessagePack.Decoders.IUInt32Decoder[] array62 = uint32Decoders;
						if (array62 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt32Decoder instance63 = global::MessagePack.Decoders.UInt32UInt32.Instance;
						if (instance63 != null)
						{
							object obj63 = instance63;
							if (((!array62.GetType().GetElementType().IsInstanceOfType(obj63)) ? null : obj63) == null)
							{
								break;
							}
						}
						array62[206] = instance63;
						global::MessagePack.Decoders.IUInt64Decoder[] array63 = uint64Decoders;
						if (array63 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt64Decoder instance64 = global::MessagePack.Decoders.UInt8UInt64.Instance;
						if (instance64 != null)
						{
							object obj64 = instance64;
							if (((!array63.GetType().GetElementType().IsInstanceOfType(obj64)) ? null : obj64) == null)
							{
								break;
							}
						}
						array63[204] = instance64;
						global::MessagePack.Decoders.IUInt64Decoder[] array64 = uint64Decoders;
						if (array64 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt64Decoder instance65 = global::MessagePack.Decoders.UInt16UInt64.Instance;
						if (instance65 != null)
						{
							object obj65 = instance65;
							if (((!array64.GetType().GetElementType().IsInstanceOfType(obj65)) ? null : obj65) == null)
							{
								break;
							}
						}
						array64[205] = instance65;
						global::MessagePack.Decoders.IUInt64Decoder[] array65 = uint64Decoders;
						if (array65 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt64Decoder instance66 = global::MessagePack.Decoders.UInt32UInt64.Instance;
						if (instance66 != null)
						{
							object obj66 = instance66;
							if (((!array65.GetType().GetElementType().IsInstanceOfType(obj66)) ? null : obj66) == null)
							{
								break;
							}
						}
						array65[206] = instance66;
						global::MessagePack.Decoders.IUInt64Decoder[] array66 = uint64Decoders;
						if (array66 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IUInt64Decoder instance67 = global::MessagePack.Decoders.UInt64UInt64.Instance;
						if (instance67 != null)
						{
							object obj67 = instance67;
							if (((!array66.GetType().GetElementType().IsInstanceOfType(obj67)) ? null : obj67) == null)
							{
								break;
							}
						}
						array66[207] = instance67;
						global::MessagePack.Decoders.ISingleDecoder[] array67 = singleDecoders;
						if (array67 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance68 = global::MessagePack.Decoders.Float32Single.Instance;
						if (instance68 != null)
						{
							object obj68 = instance68;
							if (((!array67.GetType().GetElementType().IsInstanceOfType(obj68)) ? null : obj68) == null)
							{
								break;
							}
						}
						array67[202] = instance68;
						global::MessagePack.Decoders.ISingleDecoder[] array68 = singleDecoders;
						if (array68 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance69 = global::MessagePack.Decoders.Int8Single.Instance;
						if (instance69 != null)
						{
							object obj69 = instance69;
							if (((!array68.GetType().GetElementType().IsInstanceOfType(obj69)) ? null : obj69) == null)
							{
								break;
							}
						}
						array68[208] = instance69;
						global::MessagePack.Decoders.ISingleDecoder[] array69 = singleDecoders;
						if (array69 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance70 = global::MessagePack.Decoders.Int16Single.Instance;
						if (instance70 != null)
						{
							object obj70 = instance70;
							if (((!array69.GetType().GetElementType().IsInstanceOfType(obj70)) ? null : obj70) == null)
							{
								break;
							}
						}
						array69[209] = instance70;
						global::MessagePack.Decoders.ISingleDecoder[] array70 = singleDecoders;
						if (array70 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance71 = global::MessagePack.Decoders.Int32Single.Instance;
						if (instance71 != null)
						{
							object obj71 = instance71;
							if (((!array70.GetType().GetElementType().IsInstanceOfType(obj71)) ? null : obj71) == null)
							{
								break;
							}
						}
						array70[210] = instance71;
						global::MessagePack.Decoders.ISingleDecoder[] array71 = singleDecoders;
						if (array71 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance72 = global::MessagePack.Decoders.Int64Single.Instance;
						if (instance72 != null)
						{
							object obj72 = instance72;
							if (((!array71.GetType().GetElementType().IsInstanceOfType(obj72)) ? null : obj72) == null)
							{
								break;
							}
						}
						array71[211] = instance72;
						global::MessagePack.Decoders.ISingleDecoder[] array72 = singleDecoders;
						if (array72 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance73 = global::MessagePack.Decoders.UInt8Single.Instance;
						if (instance73 != null)
						{
							object obj73 = instance73;
							if (((!array72.GetType().GetElementType().IsInstanceOfType(obj73)) ? null : obj73) == null)
							{
								break;
							}
						}
						array72[204] = instance73;
						global::MessagePack.Decoders.ISingleDecoder[] array73 = singleDecoders;
						if (array73 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance74 = global::MessagePack.Decoders.UInt16Single.Instance;
						if (instance74 != null)
						{
							object obj74 = instance74;
							if (((!array73.GetType().GetElementType().IsInstanceOfType(obj74)) ? null : obj74) == null)
							{
								break;
							}
						}
						array73[205] = instance74;
						global::MessagePack.Decoders.ISingleDecoder[] array74 = singleDecoders;
						if (array74 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance75 = global::MessagePack.Decoders.UInt32Single.Instance;
						if (instance75 != null)
						{
							object obj75 = instance75;
							if (((!array74.GetType().GetElementType().IsInstanceOfType(obj75)) ? null : obj75) == null)
							{
								break;
							}
						}
						array74[206] = instance75;
						global::MessagePack.Decoders.ISingleDecoder[] array75 = singleDecoders;
						if (array75 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.ISingleDecoder instance76 = global::MessagePack.Decoders.UInt64Single.Instance;
						if (instance76 != null)
						{
							object obj76 = instance76;
							if (((!array75.GetType().GetElementType().IsInstanceOfType(obj76)) ? null : obj76) == null)
							{
								break;
							}
						}
						array75[207] = instance76;
						global::MessagePack.Decoders.IDoubleDecoder[] array76 = doubleDecoders;
						if (array76 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance77 = global::MessagePack.Decoders.Float32Double.Instance;
						if (instance77 != null)
						{
							object obj77 = instance77;
							if (((!array76.GetType().GetElementType().IsInstanceOfType(obj77)) ? null : obj77) == null)
							{
								break;
							}
						}
						array76[202] = instance77;
						global::MessagePack.Decoders.IDoubleDecoder[] array77 = doubleDecoders;
						if (array77 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance78 = global::MessagePack.Decoders.Float64Double.Instance;
						if (instance78 != null)
						{
							object obj78 = instance78;
							if (((!array77.GetType().GetElementType().IsInstanceOfType(obj78)) ? null : obj78) == null)
							{
								break;
							}
						}
						array77[203] = instance78;
						global::MessagePack.Decoders.IDoubleDecoder[] array78 = doubleDecoders;
						if (array78 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance79 = global::MessagePack.Decoders.Int8Double.Instance;
						if (instance79 != null)
						{
							object obj79 = instance79;
							if (((!array78.GetType().GetElementType().IsInstanceOfType(obj79)) ? null : obj79) == null)
							{
								break;
							}
						}
						array78[208] = instance79;
						global::MessagePack.Decoders.IDoubleDecoder[] array79 = doubleDecoders;
						if (array79 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance80 = global::MessagePack.Decoders.Int16Double.Instance;
						if (instance80 != null)
						{
							object obj80 = instance80;
							if (((!array79.GetType().GetElementType().IsInstanceOfType(obj80)) ? null : obj80) == null)
							{
								break;
							}
						}
						array79[209] = instance80;
						global::MessagePack.Decoders.IDoubleDecoder[] array80 = doubleDecoders;
						if (array80 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance81 = global::MessagePack.Decoders.Int32Double.Instance;
						if (instance81 != null)
						{
							object obj81 = instance81;
							if (((!array80.GetType().GetElementType().IsInstanceOfType(obj81)) ? null : obj81) == null)
							{
								break;
							}
						}
						array80[210] = instance81;
						global::MessagePack.Decoders.IDoubleDecoder[] array81 = doubleDecoders;
						if (array81 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance82 = global::MessagePack.Decoders.Int64Double.Instance;
						if (instance82 != null)
						{
							object obj82 = instance82;
							if (((!array81.GetType().GetElementType().IsInstanceOfType(obj82)) ? null : obj82) == null)
							{
								break;
							}
						}
						array81[211] = instance82;
						global::MessagePack.Decoders.IDoubleDecoder[] array82 = doubleDecoders;
						if (array82 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance83 = global::MessagePack.Decoders.UInt8Double.Instance;
						if (instance83 != null)
						{
							object obj83 = instance83;
							if (((!array82.GetType().GetElementType().IsInstanceOfType(obj83)) ? null : obj83) == null)
							{
								break;
							}
						}
						array82[204] = instance83;
						global::MessagePack.Decoders.IDoubleDecoder[] array83 = doubleDecoders;
						if (array83 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance84 = global::MessagePack.Decoders.UInt16Double.Instance;
						if (instance84 != null)
						{
							object obj84 = instance84;
							if (((!array83.GetType().GetElementType().IsInstanceOfType(obj84)) ? null : obj84) == null)
							{
								break;
							}
						}
						array83[205] = instance84;
						global::MessagePack.Decoders.IDoubleDecoder[] array84 = doubleDecoders;
						if (array84 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance85 = global::MessagePack.Decoders.UInt32Double.Instance;
						if (instance85 != null)
						{
							object obj85 = instance85;
							if (((!array84.GetType().GetElementType().IsInstanceOfType(obj85)) ? null : obj85) == null)
							{
								break;
							}
						}
						array84[206] = instance85;
						global::MessagePack.Decoders.IDoubleDecoder[] array85 = doubleDecoders;
						if (array85 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IDoubleDecoder instance86 = global::MessagePack.Decoders.UInt64Double.Instance;
						if (instance86 != null)
						{
							object obj86 = instance86;
							if (((!array85.GetType().GetElementType().IsInstanceOfType(obj86)) ? null : obj86) == null)
							{
								break;
							}
						}
						array85[207] = instance86;
						global::MessagePack.Decoders.IReadNextDecoder[] array86 = readNextDecoders;
						if (array86 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance87 = global::MessagePack.Decoders.ReadNext2.Instance;
						if (instance87 != null)
						{
							object obj87 = instance87;
							if (((!array86.GetType().GetElementType().IsInstanceOfType(obj87)) ? null : obj87) == null)
							{
								break;
							}
						}
						array86[208] = instance87;
						global::MessagePack.Decoders.IReadNextDecoder[] array87 = readNextDecoders;
						if (array87 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance88 = global::MessagePack.Decoders.ReadNext3.Instance;
						if (instance88 != null)
						{
							object obj88 = instance88;
							if (((!array87.GetType().GetElementType().IsInstanceOfType(obj88)) ? null : obj88) == null)
							{
								break;
							}
						}
						array87[209] = instance88;
						global::MessagePack.Decoders.IReadNextDecoder[] array88 = readNextDecoders;
						if (array88 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance89 = global::MessagePack.Decoders.ReadNext5.Instance;
						if (instance89 != null)
						{
							object obj89 = instance89;
							if (((!array88.GetType().GetElementType().IsInstanceOfType(obj89)) ? null : obj89) == null)
							{
								break;
							}
						}
						array88[210] = instance89;
						global::MessagePack.Decoders.IReadNextDecoder[] array89 = readNextDecoders;
						if (array89 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance90 = global::MessagePack.Decoders.ReadNext9.Instance;
						if (instance90 != null)
						{
							object obj90 = instance90;
							if (((!array89.GetType().GetElementType().IsInstanceOfType(obj90)) ? null : obj90) == null)
							{
								break;
							}
						}
						array89[211] = instance90;
						global::MessagePack.Decoders.IReadNextDecoder[] array90 = readNextDecoders;
						if (array90 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance91 = global::MessagePack.Decoders.ReadNext2.Instance;
						if (instance91 != null)
						{
							object obj91 = instance91;
							if (((!array90.GetType().GetElementType().IsInstanceOfType(obj91)) ? null : obj91) == null)
							{
								break;
							}
						}
						array90[204] = instance91;
						global::MessagePack.Decoders.IReadNextDecoder[] array91 = readNextDecoders;
						if (array91 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance92 = global::MessagePack.Decoders.ReadNext3.Instance;
						if (instance92 != null)
						{
							object obj92 = instance92;
							if (((!array91.GetType().GetElementType().IsInstanceOfType(obj92)) ? null : obj92) == null)
							{
								break;
							}
						}
						array91[205] = instance92;
						global::MessagePack.Decoders.IReadNextDecoder[] array92 = readNextDecoders;
						if (array92 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance93 = global::MessagePack.Decoders.ReadNext5.Instance;
						if (instance93 != null)
						{
							object obj93 = instance93;
							if (((!array92.GetType().GetElementType().IsInstanceOfType(obj93)) ? null : obj93) == null)
							{
								break;
							}
						}
						array92[206] = instance93;
						global::MessagePack.Decoders.IReadNextDecoder[] array93 = readNextDecoders;
						if (array93 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance94 = global::MessagePack.Decoders.ReadNext9.Instance;
						if (instance94 != null)
						{
							object obj94 = instance94;
							if (((!array93.GetType().GetElementType().IsInstanceOfType(obj94)) ? null : obj94) == null)
							{
								break;
							}
						}
						array93[207] = instance94;
						global::MessagePack.Decoders.IReadNextDecoder[] array94 = readNextDecoders;
						if (array94 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance95 = global::MessagePack.Decoders.ReadNext5.Instance;
						if (instance95 != null)
						{
							object obj95 = instance95;
							if (((!array94.GetType().GetElementType().IsInstanceOfType(obj95)) ? null : obj95) == null)
							{
								break;
							}
						}
						array94[202] = instance95;
						global::MessagePack.Decoders.IReadNextDecoder[] array95 = readNextDecoders;
						if (array95 == null)
						{
							throw new global::System.NullReferenceException();
						}
						global::MessagePack.Decoders.IReadNextDecoder instance96 = global::MessagePack.Decoders.ReadNext9.Instance;
						global::MessagePack.Decoders.IMapHeaderDecoder[] array96;
						long num5;
						long num6;
						if (instance96 != null)
						{
							object obj96 = instance96;
							if (((!array95.GetType().GetElementType().IsInstanceOfType(obj96)) ? null : obj96) == null)
							{
								break;
							}
							array95[203] = instance96;
							array96 = mapHeaderDecoders;
							num5 = 128L;
							num6 = 0L;
						}
						else
						{
							array95[203] = instance96;
							array96 = mapHeaderDecoders;
							num5 = 128L;
							num6 = 0L;
						}
						while (true)
						{
							if (array96 == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::MessagePack.Decoders.IMapHeaderDecoder instance97 = global::MessagePack.Decoders.FixMapHeader.Instance;
							if (instance97 != null)
							{
								object obj97 = instance97;
								if (((!array96.GetType().GetElementType().IsInstanceOfType(obj97)) ? null : obj97) == null)
								{
									break;
								}
							}
							if ((uint)num5 >= (uint)array96.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array96[(nint)(num6 + 128L)] = instance97;
							global::MessagePack.Decoders.IReadNextDecoder[] array97 = readNextDecoders;
							if (array97 == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::MessagePack.Decoders.IReadNextDecoder instance98 = global::MessagePack.Decoders.ReadNext1.Instance;
							if (instance98 != null)
							{
								object obj98 = instance98;
								if (((!array97.GetType().GetElementType().IsInstanceOfType(obj98)) ? null : obj98) == null)
								{
									break;
								}
							}
							if ((uint)num5 >= (uint)array97.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							array97[(nint)(num6 + 128L)] = instance98;
							array96 = mapHeaderDecoders;
							if (num5 + 1L != 144L)
							{
								num5++;
								num6++;
								continue;
							}
							if (array96 == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::MessagePack.Decoders.IMapHeaderDecoder instance99 = global::MessagePack.Decoders.Map16Header.Instance;
							if (instance99 != null)
							{
								object obj99 = instance99;
								if (((!array96.GetType().GetElementType().IsInstanceOfType(obj99)) ? null : obj99) == null)
								{
									break;
								}
							}
							array96[222] = instance99;
							global::MessagePack.Decoders.IMapHeaderDecoder[] array98 = mapHeaderDecoders;
							if (array98 == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::MessagePack.Decoders.IMapHeaderDecoder instance100 = global::MessagePack.Decoders.Map32Header.Instance;
							if (instance100 != null)
							{
								object obj100 = instance100;
								if (((!array98.GetType().GetElementType().IsInstanceOfType(obj100)) ? null : obj100) == null)
								{
									break;
								}
							}
							array98[223] = instance100;
							global::MessagePack.Decoders.IReadNextDecoder[] array99 = readNextDecoders;
							if (array99 == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::MessagePack.Decoders.IReadNextDecoder instance101 = global::MessagePack.Decoders.ReadNextMap.Instance;
							if (instance101 != null)
							{
								object obj101 = instance101;
								if (((!array99.GetType().GetElementType().IsInstanceOfType(obj101)) ? null : obj101) == null)
								{
									break;
								}
							}
							array99[222] = instance101;
							global::MessagePack.Decoders.IReadNextDecoder[] array100 = readNextDecoders;
							if (array100 == null)
							{
								throw new global::System.NullReferenceException();
							}
							global::MessagePack.Decoders.IReadNextDecoder instance102 = global::MessagePack.Decoders.ReadNextMap.Instance;
							global::MessagePack.Decoders.IArrayHeaderDecoder[] array101;
							long num7;
							long num8;
							if (instance102 != null)
							{
								object obj102 = instance102;
								if (((!array100.GetType().GetElementType().IsInstanceOfType(obj102)) ? null : obj102) == null)
								{
									break;
								}
								array100[223] = instance102;
								array101 = arrayHeaderDecoders;
								num7 = 144L;
								num8 = 0L;
							}
							else
							{
								array100[223] = instance102;
								array101 = arrayHeaderDecoders;
								num7 = 144L;
								num8 = 0L;
							}
							while (true)
							{
								if (array101 == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::MessagePack.Decoders.IArrayHeaderDecoder instance103 = global::MessagePack.Decoders.FixArrayHeader.Instance;
								if (instance103 != null)
								{
									object obj103 = instance103;
									if (((!array101.GetType().GetElementType().IsInstanceOfType(obj103)) ? null : obj103) == null)
									{
										break;
									}
								}
								if ((uint)num7 >= (uint)array101.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array101[(nint)(num8 + 144L)] = instance103;
								global::MessagePack.Decoders.IReadNextDecoder[] array102 = readNextDecoders;
								if (array102 == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::MessagePack.Decoders.IReadNextDecoder instance104 = global::MessagePack.Decoders.ReadNext1.Instance;
								if (instance104 != null)
								{
									object obj104 = instance104;
									if (((!array102.GetType().GetElementType().IsInstanceOfType(obj104)) ? null : obj104) == null)
									{
										break;
									}
								}
								if ((uint)num7 >= (uint)array102.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array102[(nint)(num8 + 144L)] = instance104;
								array101 = arrayHeaderDecoders;
								if (num7 + 1L != 160L)
								{
									num7++;
									num8++;
									continue;
								}
								if (array101 == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::MessagePack.Decoders.IArrayHeaderDecoder instance105 = global::MessagePack.Decoders.Array16Header.Instance;
								if (instance105 != null)
								{
									object obj105 = instance105;
									if (((!array101.GetType().GetElementType().IsInstanceOfType(obj105)) ? null : obj105) == null)
									{
										break;
									}
								}
								array101[220] = instance105;
								global::MessagePack.Decoders.IArrayHeaderDecoder[] array103 = arrayHeaderDecoders;
								if (array103 == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::MessagePack.Decoders.IArrayHeaderDecoder instance106 = global::MessagePack.Decoders.Array32Header.Instance;
								if (instance106 != null)
								{
									object obj106 = instance106;
									if (((!array103.GetType().GetElementType().IsInstanceOfType(obj106)) ? null : obj106) == null)
									{
										break;
									}
								}
								array103[221] = instance106;
								global::MessagePack.Decoders.IReadNextDecoder[] array104 = readNextDecoders;
								if (array104 == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::MessagePack.Decoders.IReadNextDecoder instance107 = global::MessagePack.Decoders.ReadNextArray.Instance;
								if (instance107 != null)
								{
									object obj107 = instance107;
									if (((!array104.GetType().GetElementType().IsInstanceOfType(obj107)) ? null : obj107) == null)
									{
										break;
									}
								}
								array104[220] = instance107;
								global::MessagePack.Decoders.IReadNextDecoder[] array105 = readNextDecoders;
								if (array105 == null)
								{
									throw new global::System.NullReferenceException();
								}
								global::MessagePack.Decoders.IReadNextDecoder instance108 = global::MessagePack.Decoders.ReadNextArray.Instance;
								global::MessagePack.Decoders.IStringDecoder[] array106;
								long num9;
								long num10;
								if (instance108 != null)
								{
									object obj108 = instance108;
									if (((!array105.GetType().GetElementType().IsInstanceOfType(obj108)) ? null : obj108) == null)
									{
										break;
									}
									array105[221] = instance108;
									array106 = stringDecoders;
									num9 = 160L;
									num10 = 0L;
								}
								else
								{
									array105[221] = instance108;
									array106 = stringDecoders;
									num9 = 160L;
									num10 = 0L;
								}
								while (true)
								{
									if (array106 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringDecoder instance109 = global::MessagePack.Decoders.FixString.Instance;
									if (instance109 != null)
									{
										object obj109 = instance109;
										if (((!array106.GetType().GetElementType().IsInstanceOfType(obj109)) ? null : obj109) == null)
										{
											break;
										}
									}
									if ((uint)num9 >= (uint)array106.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									array106[(nint)(num10 + 160L)] = instance109;
									global::MessagePack.Decoders.IStringSegmentDecoder[] array107 = stringSegmentDecoders;
									if (array107 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringSegmentDecoder instance110 = global::MessagePack.Decoders.FixStringSegment.Instance;
									if (instance110 != null)
									{
										object obj110 = instance110;
										if (((!array107.GetType().GetElementType().IsInstanceOfType(obj110)) ? null : obj110) == null)
										{
											break;
										}
									}
									if ((uint)num9 >= (uint)array107.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									array107[(nint)(num10 + 160L)] = instance110;
									global::MessagePack.Decoders.IReadNextDecoder[] array108 = readNextDecoders;
									if (array108 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance111 = global::MessagePack.Decoders.ReadNextFixStr.Instance;
									if (instance111 != null)
									{
										object obj111 = instance111;
										if (((!array108.GetType().GetElementType().IsInstanceOfType(obj111)) ? null : obj111) == null)
										{
											break;
										}
									}
									if ((uint)num9 >= (uint)array108.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									array108[(nint)(num10 + 160L)] = instance111;
									array106 = stringDecoders;
									if (num10 * 8L + 1320L != 1568L)
									{
										num9++;
										num10++;
										continue;
									}
									if (array106 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringDecoder instance112 = global::MessagePack.Decoders.Str8String.Instance;
									if (instance112 != null)
									{
										object obj112 = instance112;
										if (((!array106.GetType().GetElementType().IsInstanceOfType(obj112)) ? null : obj112) == null)
										{
											break;
										}
									}
									array106[217] = instance112;
									global::MessagePack.Decoders.IStringDecoder[] array109 = stringDecoders;
									if (array109 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringDecoder instance113 = global::MessagePack.Decoders.Str16String.Instance;
									if (instance113 != null)
									{
										object obj113 = instance113;
										if (((!array109.GetType().GetElementType().IsInstanceOfType(obj113)) ? null : obj113) == null)
										{
											break;
										}
									}
									array109[218] = instance113;
									global::MessagePack.Decoders.IStringDecoder[] array110 = stringDecoders;
									if (array110 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringDecoder instance114 = global::MessagePack.Decoders.Str32String.Instance;
									if (instance114 != null)
									{
										object obj114 = instance114;
										if (((!array110.GetType().GetElementType().IsInstanceOfType(obj114)) ? null : obj114) == null)
										{
											break;
										}
									}
									array110[219] = instance114;
									global::MessagePack.Decoders.IStringSegmentDecoder[] array111 = stringSegmentDecoders;
									if (array111 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringSegmentDecoder instance115 = global::MessagePack.Decoders.Str8StringSegment.Instance;
									if (instance115 != null)
									{
										object obj115 = instance115;
										if (((!array111.GetType().GetElementType().IsInstanceOfType(obj115)) ? null : obj115) == null)
										{
											break;
										}
									}
									array111[217] = instance115;
									global::MessagePack.Decoders.IStringSegmentDecoder[] array112 = stringSegmentDecoders;
									if (array112 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringSegmentDecoder instance116 = global::MessagePack.Decoders.Str16StringSegment.Instance;
									if (instance116 != null)
									{
										object obj116 = instance116;
										if (((!array112.GetType().GetElementType().IsInstanceOfType(obj116)) ? null : obj116) == null)
										{
											break;
										}
									}
									array112[218] = instance116;
									global::MessagePack.Decoders.IStringSegmentDecoder[] array113 = stringSegmentDecoders;
									if (array113 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringSegmentDecoder instance117 = global::MessagePack.Decoders.Str32StringSegment.Instance;
									if (instance117 != null)
									{
										object obj117 = instance117;
										if (((!array113.GetType().GetElementType().IsInstanceOfType(obj117)) ? null : obj117) == null)
										{
											break;
										}
									}
									array113[219] = instance117;
									global::MessagePack.Decoders.IReadNextDecoder[] array114 = readNextDecoders;
									if (array114 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance118 = global::MessagePack.Decoders.ReadNextStr8.Instance;
									if (instance118 != null)
									{
										object obj118 = instance118;
										if (((!array114.GetType().GetElementType().IsInstanceOfType(obj118)) ? null : obj118) == null)
										{
											break;
										}
									}
									array114[217] = instance118;
									global::MessagePack.Decoders.IReadNextDecoder[] array115 = readNextDecoders;
									if (array115 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance119 = global::MessagePack.Decoders.ReadNextStr16.Instance;
									if (instance119 != null)
									{
										object obj119 = instance119;
										if (((!array115.GetType().GetElementType().IsInstanceOfType(obj119)) ? null : obj119) == null)
										{
											break;
										}
									}
									array115[218] = instance119;
									global::MessagePack.Decoders.IReadNextDecoder[] array116 = readNextDecoders;
									if (array116 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance120 = global::MessagePack.Decoders.ReadNextStr32.Instance;
									if (instance120 != null)
									{
										object obj120 = instance120;
										if (((!array116.GetType().GetElementType().IsInstanceOfType(obj120)) ? null : obj120) == null)
										{
											break;
										}
									}
									array116[219] = instance120;
									global::MessagePack.Decoders.IStringDecoder[] array117 = stringDecoders;
									if (array117 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringDecoder instance121 = global::MessagePack.Decoders.NilString.Instance;
									if (instance121 != null)
									{
										object obj121 = instance121;
										if (((!array117.GetType().GetElementType().IsInstanceOfType(obj121)) ? null : obj121) == null)
										{
											break;
										}
									}
									array117[192] = instance121;
									global::MessagePack.Decoders.IStringSegmentDecoder[] array118 = stringSegmentDecoders;
									if (array118 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IStringSegmentDecoder instance122 = global::MessagePack.Decoders.NilStringSegment.Instance;
									if (instance122 != null)
									{
										object obj122 = instance122;
										if (((!array118.GetType().GetElementType().IsInstanceOfType(obj122)) ? null : obj122) == null)
										{
											break;
										}
									}
									array118[192] = instance122;
									global::MessagePack.Decoders.IBytesDecoder[] array119 = bytesDecoders;
									if (array119 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBytesDecoder instance123 = global::MessagePack.Decoders.NilBytes.Instance;
									if (instance123 != null)
									{
										object obj123 = instance123;
										if (((!array119.GetType().GetElementType().IsInstanceOfType(obj123)) ? null : obj123) == null)
										{
											break;
										}
									}
									array119[192] = instance123;
									global::MessagePack.Decoders.IBytesSegmentDecoder[] array120 = bytesSegmentDecoders;
									if (array120 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBytesSegmentDecoder instance124 = global::MessagePack.Decoders.NilBytesSegment.Instance;
									if (instance124 != null)
									{
										object obj124 = instance124;
										if (((!array120.GetType().GetElementType().IsInstanceOfType(obj124)) ? null : obj124) == null)
										{
											break;
										}
									}
									array120[192] = instance124;
									global::MessagePack.Decoders.IReadNextDecoder[] array121 = readNextDecoders;
									if (array121 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance125 = global::MessagePack.Decoders.ReadNext1.Instance;
									if (instance125 != null)
									{
										object obj125 = instance125;
										if (((!array121.GetType().GetElementType().IsInstanceOfType(obj125)) ? null : obj125) == null)
										{
											break;
										}
									}
									array121[192] = instance125;
									global::MessagePack.Decoders.IBooleanDecoder[] array122 = booleanDecoders;
									if (array122 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBooleanDecoder instance126 = global::MessagePack.Decoders.False.Instance;
									if (instance126 != null)
									{
										object obj126 = instance126;
										if (((!array122.GetType().GetElementType().IsInstanceOfType(obj126)) ? null : obj126) == null)
										{
											break;
										}
									}
									array122[194] = instance126;
									global::MessagePack.Decoders.IBooleanDecoder[] array123 = booleanDecoders;
									if (array123 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBooleanDecoder instance127 = global::MessagePack.Decoders.True.Instance;
									if (instance127 != null)
									{
										object obj127 = instance127;
										if (((!array123.GetType().GetElementType().IsInstanceOfType(obj127)) ? null : obj127) == null)
										{
											break;
										}
									}
									array123[195] = instance127;
									global::MessagePack.Decoders.IReadNextDecoder[] array124 = readNextDecoders;
									if (array124 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance128 = global::MessagePack.Decoders.ReadNext1.Instance;
									if (instance128 != null)
									{
										object obj128 = instance128;
										if (((!array124.GetType().GetElementType().IsInstanceOfType(obj128)) ? null : obj128) == null)
										{
											break;
										}
									}
									array124[194] = instance128;
									global::MessagePack.Decoders.IReadNextDecoder[] array125 = readNextDecoders;
									if (array125 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance129 = global::MessagePack.Decoders.ReadNext1.Instance;
									if (instance129 != null)
									{
										object obj129 = instance129;
										if (((!array125.GetType().GetElementType().IsInstanceOfType(obj129)) ? null : obj129) == null)
										{
											break;
										}
									}
									array125[195] = instance129;
									global::MessagePack.Decoders.IBytesDecoder[] array126 = bytesDecoders;
									if (array126 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBytesDecoder instance130 = global::MessagePack.Decoders.Bin8Bytes.Instance;
									if (instance130 != null)
									{
										object obj130 = instance130;
										if (((!array126.GetType().GetElementType().IsInstanceOfType(obj130)) ? null : obj130) == null)
										{
											break;
										}
									}
									array126[196] = instance130;
									global::MessagePack.Decoders.IBytesDecoder[] array127 = bytesDecoders;
									if (array127 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBytesDecoder instance131 = global::MessagePack.Decoders.Bin16Bytes.Instance;
									if (instance131 != null)
									{
										object obj131 = instance131;
										if (((!array127.GetType().GetElementType().IsInstanceOfType(obj131)) ? null : obj131) == null)
										{
											break;
										}
									}
									array127[197] = instance131;
									global::MessagePack.Decoders.IBytesDecoder[] array128 = bytesDecoders;
									if (array128 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBytesDecoder instance132 = global::MessagePack.Decoders.Bin32Bytes.Instance;
									if (instance132 != null)
									{
										object obj132 = instance132;
										if (((!array128.GetType().GetElementType().IsInstanceOfType(obj132)) ? null : obj132) == null)
										{
											break;
										}
									}
									array128[198] = instance132;
									global::MessagePack.Decoders.IBytesSegmentDecoder[] array129 = bytesSegmentDecoders;
									if (array129 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBytesSegmentDecoder instance133 = global::MessagePack.Decoders.Bin8BytesSegment.Instance;
									if (instance133 != null)
									{
										object obj133 = instance133;
										if (((!array129.GetType().GetElementType().IsInstanceOfType(obj133)) ? null : obj133) == null)
										{
											break;
										}
									}
									array129[196] = instance133;
									global::MessagePack.Decoders.IBytesSegmentDecoder[] array130 = bytesSegmentDecoders;
									if (array130 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBytesSegmentDecoder instance134 = global::MessagePack.Decoders.Bin16BytesSegment.Instance;
									if (instance134 != null)
									{
										object obj134 = instance134;
										if (((!array130.GetType().GetElementType().IsInstanceOfType(obj134)) ? null : obj134) == null)
										{
											break;
										}
									}
									array130[197] = instance134;
									global::MessagePack.Decoders.IBytesSegmentDecoder[] array131 = bytesSegmentDecoders;
									if (array131 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IBytesSegmentDecoder instance135 = global::MessagePack.Decoders.Bin32BytesSegment.Instance;
									if (instance135 != null)
									{
										object obj135 = instance135;
										if (((!array131.GetType().GetElementType().IsInstanceOfType(obj135)) ? null : obj135) == null)
										{
											break;
										}
									}
									array131[198] = instance135;
									global::MessagePack.Decoders.IReadNextDecoder[] array132 = readNextDecoders;
									if (array132 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance136 = global::MessagePack.Decoders.ReadNextBin8.Instance;
									if (instance136 != null)
									{
										object obj136 = instance136;
										if (((!array132.GetType().GetElementType().IsInstanceOfType(obj136)) ? null : obj136) == null)
										{
											break;
										}
									}
									array132[196] = instance136;
									global::MessagePack.Decoders.IReadNextDecoder[] array133 = readNextDecoders;
									if (array133 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance137 = global::MessagePack.Decoders.ReadNextBin16.Instance;
									if (instance137 != null)
									{
										object obj137 = instance137;
										if (((!array133.GetType().GetElementType().IsInstanceOfType(obj137)) ? null : obj137) == null)
										{
											break;
										}
									}
									array133[197] = instance137;
									global::MessagePack.Decoders.IReadNextDecoder[] array134 = readNextDecoders;
									if (array134 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance138 = global::MessagePack.Decoders.ReadNextBin32.Instance;
									if (instance138 != null)
									{
										object obj138 = instance138;
										if (((!array134.GetType().GetElementType().IsInstanceOfType(obj138)) ? null : obj138) == null)
										{
											break;
										}
									}
									array134[198] = instance138;
									global::MessagePack.Decoders.IExtDecoder[] array135 = extDecoders;
									if (array135 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtDecoder instance139 = global::MessagePack.Decoders.FixExt1.Instance;
									if (instance139 != null)
									{
										object obj139 = instance139;
										if (((!array135.GetType().GetElementType().IsInstanceOfType(obj139)) ? null : obj139) == null)
										{
											break;
										}
									}
									array135[212] = instance139;
									global::MessagePack.Decoders.IExtDecoder[] array136 = extDecoders;
									if (array136 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtDecoder instance140 = global::MessagePack.Decoders.FixExt2.Instance;
									if (instance140 != null)
									{
										object obj140 = instance140;
										if (((!array136.GetType().GetElementType().IsInstanceOfType(obj140)) ? null : obj140) == null)
										{
											break;
										}
									}
									array136[213] = instance140;
									global::MessagePack.Decoders.IExtDecoder[] array137 = extDecoders;
									if (array137 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtDecoder instance141 = global::MessagePack.Decoders.FixExt4.Instance;
									if (instance141 != null)
									{
										object obj141 = instance141;
										if (((!array137.GetType().GetElementType().IsInstanceOfType(obj141)) ? null : obj141) == null)
										{
											break;
										}
									}
									array137[214] = instance141;
									global::MessagePack.Decoders.IExtDecoder[] array138 = extDecoders;
									if (array138 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtDecoder instance142 = global::MessagePack.Decoders.FixExt8.Instance;
									if (instance142 != null)
									{
										object obj142 = instance142;
										if (((!array138.GetType().GetElementType().IsInstanceOfType(obj142)) ? null : obj142) == null)
										{
											break;
										}
									}
									array138[215] = instance142;
									global::MessagePack.Decoders.IExtDecoder[] array139 = extDecoders;
									if (array139 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtDecoder instance143 = global::MessagePack.Decoders.FixExt16.Instance;
									if (instance143 != null)
									{
										object obj143 = instance143;
										if (((!array139.GetType().GetElementType().IsInstanceOfType(obj143)) ? null : obj143) == null)
										{
											break;
										}
									}
									array139[216] = instance143;
									global::MessagePack.Decoders.IExtDecoder[] array140 = extDecoders;
									if (array140 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtDecoder instance144 = global::MessagePack.Decoders.Ext8.Instance;
									if (instance144 != null)
									{
										object obj144 = instance144;
										if (((!array140.GetType().GetElementType().IsInstanceOfType(obj144)) ? null : obj144) == null)
										{
											break;
										}
									}
									array140[199] = instance144;
									global::MessagePack.Decoders.IExtDecoder[] array141 = extDecoders;
									if (array141 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtDecoder instance145 = global::MessagePack.Decoders.Ext16.Instance;
									if (instance145 != null)
									{
										object obj145 = instance145;
										if (((!array141.GetType().GetElementType().IsInstanceOfType(obj145)) ? null : obj145) == null)
										{
											break;
										}
									}
									array141[200] = instance145;
									global::MessagePack.Decoders.IExtDecoder[] array142 = extDecoders;
									if (array142 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtDecoder instance146 = global::MessagePack.Decoders.Ext32.Instance;
									if (instance146 != null)
									{
										object obj146 = instance146;
										if (((!array142.GetType().GetElementType().IsInstanceOfType(obj146)) ? null : obj146) == null)
										{
											break;
										}
									}
									array142[201] = instance146;
									global::MessagePack.Decoders.IExtHeaderDecoder[] array143 = extHeaderDecoders;
									if (array143 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtHeaderDecoder instance147 = global::MessagePack.Decoders.FixExt1Header.Instance;
									if (instance147 != null)
									{
										object obj147 = instance147;
										if (((!array143.GetType().GetElementType().IsInstanceOfType(obj147)) ? null : obj147) == null)
										{
											break;
										}
									}
									array143[212] = instance147;
									global::MessagePack.Decoders.IExtHeaderDecoder[] array144 = extHeaderDecoders;
									if (array144 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtHeaderDecoder instance148 = global::MessagePack.Decoders.FixExt2Header.Instance;
									if (instance148 != null)
									{
										object obj148 = instance148;
										if (((!array144.GetType().GetElementType().IsInstanceOfType(obj148)) ? null : obj148) == null)
										{
											break;
										}
									}
									array144[213] = instance148;
									global::MessagePack.Decoders.IExtHeaderDecoder[] array145 = extHeaderDecoders;
									if (array145 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtHeaderDecoder instance149 = global::MessagePack.Decoders.FixExt4Header.Instance;
									if (instance149 != null)
									{
										object obj149 = instance149;
										if (((!array145.GetType().GetElementType().IsInstanceOfType(obj149)) ? null : obj149) == null)
										{
											break;
										}
									}
									array145[214] = instance149;
									global::MessagePack.Decoders.IExtHeaderDecoder[] array146 = extHeaderDecoders;
									if (array146 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtHeaderDecoder instance150 = global::MessagePack.Decoders.FixExt8Header.Instance;
									if (instance150 != null)
									{
										object obj150 = instance150;
										if (((!array146.GetType().GetElementType().IsInstanceOfType(obj150)) ? null : obj150) == null)
										{
											break;
										}
									}
									array146[215] = instance150;
									global::MessagePack.Decoders.IExtHeaderDecoder[] array147 = extHeaderDecoders;
									if (array147 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtHeaderDecoder instance151 = global::MessagePack.Decoders.FixExt16Header.Instance;
									if (instance151 != null)
									{
										object obj151 = instance151;
										if (((!array147.GetType().GetElementType().IsInstanceOfType(obj151)) ? null : obj151) == null)
										{
											break;
										}
									}
									array147[216] = instance151;
									global::MessagePack.Decoders.IExtHeaderDecoder[] array148 = extHeaderDecoders;
									if (array148 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtHeaderDecoder instance152 = global::MessagePack.Decoders.Ext8Header.Instance;
									if (instance152 != null)
									{
										object obj152 = instance152;
										if (((!array148.GetType().GetElementType().IsInstanceOfType(obj152)) ? null : obj152) == null)
										{
											break;
										}
									}
									array148[199] = instance152;
									global::MessagePack.Decoders.IExtHeaderDecoder[] array149 = extHeaderDecoders;
									if (array149 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtHeaderDecoder instance153 = global::MessagePack.Decoders.Ext16Header.Instance;
									if (instance153 != null)
									{
										object obj153 = instance153;
										if (((!array149.GetType().GetElementType().IsInstanceOfType(obj153)) ? null : obj153) == null)
										{
											break;
										}
									}
									array149[200] = instance153;
									global::MessagePack.Decoders.IExtHeaderDecoder[] array150 = extHeaderDecoders;
									if (array150 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IExtHeaderDecoder instance154 = global::MessagePack.Decoders.Ext32Header.Instance;
									if (instance154 != null)
									{
										object obj154 = instance154;
										if (((!array150.GetType().GetElementType().IsInstanceOfType(obj154)) ? null : obj154) == null)
										{
											break;
										}
									}
									array150[201] = instance154;
									global::MessagePack.Decoders.IReadNextDecoder[] array151 = readNextDecoders;
									if (array151 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance155 = global::MessagePack.Decoders.ReadNext3.Instance;
									if (instance155 != null)
									{
										object obj155 = instance155;
										if (((!array151.GetType().GetElementType().IsInstanceOfType(obj155)) ? null : obj155) == null)
										{
											break;
										}
									}
									array151[212] = instance155;
									global::MessagePack.Decoders.IReadNextDecoder[] array152 = readNextDecoders;
									if (array152 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance156 = global::MessagePack.Decoders.ReadNext4.Instance;
									if (instance156 != null)
									{
										object obj156 = instance156;
										if (((!array152.GetType().GetElementType().IsInstanceOfType(obj156)) ? null : obj156) == null)
										{
											break;
										}
									}
									array152[213] = instance156;
									global::MessagePack.Decoders.IReadNextDecoder[] array153 = readNextDecoders;
									if (array153 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance157 = global::MessagePack.Decoders.ReadNext6.Instance;
									if (instance157 != null)
									{
										object obj157 = instance157;
										if (((!array153.GetType().GetElementType().IsInstanceOfType(obj157)) ? null : obj157) == null)
										{
											break;
										}
									}
									array153[214] = instance157;
									global::MessagePack.Decoders.IReadNextDecoder[] array154 = readNextDecoders;
									if (array154 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance158 = global::MessagePack.Decoders.ReadNext10.Instance;
									if (instance158 != null)
									{
										object obj158 = instance158;
										if (((!array154.GetType().GetElementType().IsInstanceOfType(obj158)) ? null : obj158) == null)
										{
											break;
										}
									}
									array154[215] = instance158;
									global::MessagePack.Decoders.IReadNextDecoder[] array155 = readNextDecoders;
									if (array155 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance159 = global::MessagePack.Decoders.ReadNext18.Instance;
									if (instance159 != null)
									{
										object obj159 = instance159;
										if (((!array155.GetType().GetElementType().IsInstanceOfType(obj159)) ? null : obj159) == null)
										{
											break;
										}
									}
									array155[216] = instance159;
									global::MessagePack.Decoders.IReadNextDecoder[] array156 = readNextDecoders;
									if (array156 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance160 = global::MessagePack.Decoders.ReadNextExt8.Instance;
									if (instance160 != null)
									{
										object obj160 = instance160;
										if (((!array156.GetType().GetElementType().IsInstanceOfType(obj160)) ? null : obj160) == null)
										{
											break;
										}
									}
									array156[199] = instance160;
									global::MessagePack.Decoders.IReadNextDecoder[] array157 = readNextDecoders;
									if (array157 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance161 = global::MessagePack.Decoders.ReadNextExt16.Instance;
									if (instance161 != null)
									{
										object obj161 = instance161;
										if (((!array157.GetType().GetElementType().IsInstanceOfType(obj161)) ? null : obj161) == null)
										{
											break;
										}
									}
									array157[200] = instance161;
									global::MessagePack.Decoders.IReadNextDecoder[] array158 = readNextDecoders;
									if (array158 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IReadNextDecoder instance162 = global::MessagePack.Decoders.ReadNextExt32.Instance;
									if (instance162 != null)
									{
										object obj162 = instance162;
										if (((!array158.GetType().GetElementType().IsInstanceOfType(obj162)) ? null : obj162) == null)
										{
											break;
										}
									}
									array158[201] = instance162;
									global::MessagePack.Decoders.IDateTimeDecoder[] array159 = dateTimeDecoders;
									if (array159 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IDateTimeDecoder instance163 = global::MessagePack.Decoders.FixExt4DateTime.Instance;
									if (instance163 != null)
									{
										object obj163 = instance163;
										if (((!array159.GetType().GetElementType().IsInstanceOfType(obj163)) ? null : obj163) == null)
										{
											break;
										}
									}
									array159[214] = instance163;
									global::MessagePack.Decoders.IDateTimeDecoder[] array160 = dateTimeDecoders;
									if (array160 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IDateTimeDecoder instance164 = global::MessagePack.Decoders.FixExt8DateTime.Instance;
									if (instance164 != null)
									{
										object obj164 = instance164;
										if (((!array160.GetType().GetElementType().IsInstanceOfType(obj164)) ? null : obj164) == null)
										{
											break;
										}
									}
									array160[215] = instance164;
									global::MessagePack.Decoders.IDateTimeDecoder[] array161 = dateTimeDecoders;
									if (array161 == null)
									{
										throw new global::System.NullReferenceException();
									}
									global::MessagePack.Decoders.IDateTimeDecoder instance165 = global::MessagePack.Decoders.Ext8DateTime.Instance;
									if (instance165 != null)
									{
										object obj165 = instance165;
										if (((!array161.GetType().GetElementType().IsInstanceOfType(obj165)) ? null : obj165) == null)
										{
											break;
										}
										array161[199] = instance165;
									}
									else
									{
										array161[199] = instance165;
									}
									return;
								}
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				break;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		public static void EnsureCapacity(ref byte[] bytes, int offset, int appendLength)
		{
			byte[] array = bytes;
			if (array != null)
			{
				int num = array.Length;
				if (appendLength + offset <= num)
				{
					return;
				}
				int newSize;
				if (appendLength + offset > 255)
				{
					if (num == 2147483591)
					{
						throw new global::System.InvalidOperationException("byte[] size reached maximum size of array(0x7FFFFFC7), can not write to single byte[]. Details: https://msdn.microsoft.com/en-us/library/system.array");
					}
					newSize = (((num & 0x7FFFFFFF) << 1 < 0) ? 2147483591 : ((appendLength + offset >= (num & 0x7FFFFFFF) << 1) ? (appendLength + offset) : ((num & 0x7FFFFFFF) << 1)));
				}
				else
				{
					newSize = 256;
				}
				FastResize(ref bytes, newSize);
			}
			else
			{
				bytes = new byte[appendLength + offset];
			}
		}

		public static void FastResize(ref byte[] array, int newSize)
		{
			if ((uint)newSize >> 31 << 31 == 0)
			{
				byte[] array2 = array;
				byte[] array3;
				if (array2 != null)
				{
					if (array2.Length == newSize)
					{
						return;
					}
					array3 = new byte[newSize];
					int num = array2.Length;
					global::System.Buffer.BlockCopy(array2, 0, array3, 0, (num <= newSize) ? num : newSize);
				}
				else
				{
					array3 = new byte[newSize];
				}
				array = array3;
				return;
			}
			throw new global::System.ArgumentOutOfRangeException("newSize");
		}

		public static byte[] FastCloneWithResize(byte[] array, int newSize)
		{
			if ((uint)newSize >> 31 << 31 == 0)
			{
				byte[] array2 = new byte[newSize];
				if (array != null)
				{
					int num = array.Length;
					global::System.Buffer.BlockCopy(array, 0, array2, 0, (num <= newSize) ? num : newSize);
				}
				return array2;
			}
			throw new global::System.ArgumentOutOfRangeException("newSize");
		}

		public static MessagePackType GetMessagePackType(byte[] bytes, int offset)
		{
			return MessagePackCode.ToMessagePackType(bytes[offset]);
		}

		public static int ReadNext(byte[] bytes, int offset)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IReadNextDecoder[] array = readNextDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset);
		}

		public static int ReadNextBlock(byte[] bytes, int offset)
		{
			MessagePackType messagePackType = GetMessagePackType(bytes, offset);
			if (messagePackType != MessagePackType.Array)
			{
				if (messagePackType == MessagePackType.Map)
				{
					int num = ReadMapHeader(bytes, offset, out var readSize);
					if (num >= 1)
					{
						int num2 = readSize + offset;
						int num3;
						int num4;
						while (true)
						{
							num3 = ReadNextBlock(bytes, num2);
							num4 = ReadNextBlock(bytes, num3 + num2);
							if (num == 1)
							{
								break;
							}
							num2 = num4 + (num3 + num2);
							num += -1;
						}
						return num4 + (num3 + num2) - offset;
					}
					return readSize + offset - offset;
				}
				return ReadNext(bytes, offset);
			}
			int num5 = ReadArrayHeader(bytes, offset, out var readSize2);
			if (num5 >= 1)
			{
				int num6 = readSize2 + offset;
				int num7;
				while (true)
				{
					num7 = ReadNextBlock(bytes, num6);
					if (num5 == 1)
					{
						break;
					}
					num6 = num7 + num6;
					num5 += -1;
				}
				return num7 + num6 - offset;
			}
			return readSize2 + offset - offset;
		}

		public static int WriteNil(ref byte[] bytes, int offset)
		{
			EnsureCapacity(ref bytes, offset, 1);
			bytes[offset] = 192;
			return 1;
		}

		public static Nil ReadNil(byte[] bytes, int offset, out int readSize)
		{
			byte b = bytes[offset];
			if (b == 192)
			{
				readSize = 1;
				return Nil.Default;
			}
			throw new global::System.InvalidOperationException($"code is invalid. code:{b} format:{MessagePackCode.ToFormatName(bytes[offset])}");
		}

		public static bool IsNil(byte[] bytes, int offset)
		{
			return bytes[offset] == 192;
		}

		public static int WriteRaw(ref byte[] bytes, int offset, byte[] rawMessagePackBlock)
		{
			EnsureCapacity(ref bytes, offset, rawMessagePackBlock.Length);
			global::System.Buffer.BlockCopy(rawMessagePackBlock, 0, bytes, offset, rawMessagePackBlock.Length);
			return rawMessagePackBlock.Length;
		}

		public static int WriteFixedMapHeaderUnsafe(ref byte[] bytes, int offset, int count)
		{
			EnsureCapacity(ref bytes, offset, 1);
			bytes[offset] = (byte)((byte)(count & 0xFF) | (byte)0x80);
			return 1;
		}

		public static int WriteMapHeader(ref byte[] bytes, int offset, int count)
		{
			return WriteMapHeader(ref bytes, offset, (uint)count);
		}

		public static int WriteMapHeader(ref byte[] bytes, int offset, uint count)
		{
			byte[] array;
			long num;
			byte b;
			int result;
			if (count <= 15)
			{
				EnsureCapacity(ref bytes, offset, 1);
				array = bytes;
				if ((uint)offset >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)offset;
				b = (byte)((byte)(count & 0xFF) | (byte)0x80);
				result = 1;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if (count >> 16 == 0)
				{
					EnsureCapacity(ref bytes, offset, 3);
					bytes[offset] = 222;
					bytes[offset + 1] = (byte)((count >> 8) & 0xFF);
					array = bytes;
					if ((uint)(offset + 2) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 2);
					b = (byte)(count & 0xFF);
					result = 3;
				}
				else
				{
					EnsureCapacity(ref bytes, offset, 5);
					bytes[offset] = 223;
					bytes[offset + 1] = (byte)(count >> 24);
					bytes[offset + 2] = (byte)((count >> 16) & 0xFF);
					bytes[offset + 3] = (byte)((count >> 8) & 0xFF);
					array = bytes;
					if ((uint)(offset + 4) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 4);
					b = (byte)(count & 0xFF);
					result = 5;
				}
			}
			array[(nint)num] = b;
			return result;
		}

		public static int WriteMapHeaderForceMap32Block(ref byte[] bytes, int offset, uint count)
		{
			EnsureCapacity(ref bytes, offset, 5);
			bytes[offset] = 223;
			bytes[offset + 1] = (byte)(count >> 24);
			bytes[offset + 2] = (byte)((count >> 16) & 0xFF);
			bytes[offset + 3] = (byte)((count >> 8) & 0xFF);
			bytes[offset + 4] = (byte)(count & 0xFF);
			return 5;
		}

		public static int ReadMapHeader(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IMapHeaderDecoder[] array = mapHeaderDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			uint num = array[b].Read(bytes, offset, out readSize);
			if (num >> 31 << 31 == 0)
			{
				return (int)num;
			}
			throw new global::System.OverflowException();
		}

		public static uint ReadMapHeaderRaw(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IMapHeaderDecoder[] array = mapHeaderDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int GetArrayHeaderLength(int count)
		{
			if (count >= 16)
			{
				return (count < 65536) ? 3 : 5;
			}
			return 1;
		}

		public static int WriteFixedArrayHeaderUnsafe(ref byte[] bytes, int offset, int count)
		{
			EnsureCapacity(ref bytes, offset, 1);
			bytes[offset] = (byte)((byte)(count & 0xFF) | (byte)0x90);
			return 1;
		}

		public static int WriteArrayHeader(ref byte[] bytes, int offset, int count)
		{
			return WriteArrayHeader(ref bytes, offset, (uint)count);
		}

		public static int WriteArrayHeader(ref byte[] bytes, int offset, uint count)
		{
			byte[] array;
			long num;
			byte b;
			int result;
			if (count <= 15)
			{
				EnsureCapacity(ref bytes, offset, 1);
				array = bytes;
				if ((uint)offset >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)offset;
				b = (byte)((byte)(count & 0xFF) | (byte)0x90);
				result = 1;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if (count >> 16 == 0)
				{
					EnsureCapacity(ref bytes, offset, 3);
					bytes[offset] = 220;
					bytes[offset + 1] = (byte)((count >> 8) & 0xFF);
					array = bytes;
					if ((uint)(offset + 2) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 2);
					b = (byte)(count & 0xFF);
					result = 3;
				}
				else
				{
					EnsureCapacity(ref bytes, offset, 5);
					bytes[offset] = 221;
					bytes[offset + 1] = (byte)(count >> 24);
					bytes[offset + 2] = (byte)((count >> 16) & 0xFF);
					bytes[offset + 3] = (byte)((count >> 8) & 0xFF);
					array = bytes;
					if ((uint)(offset + 4) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 4);
					b = (byte)(count & 0xFF);
					result = 5;
				}
			}
			array[(nint)num] = b;
			return result;
		}

		public static int WriteArrayHeaderForceArray32Block(ref byte[] bytes, int offset, uint count)
		{
			EnsureCapacity(ref bytes, offset, 5);
			bytes[offset] = 221;
			bytes[offset + 1] = (byte)(count >> 24);
			bytes[offset + 2] = (byte)((count >> 16) & 0xFF);
			bytes[offset + 3] = (byte)((count >> 8) & 0xFF);
			bytes[offset + 4] = (byte)(count & 0xFF);
			return 5;
		}

		public static int ReadArrayHeader(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IArrayHeaderDecoder[] array = arrayHeaderDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			uint num = array[b].Read(bytes, offset, out readSize);
			if (num >> 31 << 31 == 0)
			{
				return (int)num;
			}
			throw new global::System.OverflowException();
		}

		public static uint ReadArrayHeaderRaw(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IArrayHeaderDecoder[] array = arrayHeaderDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteBoolean(ref byte[] bytes, int offset, bool value)
		{
			EnsureCapacity(ref bytes, offset, 1);
			bytes[offset] = (byte)(value ? 195 : 194);
			return 1;
		}

		public static bool ReadBoolean(byte[] bytes, int offset, out int readSize)
		{
			readSize = 1;
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IBooleanDecoder[] array = booleanDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read();
		}

		public static int WriteByte(ref byte[] bytes, int offset, byte value)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			byte[] array;
			long num;
			int result;
			if ((byte)((uint)value >> (7 & 7)) << 7 != 0)
			{
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 204;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			else
			{
				EnsureCapacity(ref bytes, offset, 1);
				array = bytes;
				if ((uint)offset >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)offset;
				result = 1;
			}
			array[(nint)num] = value;
			return result;
		}

		public static int WriteByteForceByteBlock(ref byte[] bytes, int offset, byte value)
		{
			EnsureCapacity(ref bytes, offset, 2);
			bytes[offset] = 204;
			bytes[offset + 1] = value;
			return 2;
		}

		public static byte ReadByte(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IByteDecoder[] array = byteDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteBytes(ref byte[] bytes, int offset, byte[] value)
		{
			if (value != null)
			{
				return WriteBytes(ref bytes, offset, value, 0, value.Length);
			}
			int num = WriteNil(ref bytes, offset);
			return 1;
		}

		public static int WriteBytes(ref byte[] dest, int dstOffset, byte[] src, int srcOffset, int count)
		{
			int result;
			if (src != null)
			{
				byte[] dst;
				int dstOffset2;
				if (count > 255)
				{
					if (count >= 65536)
					{
						EnsureCapacity(ref dest, dstOffset, count + 5);
						dest[dstOffset] = 198;
						dest[dstOffset + 1] = (byte)((uint)count >> 24);
						dest[dstOffset + 2] = (byte)(((uint)count >> 16) & 0xFF);
						dest[dstOffset + 3] = (byte)(((uint)count >> 8) & 0xFF);
						dest[dstOffset + 4] = (byte)(count & 0xFF);
						dst = dest;
						dstOffset2 = dstOffset + 5;
						result = count + 5;
					}
					else
					{
						EnsureCapacity(ref dest, dstOffset, count + 3);
						dest[dstOffset] = 197;
						dest[dstOffset + 1] = (byte)(((uint)count >> 8) & 0xFF);
						dest[dstOffset + 2] = (byte)(count & 0xFF);
						dst = dest;
						dstOffset2 = dstOffset + 3;
						result = count + 3;
					}
				}
				else
				{
					EnsureCapacity(ref dest, dstOffset, count + 2);
					dest[dstOffset] = 196;
					dest[dstOffset + 1] = (byte)(count & 0xFF);
					dst = dest;
					dstOffset2 = dstOffset + 2;
					result = count + 2;
				}
				global::System.Buffer.BlockCopy(src, srcOffset, dst, dstOffset2, count);
			}
			else
			{
				int num = WriteNil(ref dest, dstOffset);
				result = 1;
			}
			return result;
		}

		public static byte[] ReadBytes(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IBytesDecoder[] array = bytesDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static global::System.ArraySegment<byte> ReadBytesSegment(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IBytesSegmentDecoder[] array = bytesSegmentDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteSByte(ref byte[] bytes, int offset, sbyte value)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			byte[] array;
			long num;
			int result;
			if (-33 < value)
			{
				EnsureCapacity(ref bytes, offset, 1);
				array = bytes;
				if ((uint)offset >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)offset;
				result = 1;
			}
			else
			{
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 208;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			array[(nint)num] = (byte)value;
			return result;
		}

		public static int WriteSByteForceSByteBlock(ref byte[] bytes, int offset, sbyte value)
		{
			EnsureCapacity(ref bytes, offset, 2);
			bytes[offset] = 208;
			bytes[offset + 1] = (byte)value;
			return 2;
		}

		public static sbyte ReadSByte(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.ISByteDecoder[] array = sbyteDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteSingle(ref byte[] bytes, int offset, float value)
		{
			EnsureCapacity(ref bytes, offset, 5);
			bytes[offset] = 202;
			bytes[offset + 1] = (byte)((uint)global::System.BitConverter.SingleToInt32Bits(value) >> 24);
			bytes[offset + 2] = (byte)(((uint)global::System.BitConverter.SingleToInt32Bits(value) >> 16) & 0xFF);
			bytes[offset + 3] = (byte)(((uint)global::System.BitConverter.SingleToInt32Bits(value) >> 8) & 0xFF);
			bytes[offset + 4] = (byte)(global::System.BitConverter.SingleToInt32Bits(value) & 0xFF);
			return 5;
		}

		public static float ReadSingle(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.ISingleDecoder[] array = singleDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteDouble(ref byte[] bytes, int offset, double value)
		{
			EnsureCapacity(ref bytes, offset, 9);
			bytes[offset] = 203;
			bytes[offset + 1] = (byte)((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 56);
			bytes[offset + 2] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 48) & 0xFFL);
			bytes[offset + 3] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 40) & 0xFFL);
			bytes[offset + 4] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 32) & 0xFFL);
			bytes[offset + 5] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 24) & 0xFFL);
			bytes[offset + 6] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 16) & 0xFFL);
			bytes[offset + 7] = (byte)(((ulong)global::System.BitConverter.DoubleToInt64Bits(value) >> 8) & 0xFFL);
			bytes[offset + 8] = (byte)(global::System.BitConverter.DoubleToInt64Bits(value) & 0xFFL);
			return 9;
		}

		public static double ReadDouble(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IDoubleDecoder[] array = doubleDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteInt16(ref byte[] bytes, int offset, short value)
		{
			byte b;
			byte[] array;
			long num;
			int result;
			if ((ushort)(short)((uint)(ushort)value >> (0xF & 0xF)) << 15 == 0)
			{
				if (value <= 127)
				{
					goto IL_038f;
				}
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if (value > 255)
				{
					EnsureCapacity(ref bytes, offset, 3);
					if ((uint)offset >= (uint)bytes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					b = 205;
					goto IL_01b6;
				}
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 204;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			else
			{
				if (-32 <= value)
				{
					goto IL_038f;
				}
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if (-128 > value)
				{
					EnsureCapacity(ref bytes, offset, 3);
					if ((uint)offset >= (uint)bytes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					b = 209;
					goto IL_01b6;
				}
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 208;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			goto IL_03ec;
			IL_038f:
			EnsureCapacity(ref bytes, offset, 1);
			array = bytes;
			if ((uint)offset >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)offset;
			result = 1;
			goto IL_03ec;
			IL_01b6:
			bytes[offset] = b;
			byte[] array2 = bytes;
			int num2 = array2.Length;
			array2[offset + 1] = (byte)(ushort)(short)((uint)(ushort)value >> (8 & 0xF));
			array = bytes;
			if ((uint)(offset + 2) >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)(offset + 2);
			result = 3;
			IL_03ec:
			array[(nint)num] = (byte)(ushort)(short)((ushort)value & (ushort)0xFF);
			return result;
		}

		public static int WriteInt16ForceInt16Block(ref byte[] bytes, int offset, short value)
		{
			EnsureCapacity(ref bytes, offset, 3);
			bytes[offset] = 209;
			byte[] array = bytes;
			int num = array.Length;
			array[offset + 1] = (byte)(ushort)(short)((uint)(ushort)value >> (8 & 0xF));
			bytes[offset + 2] = (byte)(ushort)(short)((ushort)value & (ushort)0xFF);
			return 3;
		}

		public static short ReadInt16(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IInt16Decoder[] array = int16Decoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WritePositiveFixedIntUnsafe(ref byte[] bytes, int offset, int value)
		{
			EnsureCapacity(ref bytes, offset, 1);
			bytes[offset] = (byte)(value & 0xFF);
			return 1;
		}

		public static int WriteInt32(ref byte[] bytes, int offset, int value)
		{
			byte b;
			byte[] array;
			long num;
			int result;
			if ((uint)value >> 31 << 31 == 0)
			{
				if (value <= 127)
				{
					goto IL_051d;
				}
				if (value > 255)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
					if (value >= 65536)
					{
						EnsureCapacity(ref bytes, offset, 5);
						if ((uint)offset >= (uint)bytes.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						b = 206;
						goto IL_021e;
					}
					EnsureCapacity(ref bytes, offset, 3);
					bytes[offset] = 205;
					goto IL_038d;
				}
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 204;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			else
			{
				if (value >= -32)
				{
					goto IL_051d;
				}
				if (value < -128)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
					if (value < -32768)
					{
						EnsureCapacity(ref bytes, offset, 5);
						if ((uint)offset >= (uint)bytes.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						b = 210;
						goto IL_021e;
					}
					EnsureCapacity(ref bytes, offset, 3);
					bytes[offset] = 209;
					goto IL_038d;
				}
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 208;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			goto IL_057a;
			IL_021e:
			bytes[offset] = b;
			bytes[offset + 1] = (byte)((uint)value >> 24);
			bytes[offset + 2] = (byte)(((uint)value >> 16) & 0xFF);
			bytes[offset + 3] = (byte)(((uint)value >> 8) & 0xFF);
			array = bytes;
			if ((uint)(offset + 4) >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)(offset + 4);
			result = 5;
			IL_057a:
			array[(nint)num] = (byte)(value & 0xFF);
			return result;
			IL_051d:
			EnsureCapacity(ref bytes, offset, 1);
			array = bytes;
			if ((uint)offset >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)offset;
			result = 1;
			goto IL_057a;
			IL_038d:
			bytes[offset + 1] = (byte)(((uint)value >> 8) & 0xFF);
			array = bytes;
			if ((uint)(offset + 2) >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)(offset + 2);
			result = 3;
			goto IL_057a;
		}

		public static int WriteInt32ForceInt32Block(ref byte[] bytes, int offset, int value)
		{
			EnsureCapacity(ref bytes, offset, 5);
			bytes[offset] = 210;
			bytes[offset + 1] = (byte)((uint)value >> 24);
			bytes[offset + 2] = (byte)(((uint)value >> 16) & 0xFF);
			bytes[offset + 3] = (byte)(((uint)value >> 8) & 0xFF);
			bytes[offset + 4] = (byte)(value & 0xFF);
			return 5;
		}

		public static int ReadInt32(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IInt32Decoder[] array = int32Decoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteInt64(ref byte[] bytes, int offset, long value)
		{
			byte b;
			byte[] array;
			long num;
			int result;
			if ((ulong)value >> 63 << 63 == 0L)
			{
				if (value <= 127L)
				{
					goto IL_0852;
				}
				if (value > 255L)
				{
					if (value >= 65536L)
					{
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
						if (value > 4294967295L)
						{
							EnsureCapacity(ref bytes, offset, 9);
							if ((uint)offset >= (uint)bytes.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							b = 207;
							goto IL_02c9;
						}
						EnsureCapacity(ref bytes, offset, 5);
						bytes[offset] = 206;
						goto IL_0558;
					}
					EnsureCapacity(ref bytes, offset, 3);
					bytes[offset] = 205;
					goto IL_06be;
				}
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 204;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			else
			{
				if (value >= -32L)
				{
					goto IL_0852;
				}
				if (value < -128L)
				{
					if (value < -32768L)
					{
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
						if (value < -2147483648L)
						{
							EnsureCapacity(ref bytes, offset, 9);
							if ((uint)offset >= (uint)bytes.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							b = 211;
							goto IL_02c9;
						}
						EnsureCapacity(ref bytes, offset, 5);
						bytes[offset] = 210;
						goto IL_0558;
					}
					EnsureCapacity(ref bytes, offset, 3);
					bytes[offset] = 209;
					goto IL_06be;
				}
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 208;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			goto IL_08af;
			IL_06be:
			bytes[offset + 1] = (byte)(((ulong)value >> 8) & 0xFFL);
			array = bytes;
			if ((uint)(offset + 2) >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)(offset + 2);
			result = 3;
			IL_08af:
			array[(nint)num] = (byte)(value & 0xFFL);
			return result;
			IL_0852:
			EnsureCapacity(ref bytes, offset, 1);
			array = bytes;
			if ((uint)offset >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)offset;
			result = 1;
			goto IL_08af;
			IL_02c9:
			bytes[offset] = b;
			bytes[offset + 1] = (byte)((ulong)value >> 56);
			bytes[offset + 2] = (byte)(((ulong)value >> 48) & 0xFFL);
			bytes[offset + 3] = (byte)(((ulong)value >> 40) & 0xFFL);
			bytes[offset + 4] = (byte)(((ulong)value >> 32) & 0xFFL);
			bytes[offset + 5] = (byte)(((ulong)value >> 24) & 0xFFL);
			bytes[offset + 6] = (byte)(((ulong)value >> 16) & 0xFFL);
			bytes[offset + 7] = (byte)(((ulong)value >> 8) & 0xFFL);
			array = bytes;
			if ((uint)(offset + 8) >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)(offset + 8);
			result = 9;
			goto IL_08af;
			IL_0558:
			bytes[offset + 1] = (byte)(((ulong)value >> 24) & 0xFFL);
			bytes[offset + 2] = (byte)(((ulong)value >> 16) & 0xFFL);
			bytes[offset + 3] = (byte)(((ulong)value >> 8) & 0xFFL);
			array = bytes;
			if ((uint)(offset + 4) >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)(offset + 4);
			result = 5;
			goto IL_08af;
		}

		public static int WriteInt64ForceInt64Block(ref byte[] bytes, int offset, long value)
		{
			EnsureCapacity(ref bytes, offset, 9);
			bytes[offset] = 211;
			bytes[offset + 1] = (byte)((ulong)value >> 56);
			bytes[offset + 2] = (byte)(((ulong)value >> 48) & 0xFFL);
			bytes[offset + 3] = (byte)(((ulong)value >> 40) & 0xFFL);
			bytes[offset + 4] = (byte)(((ulong)value >> 32) & 0xFFL);
			bytes[offset + 5] = (byte)(((ulong)value >> 24) & 0xFFL);
			bytes[offset + 6] = (byte)(((ulong)value >> 16) & 0xFFL);
			bytes[offset + 7] = (byte)(((ulong)value >> 8) & 0xFFL);
			bytes[offset + 8] = (byte)(value & 0xFFL);
			return 9;
		}

		public static long ReadInt64(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IInt64Decoder[] array = int64Decoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteUInt16(ref byte[] bytes, int offset, ushort value)
		{
			byte[] array2;
			long num2;
			int result;
			if ((uint)value > 127u)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if ((uint)value > 255u)
				{
					EnsureCapacity(ref bytes, offset, 3);
					bytes[offset] = 205;
					byte[] array = bytes;
					int num = array.Length;
					array[offset + 1] = (byte)(ushort)((uint)value >> (8 & 0xF));
					array2 = bytes;
					if ((uint)(offset + 2) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2 = (uint)(offset + 2);
					result = 3;
				}
				else
				{
					EnsureCapacity(ref bytes, offset, 2);
					bytes[offset] = 204;
					array2 = bytes;
					if ((uint)(offset + 1) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2 = (uint)(offset + 1);
					result = 2;
				}
			}
			else
			{
				EnsureCapacity(ref bytes, offset, 1);
				array2 = bytes;
				if ((uint)offset >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num2 = (uint)offset;
				result = 1;
			}
			array2[(nint)num2] = (byte)(ushort)(value & (ushort)0xFF);
			return result;
		}

		public static int WriteUInt16ForceUInt16Block(ref byte[] bytes, int offset, ushort value)
		{
			EnsureCapacity(ref bytes, offset, 3);
			bytes[offset] = 205;
			byte[] array = bytes;
			int num = array.Length;
			array[offset + 1] = (byte)(ushort)((uint)value >> (8 & 0xF));
			bytes[offset + 2] = (byte)(ushort)(value & (ushort)0xFF);
			return 3;
		}

		public static ushort ReadUInt16(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IUInt16Decoder[] array = uint16Decoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteUInt32(ref byte[] bytes, int offset, uint value)
		{
			byte[] array;
			long num;
			int result;
			if (value <= 127)
			{
				EnsureCapacity(ref bytes, offset, 1);
				array = bytes;
				if ((uint)offset >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)offset;
				result = 1;
			}
			else if (value <= 255)
			{
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 204;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if (value >> 16 == 0)
				{
					EnsureCapacity(ref bytes, offset, 3);
					bytes[offset] = 205;
					bytes[offset + 1] = (byte)((value >> 8) & 0xFF);
					array = bytes;
					if ((uint)(offset + 2) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 2);
					result = 3;
				}
				else
				{
					EnsureCapacity(ref bytes, offset, 5);
					bytes[offset] = 206;
					bytes[offset + 1] = (byte)(value >> 24);
					bytes[offset + 2] = (byte)((value >> 16) & 0xFF);
					bytes[offset + 3] = (byte)((value >> 8) & 0xFF);
					array = bytes;
					if ((uint)(offset + 4) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 4);
					result = 5;
				}
			}
			array[(nint)num] = (byte)(value & 0xFF);
			return result;
		}

		public static int WriteUInt32ForceUInt32Block(ref byte[] bytes, int offset, uint value)
		{
			EnsureCapacity(ref bytes, offset, 5);
			bytes[offset] = 206;
			bytes[offset + 1] = (byte)(value >> 24);
			bytes[offset + 2] = (byte)((value >> 16) & 0xFF);
			bytes[offset + 3] = (byte)((value >> 8) & 0xFF);
			bytes[offset + 4] = (byte)(value & 0xFF);
			return 5;
		}

		public static uint ReadUInt32(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IUInt32Decoder[] array = uint32Decoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteUInt64(ref byte[] bytes, int offset, ulong value)
		{
			byte[] array;
			long num;
			int result;
			if (value <= 127L)
			{
				EnsureCapacity(ref bytes, offset, 1);
				array = bytes;
				if ((uint)offset >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)offset;
				result = 1;
			}
			else if (value <= 255L)
			{
				EnsureCapacity(ref bytes, offset, 2);
				bytes[offset] = 204;
				array = bytes;
				if ((uint)(offset + 1) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 1);
				result = 2;
			}
			else if (value >> 16 == 0L)
			{
				EnsureCapacity(ref bytes, offset, 3);
				bytes[offset] = 205;
				bytes[offset + 1] = (byte)((value >> 8) & 0xFFL);
				array = bytes;
				if ((uint)(offset + 2) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 2);
				result = 3;
			}
			else
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if (value >> 32 == 0L)
				{
					EnsureCapacity(ref bytes, offset, 5);
					bytes[offset] = 206;
					bytes[offset + 1] = (byte)((value >> 24) & 0xFFL);
					bytes[offset + 2] = (byte)((value >> 16) & 0xFFL);
					bytes[offset + 3] = (byte)((value >> 8) & 0xFFL);
					array = bytes;
					if ((uint)(offset + 4) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 4);
					result = 5;
				}
				else
				{
					EnsureCapacity(ref bytes, offset, 9);
					bytes[offset] = 207;
					bytes[offset + 1] = (byte)(value >> 56);
					bytes[offset + 2] = (byte)((value >> 48) & 0xFFL);
					bytes[offset + 3] = (byte)((value >> 40) & 0xFFL);
					bytes[offset + 4] = (byte)((value >> 32) & 0xFFL);
					bytes[offset + 5] = (byte)((value >> 24) & 0xFFL);
					bytes[offset + 6] = (byte)((value >> 16) & 0xFFL);
					bytes[offset + 7] = (byte)((value >> 8) & 0xFFL);
					array = bytes;
					if ((uint)(offset + 8) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 8);
					result = 9;
				}
			}
			array[(nint)num] = (byte)(value & 0xFFL);
			return result;
		}

		public static int WriteUInt64ForceUInt64Block(ref byte[] bytes, int offset, ulong value)
		{
			EnsureCapacity(ref bytes, offset, 9);
			bytes[offset] = 207;
			bytes[offset + 1] = (byte)(value >> 56);
			bytes[offset + 2] = (byte)((value >> 48) & 0xFFL);
			bytes[offset + 3] = (byte)((value >> 40) & 0xFFL);
			bytes[offset + 4] = (byte)((value >> 32) & 0xFFL);
			bytes[offset + 5] = (byte)((value >> 24) & 0xFFL);
			bytes[offset + 6] = (byte)((value >> 16) & 0xFFL);
			bytes[offset + 7] = (byte)((value >> 8) & 0xFFL);
			bytes[offset + 8] = (byte)(value & 0xFFL);
			return 9;
		}

		public static ulong ReadUInt64(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IUInt64Decoder[] array = uint64Decoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteChar(ref byte[] bytes, int offset, char value)
		{
			return WriteUInt16(ref bytes, offset, value);
		}

		public static char ReadChar(byte[] bytes, int offset, out int readSize)
		{
			return (char)ReadUInt16(bytes, offset, out readSize);
		}

		public static int WriteFixedStringUnsafe(ref byte[] bytes, int offset, string value, int byteCount)
		{
			EnsureCapacity(ref bytes, offset, byteCount + 1);
			bytes[offset] = (byte)((byte)(byteCount & 0xFF) | (byte)0xA0);
			int num = StringEncoding.UTF8.GetBytes(value, 0, value.Length, bytes, offset + 1);
			return byteCount + 1;
		}

		public static int WriteStringUnsafe(ref byte[] bytes, int offset, string value, int byteCount)
		{
			if (byteCount > 31)
			{
				if (byteCount > 255)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
					if (byteCount >= 65536)
					{
						EnsureCapacity(ref bytes, offset, byteCount + 5);
						bytes[offset] = 219;
						bytes[offset + 1] = (byte)((uint)byteCount >> 24);
						bytes[offset + 2] = (byte)(((uint)byteCount >> 16) & 0xFF);
						bytes[offset + 3] = (byte)(((uint)byteCount >> 8) & 0xFF);
						bytes[offset + 4] = (byte)(byteCount & 0xFF);
						int num = StringEncoding.UTF8.GetBytes(value, 0, value.Length, bytes, offset + 5);
						return byteCount + 5;
					}
					EnsureCapacity(ref bytes, offset, byteCount + 3);
					bytes[offset] = 218;
					bytes[offset + 1] = (byte)(((uint)byteCount >> 8) & 0xFF);
					bytes[offset + 2] = (byte)(byteCount & 0xFF);
					int num2 = StringEncoding.UTF8.GetBytes(value, 0, value.Length, bytes, offset + 3);
					return byteCount + 3;
				}
				EnsureCapacity(ref bytes, offset, byteCount + 2);
				bytes[offset] = 217;
				bytes[offset + 1] = (byte)(byteCount & 0xFF);
				int num3 = StringEncoding.UTF8.GetBytes(value, 0, value.Length, bytes, offset + 2);
				return byteCount + 2;
			}
			EnsureCapacity(ref bytes, offset, byteCount + 1);
			bytes[offset] = (byte)((byte)(byteCount & 0xFF) | (byte)0xA0);
			int num4 = StringEncoding.UTF8.GetBytes(value, 0, value.Length, bytes, offset + 1);
			return byteCount + 1;
		}

		public static int WriteStringBytes(ref byte[] bytes, int offset, byte[] utf8stringBytes)
		{
			int num = utf8stringBytes.Length;
			byte[] array;
			long num2;
			int num3;
			uint result;
			byte b;
			if (num > 31)
			{
				if (num > 255)
				{
					global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
					if (num >= 65536)
					{
						EnsureCapacity(ref bytes, offset, num + 5);
						bytes[offset] = 219;
						bytes[offset + 1] = (byte)((uint)num >> 24);
						bytes[offset + 2] = (byte)(((uint)num >> 16) & 0xFF);
						bytes[offset + 3] = (byte)(((uint)num >> 8) & 0xFF);
						array = bytes;
						if ((uint)(offset + 4) >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num2 = (uint)(offset + 4);
						num3 = 5;
						result = (uint)(num + 5);
					}
					else
					{
						EnsureCapacity(ref bytes, offset, num + 3);
						bytes[offset] = 218;
						bytes[offset + 1] = (byte)(((uint)num >> 8) & 0xFF);
						array = bytes;
						if ((uint)(offset + 2) >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						num2 = (uint)(offset + 2);
						num3 = 3;
						result = (uint)(num + 3);
					}
				}
				else
				{
					EnsureCapacity(ref bytes, offset, num + 2);
					bytes[offset] = 217;
					array = bytes;
					if ((uint)(offset + 1) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2 = (uint)(offset + 1);
					num3 = 2;
					result = (uint)(num + 2);
				}
				b = (byte)(num & 0xFF);
			}
			else
			{
				EnsureCapacity(ref bytes, offset, num + 1);
				array = bytes;
				if ((uint)offset >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num2 = (uint)offset;
				b = (byte)((byte)(num & 0xFF) | (byte)0xA0);
				num3 = 1;
				result = (uint)(num + 1);
			}
			array[(nint)num2] = b;
			global::System.Buffer.BlockCopy(utf8stringBytes, 0, bytes, num3 + offset, num);
			return (int)result;
		}

		public static byte[] GetEncodedStringBytes(string value)
		{
			int byteCount = StringEncoding.UTF8.GetByteCount(value);
			if (byteCount > 31)
			{
				if (byteCount > 255)
				{
					if (byteCount >= 65536)
					{
						byte[] array = new byte[byteCount + 5];
						int num = array.Length;
						array[0] = 219;
						array[1] = (byte)((uint)byteCount >> 24);
						array[2] = (byte)(((uint)byteCount >> 16) & 0xFF);
						array[3] = (byte)(((uint)byteCount >> 8) & 0xFF);
						array[4] = (byte)(byteCount & 0xFF);
						int bytes = StringEncoding.UTF8.GetBytes(value, 0, value.Length, array, 5);
						return array;
					}
					byte[] array2 = new byte[byteCount + 3];
					int num2 = array2.Length;
					array2[0] = 218;
					array2[1] = (byte)(((uint)byteCount >> 8) & 0xFF);
					array2[2] = (byte)(byteCount & 0xFF);
					int bytes2 = StringEncoding.UTF8.GetBytes(value, 0, value.Length, array2, 3);
					return array2;
				}
				byte[] array3 = new byte[byteCount + 2];
				int num3 = array3.Length;
				array3[0] = 217;
				array3[1] = (byte)(byteCount & 0xFF);
				int bytes3 = StringEncoding.UTF8.GetBytes(value, 0, value.Length, array3, 2);
				return array3;
			}
			byte[] array4 = new byte[byteCount + 1];
			array4[0] = (byte)((byte)(byteCount & 0xFF) | (byte)0xA0);
			int bytes4 = StringEncoding.UTF8.GetBytes(value, 0, value.Length, array4, 1);
			return array4;
		}

		public static int WriteString(ref byte[] bytes, int offset, string value)
		{
			if (value != null)
			{
				EnsureCapacity(ref bytes, offset, StringEncoding.UTF8.GetMaxByteCount(value.Length) + 5);
				int length = value.Length;
				int num;
				bool flag;
				bool flag2;
				bool flag3;
				bool flag4;
				if (length >= 32)
				{
					if (length >= 256)
					{
						if (length >= 65536)
						{
							num = 5;
							flag = true;
							flag2 = false;
							flag3 = false;
							flag4 = false;
						}
						else
						{
							num = 3;
							flag = false;
							flag2 = true;
							flag3 = false;
							flag4 = false;
						}
					}
					else
					{
						num = 2;
						flag = false;
						flag2 = false;
						flag3 = true;
						flag4 = false;
					}
				}
				else
				{
					num = 1;
					flag = false;
					flag2 = false;
					flag3 = false;
					flag4 = true;
				}
				int num2 = StringEncoding.UTF8.GetBytes(value, 0, value.Length, bytes, num + offset);
				if (num2 > 31)
				{
					if (num2 > 255)
					{
						if (num2 >= 65536)
						{
							if (!flag)
							{
								byte[] array = bytes;
								global::System.Buffer.BlockCopy(array, num + offset, array, offset + 5, num2);
							}
							bytes[offset] = 219;
							bytes[offset + 1] = (byte)((uint)num2 >> 24);
							bytes[offset + 2] = (byte)(((uint)num2 >> 16) & 0xFF);
							bytes[offset + 3] = (byte)(((uint)num2 >> 8) & 0xFF);
							bytes[offset + 4] = (byte)(num2 & 0xFF);
							return num2 + 5;
						}
						if (!flag2)
						{
							byte[] array2 = bytes;
							global::System.Buffer.BlockCopy(array2, num + offset, array2, offset + 3, num2);
						}
						bytes[offset] = 218;
						bytes[offset + 1] = (byte)(((uint)num2 >> 8) & 0xFF);
						bytes[offset + 2] = (byte)(num2 & 0xFF);
						return num2 + 3;
					}
					if (!flag3)
					{
						byte[] array3 = bytes;
						global::System.Buffer.BlockCopy(array3, num + offset, array3, offset + 2, num2);
					}
					bytes[offset] = 217;
					bytes[offset + 1] = (byte)(num2 & 0xFF);
					return num2 + 2;
				}
				if (!flag4)
				{
					byte[] array4 = bytes;
					global::System.Buffer.BlockCopy(array4, num + offset, array4, offset + 1, num2);
				}
				bytes[offset] = (byte)((byte)(num2 & 0xFF) | (byte)0xA0);
				return num2 + 1;
			}
			int num3 = WriteNil(ref bytes, offset);
			return 1;
		}

		public static int WriteStringForceStr32Block(ref byte[] bytes, int offset, string value)
		{
			if (value != null)
			{
				EnsureCapacity(ref bytes, offset, StringEncoding.UTF8.GetMaxByteCount(value.Length) + 5);
				int num = StringEncoding.UTF8.GetBytes(value, 0, value.Length, bytes, offset + 5);
				bytes[offset] = 219;
				bytes[offset + 1] = (byte)((uint)num >> 24);
				bytes[offset + 2] = (byte)(((uint)num >> 16) & 0xFF);
				bytes[offset + 3] = (byte)(((uint)num >> 8) & 0xFF);
				bytes[offset + 4] = (byte)(num & 0xFF);
				return num + 5;
			}
			int num2 = WriteNil(ref bytes, offset);
			return 1;
		}

		public static string ReadString(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IStringDecoder[] array = stringDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static global::System.ArraySegment<byte> ReadStringSegment(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IStringSegmentDecoder[] array = stringSegmentDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int WriteExtensionFormatHeader(ref byte[] bytes, int offset, sbyte typeCode, int dataLength)
		{
			byte b;
			if ((uint)(dataLength + -1) <= 7u)
			{
				switch (dataLength + -1)
				{
				case 7:
					break;
				case 3:
					goto IL_00e2;
				case 1:
					EnsureCapacity(ref bytes, offset, 4);
					if ((uint)offset >= (uint)bytes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					b = 213;
					goto IL_024d;
				default:
					EnsureCapacity(ref bytes, offset, 3);
					if ((uint)offset >= (uint)bytes.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					b = 212;
					goto IL_024d;
				case 2:
				case 4:
				case 5:
				case 6:
					goto IL_02c8;
				}
				EnsureCapacity(ref bytes, offset, 10);
				if ((uint)offset >= (uint)bytes.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				b = 215;
			}
			else
			{
				if (dataLength != 16)
				{
					goto IL_02c8;
				}
				EnsureCapacity(ref bytes, offset, 18);
				if ((uint)offset >= (uint)bytes.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				b = 216;
			}
			goto IL_024d;
			IL_02c8:
			byte[] array;
			long num;
			int result;
			if (dataLength > 255)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if (dataLength >= 65536)
				{
					EnsureCapacity(ref bytes, offset, dataLength + 6);
					bytes[offset] = 201;
					bytes[offset + 1] = (byte)((uint)dataLength >> 24);
					bytes[offset + 2] = (byte)(((uint)dataLength >> 16) & 0xFF);
					bytes[offset + 3] = (byte)(((uint)dataLength >> 8) & 0xFF);
					bytes[offset + 4] = (byte)(dataLength & 0xFF);
					array = bytes;
					if ((uint)(offset + 5) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 5);
					result = 6;
				}
				else
				{
					EnsureCapacity(ref bytes, offset, dataLength + 4);
					bytes[offset] = 200;
					bytes[offset + 1] = (byte)(((uint)dataLength >> 8) & 0xFF);
					bytes[offset + 2] = (byte)(dataLength & 0xFF);
					array = bytes;
					if ((uint)(offset + 3) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 3);
					result = 4;
				}
			}
			else
			{
				EnsureCapacity(ref bytes, offset, dataLength + 3);
				bytes[offset] = 199;
				bytes[offset + 1] = (byte)(dataLength & 0xFF);
				array = bytes;
				if ((uint)(offset + 2) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 2);
				result = 3;
			}
			IL_0664:
			array[(nint)num] = (byte)typeCode;
			return result;
			IL_00e2:
			EnsureCapacity(ref bytes, offset, 6);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			b = 214;
			IL_024d:
			bytes[offset] = b;
			array = bytes;
			if ((uint)(offset + 1) >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			num = (uint)(offset + 1);
			result = 2;
			goto IL_0664;
		}

		public static int WriteExtensionFormatHeaderForceExt32Block(ref byte[] bytes, int offset, sbyte typeCode, int dataLength)
		{
			EnsureCapacity(ref bytes, offset, dataLength + 6);
			bytes[offset] = 201;
			bytes[offset + 1] = (byte)((uint)dataLength >> 24);
			bytes[offset + 2] = (byte)(((uint)dataLength >> 16) & 0xFF);
			bytes[offset + 3] = (byte)(((uint)dataLength >> 8) & 0xFF);
			bytes[offset + 4] = (byte)(dataLength & 0xFF);
			bytes[offset + 5] = (byte)typeCode;
			return 6;
		}

		public static int WriteExtensionFormat(ref byte[] bytes, int offset, sbyte typeCode, byte[] data)
		{
			int num = data.Length;
			uint result;
			if ((uint)(num + -1) <= 7u)
			{
				byte[] array27;
				byte[] array28;
				byte[] array29;
				byte[] array30;
				byte[] array25;
				byte[] array26;
				byte[] array31;
				switch (num + -1)
				{
				case 7:
					break;
				case 3:
					EnsureCapacity(ref bytes, offset, 6);
					bytes[offset] = 214;
					bytes[offset + 1] = (byte)typeCode;
					if (data.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array27 = bytes;
					if ((uint)(offset + 2) >= (uint)array27.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array27[offset + 2] = data[0];
					if (1u >= (uint)data.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array28 = bytes;
					if ((uint)(offset + 3) >= (uint)array28.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array28[offset + 3] = data[1];
					if (2u >= (uint)data.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array29 = bytes;
					if ((uint)(offset + 4) >= (uint)array29.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array29[offset + 4] = data[2];
					if (3u >= (uint)data.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array30 = bytes;
					if ((uint)(offset + 5) >= (uint)array30.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array30[offset + 5] = data[3];
					result = 6u;
					return (int)result;
				case 1:
					EnsureCapacity(ref bytes, offset, 4);
					bytes[offset] = 213;
					bytes[offset + 1] = (byte)typeCode;
					if (data.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array25 = bytes;
					if ((uint)(offset + 2) >= (uint)array25.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array25[offset + 2] = data[0];
					if (1u >= (uint)data.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array26 = bytes;
					if ((uint)(offset + 3) >= (uint)array26.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array26[offset + 3] = data[1];
					result = 4u;
					return (int)result;
				default:
					EnsureCapacity(ref bytes, offset, 3);
					bytes[offset] = 212;
					bytes[offset + 1] = (byte)typeCode;
					if (data.Length == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array31 = bytes;
					if ((uint)(offset + 2) >= (uint)array31.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array31[offset + 2] = data[0];
					result = 3u;
					return (int)result;
				case 2:
				case 4:
				case 5:
				case 6:
					goto IL_13d3;
				}
				EnsureCapacity(ref bytes, offset, 10);
				bytes[offset] = 215;
				bytes[offset + 1] = (byte)typeCode;
				if (data.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array = bytes;
				if ((uint)(offset + 2) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[offset + 2] = data[0];
				if (1u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array2 = bytes;
				if ((uint)(offset + 3) >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[offset + 3] = data[1];
				if (2u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array3 = bytes;
				if ((uint)(offset + 4) >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array3[offset + 4] = data[2];
				if (3u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array4 = bytes;
				if ((uint)(offset + 5) >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array4[offset + 5] = data[3];
				if (4u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array5 = bytes;
				if ((uint)(offset + 6) >= (uint)array5.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array5[offset + 6] = data[4];
				if (5u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array6 = bytes;
				if ((uint)(offset + 7) >= (uint)array6.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array6[offset + 7] = data[5];
				if (6u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array7 = bytes;
				if ((uint)(offset + 8) >= (uint)array7.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array7[offset + 8] = data[6];
				if (7u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array8 = bytes;
				if ((uint)(offset + 9) >= (uint)array8.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array8[offset + 9] = data[7];
				result = 10u;
			}
			else
			{
				if (num != 16)
				{
					goto IL_13d3;
				}
				EnsureCapacity(ref bytes, offset, 18);
				bytes[offset] = 216;
				bytes[offset + 1] = (byte)typeCode;
				if (data.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array9 = bytes;
				if ((uint)(offset + 2) >= (uint)array9.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array9[offset + 2] = data[0];
				if (1u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array10 = bytes;
				if ((uint)(offset + 3) >= (uint)array10.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array10[offset + 3] = data[1];
				if (2u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array11 = bytes;
				if ((uint)(offset + 4) >= (uint)array11.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array11[offset + 4] = data[2];
				if (3u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array12 = bytes;
				if ((uint)(offset + 5) >= (uint)array12.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array12[offset + 5] = data[3];
				if (4u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array13 = bytes;
				if ((uint)(offset + 6) >= (uint)array13.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array13[offset + 6] = data[4];
				if (5u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array14 = bytes;
				if ((uint)(offset + 7) >= (uint)array14.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array14[offset + 7] = data[5];
				if (6u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array15 = bytes;
				if ((uint)(offset + 8) >= (uint)array15.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array15[offset + 8] = data[6];
				if (7u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array16 = bytes;
				if ((uint)(offset + 9) >= (uint)array16.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array16[offset + 9] = data[7];
				if (8u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array17 = bytes;
				if ((uint)(offset + 10) >= (uint)array17.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array17[offset + 10] = data[8];
				if (9u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array18 = bytes;
				if ((uint)(offset + 11) >= (uint)array18.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array18[offset + 11] = data[9];
				if (10u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array19 = bytes;
				if ((uint)(offset + 12) >= (uint)array19.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array19[offset + 12] = data[10];
				if (11u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array20 = bytes;
				if ((uint)(offset + 13) >= (uint)array20.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array20[offset + 13] = data[11];
				if (12u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array21 = bytes;
				if ((uint)(offset + 14) >= (uint)array21.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array21[offset + 14] = data[12];
				if (13u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array22 = bytes;
				if ((uint)(offset + 15) >= (uint)array22.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array22[offset + 15] = data[13];
				if (14u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array23 = bytes;
				if ((uint)(offset + 16) >= (uint)array23.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array23[offset + 16] = data[14];
				if (15u >= (uint)data.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				byte[] array24 = bytes;
				if ((uint)(offset + 17) >= (uint)array24.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array24[offset + 17] = data[15];
				result = 18u;
			}
			return (int)result;
			IL_13d3:
			byte[] dst;
			int dstOffset;
			if (num > 255)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if (num >= 65536)
				{
					EnsureCapacity(ref bytes, offset, num + 6);
					bytes[offset] = 201;
					bytes[offset + 1] = (byte)((uint)num >> 24);
					bytes[offset + 2] = (byte)(((uint)num >> 16) & 0xFF);
					bytes[offset + 3] = (byte)(((uint)num >> 8) & 0xFF);
					bytes[offset + 4] = (byte)(num & 0xFF);
					bytes[offset + 5] = (byte)typeCode;
					dst = bytes;
					dstOffset = offset + 6;
					result = (uint)(num + 6);
				}
				else
				{
					EnsureCapacity(ref bytes, offset, num + 4);
					bytes[offset] = 200;
					bytes[offset + 1] = (byte)(((uint)num >> 8) & 0xFF);
					bytes[offset + 2] = (byte)(num & 0xFF);
					bytes[offset + 3] = (byte)typeCode;
					dst = bytes;
					dstOffset = offset + 4;
					result = (uint)(num + 4);
				}
			}
			else
			{
				EnsureCapacity(ref bytes, offset, num + 3);
				bytes[offset] = 199;
				bytes[offset + 1] = (byte)(num & 0xFF);
				bytes[offset + 2] = (byte)typeCode;
				dst = bytes;
				dstOffset = offset + 3;
				result = (uint)(num + 3);
			}
			global::System.Buffer.BlockCopy(data, 0, dst, dstOffset, num);
			return (int)result;
		}

		public static ExtensionResult ReadExtensionFormat(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IExtDecoder[] array = extDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static ExtensionHeader ReadExtensionFormatHeader(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IExtHeaderDecoder[] array = extHeaderDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		public static int GetExtensionFormatHeaderLength(int dataLength)
		{
			if (dataLength > 4)
			{
				if (dataLength == 8)
				{
					return 2;
				}
				if (dataLength == 16)
				{
					return 2;
				}
				if (dataLength >= 256)
				{
					return (dataLength < 65536) ? 4 : 6;
				}
				return 3;
			}
			return ((uint)(dataLength + -1) >= 2u && dataLength != 4) ? 3 : 2;
		}

		public static int WriteDateTime(ref byte[] bytes, int offset, global::System.DateTime dateTime)
		{
			global::System.DateTime dateTime2 = ((global::System.DateTime)dateTime).ToUniversalTime();
			long ticks = dateTime2.Ticks;
			long ticks2 = dateTime2.Ticks;
			byte[] array4;
			long num;
			int result;
			if ((ulong)(ticks / 10000000L + -62135596800L) >> 34 == 0L)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
				if ((long)(uint)(((int)((ticks2 % 10000000L) & 0xFFFFFFFFL) * 400) | (int)((ulong)(ticks / 10000000L + -62135596800L) >> 32)) == 0L)
				{
					EnsureCapacity(ref bytes, offset, 6);
					bytes[offset] = 214;
					bytes[offset + 1] = byte.MaxValue;
					byte[] array = bytes;
					if ((uint)(offset + 2) >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[offset + 2] = (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 24) & 0xFFL);
					byte[] array2 = bytes;
					if ((uint)(offset + 3) >= (uint)array2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array2[offset + 3] = (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 16) & 0xFFL);
					byte[] array3 = bytes;
					if ((uint)(offset + 4) >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array3[offset + 4] = (byte)((byte)(((ulong)(ticks / 10000000L) >> 8) & 0xFFL) + (byte)9);
					array4 = bytes;
					if ((uint)(offset + 5) >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 5);
					result = 6;
				}
				else
				{
					EnsureCapacity(ref bytes, offset, 10);
					bytes[offset] = 215;
					bytes[offset + 1] = byte.MaxValue;
					byte[] array5 = bytes;
					if ((uint)(offset + 2) >= (uint)array5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array5[offset + 2] = (byte)((byte)((ulong)(ticks2 % 10000000L * 1717986918400L) >> 56) | (byte)((ulong)(ticks / 10000000L + -62135596800L) >> 56));
					byte[] array6 = bytes;
					if ((uint)(offset + 3) >= (uint)array6.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array6[offset + 3] = (byte)((byte)(((ulong)(ticks2 % 10000000L * 1717986918400L) >> 48) & 0xFFL) | (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 48) & 0xFFL));
					byte[] array7 = bytes;
					if ((uint)(offset + 4) >= (uint)array7.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array7[offset + 4] = (byte)((byte)(((ulong)(ticks2 % 10000000L * 1717986918400L) >> 40) & 0xFFL) | (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 40) & 0xFFL));
					bytes[offset + 5] = (byte)((byte)((byte)((ticks2 % 10000000L) & 0xFFL) * (byte)144) | (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 32) & 0xFFL));
					byte[] array8 = bytes;
					if ((uint)(offset + 6) >= (uint)array8.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array8[offset + 6] = (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 24) & 0xFFL);
					byte[] array9 = bytes;
					if ((uint)(offset + 7) >= (uint)array9.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array9[offset + 7] = (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 16) & 0xFFL);
					byte[] array10 = bytes;
					if ((uint)(offset + 8) >= (uint)array10.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array10[offset + 8] = (byte)((byte)(((ulong)(ticks / 10000000L) >> 8) & 0xFFL) + (byte)9);
					array4 = bytes;
					if ((uint)(offset + 9) >= (uint)array4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num = (uint)(offset + 9);
					result = 10;
				}
			}
			else
			{
				EnsureCapacity(ref bytes, offset, 15);
				bytes[offset] = 199;
				bytes[offset + 1] = 12;
				bytes[offset + 2] = byte.MaxValue;
				byte[] array11 = bytes;
				if ((uint)(offset + 3) >= (uint)array11.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array11[offset + 3] = (byte)(((ulong)(ticks2 % 10000000L * 100L) >> 24) & 0xFFL);
				byte[] array12 = bytes;
				if ((uint)(offset + 4) >= (uint)array12.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array12[offset + 4] = (byte)(((ulong)(ticks2 % 10000000L * 100L) >> 16) & 0xFFL);
				byte[] array13 = bytes;
				if ((uint)(offset + 5) >= (uint)array13.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array13[offset + 5] = (byte)(((ulong)(ticks2 % 10000000L * 100L) >> 8) & 0xFFL);
				bytes[offset + 6] = (byte)((byte)((ticks2 % 10000000L) & 0xFFL) * (byte)100);
				byte[] array14 = bytes;
				if ((uint)(offset + 7) >= (uint)array14.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array14[offset + 7] = (byte)((ulong)(ticks / 10000000L + -62135596800L) >> 56);
				byte[] array15 = bytes;
				if ((uint)(offset + 8) >= (uint)array15.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array15[offset + 8] = (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 48) & 0xFFL);
				byte[] array16 = bytes;
				if ((uint)(offset + 9) >= (uint)array16.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array16[offset + 9] = (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 40) & 0xFFL);
				byte[] array17 = bytes;
				if ((uint)(offset + 10) >= (uint)array17.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array17[offset + 10] = (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 32) & 0xFFL);
				byte[] array18 = bytes;
				if ((uint)(offset + 11) >= (uint)array18.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array18[offset + 11] = (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 24) & 0xFFL);
				byte[] array19 = bytes;
				if ((uint)(offset + 12) >= (uint)array19.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array19[offset + 12] = (byte)(((ulong)(ticks / 10000000L + -62135596800L) >> 16) & 0xFFL);
				byte[] array20 = bytes;
				if ((uint)(offset + 13) >= (uint)array20.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array20[offset + 13] = (byte)((byte)(((ulong)(ticks / 10000000L) >> 8) & 0xFFL) + (byte)9);
				array4 = bytes;
				if ((uint)(offset + 14) >= (uint)array4.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num = (uint)(offset + 14);
				result = 15;
			}
			array4[(nint)num] = (byte)((ticks / 10000000L) & 0xFFL);
			return result;
		}

		public static global::System.DateTime ReadDateTime(byte[] bytes, int offset, out int readSize)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
			if ((uint)offset >= (uint)bytes.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			global::MessagePack.Decoders.IDateTimeDecoder[] array = dateTimeDecoders;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			byte b = bytes[offset];
			if ((uint)b >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			return array[b].Read(bytes, offset, out readSize);
		}

		private static byte[] ReadMessageBlockFromStreamUnsafe(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadMessageBlockFromStreamUnsafe(stream, readOnlySingleMessage: false, out readSize);
		}

		public static byte[] ReadMessageBlockFromStreamUnsafe(global::System.IO.Stream stream, bool readOnlySingleMessage, out int readSize)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			readSize = ReadMessageBlockFromStreamCore(stream, ref bytes, 0, readOnlySingleMessage);
			return bytes;
		}

		private static int ReadMessageBlockFromStreamCore(global::System.IO.Stream stream, ref byte[] bytes, int offset, bool readOnlySingleMessage)
		{
			int num = stream.ReadByte();
			if ((uint)num < 256u)
			{
				EnsureCapacity(ref bytes, offset, 1);
				bytes[offset] = (byte)(num & 0xFF);
				MessagePackType messagePackType = MessagePackCode.ToMessagePackType((byte)(num & 0xFF));
				if (messagePackType <= MessagePackType.Extension)
				{
					int result;
					int num11;
					int num7;
					byte[] array;
					int num3;
					byte b;
					byte b2;
					byte b3;
					int num4;
					int num5;
					uint num6;
					int readSize;
					uint num13;
					int readSize3;
					byte b4;
					byte[] array2;
					int num18;
					byte b5;
					int num19;
					int num20;
					byte[] bytes2;
					int offset2;
					int num2;
					switch (messagePackType)
					{
					default:
						result = 1;
						goto IL_123a;
					case MessagePackType.Unknown:
						result = 1;
						goto IL_123a;
					case MessagePackType.Nil:
						result = 1;
						goto IL_123a;
					case MessagePackType.Boolean:
						result = 1;
						goto IL_123a;
					case MessagePackType.Extension:
					{
						int num12;
						if ((uint)(num + -199) < 3u)
						{
							num12 = ((num + -199 == 0) ? 2 : ((num + -199 != 1) ? 5 : 3));
						}
						else
						{
							if ((uint)(num + -212) >= 5u)
							{
								break;
							}
							num12 = 1;
						}
						EnsureCapacity(ref bytes, offset, num12 + 1);
						ReadFully(stream, bytes, offset + 1, num12);
						if (readOnlySingleMessage)
						{
							result = num12 + 1;
						}
						else
						{
							ExtensionHeader extensionHeader = ReadExtensionFormatHeader(bytes, offset, out var _);
							EnsureCapacity(ref bytes, offset, num12 + 1 + (int)extensionHeader.Length);
							bytes2 = bytes;
							int offset3 = num12 + (offset + 1);
							uint length = extensionHeader.Length;
							result = num12 + 1 + (int)extensionHeader.Length;
							ReadFully(stream, bytes2, offset3, (int)length);
						}
						goto IL_123a;
					}
					case MessagePackType.Map:
						if ((uint)num >> 4 << 4 == 128)
						{
							goto IL_04b4;
						}
						if (num != 222)
						{
							if (num != 223)
							{
								goto IL_04b4;
							}
							long num22 = 4L;
							num11 = 4;
							EnsureCapacity(ref bytes, offset, 1 | ((int)(((ulong)num22 >> 1) & 0x7FFFFFFFL) << 1));
							ReadFully(stream, bytes, offset + 1, num11);
						}
						else
						{
							long num22 = 2L;
							num11 = 2;
							EnsureCapacity(ref bytes, offset, 1 | ((int)(((ulong)num22 >> 1) & 0x7FFFFFFFL) << 1));
							ReadFully(stream, bytes, offset + 1, num11);
						}
						goto IL_04c3;
					case MessagePackType.Array:
						if ((uint)num >> 4 << 4 == 144)
						{
							goto IL_07ed;
						}
						if (num != 220)
						{
							if (num != 221)
							{
								goto IL_07ed;
							}
							long num21 = 4L;
							num7 = 4;
							EnsureCapacity(ref bytes, offset, 1 | ((int)(((ulong)num21 >> 1) & 0x7FFFFFFFL) << 1));
							ReadFully(stream, bytes, offset + 1, num7);
						}
						else
						{
							long num21 = 2L;
							num7 = 2;
							EnsureCapacity(ref bytes, offset, 1 | ((int)(((ulong)num21 >> 1) & 0x7FFFFFFFL) << 1));
							ReadFully(stream, bytes, offset + 1, num7);
						}
						goto IL_07fc;
					case MessagePackType.Binary:
						if (num == 198)
						{
							goto IL_0cd0;
						}
						if (num == 197)
						{
							goto IL_0b5c;
						}
						if (num != 196)
						{
							break;
						}
						goto IL_0a9a;
					case MessagePackType.String:
						if ((uint)num >> 5 << 5 == 160)
						{
							num2 = (byte)(bytes[offset] & (byte)0x1F);
							EnsureCapacity(ref bytes, offset, num2 + 1);
							bytes2 = bytes;
							offset2 = offset + 1;
							result = num2 + 1;
							ReadFully(stream, bytes2, offset2, num2);
							goto IL_123a;
						}
						if (num == 219)
						{
							goto IL_0cd0;
						}
						if (num == 218)
						{
							goto IL_0b5c;
						}
						if (num == 217)
						{
							goto IL_0a9a;
						}
						break;
					case MessagePackType.Float:
					{
						global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MessagePackBinary).TypeHandle);
						uint readSize4;
						if (num == 202)
						{
							EnsureCapacity(ref bytes, offset, 5);
							bytes2 = bytes;
							readSize4 = 4u;
							result = 5;
						}
						else
						{
							EnsureCapacity(ref bytes, offset, 9);
							bytes2 = bytes;
							readSize4 = 8u;
							result = 9;
						}
						ReadFully(stream, bytes2, offset + 1, (int)readSize4);
						goto IL_123a;
					}
					case MessagePackType.Integer:
						{
							if ((uint)(num + -128) <= 95u)
							{
								if ((uint)(num + -204) >= 8u)
								{
									break;
								}
								num2 = ((num + -204 == 0) ? 1 : ((num + -204 == 1) ? 2 : ((num + -204 == 2) ? 4 : ((num + -204 == 3) ? 8 : ((num + -204 == 4) ? 1 : ((num + -204 == 5) ? 2 : ((num + -204 != 6) ? 8 : 4)))))));
								EnsureCapacity(ref bytes, offset, num2 + 1);
								bytes2 = bytes;
								offset2 = offset + 1;
								result = num2 + 1;
								goto IL_11e7;
							}
							result = 1;
							goto IL_123a;
						}
						IL_0cd0:
						EnsureCapacity(ref bytes, offset, 5);
						ReadFully(stream, bytes, offset + 1, 4);
						array = bytes;
						num3 = array.Length;
						if ((uint)(offset + 1) >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(offset + 2) >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(offset + 3) >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(offset + 4) >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						b = array[offset + 1];
						b2 = array[offset + 2];
						b3 = array[offset + 3];
						num4 = array[offset + 4] | (b3 << 8) | (b2 << 16) | (b << 24);
						num5 = num4 + 5;
						EnsureCapacity(ref bytes, offset, num5);
						bytes2 = bytes;
						offset2 = offset + 5;
						num2 = num4;
						result = num5;
						ReadFully(stream, bytes2, offset2, num2);
						goto IL_123a;
						IL_07fc:
						num6 = ReadArrayHeaderRaw(bytes, offset, out readSize);
						if (readOnlySingleMessage)
						{
							result = offset + num7 + 1 - offset;
						}
						else if (num6 == 0)
						{
							result = offset + num7 + 1 - offset;
						}
						else
						{
							int num8 = offset + num7 + 1;
							int num9 = 1;
							int num10;
							while (true)
							{
								num10 = ReadMessageBlockFromStreamCore(stream, ref bytes, num8, readOnlySingleMessage: false);
								if (num9 >= num6)
								{
									break;
								}
								num8 = num10 + num8;
								num9++;
							}
							result = num10 + num8 - offset;
						}
						goto IL_123a;
						IL_04b4:
						num11 = 0;
						goto IL_04c3;
						IL_04c3:
						num13 = ReadMapHeaderRaw(bytes, offset, out readSize3);
						if (!readOnlySingleMessage)
						{
							if (num13 == 0)
							{
								result = offset + num11 + 1 - offset;
							}
							else
							{
								int num14 = offset + num11 + 1;
								int num15 = 1;
								int num16;
								int num17;
								while (true)
								{
									num16 = ReadMessageBlockFromStreamCore(stream, ref bytes, num14, readOnlySingleMessage: false);
									num17 = ReadMessageBlockFromStreamCore(stream, ref bytes, num16 + num14, readOnlySingleMessage: false);
									if (num15 >= num13)
									{
										break;
									}
									num14 = num17 + (num16 + num14);
									num15++;
								}
								result = num17 + (num16 + num14) - offset;
							}
						}
						else
						{
							result = offset + num11 + 1 - offset;
						}
						goto IL_123a;
						IL_0a9a:
						EnsureCapacity(ref bytes, offset, 2);
						ReadFully(stream, bytes, offset + 1, 1);
						b4 = bytes[offset + 1];
						EnsureCapacity(ref bytes, offset, b4 + 2);
						bytes2 = bytes;
						offset2 = offset + 2;
						num2 = b4;
						result = b4 + 2;
						goto IL_11e7;
						IL_11e7:
						ReadFully(stream, bytes2, offset2, num2);
						goto IL_123a;
						IL_0b5c:
						EnsureCapacity(ref bytes, offset, 3);
						ReadFully(stream, bytes, offset + 1, 2);
						array2 = bytes;
						num18 = array2.Length;
						if ((uint)(offset + 1) >= (uint)num18)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(offset + 2) >= (uint)num18)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						b5 = array2[offset + 1];
						num19 = array2[offset + 2] | (b5 << 8);
						num20 = num19 + 3;
						EnsureCapacity(ref bytes, offset, num20);
						bytes2 = bytes;
						offset2 = offset + 3;
						num2 = num19;
						result = num20;
						ReadFully(stream, bytes2, offset2, num2);
						goto IL_123a;
						IL_123a:
						return result;
						IL_07ed:
						num7 = 0;
						goto IL_07fc;
					}
				}
				throw new global::System.InvalidOperationException("Invalid Code");
			}
			throw new global::System.InvalidOperationException("Invalid MessagePack code was detected, code:" + num);
		}

		private static void ReadFully(global::System.IO.Stream stream, byte[] bytes, int offset, int readSize)
		{
			if (readSize == 0)
			{
				return;
			}
			int num = offset;
			int num2 = readSize;
			while (true)
			{
				int num3 = stream.Read(bytes, num, num2);
				if (num3 == -1 || num2 == num3)
				{
					break;
				}
				num = num3 + num;
				num2 -= num3;
			}
		}

		public static int ReadNext(global::System.IO.Stream stream)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			return ReadMessageBlockFromStreamCore(stream, ref bytes, 0, readOnlySingleMessage: true);
		}

		public static int ReadNextBlock(global::System.IO.Stream stream)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			return ReadMessageBlockFromStreamCore(stream, ref bytes, 0, readOnlySingleMessage: false);
		}

		public static int WriteNil(global::System.IO.Stream stream)
		{
			stream.WriteByte(192);
			return 1;
		}

		public static Nil ReadNil(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadNil(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static bool IsNil(global::System.IO.Stream stream)
		{
			return ReadMessageBlockFromStreamUnsafe(stream)[0] == 192;
		}

		public static int WriteFixedMapHeaderUnsafe(global::System.IO.Stream stream, int count)
		{
			stream.WriteByte((byte)((byte)(count & 0xFF) | (byte)0x80));
			return 1;
		}

		public static int WriteMapHeader(global::System.IO.Stream stream, int count)
		{
			return WriteMapHeader(stream, (uint)count);
		}

		public static int WriteMapHeader(global::System.IO.Stream stream, uint count)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteMapHeader(ref bytes, 0, count);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteMapHeaderForceMap32Block(global::System.IO.Stream stream, uint count)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteMapHeaderForceMap32Block(ref bytes, 0, count);
			stream.Write(bytes, 0, 5);
			return 5;
		}

		public static int ReadMapHeader(global::System.IO.Stream stream)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = ReadMessageBlockFromStreamCore(stream, ref bytes, 0, readOnlySingleMessage: true);
			int readSize;
			return ReadMapHeader(bytes, 0, out readSize);
		}

		public static uint ReadMapHeaderRaw(global::System.IO.Stream stream)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = ReadMessageBlockFromStreamCore(stream, ref bytes, 0, readOnlySingleMessage: true);
			int readSize;
			return ReadMapHeaderRaw(bytes, 0, out readSize);
		}

		public static int WriteFixedArrayHeaderUnsafe(global::System.IO.Stream stream, int count)
		{
			stream.WriteByte((byte)((byte)(count & 0xFF) | (byte)0x90));
			return 1;
		}

		public static int WriteArrayHeader(global::System.IO.Stream stream, int count)
		{
			return WriteArrayHeader(stream, (uint)count);
		}

		public static int WriteArrayHeader(global::System.IO.Stream stream, uint count)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteArrayHeader(ref bytes, 0, count);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteArrayHeaderForceArray32Block(global::System.IO.Stream stream, uint count)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteArrayHeaderForceArray32Block(ref bytes, 0, count);
			stream.Write(bytes, 0, 5);
			return 5;
		}

		public static int ReadArrayHeader(global::System.IO.Stream stream)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = ReadMessageBlockFromStreamCore(stream, ref bytes, 0, readOnlySingleMessage: true);
			int readSize;
			return ReadArrayHeader(bytes, 0, out readSize);
		}

		public static uint ReadArrayHeaderRaw(global::System.IO.Stream stream)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = ReadMessageBlockFromStreamCore(stream, ref bytes, 0, readOnlySingleMessage: true);
			int readSize;
			return ReadArrayHeaderRaw(bytes, 0, out readSize);
		}

		public static int WriteBoolean(global::System.IO.Stream stream, bool value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteBoolean(ref bytes, 0, value);
			stream.Write(bytes, 0, 1);
			return 1;
		}

		public static bool ReadBoolean(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadBoolean(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteByte(global::System.IO.Stream stream, byte value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteByte(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteByteForceByteBlock(global::System.IO.Stream stream, byte value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteByteForceByteBlock(ref bytes, 0, value);
			stream.Write(bytes, 0, 2);
			return 2;
		}

		public static byte ReadByte(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadByte(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteBytes(global::System.IO.Stream stream, byte[] value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteBytes(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteBytes(global::System.IO.Stream stream, byte[] src, int srcOffset, int count)
		{
			byte[] dest = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteBytes(ref dest, 0, src, srcOffset, count);
			stream.Write(dest, 0, num);
			return num;
		}

		public static byte[] ReadBytes(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadBytes(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteSByte(global::System.IO.Stream stream, sbyte value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteSByte(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteSByteForceSByteBlock(global::System.IO.Stream stream, sbyte value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteSByteForceSByteBlock(ref bytes, 0, value);
			stream.Write(bytes, 0, 2);
			return 2;
		}

		public static sbyte ReadSByte(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadSByte(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteSingle(global::System.IO.Stream stream, float value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteSingle(ref bytes, 0, value);
			stream.Write(bytes, 0, 5);
			return 5;
		}

		public static float ReadSingle(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadSingle(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteDouble(global::System.IO.Stream stream, double value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteDouble(ref bytes, 0, value);
			stream.Write(bytes, 0, 9);
			return 9;
		}

		public static double ReadDouble(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadDouble(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteInt16(global::System.IO.Stream stream, short value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteInt16(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteInt16ForceInt16Block(global::System.IO.Stream stream, short value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteInt16ForceInt16Block(ref bytes, 0, value);
			stream.Write(bytes, 0, 3);
			return 3;
		}

		public static short ReadInt16(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadInt16(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WritePositiveFixedIntUnsafe(global::System.IO.Stream stream, int value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WritePositiveFixedIntUnsafe(ref bytes, 0, value);
			stream.Write(bytes, 0, 1);
			return 1;
		}

		public static int WriteInt32(global::System.IO.Stream stream, int value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteInt32(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteInt32ForceInt32Block(global::System.IO.Stream stream, int value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteInt32ForceInt32Block(ref bytes, 0, value);
			stream.Write(bytes, 0, 5);
			return 5;
		}

		public static int ReadInt32(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadInt32(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteInt64(global::System.IO.Stream stream, long value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteInt64(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteInt64ForceInt64Block(global::System.IO.Stream stream, long value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteInt64ForceInt64Block(ref bytes, 0, value);
			stream.Write(bytes, 0, 9);
			return 9;
		}

		public static long ReadInt64(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadInt64(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteUInt16(global::System.IO.Stream stream, ushort value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteUInt16(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteUInt16ForceUInt16Block(global::System.IO.Stream stream, ushort value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteUInt16ForceUInt16Block(ref bytes, 0, value);
			stream.Write(bytes, 0, 3);
			return 3;
		}

		public static ushort ReadUInt16(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadUInt16(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteUInt32(global::System.IO.Stream stream, uint value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteUInt32(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteUInt32ForceUInt32Block(global::System.IO.Stream stream, uint value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteUInt32ForceUInt32Block(ref bytes, 0, value);
			stream.Write(bytes, 0, 5);
			return 5;
		}

		public static uint ReadUInt32(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadUInt32(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteUInt64(global::System.IO.Stream stream, ulong value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteUInt64(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteUInt64ForceUInt64Block(global::System.IO.Stream stream, ulong value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteUInt64ForceUInt64Block(ref bytes, 0, value);
			stream.Write(bytes, 0, 9);
			return 9;
		}

		public static ulong ReadUInt64(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadUInt64(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteChar(global::System.IO.Stream stream, char value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteChar(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static char ReadChar(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadChar(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteFixedStringUnsafe(global::System.IO.Stream stream, string value, int byteCount)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteFixedStringUnsafe(ref bytes, 0, value, byteCount);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteStringUnsafe(global::System.IO.Stream stream, string value, int byteCount)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteStringUnsafe(ref bytes, 0, value, byteCount);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteStringBytes(global::System.IO.Stream stream, byte[] utf8stringBytes)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteStringBytes(ref bytes, 0, utf8stringBytes);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteString(global::System.IO.Stream stream, string value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteString(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteStringForceStr32Block(global::System.IO.Stream stream, string value)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteStringForceStr32Block(ref bytes, 0, value);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static string ReadString(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadString(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static int WriteExtensionFormatHeader(global::System.IO.Stream stream, sbyte typeCode, int dataLength)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteExtensionFormatHeader(ref bytes, 0, typeCode, dataLength);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static int WriteExtensionFormatHeaderForceExt32Block(global::System.IO.Stream stream, sbyte typeCode, int dataLength)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteExtensionFormatHeaderForceExt32Block(ref bytes, 0, typeCode, dataLength);
			stream.Write(bytes, 0, 6);
			return 6;
		}

		public static int WriteExtensionFormat(global::System.IO.Stream stream, sbyte typeCode, byte[] data)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteExtensionFormat(ref bytes, 0, typeCode, data);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static ExtensionResult ReadExtensionFormat(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadExtensionFormat(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}

		public static ExtensionHeader ReadExtensionFormatHeader(global::System.IO.Stream stream)
		{
			int readSize;
			int readSize2;
			return ReadExtensionFormatHeader(ReadMessageBlockFromStreamUnsafe(stream, readOnlySingleMessage: true, out readSize), 0, out readSize2);
		}

		public static int WriteDateTime(global::System.IO.Stream stream, global::System.DateTime dateTime)
		{
			byte[] bytes = StreamDecodeMemoryPool.GetBuffer();
			int num = WriteDateTime(ref bytes, 0, dateTime);
			stream.Write(bytes, 0, num);
			return num;
		}

		public static global::System.DateTime ReadDateTime(global::System.IO.Stream stream)
		{
			int readSize;
			return ReadDateTime(ReadMessageBlockFromStreamUnsafe(stream), 0, out readSize);
		}
	}
}
