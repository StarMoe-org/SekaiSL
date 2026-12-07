namespace UnityEngine.Rendering.Universal
{
	internal struct IntPoint
	{
		public long N;

		public long X;

		public long Y;

		public long D;

		public double NX;

		public double NY;

		public IntPoint(long X, long Y)
		{
			this = default;
			this.N = -1L;
			this.X = X;
			this.Y = Y;
		}

		public IntPoint(double x, double y)
		{
			IntPoint intPoint = new IntPoint
			{
				N = -1L
			};
			long x2;
			if (x == double.PositiveInfinity)
			{
				x2 = long.MinValue;
			}
			else
			{
				x2 = ((x != x) ? 0L : ((!(x < 9.223372036854776E+18)) ? long.MaxValue : ((x > -9.223372036854776E+18) ? ((long)x) : long.MinValue)));
			}
			intPoint.X = x2;
			long y2;
			if (y == double.PositiveInfinity)
			{
				y2 = long.MinValue;
			}
			else
			{
				y2 = ((y != y) ? 0L : ((!(y < 9.223372036854776E+18)) ? long.MaxValue : ((y > -9.223372036854776E+18) ? ((long)y) : long.MinValue)));
			}
			intPoint.Y = y2;
			this = intPoint;
		}

		public IntPoint(IntPoint pt)
		{
			this = pt;
		}

		public static bool operator ==(IntPoint a, IntPoint b)
		{
			if (a.X == b.X)
			{
				return a.Y == b.Y;
			}
			return false;
		}

		public static bool operator !=(IntPoint a, IntPoint b)
		{
			if (a.X == b.X)
			{
				return a.Y != b.Y;
			}
			return true;
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				if (!(obj is IntPoint))
				{
					return false;
				}
				IntPoint reference = (IntPoint)obj;
				long x = reference.X;
				if (X != x)
				{
					return false;
				}
				long y = reference.Y;
				return Y == y;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
