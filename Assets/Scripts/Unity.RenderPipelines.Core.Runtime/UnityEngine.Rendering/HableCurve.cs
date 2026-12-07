using System;
using ReSekai.Decompiler;

namespace UnityEngine.Rendering
{
	public class HableCurve
	{
		public class Segment
		{
			public float offsetX;

			public float offsetY;

			public float scaleX;

			public float scaleY;

			public float lnA;

			public float B;

			public float Eval(float x)
			{
				float num = offsetX;
				float num2 = scaleX;
				float num3;
				if (!((x - num) * num2 > 0f))
				{
					num3 = 0f;
				}
				else
				{
					float num4 = lnA;
					float b = B;
					num3 = global::ReSekai.Decompiler.NativeImports.expf(num4 + global::ReSekai.Decompiler.NativeImports.logf((x - num) * num2) * b);
				}
				return num3 * scaleY + offsetY;
			}
		}

		private struct DirectParams
		{
			internal float x0;

			internal float y0;

			internal float x1;

			internal float y1;

			internal float W;

			internal float overshootX;

			internal float overshootY;

			internal float gamma;
		}

		public class Uniforms
		{
			private HableCurve parent;

			public global::UnityEngine.Vector4 curve
			{
				get
				{
					HableCurve hableCurve = parent;
					float x = hableCurve.inverseWhitePoint;
					float y = hableCurve.x0;
					float z = hableCurve.x1;
					return new global::UnityEngine.Vector4
					{
						x = x,
						y = y,
						z = z
					};
				}
			}

			public global::UnityEngine.Vector4 toeSegmentA
			{
				get
				{
					Segment segment = parent.segments[0];
					float offsetX = segment.offsetX;
					float offsetY = segment.offsetY;
					float scaleX = segment.scaleX;
					float scaleY = segment.scaleY;
					return new global::UnityEngine.Vector4
					{
						x = offsetX,
						y = offsetY,
						z = scaleX,
						w = scaleY
					};
				}
			}

			public global::UnityEngine.Vector4 toeSegmentB
			{
				get
				{
					Segment segment = parent.segments[0];
					float lnA = segment.lnA;
					float b = segment.B;
					return new global::UnityEngine.Vector4
					{
						x = lnA,
						y = b
					};
				}
			}

			public global::UnityEngine.Vector4 midSegmentA
			{
				get
				{
					Segment segment = parent.segments[1];
					float offsetX = segment.offsetX;
					float offsetY = segment.offsetY;
					float scaleX = segment.scaleX;
					float scaleY = segment.scaleY;
					return new global::UnityEngine.Vector4
					{
						x = offsetX,
						y = offsetY,
						z = scaleX,
						w = scaleY
					};
				}
			}

			public global::UnityEngine.Vector4 midSegmentB
			{
				get
				{
					Segment segment = parent.segments[1];
					float lnA = segment.lnA;
					float b = segment.B;
					return new global::UnityEngine.Vector4
					{
						x = lnA,
						y = b
					};
				}
			}

			public global::UnityEngine.Vector4 shoSegmentA
			{
				get
				{
					Segment segment = parent.segments[2];
					float offsetX = segment.offsetX;
					float offsetY = segment.offsetY;
					float scaleX = segment.scaleX;
					float scaleY = segment.scaleY;
					return new global::UnityEngine.Vector4
					{
						x = offsetX,
						y = offsetY,
						z = scaleX,
						w = scaleY
					};
				}
			}

			public global::UnityEngine.Vector4 shoSegmentB
			{
				get
				{
					Segment segment = parent.segments[2];
					float lnA = segment.lnA;
					float b = segment.B;
					return new global::UnityEngine.Vector4
					{
						x = lnA,
						y = b
					};
				}
			}

			internal Uniforms(HableCurve parent)
			{
				this.parent = parent;
			}
		}

		public readonly Segment[] segments = new Segment[3];

		public readonly Uniforms uniforms;

		public float whitePoint { get; private set; }

		public float inverseWhitePoint { get; private set; }

		public float x0 { get; private set; }

		public float x1 { get; private set; }

