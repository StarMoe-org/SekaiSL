using System;

namespace UnityEngine.Timeline
{
	internal struct DiscreteTime : global::System.IComparable
	{
		private const double k_Tick = 1E-12;

		public static readonly DiscreteTime kMaxTime = new DiscreteTime
		{
			m_DiscreteTime = long.MaxValue
		};

		private long m_DiscreteTime;

		public static double tickValue => 1E-12;

		public DiscreteTime(DiscreteTime time)
		{
			this = time;
		}

		internal DiscreteTime(long time)
		{
			m_DiscreteTime = time;
		}

		public DiscreteTime(double time)
		{
			m_DiscreteTime = DoubleToDiscreteTime(time);
		}

		public DiscreteTime(float time)
		{
			m_DiscreteTime = FloatToDiscreteTime(time);
		}

		public DiscreteTime(int time)
		{
			m_DiscreteTime = IntToDiscreteTime(time);
		}

		public DiscreteTime(int frame, double fps)
		{
			m_DiscreteTime = DoubleToDiscreteTime((double)frame * fps);
		}

		public DiscreteTime OneTickBefore()
		{
			DiscreteTime discreteTime = this;
			return new DiscreteTime
			{
				m_DiscreteTime = discreteTime.m_DiscreteTime + -1L
			};
		}

		public DiscreteTime OneTickAfter()
		{
			DiscreteTime discreteTime = this;
			return new DiscreteTime
			{
				m_DiscreteTime = discreteTime.m_DiscreteTime + 1L
			};
		}

		public long GetTick()
		{
			DiscreteTime discreteTime = this;
			return discreteTime.m_DiscreteTime;
		}

		public static DiscreteTime FromTicks(long ticks)
		{
			return new DiscreteTime
			{
				m_DiscreteTime = ticks
			};
		}

		public int CompareTo(object obj)
		{
			if (obj != null && obj is DiscreteTime)
			{
				DiscreteTime discreteTime = this;
				DiscreteTime discreteTime2 = (DiscreteTime)obj;
				return ((long)discreteTime.m_DiscreteTime).CompareTo(discreteTime2.m_DiscreteTime);
			}
			return 1;
		}

		public bool Equals(DiscreteTime other)
		{
			DiscreteTime discreteTime = this;
			return discreteTime.m_DiscreteTime == other.m_DiscreteTime;
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is DiscreteTime)
			{
				DiscreteTime discreteTime = (DiscreteTime)obj;
				DiscreteTime discreteTime2 = this;
				return discreteTime2.m_DiscreteTime == discreteTime.m_DiscreteTime;
			}
			return false;
		}

		private static long DoubleToDiscreteTime(double time)
		{
			if (time / 1E-12 + 0.5 < 9.223372036854776E+18 && time / 1E-12 + 0.5 > -9.223372036854776E+18)
			{
				long result;
				if (time / 1E-12 + 0.5 == double.PositiveInfinity)
				{
					result = long.MinValue;
				}
				else
				{
					double num = time / 1E-12 + 0.5;
					result = ((num != num) ? 0L : ((!(num < 9.223372036854776E+18)) ? long.MaxValue : ((num > -9.223372036854776E+18) ? ((long)num) : long.MinValue)));
				}
				return result;
			}
			throw new global::System.ArgumentOutOfRangeException("Time is over the discrete range.");
		}

		private static long FloatToDiscreteTime(float time)
		{
			if (time / 1E-12f + 0.5f < 9.223372E+18f && time / 1E-12f + 0.5f > -9.223372E+18f)
			{
				long result;
				if (time / 1E-12f + 0.5f == float.PositiveInfinity)
				{
					result = long.MinValue;
				}
				else
				{
					float num = time / 1E-12f + 0.5f;
					result = ((num != num) ? 0L : ((!(num < 9.223372E+18f)) ? long.MaxValue : ((num > -9.223372E+18f) ? ((long)num) : long.MinValue)));
				}
				return result;
			}
			throw new global::System.ArgumentOutOfRangeException("Time is over the discrete range.");
		}

