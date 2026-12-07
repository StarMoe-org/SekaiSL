using System;

namespace Sekai.MusicScoreMaker.Ingame.Models
{
	public class SelectedTargetOperation
	{
		public enum NoteTapPosition
		{
			none,
			center,
			left,
			right
		}

		private const float DRAG_TO_LANE_COEFFICIENT = 0.01f;

		public long deltaTicks;

		public int deltaLane;

		public NoteTapPosition noteTapPosition;

		public void Expand(NoteTapPosition position)
		{
			noteTapPosition = position;
		}

		public void ExpandDrag(NoteTapPosition position, float dragDelta)
		{
			noteTapPosition = position;
			int num = deltaLane;
			double num4;
			if (!(dragDelta * 0.01f >= 0f))
			{
				if ((((double)(dragDelta * 0.01f) != global::System.Math.Truncate(dragDelta * 0.01f)) ? ((double)(dragDelta * 0.01f) - global::System.Math.Truncate(dragDelta * 0.01f)) : (((double)(dragDelta * 0.01f) == 0.0) ? ((double)(dragDelta * 0.01f)) : ((!((double)(dragDelta * 0.01f) < 0.0)) ? 0.0 : -0.0))) == -0.5)
				{
					double num2 = -1.0;
					double num3 = global::System.Math.Truncate(dragDelta * 0.01f);
					num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(dragDelta * 0.01f) + num2) : global::System.Math.Truncate(dragDelta * 0.01f));
				}
				else
				{
					num4 = global::System.Math.Ceiling((double)(dragDelta * 0.01f) + -0.5);
				}
			}
			else if ((((double)(dragDelta * 0.01f) != global::System.Math.Truncate(dragDelta * 0.01f)) ? ((double)(dragDelta * 0.01f) - global::System.Math.Truncate(dragDelta * 0.01f)) : (((double)(dragDelta * 0.01f) == 0.0) ? ((double)(dragDelta * 0.01f)) : ((!((double)(dragDelta * 0.01f) < 0.0)) ? 0.0 : -0.0))) == 0.5)
			{
				double num2 = 1.0;
				double num5 = global::System.Math.Truncate(dragDelta * 0.01f);
				num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(dragDelta * 0.01f) + num2) : global::System.Math.Truncate(dragDelta * 0.01f));
			}
			else
			{
				num4 = global::System.Math.Floor((double)(dragDelta * 0.01f) + 0.5);
			}
			int num6;
			if (num4 == double.PositiveInfinity)
			{
				num6 = int.MinValue;
			}
			else
			{
				double num7 = num4;
				num6 = ((num7 == num7) ? ((!(num7 < 2147483648.0)) ? int.MaxValue : ((num7 > -2147483648.0) ? ((int)num7) : int.MinValue)) : 0);
			}
			deltaLane = num6 + num;
		}
	}
}
