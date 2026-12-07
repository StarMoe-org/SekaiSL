using System;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal static class Geom
	{
		public static bool IsWindingInside(WindingRule rule, int n)
		{
			if ((uint)rule <= 4u)
			{
				return rule switch
				{
					WindingRule.AbsGeqTwo => (uint)(n + 1) > 2u, 
					WindingRule.Negative => (uint)n >> 31 != 0, 
					WindingRule.Positive => n > 0, 
					WindingRule.NonZero => n != 0, 
					_ => (n & 1) != 0, 
				};
			}
			throw new global::System.Exception("Wrong winding rule");
		}

		public static bool VertCCW(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			float s = v._s;
			float t = v._t;
			float s2 = w._s;
			float t2 = w._t;
			float s3 = u._s;
			float t3 = u._t;
			return s2 * (t3 - t) + (s3 * (t - t2) + s * (t2 - t3)) >= 0f;
		}

		public static bool VertEq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs)
		{
			if (lhs._s == rhs._s)
			{
				return lhs._t == rhs._t;
			}
			return false;
		}

		public static bool VertLeq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs)
		{
			float s = lhs._s;
			float s2 = rhs._s;
			if (s < s2)
			{
				return true;
			}
			if (s == s2)
			{
				return lhs._t <= rhs._t;
			}
			return false;
		}

		public static float EdgeEval(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			float s = v._s;
			float s2 = u._s;
			float s3 = w._s;
			if (!(s - s2 + (s3 - s) > 0f))
			{
				return 0f;
			}
			float t = u._t;
			float t2 = w._t;
			float t3 = w._t;
			float t4 = u._t;
			return v._t - ((!(s - s2 < s3 - s)) ? t2 : t) + ((!(s - s2 < s3 - s)) ? (s3 - s) : (s - s2)) / (s - s2 + (s3 - s)) * (((!(s - s2 < s3 - s)) ? t2 : t) - ((!(s - s2 < s3 - s)) ? t4 : t3));
		}

		public static float EdgeSign(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			float s = v._s;
			float s2 = u._s;
			float s3 = w._s;
			if (!(s - s2 + (s3 - s) > 0f))
			{
				return 0f;
			}
			float t = v._t;
			return (s - s2) * (t - w._t) + (s3 - s) * (t - u._t);
		}

		public static bool TransLeq(MeshUtils.Vertex lhs, MeshUtils.Vertex rhs)
		{
			float t = lhs._t;
			float t2 = rhs._t;
			if (t < t2)
			{
				return true;
			}
			if (t == t2)
			{
				return lhs._s <= rhs._s;
			}
			return false;
		}

		public static float TransEval(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			float t = v._t;
			float t2 = u._t;
			float t3 = w._t;
			if (!(t - t2 + (t3 - t) > 0f))
			{
				return 0f;
			}
			float s = u._s;
			float s2 = w._s;
			float s3 = w._s;
			float s4 = u._s;
			return v._s - ((!(t - t2 < t3 - t)) ? s2 : s) + ((!(t - t2 < t3 - t)) ? (t3 - t) : (t - t2)) / (t - t2 + (t3 - t)) * (((!(t - t2 < t3 - t)) ? s2 : s) - ((!(t - t2 < t3 - t)) ? s4 : s3));
		}

		public static float TransSign(MeshUtils.Vertex u, MeshUtils.Vertex v, MeshUtils.Vertex w)
		{
			float t = v._t;
			float t2 = u._t;
			float t3 = w._t;
			if (!(t - t2 + (t3 - t) > 0f))
			{
				return 0f;
			}
			float s = v._s;
			return (t - t2) * (s - w._s) + (t3 - t) * (s - u._s);
		}

		public static bool EdgeGoesLeft(MeshUtils.Edge e)
		{
			return VertLeq(e._Sym._Org, e._Org);
		}

		public static bool EdgeGoesRight(MeshUtils.Edge e)
		{
			return VertLeq(e._Org, e._Sym._Org);
		}

		public static float VertL1dist(MeshUtils.Vertex u, MeshUtils.Vertex v)
		{
			float s = u._s;
			float s2 = v._s;
			float t = u._t;
			float t2 = v._t;
			return global::System.Math.Abs(s - s2) + global::System.Math.Abs(t - t2);
		}

		public static void AddWinding(MeshUtils.Edge eDst, MeshUtils.Edge eSrc)
		{
			int winding = eDst._winding;
			int winding2 = eSrc._winding;
			MeshUtils.Edge sym = eDst._Sym;
			eDst._winding = winding2 + winding;
			MeshUtils.Edge sym2 = eSrc._Sym;
			int winding3 = sym._winding;
			sym._winding = sym2._winding + winding3;
		}

		public static float Interpolate(float a, float x, float b, float y)
		{
			float num = 0f;
			uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(a);
			uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
			float num4 = ((a == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(a > num)) ? num : a))))));
			float num5 = 0f;
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(b);
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			if (!(num4 <= ((b == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(b > num5)) ? num5 : b))))))))
			{
				float num8 = x - y;
				float num9 = 0f;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(b);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				float num12 = ((b == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : ((!(b > num9)) ? num9 : b))))));
				float num13 = 0f;
				uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(a);
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				float num16 = ((a == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(a > num13)) ? num13 : a))))));
				float num17 = 0f;
				uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(b);
				uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
				return num8 * (num12 / (num16 + ((b == num17) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(b > num17)) ? num17 : b)))))))) + y;
			}
			float num20 = 0f;
			uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(b);
			uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
			if (((b == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 & num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(b > num20)) ? num20 : b)))))) == 0f)
			{
				return (x + y) * 0.5f;
			}
			float num23 = y - x;
			float num24 = 0f;
			uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(a);
			uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
			float num27 = ((a == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 & num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(a > num24)) ? num24 : a))))));
			float num28 = 0f;
			uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(a);
			uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
			float num31 = ((a == num28) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 & num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(a > num28)) ? num28 : a))))));
			float num32 = 0f;
			uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(b);
			uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
			return num23 * (num27 / (num31 + ((b == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 & num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : ((!(b > num32)) ? num32 : b)))))))) + x;
		}

		private static void Swap(ref MeshUtils.Vertex a, ref MeshUtils.Vertex b)
		{
			MeshUtils.Vertex vertex = b;
			MeshUtils.Vertex vertex2 = a;
			a = vertex;
			b = vertex2;
		}

		public static void EdgeIntersect(MeshUtils.Vertex o1, MeshUtils.Vertex d1, MeshUtils.Vertex o2, MeshUtils.Vertex d2, MeshUtils.Vertex v)
		{
			MeshUtils.Vertex vertex;
			MeshUtils.Vertex vertex2;
			if (VertLeq(o1, d1))
			{
				vertex = o1;
				vertex2 = d1;
			}
			else
			{
				vertex = d1;
				vertex2 = o1;
			}
			MeshUtils.Vertex vertex3;
			MeshUtils.Vertex vertex4;
			if (VertLeq(o2, d2))
			{
				vertex3 = o2;
				vertex4 = d2;
			}
			else
			{
				vertex3 = d2;
				vertex4 = o2;
			}
			if (!VertLeq(vertex, vertex3))
			{
				MeshUtils.Vertex vertex5 = vertex;
				MeshUtils.Vertex vertex6 = vertex4;
				MeshUtils.Vertex vertex7 = vertex2;
				vertex = vertex3;
				vertex4 = vertex7;
				vertex2 = vertex6;
				vertex3 = vertex5;
			}
			if (VertLeq(vertex3, vertex2))
			{
				if (VertLeq(vertex2, vertex4))
				{
					float num = EdgeEval(vertex, vertex3, vertex2);
					float num2 = EdgeEval(vertex3, vertex2, vertex4);
					float s = vertex3._s;
					float s2 = vertex2._s;
					float num3 = ((!(num + num2 < 0f)) ? num : (-num));
					float num4 = 0f;
					float num5 = num3;
					uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
					float num8 = ((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 > num4)) ? num4 : num5))))));
					float num9 = ((!(num + num2 < 0f)) ? num2 : (-num2));
					float num10 = 0f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					if (!(num8 <= ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 & num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 > num10)) ? num10 : num11))))))))
					{
						float num14 = ((!(num + num2 < 0f)) ? num2 : (-num2));
						float num15 = 0f;
						float num16 = num14;
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
						float num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 & num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 > num15)) ? num15 : num16))))));
						float num20 = ((!(num + num2 < 0f)) ? num : (-num));
						float num21 = 0f;
						float num22 = num20;
						uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
						uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
						float num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 > num21)) ? num21 : num22))))));
						float num26 = ((!(num + num2 < 0f)) ? num2 : (-num2));
						float num27 = 0f;
						float num28 = num26;
						uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
						uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
						v._s = s2 + num19 / (num25 + ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 & num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(num28 > num27)) ? num27 : num28))))))) * (s - s2);
					}
					else
					{
						float num31 = ((!(num + num2 < 0f)) ? num2 : (-num2));
						float num32 = 0f;
						float num33 = num31;
						uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num33);
						uint num35 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
						if (((num33 == num32) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 & num35)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040 && (num35 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num35 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num35 | 0x400000)) : ((!(num33 > num32)) ? num32 : num33)))))) == 0f)
						{
							v._s = (s + s2) * 0.5f;
						}
						else
						{
							float num36 = ((!(num + num2 < 0f)) ? num : (-num));
							float num37 = 0f;
							float num38 = num36;
							uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num38);
							uint num40 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
							float num41 = ((num38 == num37) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 & num40)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040 && (num40 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num40 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num40 | 0x400000)) : ((!(num38 > num37)) ? num37 : num38))))));
							float num42 = ((!(num + num2 < 0f)) ? num : (-num));
							float num43 = 0f;
							float num44 = num42;
							uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num44);
							uint num46 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
							float num47 = ((num44 == num43) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 & num46)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040 && (num46 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num46 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num46 | 0x400000)) : ((!(num44 > num43)) ? num43 : num44))))));
							float num48 = ((!(num + num2 < 0f)) ? num2 : (-num2));
							float num49 = 0f;
							float num50 = num48;
							uint num51 = (uint)global::System.BitConverter.SingleToInt32Bits(num50);
							uint num52 = (uint)global::System.BitConverter.SingleToInt32Bits(num49);
							v._s = s + num41 / (num47 + ((num50 == num49) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 & num52)) : (((num51 & 0x7FFFFFFF) > 2139095040 && (num51 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040 && (num52 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : (((num51 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num51 | 0x400000)) : (((num52 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num52 | 0x400000)) : ((!(num50 > num49)) ? num49 : num50))))))) * (s2 - s);
						}
					}
				}
				else
				{
					float num53 = EdgeSign(vertex, vertex3, vertex2);
					float num54 = EdgeSign(vertex, vertex4, vertex2);
					float s3 = vertex3._s;
					float s4 = vertex4._s;
					float num55 = ((!(num53 - num54 < 0f)) ? num53 : (-num53));
					float num56 = 0f;
					float num57 = num55;
					uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num57);
					uint num59 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
					float num60 = ((num57 == num56) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 & num59)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040 && (num59 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num59 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num59 | 0x400000)) : ((!(num57 > num56)) ? num56 : num57))))));
					float num61 = ((!(num53 - num54 < 0f)) ? (-num54) : num54);
					float num62 = 0f;
					float num63 = num61;
					uint num64 = (uint)global::System.BitConverter.SingleToInt32Bits(num63);
					uint num65 = (uint)global::System.BitConverter.SingleToInt32Bits(num62);
					float s5;
					if (!(num60 <= ((num63 == num62) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 & num65)) : (((num64 & 0x7FFFFFFF) > 2139095040 && (num64 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040 && (num65 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : (((num64 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num64 | 0x400000)) : (((num65 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num65 | 0x400000)) : ((!(num63 > num62)) ? num62 : num63))))))))
					{
						float num66 = ((!(num53 - num54 < 0f)) ? (-num54) : num54);
						float num67 = 0f;
						float num68 = num66;
						uint num69 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
						uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num67);
						float num71 = ((num68 == num67) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 & num70)) : (((num69 & 0x7FFFFFFF) > 2139095040 && (num69 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num69 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num69 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : ((!(num68 > num67)) ? num67 : num68))))));
						float num72 = ((!(num53 - num54 < 0f)) ? num53 : (-num53));
						float num73 = 0f;
						float num74 = num72;
						uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
						uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
						float num77 = ((num74 == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 & num76)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : ((!(num74 > num73)) ? num73 : num74))))));
						float num78 = ((!(num53 - num54 < 0f)) ? (-num54) : num54);
						float num79 = 0f;
						float num80 = num78;
						uint num81 = (uint)global::System.BitConverter.SingleToInt32Bits(num80);
						uint num82 = (uint)global::System.BitConverter.SingleToInt32Bits(num79);
						s5 = s4 + num71 / (num77 + ((num80 == num79) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 & num82)) : (((num81 & 0x7FFFFFFF) > 2139095040 && (num81 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040 && (num82 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : (((num81 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num81 | 0x400000)) : (((num82 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num82 | 0x400000)) : ((!(num80 > num79)) ? num79 : num80))))))) * (s3 - s4);
					}
					else
					{
						float num83 = ((!(num53 - num54 < 0f)) ? (-num54) : num54);
						float num84 = 0f;
						float num85 = num83;
						uint num86 = (uint)global::System.BitConverter.SingleToInt32Bits(num85);
						uint num87 = (uint)global::System.BitConverter.SingleToInt32Bits(num84);
						if (((num85 == num84) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 & num87)) : (((num86 & 0x7FFFFFFF) > 2139095040 && (num86 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040 && (num87 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : (((num86 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num86 | 0x400000)) : (((num87 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num87 | 0x400000)) : ((!(num85 > num84)) ? num84 : num85)))))) == 0f)
						{
							s5 = (s3 + s4) * 0.5f;
						}
						else
						{
							float num88 = ((!(num53 - num54 < 0f)) ? num53 : (-num53));
							float num89 = 0f;
							float num90 = num88;
							uint num91 = (uint)global::System.BitConverter.SingleToInt32Bits(num90);
							uint num92 = (uint)global::System.BitConverter.SingleToInt32Bits(num89);
							float num93 = ((num90 == num89) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 & num92)) : (((num91 & 0x7FFFFFFF) > 2139095040 && (num91 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040 && (num92 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : (((num91 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num91 | 0x400000)) : (((num92 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num92 | 0x400000)) : ((!(num90 > num89)) ? num89 : num90))))));
							float num94 = ((!(num53 - num54 < 0f)) ? num53 : (-num53));
							float num95 = 0f;
							float num96 = num94;
							uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num96);
							uint num98 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
							float num99 = ((num96 == num95) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 & num98)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040 && (num98 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num98 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num98 | 0x400000)) : ((!(num96 > num95)) ? num95 : num96))))));
							float num100 = ((!(num53 - num54 < 0f)) ? (-num54) : num54);
							float num101 = 0f;
							float num102 = num100;
							uint num103 = (uint)global::System.BitConverter.SingleToInt32Bits(num102);
							uint num104 = (uint)global::System.BitConverter.SingleToInt32Bits(num101);
							s5 = s3 + num93 / (num99 + ((num102 == num101) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 & num104)) : (((num103 & 0x7FFFFFFF) > 2139095040 && (num103 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040 && (num104 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : (((num103 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num103 | 0x400000)) : (((num104 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num104 | 0x400000)) : ((!(num102 > num101)) ? num101 : num102))))))) * (s4 - s3);
						}
					}
					v._s = s5;
				}
			}
			else
			{
				v._s = (vertex3._s + vertex2._s) * 0.5f;
			}
			if (!TransLeq(vertex, vertex2))
			{
				MeshUtils.Vertex vertex8 = vertex2;
				vertex2 = vertex;
				vertex = vertex8;
			}
			if (!TransLeq(vertex3, vertex4))
			{
				MeshUtils.Vertex vertex9 = vertex4;
				vertex4 = vertex3;
				vertex3 = vertex9;
			}
			if (!TransLeq(vertex, vertex3))
			{
				MeshUtils.Vertex vertex10 = vertex;
				MeshUtils.Vertex vertex11 = vertex4;
				MeshUtils.Vertex vertex12 = vertex2;
				vertex = vertex3;
				vertex4 = vertex12;
				vertex2 = vertex11;
				vertex3 = vertex10;
			}
			float t3;
			if (TransLeq(vertex3, vertex2))
			{
				float t;
				float t2;
				float num129;
				float num130;
				float num142;
				float num143;
				if (TransLeq(vertex2, vertex4))
				{
					float num105 = TransEval(vertex, vertex3, vertex2);
					float num106 = TransEval(vertex3, vertex2, vertex4);
					t = vertex3._t;
					t2 = vertex2._t;
					float num107 = ((!(num105 + num106 < 0f)) ? num105 : (-num105));
					float num108 = 0f;
					float num109 = num107;
					uint num110 = (uint)global::System.BitConverter.SingleToInt32Bits(num109);
					uint num111 = (uint)global::System.BitConverter.SingleToInt32Bits(num108);
					float num112 = ((num109 == num108) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 & num111)) : (((num110 & 0x7FFFFFFF) > 2139095040 && (num110 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040 && (num111 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : (((num110 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : (((num111 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num111 | 0x400000)) : ((!(num109 > num108)) ? num108 : num109))))));
					float num113 = ((!(num105 + num106 < 0f)) ? num106 : (-num106));
					float num114 = 0f;
					float num115 = num113;
					uint num116 = (uint)global::System.BitConverter.SingleToInt32Bits(num115);
					uint num117 = (uint)global::System.BitConverter.SingleToInt32Bits(num114);
					if (!(num112 <= ((num115 == num114) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 & num117)) : (((num116 & 0x7FFFFFFF) > 2139095040 && (num116 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : (((num117 & 0x7FFFFFFF) > 2139095040 && (num117 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : (((num116 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num116 | 0x400000)) : (((num117 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num117 | 0x400000)) : ((!(num115 > num114)) ? num114 : num115))))))))
					{
						float num118 = ((!(num105 + num106 < 0f)) ? num106 : (-num106));
						float num119 = 0f;
						float num120 = num118;
						uint num121 = (uint)global::System.BitConverter.SingleToInt32Bits(num120);
						uint num122 = (uint)global::System.BitConverter.SingleToInt32Bits(num119);
						float num123 = ((num120 == num119) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 & num122)) : (((num121 & 0x7FFFFFFF) > 2139095040 && (num121 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : (((num122 & 0x7FFFFFFF) > 2139095040 && (num122 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num121 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num121 | 0x400000)) : (((num122 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : ((!(num120 > num119)) ? num119 : num120))))));
						float num124 = ((!(num105 + num106 < 0f)) ? num105 : (-num105));
						float num125 = 0f;
						float num126 = num124;
						uint num127 = (uint)global::System.BitConverter.SingleToInt32Bits(num126);
						uint num128 = (uint)global::System.BitConverter.SingleToInt32Bits(num125);
						num129 = ((num126 == num125) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 & num128)) : (((num127 & 0x7FFFFFFF) > 2139095040 && (num127 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : (((num128 & 0x7FFFFFFF) > 2139095040 && (num128 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num128 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : (((num128 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num128 | 0x400000)) : ((!(num126 > num125)) ? num125 : num126))))));
						num130 = num123;
						t3 = t2 + num130 / (num129 + num130) * (t - t2);
						goto IL_2ead;
					}
					float num131 = ((!(num105 + num106 < 0f)) ? num106 : (-num106));
					float num132 = 0f;
					float num133 = num131;
					uint num134 = (uint)global::System.BitConverter.SingleToInt32Bits(num133);
					uint num135 = (uint)global::System.BitConverter.SingleToInt32Bits(num132);
					float num136 = ((num133 == num132) ? global::System.BitConverter.Int32BitsToSingle((int)(num134 & num135)) : (((num134 & 0x7FFFFFFF) > 2139095040 && (num134 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num134 | 0x400000)) : (((num135 & 0x7FFFFFFF) > 2139095040 && (num135 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num134 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num134 | 0x400000)) : (((num135 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : ((!(num133 > num132)) ? num132 : num133))))));
					float num137 = ((!(num105 + num106 < 0f)) ? num105 : (-num105));
					float num138 = 0f;
					float num139 = num137;
					uint num140 = (uint)global::System.BitConverter.SingleToInt32Bits(num139);
					uint num141 = (uint)global::System.BitConverter.SingleToInt32Bits(num138);
					num142 = ((num139 == num138) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 & num141)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040 && (num141 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : ((!(num139 > num138)) ? num138 : num139))))));
					num143 = num136;
				}
				else
				{
					float num144 = TransSign(vertex, vertex3, vertex2);
					float num145 = TransSign(vertex, vertex4, vertex2);
					t = vertex3._t;
					t2 = vertex4._t;
					float num146 = ((!(num144 - num145 < 0f)) ? num144 : (-num144));
					float num147 = 0f;
					float num148 = num146;
					uint num149 = (uint)global::System.BitConverter.SingleToInt32Bits(num148);
					uint num150 = (uint)global::System.BitConverter.SingleToInt32Bits(num147);
					float num151 = ((num148 == num147) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 & num150)) : (((num149 & 0x7FFFFFFF) > 2139095040 && (num149 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : (((num150 & 0x7FFFFFFF) > 2139095040 && (num150 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num150 | 0x400000)) : (((num149 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : (((num150 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num150 | 0x400000)) : ((!(num148 > num147)) ? num147 : num148))))));
					float num152 = ((!(num144 - num145 < 0f)) ? (-num145) : num145);
					float num153 = 0f;
					float num154 = num152;
					uint num155 = (uint)global::System.BitConverter.SingleToInt32Bits(num154);
					uint num156 = (uint)global::System.BitConverter.SingleToInt32Bits(num153);
					if (!(num151 <= ((num154 == num153) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 & num156)) : (((num155 & 0x7FFFFFFF) > 2139095040 && (num155 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : (((num156 & 0x7FFFFFFF) > 2139095040 && (num156 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num156 | 0x400000)) : (((num155 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num155 | 0x400000)) : (((num156 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num156 | 0x400000)) : ((!(num154 > num153)) ? num153 : num154))))))))
					{
						float num157 = ((!(num144 - num145 < 0f)) ? (-num145) : num145);
						float num158 = 0f;
						float num159 = num157;
						uint num160 = (uint)global::System.BitConverter.SingleToInt32Bits(num159);
						uint num161 = (uint)global::System.BitConverter.SingleToInt32Bits(num158);
						float num162 = ((num159 == num158) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 & num161)) : (((num160 & 0x7FFFFFFF) > 2139095040 && (num160 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 | 0x400000)) : (((num161 & 0x7FFFFFFF) > 2139095040 && (num161 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : (((num160 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 | 0x400000)) : (((num161 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num161 | 0x400000)) : ((!(num159 > num158)) ? num158 : num159))))));
						float num163 = ((!(num144 - num145 < 0f)) ? num144 : (-num144));
						float num164 = 0f;
						float num165 = num163;
						uint num166 = (uint)global::System.BitConverter.SingleToInt32Bits(num165);
						uint num167 = (uint)global::System.BitConverter.SingleToInt32Bits(num164);
						num129 = ((num165 == num164) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 & num167)) : (((num166 & 0x7FFFFFFF) > 2139095040 && (num166 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 | 0x400000)) : (((num167 & 0x7FFFFFFF) > 2139095040 && (num167 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 | 0x400000)) : (((num166 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 | 0x400000)) : (((num167 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num167 | 0x400000)) : ((!(num165 > num164)) ? num164 : num165))))));
						num130 = num162;
						t3 = t2 + num130 / (num129 + num130) * (t - t2);
						goto IL_2ead;
					}
					float num168 = ((!(num144 - num145 < 0f)) ? (-num145) : num145);
					float num169 = 0f;
					float num170 = num168;
					uint num171 = (uint)global::System.BitConverter.SingleToInt32Bits(num170);
					uint num172 = (uint)global::System.BitConverter.SingleToInt32Bits(num169);
					float num173 = ((num170 == num169) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 & num172)) : (((num171 & 0x7FFFFFFF) > 2139095040 && (num171 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num172 & 0x7FFFFFFF) > 2139095040 && (num172 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : (((num171 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num172 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num172 | 0x400000)) : ((!(num170 > num169)) ? num169 : num170))))));
					float num174 = ((!(num144 - num145 < 0f)) ? num144 : (-num144));
					float num175 = 0f;
					float num176 = num174;
					uint num177 = (uint)global::System.BitConverter.SingleToInt32Bits(num176);
					uint num178 = (uint)global::System.BitConverter.SingleToInt32Bits(num175);
					num142 = ((num176 == num175) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 & num178)) : (((num177 & 0x7FFFFFFF) > 2139095040 && (num177 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | 0x400000)) : (((num178 & 0x7FFFFFFF) > 2139095040 && (num178 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : (((num177 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num177 | 0x400000)) : (((num178 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : ((!(num176 > num175)) ? num175 : num176))))));
					num143 = num173;
				}
				t3 = ((num143 != 0f) ? (t + num142 / (num142 + num143) * (t2 - t)) : ((t + t2) * 0.5f));
			}
			else
			{
				t3 = (vertex3._t + vertex2._t) * 0.5f;
			}
			IL_2ead:
			v._t = t3;
		}
	}
}
