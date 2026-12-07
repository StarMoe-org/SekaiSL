using System;

namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal struct Vec3
	{
		public static readonly Vec3 Zero;

		public float X;

		public float Y;

		public float Z;

		public float this[int index]
		{
			get
			{
				return index switch
				{
					0 => X, 
					1 => Y, 
					2 => Z, 
					_ => throw new global::System.IndexOutOfRangeException(), 
				};
			}
			set
			{
				switch (index)
				{
				default:
					throw new global::System.IndexOutOfRangeException();
				case 0:
					X = value;
					break;
				case 1:
					Y = value;
					break;
				case 2:
					Z = value;
					break;
				}
			}
		}

		public static void Sub(ref Vec3 lhs, ref Vec3 rhs, out Vec3 result)
		{
			result = default;
			float x = lhs.X;
			float y = lhs.Y;
			float x2 = rhs.X;
			float y2 = rhs.Y;
			result.X = x - x2;
			result.Y = y - y2;
			result.Z = lhs.Z - rhs.Z;
		}

		public static void Neg(ref Vec3 v)
		{
			float x = v.X;
			float y = v.Y;
			float z = v.Z;
			v = new Vec3
			{
				X = -x,
				Y = -y,
				Z = -z
			};
		}

		public static void Dot(ref Vec3 u, ref Vec3 v, out float dot)
		{
			float x = u.X;
			float y = u.Y;
			dot = x * v.X + y * v.Y + u.Z * v.Z;
		}

		public static void Normalize(ref Vec3 v)
		{
			float x = v.X;
			float y = v.Y;
			float z = v.Z;
			float x2 = v.X;
			float y2 = v.Y;
			float z2 = v.Z;
			v = new Vec3
			{
				X = x2 * (1f / (float)global::System.Math.Sqrt(x * x + y * y + z * z)),
				Y = y2 * (1f / (float)global::System.Math.Sqrt(x * x + y * y + z * z)),
				Z = 1f / (float)global::System.Math.Sqrt(x * x + y * y + z * z) * z2
			};
		}

		public static int LongAxis(ref Vec3 v)
		{
			float y = v.Y;
			float x = v.X;
			float z = v.Z;
			float x2 = v.X;
			float y2 = v.Y;
			return (!(global::System.Math.Abs(z) > global::System.Math.Abs((global::System.Math.Abs(y) > global::System.Math.Abs(x)) ? y2 : x2))) ? (((global::System.Math.Abs(y) > global::System.Math.Abs(x)) ? 1 : 0) & 1) : 2;
		}

		public override string ToString()
		{
			return $"{X}, {Y}, {Z}";
		}
	}
}