		private static long IntToDiscreteTime(int time)
		{
			return DoubleToDiscreteTime(time);
		}

		private static double ToDouble(long time)
		{
			return (double)time * 1E-12;
		}

		private static float ToFloat(long time)
		{
			return (float)((double)time * 1E-12);
		}

		public static explicit operator double(DiscreteTime b)
		{
			return (double)b.m_DiscreteTime * 1E-12;
		}

		public static explicit operator float(DiscreteTime b)
		{
			return ToFloat(b.m_DiscreteTime);
		}

		public static explicit operator long(DiscreteTime b)
		{
			return b.m_DiscreteTime;
		}

		public static explicit operator DiscreteTime(double time)
		{
			DiscreteTime discreteTime = default;
			return new DiscreteTime(time);
		}

		public static explicit operator DiscreteTime(float time)
		{
			DiscreteTime discreteTime = default;
			return new DiscreteTime(time);
		}

		public static implicit operator DiscreteTime(int time)
		{
			DiscreteTime discreteTime = default;
			return new DiscreteTime(time);
		}

		public static explicit operator DiscreteTime(long time)
		{
			return new DiscreteTime
			{
				m_DiscreteTime = time
			};
		}

		public static bool operator ==(DiscreteTime lhs, DiscreteTime rhs)
		{
			return lhs.m_DiscreteTime == rhs.m_DiscreteTime;
		}

		public static bool operator !=(DiscreteTime lhs, DiscreteTime rhs)
		{
			return lhs.m_DiscreteTime != rhs.m_DiscreteTime;
		}

		public static bool operator >(DiscreteTime lhs, DiscreteTime rhs)
		{
			return lhs.m_DiscreteTime > rhs.m_DiscreteTime;
		}

		public static bool operator <(DiscreteTime lhs, DiscreteTime rhs)
		{
			return lhs.m_DiscreteTime < rhs.m_DiscreteTime;
		}

		public static bool operator <=(DiscreteTime lhs, DiscreteTime rhs)
		{
			return lhs.m_DiscreteTime <= rhs.m_DiscreteTime;
		}

		public static bool operator >=(DiscreteTime lhs, DiscreteTime rhs)
		{
			return lhs.m_DiscreteTime >= rhs.m_DiscreteTime;
		}

		public static DiscreteTime operator +(DiscreteTime lhs, DiscreteTime rhs)
		{
			return new DiscreteTime
			{
				m_DiscreteTime = rhs.m_DiscreteTime + lhs.m_DiscreteTime
			};
		}

		public static DiscreteTime operator -(DiscreteTime lhs, DiscreteTime rhs)
		{
			return new DiscreteTime
			{
				m_DiscreteTime = lhs.m_DiscreteTime - rhs.m_DiscreteTime
			};
		}

		public override string ToString()
		{
			DiscreteTime discreteTime = this;
			return ((long)discreteTime.m_DiscreteTime).ToString();
		}

		public override int GetHashCode()
		{
			DiscreteTime discreteTime = this;
			return ((long)discreteTime.m_DiscreteTime).GetHashCode();
		}

		public static DiscreteTime Min(DiscreteTime lhs, DiscreteTime rhs)
		{
			long discreteTime = global::System.Math.Min(lhs.m_DiscreteTime, rhs.m_DiscreteTime);
			return new DiscreteTime
			{
				m_DiscreteTime = discreteTime
			};
		}

		public static DiscreteTime Max(DiscreteTime lhs, DiscreteTime rhs)
		{
			long discreteTime = global::System.Math.Max(lhs.m_DiscreteTime, rhs.m_DiscreteTime);
			return new DiscreteTime
			{
				m_DiscreteTime = discreteTime
			};
		}

		public static double SnapToNearestTick(double time)
		{
			return (double)DoubleToDiscreteTime(time) * 1E-12;
		}

		public static float SnapToNearestTick(float time)
		{
			return ToFloat(FloatToDiscreteTime(time));
		}

		public static long GetNearestTick(double time)
		{
			return DoubleToDiscreteTime(time);
		}
	}
}