		public HableCurve()
		{
			long num = -3L;
			long num2 = 0L;
			while (true)
			{
				Segment[] array = segments;
				Segment segment = new Segment();
				if (array == null)
				{
					throw new global::System.NullReferenceException();
				}
				if (segment != null)
				{
					object obj = segment;
					if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				if ((uint)(num + 3L) >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = segment;
				if ((ulong)num >= ulong.MaxValue)
				{
					break;
				}
				num++;
				num2++;
			}
			uniforms = new Uniforms(this);
		}

		public float Eval(float x)
		{
			float num = inverseWhitePoint;
			long num2 = ((num * x < x0) ? 0L : ((!(num * x < x1)) ? 2L : 1L));
			Segment segment = segments[(nint)num2];
			float offsetX = segment.offsetX;
			float scaleX = segment.scaleX;
			float num3;
			if (!((num * x - offsetX) * scaleX > 0f))
			{
				num3 = 0f;
			}
			else
			{
				float lnA = segment.lnA;
				float b = segment.B;
				num3 = global::ReSekai.Decompiler.NativeImports.expf(lnA + global::ReSekai.Decompiler.NativeImports.logf((num * x - offsetX) * scaleX) * b);
			}
			return num3 * segment.scaleY + segment.offsetY;
		}

		public void Init(float toeStrength, float toeLength, float shoulderStrength, float shoulderLength, float shoulderAngle, float gamma)
		{
			float value;
			if (!(toeLength < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(toeLength);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				value = ((toeLength == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(toeLength < num)) ? num : toeLength))))));
			}
			else
			{
				value = 0f;
			}
			float num4 = global::ReSekai.Decompiler.NativeImports.powf(value, 2.2f);
			float num5 = 0f;
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(shoulderLength);
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			float num8 = global::ReSekai.Decompiler.NativeImports.exp2f((shoulderLength == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(shoulderLength > num5)) ? num5 : shoulderLength))))));
			DirectParams srcParams = new DirectParams
			{
				x0 = num4 * 0.5f
			};
			float num12;
			if (!(toeStrength < 0f))
			{
				float num9 = 1f;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(toeStrength);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				num12 = 1f - ((toeStrength == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(toeStrength < num9)) ? num9 : toeStrength))))));
			}
			else
			{
				num12 = 1f;
			}
			srcParams.y0 = num12 * (num4 * 0.5f);
			float num13 = num4 * 0.5f;
			float num17;
			if (!(shoulderStrength < 1E-05f))
			{
				float num14 = 0.99999f;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(shoulderStrength);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				num17 = 1f - ((shoulderStrength == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(shoulderStrength < num14)) ? num14 : shoulderStrength))))));
			}
			else
			{
				num17 = 0.99999f;
			}
			float num21;
			if (!(toeStrength < 0f))
			{
				float num18 = 1f;
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(toeStrength);
				uint num20 = (uint)global::System.BitConverter.SingleToInt32Bits(num18);
				num21 = 1f - ((toeStrength == num18) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | num20)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040 && (num20 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num20 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num20 | 0x400000)) : ((!(toeStrength < num18)) ? num18 : toeStrength))))));
			}
			else
			{
				num21 = 1f;
			}
			srcParams.x1 = num13 + num17 * (1f - num21 * (num4 * 0.5f));
			float num25;
			if (!(toeStrength < 0f))
			{
				float num22 = 1f;
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(toeStrength);
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				num25 = 1f - ((toeStrength == num22) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(toeStrength < num22)) ? num22 : toeStrength))))));
			}
			else
			{
				num25 = 1f;
			}
			float num26 = num25 * (num4 * 0.5f);
			float num30;
			if (!(shoulderStrength < 1E-05f))
			{
				float num27 = 0.99999f;
				uint num28 = (uint)global::System.BitConverter.SingleToInt32Bits(shoulderStrength);
				uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
				num30 = 1f - ((shoulderStrength == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | num29)) : (((num28 & 0x7FFFFFFF) > 2139095040 && (num28 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num28 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num28 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : ((!(shoulderStrength < num27)) ? num27 : shoulderStrength))))));
			}
			else
			{
				num30 = 0.99999f;
			}
			float num34;
			if (!(toeStrength < 0f))
			{
				float num31 = 1f;
				uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(toeStrength);
				uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
				num34 = 1f - ((toeStrength == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | num33)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : ((!(toeStrength < num31)) ? num31 : toeStrength))))));
			}
			else
			{
				num34 = 1f;
			}
			srcParams.y1 = num26 + num30 * (1f - num34 * (num4 * 0.5f));
			float num35 = num8 + -1f;
			float num36 = num4 * 0.5f;
			float num40;
			if (!(toeStrength < 0f))
			{
				float num37 = 1f;
				uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(toeStrength);
				uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
				num40 = 1f - ((toeStrength == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : ((!(toeStrength < num37)) ? num37 : toeStrength))))));
			}
			else
			{
				num40 = 1f;
			}
			srcParams.W = num35 + (num36 + (1f - num40 * (num4 * 0.5f)));
			float num41 = 0f;
			uint num42 = (uint)global::System.BitConverter.SingleToInt32Bits(shoulderLength);
			uint num43 = (uint)global::System.BitConverter.SingleToInt32Bits(num41);
			float num44 = ((shoulderLength == num41) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 & num43)) : (((num42 & 0x7FFFFFFF) > 2139095040 && (num42 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040 && (num43 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : (((num42 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num42 | 0x400000)) : (((num43 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num43 | 0x400000)) : ((!(shoulderLength > num41)) ? num41 : shoulderLength))))));
			float num48;
			if (!(shoulderAngle < 0f))
			{
				float num45 = 1f;
				uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(shoulderAngle);
				uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
				num48 = ((shoulderAngle == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | num47)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : ((!(shoulderAngle < num45)) ? num45 : shoulderAngle))))));
			}
			else
			{
				num48 = 0f;
			}
			float num49 = num8 + -1f;
			float num50 = num4 * 0.5f;
			float num54;
			if (!(toeStrength < 0f))
			{
				float num51 = 1f;
				uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(toeStrength);
				uint num53 = (uint)global::System.BitConverter.SingleToInt32Bits(num51);
				num54 = 1f - ((toeStrength == num51) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | num53)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040 && (num53 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num53 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num53 | 0x400000)) : ((!(toeStrength < num51)) ? num51 : toeStrength))))));
			}
			else
			{
				num54 = 1f;
			}
			float num55 = num49 + (num50 + (1f - num54 * (num4 * 0.5f)));
			float num56 = num8 + -1f;
			float num57 = num4 * 0.5f;
			float num61;
			if (!(toeStrength < 0f))
			{
				float num58 = 1f;
				uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(toeStrength);
				uint num60 = (uint)global::System.BitConverter.SingleToInt32Bits(num58);
				num61 = 1f - ((toeStrength == num58) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | num60)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040 && (num60 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num60 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num60 | 0x400000)) : ((!(toeStrength < num58)) ? num58 : toeStrength))))));
			}
			else
			{
				num61 = 1f;
			}
			srcParams.overshootX = num44 * (num48 * (num55 + (num56 + (num57 + (1f - num61 * (num4 * 0.5f))))));
			float num62 = 0f;
			uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(shoulderLength);
			uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
			float num65 = ((shoulderLength == num62) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 & num64)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : ((!(shoulderLength > num62)) ? num62 : shoulderLength))))));
			float num69;
			if (!(shoulderAngle < 0f))
			{
				float num66 = 1f;
				uint num67 = (uint)global::System.BitConverter.SingleToInt32Bits(shoulderAngle);
				uint num68 = (uint)global::System.BitConverter.SingleToInt32Bits(num66);
				num69 = ((shoulderAngle == num66) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | num68)) : (((num67 & 0x7FFFFFFF) > 2139095040 && (num67 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040 && (num68 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : (((num67 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num67 | 0x400000)) : (((num68 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num68 | 0x400000)) : ((!(shoulderAngle < num66)) ? num66 : shoulderAngle))))));
			}
			else
			{
				num69 = 0f;
			}
			srcParams.overshootY = num65 * (num69 * 0.5f);
			float num70 = 1E-05f;
			uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(gamma);
			uint num72 = (uint)global::System.BitConverter.SingleToInt32Bits(num70);
			srcParams.gamma = ((gamma == num70) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 & num72)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040 && (num72 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num72 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num72 | 0x400000)) : ((!(gamma > num70)) ? num70 : gamma))))));
			InitSegments(srcParams);
		}

		private void InitSegments(DirectParams srcParams)
		{
			whitePoint = srcParams.W;
			Segment[] array = segments;
			inverseWhitePoint = 1f / srcParams.W;
			Segment segment = array[1];
			segment.offsetY = 0f;
			segment.scaleX = 1f;
			segment.offsetX = -(srcParams.y0 - srcParams.x0 / srcParams.W * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f)) / ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f);
			segment.scaleY = 1f;
			float num = global::ReSekai.Decompiler.NativeImports.logf((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f);
			segment.lnA = srcParams.gamma * num;
			segment.B = srcParams.gamma;
			float num2 = global::ReSekai.Decompiler.NativeImports.powf(srcParams.x1 / srcParams.W * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f) + (srcParams.y0 - srcParams.x0 / srcParams.W * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f)), srcParams.gamma + -1f);
			float num3 = global::ReSekai.Decompiler.NativeImports.powf(srcParams.y0, srcParams.gamma);
			float num4 = global::ReSekai.Decompiler.NativeImports.powf(srcParams.y1, srcParams.gamma);
			float num5 = global::ReSekai.Decompiler.NativeImports.powf(srcParams.overshootY + 1f, srcParams.gamma);
			x0 = srcParams.x0 / srcParams.W;
			x1 = srcParams.x1 / srcParams.W;
			Segment segment2 = array[0];
			if (segment2 == null)
			{
				throw new global::System.NullReferenceException();
			}
			float num6 = global::ReSekai.Decompiler.NativeImports.powf(srcParams.x0 / srcParams.W * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f) + (srcParams.y0 - srcParams.x0 / srcParams.W * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f)), srcParams.gamma + -1f);
			segment2.offsetX = 0f;
			segment2.offsetY = 0f;
			segment2.scaleX = 1f;
			segment2.scaleY = 1f;
			float num7 = 1E-05f;
			float num8 = num3;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			float num11 = global::ReSekai.Decompiler.NativeImports.logf((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8))))));
			float num12 = global::ReSekai.Decompiler.NativeImports.logf(srcParams.x0 / srcParams.W);
			float num13 = srcParams.x0 / srcParams.W * (srcParams.gamma * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f) * num6);
			float num14 = 1E-05f;
			float num15 = num3;
			uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
			uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
			segment2.lnA = num11 - num12 * (num13 / ((num15 == num14) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 & num17)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : ((!(num15 > num14)) ? num14 : num15)))))));
			float num18 = srcParams.x0 / srcParams.W * (srcParams.gamma * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f) * num6);
			float num19 = 1E-05f;
			float num20 = num3;
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
			segment2.B = num18 / ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 & num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 > num19)) ? num19 : num20))))));
			Segment segment3 = array[2];
			float num23 = num5 + -1f + 1f;
			float num24 = 1E-05f;
			float num25 = num4;
			uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num25);
			uint num27 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
			float num28 = global::ReSekai.Decompiler.NativeImports.logf(num23 - ((num25 == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 & num27)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040 && (num27 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num27 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num27 | 0x400000)) : ((!(num25 > num24)) ? num24 : num25)))))));
			float num29 = global::ReSekai.Decompiler.NativeImports.logf(srcParams.overshootX / srcParams.W + 1f - srcParams.x1 / srcParams.W);
			segment3.offsetX = srcParams.overshootX / srcParams.W + 1f;
			segment3.offsetY = num5 + -1f + 1f;
			segment3.scaleX = -1f;
			segment3.scaleY = -1f;
			float num30 = (srcParams.overshootX / srcParams.W + 1f - srcParams.x1 / srcParams.W) * (srcParams.gamma * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f) * num2);
			float num31 = num5 + -1f + 1f;
			float num32 = 1E-05f;
			float num33 = num4;
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
			uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			segment3.lnA = num28 - num29 * (num30 / (num31 - ((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 & num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(num33 > num32)) ? num32 : num33))))))));
			float num36 = (srcParams.overshootX / srcParams.W + 1f - srcParams.x1 / srcParams.W) * (srcParams.gamma * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f) * num2);
			float num37 = num5 + -1f + 1f;
			float num38 = 1E-05f;
			float num39 = num4;
			uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num39);
			uint num41 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
			segment3.B = num36 / (num37 - ((num39 == num38) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 & num41)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040 && (num41 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num41 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num41 | 0x400000)) : ((!(num39 > num38)) ? num38 : num39)))))));
			float num56;
			if (1f - (srcParams.overshootX / srcParams.W + 1f) < 0f)
			{
				float num42 = global::ReSekai.Decompiler.NativeImports.logf(-(1f - (srcParams.overshootX / srcParams.W + 1f)));
				float num43 = (srcParams.overshootX / srcParams.W + 1f - srcParams.x1 / srcParams.W) * (srcParams.gamma * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f) * num2);
				float num44 = num5 + -1f + 1f;
				float num45 = 1E-05f;
				float num46 = num4;
				uint num47 = (uint)global::System.BitConverter.SingleToInt32Bits(num46);
				uint num48 = (uint)global::System.BitConverter.SingleToInt32Bits(num45);
				float num49 = num42 * (num43 / (num44 - ((num46 == num45) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 & num48)) : (((num47 & 0x7FFFFFFF) > 2139095040 && (num47 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040 && (num48 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : (((num47 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num47 | 0x400000)) : (((num48 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num48 | 0x400000)) : ((!(num46 > num45)) ? num45 : num46))))))));
				float num50 = (srcParams.overshootX / srcParams.W + 1f - srcParams.x1 / srcParams.W) * (srcParams.gamma * ((srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W != 0f) ? ((srcParams.y1 - srcParams.y0) / (srcParams.x1 / srcParams.W - srcParams.x0 / srcParams.W)) : 1f) * num2);
				float num51 = num5 + -1f + 1f;
				float num52 = 1E-05f;
				float num53 = num4;
				uint num54 = (uint)global::System.BitConverter.SingleToInt32Bits(num53);
				uint num55 = (uint)global::System.BitConverter.SingleToInt32Bits(num52);
				num56 = -global::ReSekai.Decompiler.NativeImports.expf(num49 + (num28 - num29 * (num50 / (num51 - ((num53 == num52) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 & num55)) : (((num54 & 0x7FFFFFFF) > 2139095040 && (num54 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040 && (num55 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : (((num54 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num54 | 0x400000)) : (((num55 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num55 | 0x400000)) : ((!(num53 > num52)) ? num52 : num53))))))))));
			}
			else
			{
				num56 = -0f;
			}
			float offsetY = segment2.offsetY;
			float scaleY = segment2.scaleY;
			segment2.offsetY = offsetY * (1f / (num5 + -1f + 1f + num56));
			segment2.scaleY = 1f / (num5 + -1f + 1f + num56) * scaleY;
			float offsetY2 = segment.offsetY;
			float scaleY2 = segment.scaleY;
			segment.offsetY = 1f / (num5 + -1f + 1f + num56) * offsetY2;
			segment.scaleY = 1f / (num5 + -1f + 1f + num56) * scaleY2;
			float offsetY3 = segment3.offsetY;
			float scaleY3 = segment3.scaleY;
			segment3.offsetY = 1f / (num5 + -1f + 1f + num56) * offsetY3;
			segment3.scaleY = 1f / (num5 + -1f + 1f + num56) * scaleY3;
		}

		private void SolveAB(out float lnA, out float B, float x0, float y0, float m)
		{
			B = x0 * m / y0;
			lnA = global::ReSekai.Decompiler.NativeImports.logf(y0) - global::ReSekai.Decompiler.NativeImports.logf(x0) * (x0 * m / y0);
		}

		private void AsSlopeIntercept(out float m, out float b, float x0, float x1, float y0, float y1)
		{
			m = ((x1 - x0 != 0f) ? ((y1 - y0) / (x1 - x0)) : 1f);
			b = y0 - ((x1 - x0 != 0f) ? ((y1 - y0) / (x1 - x0)) : 1f) * x0;
		}

		private float EvalDerivativeLinearGamma(float m, float b, float g, float x)
		{
			return m * g * global::ReSekai.Decompiler.NativeImports.powf(m * x + b, g + -1f);
		}
	}
}
