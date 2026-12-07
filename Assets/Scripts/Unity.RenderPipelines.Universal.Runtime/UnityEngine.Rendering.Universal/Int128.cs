namespace UnityEngine.Rendering.Universal
{
	internal struct Int128
	{
		private long hi;

		private ulong lo;

		public Int128(long _lo)
		{
			this.hi = (long)((ulong)_lo >> 63 << 63) >> 63;
			this.lo = (ulong)_lo;
		}

		public Int128(long _hi, ulong _lo)
		{
			this.hi = _hi;
			this.lo = _lo;
		}

		public Int128(Int128 val)
		{
			this = val;
		}

		public bool IsNegative()
		{
			return (ulong)hi >> 63 != 0L;
		}

		public static bool operator ==(Int128 val1, Int128 val2)
		{
			if ((object)val1 != (object)val2)
			{
				return val1.hi == val2.hi && val1.lo == val2.lo;
			}
			return true;
		}

		public static bool operator !=(Int128 val1, Int128 val2)
		{
			return !(val1 == val2);
		}

		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				if (!(obj is Int128))
				{
					return false;
				}
				Int128 reference = (Int128)obj;
				if (reference.hi != hi)
				{
					return false;
				}
				return reference.lo == lo;
			}
			return false;
		}

		public override int GetHashCode()
		{
			int hashCode = this.hi.GetHashCode();
			return lo.GetHashCode() ^ hashCode;
		}

		public static bool operator >(Int128 val1, Int128 val2)
		{
			return (((val1.hi != val2.hi) ? (((val1.hi > val2.hi) ? 1 : 0) & 1) : (((val1.lo > val2.lo) ? 1 : 0) & 1)) & 0xFF) != 0;
		}

		public static bool operator <(Int128 val1, Int128 val2)
		{
			return (((val1.hi != val2.hi) ? (((val1.hi < val2.hi) ? 1 : 0) & 1) : (((val1.lo < val2.lo) ? 1 : 0) & 1)) & 0xFF) != 0;
		}

		public static Int128 operator +(Int128 lhs, Int128 rhs)
		{
			return new Int128
			{
				hi = ((rhs.lo + lhs.lo < rhs.lo) ? (rhs.hi + lhs.hi + 1L) : (rhs.hi + lhs.hi)),
				lo = rhs.lo + lhs.lo
			};
		}

		public static Int128 operator -(Int128 lhs, Int128 rhs)
		{
			return new Int128
			{
				hi = ((lhs.lo - rhs.lo < 0L - rhs.lo) ? (((rhs.lo != 0L) ? (~rhs.hi) : (0L - rhs.hi)) + lhs.hi + 1L) : (((rhs.lo != 0L) ? (~rhs.hi) : (0L - rhs.hi)) + lhs.hi)),
				lo = lhs.lo - rhs.lo
			};
		}

		public static Int128 operator -(Int128 val)
		{
			return new Int128
			{
				hi = ((val.lo != 0L) ? (~val.hi) : (0L - val.hi)),
				lo = 0L - val.lo
			};
		}

		public static explicit operator double(Int128 val)
		{
			if ((ulong)val.hi >> 63 << 63 == 0L)
			{
				return (double)val.hi * 1.8446744073709552E+19 + (double)val.lo;
			}
			if (val.lo != 0L)
			{
				return -((double)(~val.hi) * 1.8446744073709552E+19 + (double)(~val.lo));
			}
			return (double)val.hi * 1.8446744073709552E+19;
		}

		public static Int128 Int128Mul(long lhs, long rhs)
		{
			if ((ulong)(uint)((((ulong)rhs >> 63 != 0L != ((ulong)lhs >> 63 != 0L)) ? 1 : 0) & 1) << 63 == 0L)
			{
				return new Int128
				{
					hi = (long)(((ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL) + (long)((ulong)(uint)((int)(((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (int)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (int)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (int)(((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) << 32)) < (ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL))) ? (((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * ((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + ((ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (long)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (long)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) >> 32) + 1L) : (((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * ((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + ((ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (long)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (long)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) >> 32))),
					lo = (ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) + ((ulong)(uint)((int)(((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (int)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (int)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (int)(((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) << 32)
				};
			}
			return new Int128
			{
				hi = (long)(((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL) + (long)((ulong)(uint)((int)(((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (int)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (int)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (int)(((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) << 32) != 0L) ? (~(((ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL) + (long)((ulong)(uint)((int)(((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (int)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (int)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (int)(((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) << 32)) < (ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL))) ? (((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * ((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + ((ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (long)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (long)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) >> 32) + 1L) : (((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * ((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + ((ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (long)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (long)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) >> 32)))) : (0L - (((ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL) + (long)((ulong)(uint)((int)(((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (int)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (int)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (int)(((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) << 32)) < (ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL))) ? (((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * ((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + ((ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (long)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (long)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) >> 32) + 1L) : (((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * ((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + ((ulong)((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (long)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (long)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) >> 32))))),
				lo = (ulong)(0L - ((((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL) + (long)((ulong)(uint)((int)(((rhs < 0L) ? (-rhs) : rhs) & 0xFFFFFFFFL) * (int)((ulong)((lhs < 0L) ? (-lhs) : lhs) >> 32) + (int)((ulong)((rhs < 0L) ? (-rhs) : rhs) >> 32) * (int)(((lhs < 0L) ? (-lhs) : lhs) & 0xFFFFFFFFL)) << 32)))
			};
		}
	}
}
