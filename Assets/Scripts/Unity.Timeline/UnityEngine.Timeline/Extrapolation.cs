using System;

namespace UnityEngine.Timeline
{
	internal static class Extrapolation
	{
		internal static readonly double kMinExtrapolationTime = TimeUtility.kTimeEpsilon * 1000.0;

		internal static void CalculateExtrapolationTimes(this TrackAsset asset)
		{
			TimelineClip[] clips = asset.clips;
			if (clips == null || clips.Length == 0 || !clips[0].SupportsExtrapolation())
			{
				return;
			}
			TimelineClip[] array = SortClipsByStartTime(clips);
			int num = array.Length;
			if (num == 0)
			{
				return;
			}
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					double num5;
					if (num >= 1)
					{
						long num4 = 0L;
						num5 = double.PositiveInfinity;
						while (true)
						{
							if (num2 != num4)
							{
								TimelineClip timelineClip = array[(nint)num4];
								if (timelineClip == null)
								{
									throw new global::System.NullReferenceException();
								}
								TimelineClip timelineClip2 = array[(nint)num2];
								double start = timelineClip.start;
								double end = timelineClip2.end;
								if (start - end < num5 && start - end >= -TimeUtility.kTimeEpsilon)
								{
									num5 = global::System.Math.Min(num5, start - end);
								}
								TimelineClip timelineClip3 = array[(nint)num4];
								if (timelineClip3 == null)
								{
									throw new global::System.NullReferenceException();
								}
								TimelineClip timelineClip4 = array[(nint)num2];
								if (timelineClip3.start <= timelineClip4.end && array[(nint)num4].end > array[(nint)num2].end)
								{
									num5 = 0.0;
								}
							}
							if (num4 + 1L >= array.Length)
							{
								break;
							}
							num4++;
						}
					}
					else
					{
						num5 = double.PositiveInfinity;
					}
					num = array.Length;
					double num6 = kMinExtrapolationTime;
					array[(nint)num2].SetPostExtrapolationTime((num5 <= num6) ? 0.0 : num5);
					if (num3 + 1 >= num)
					{
						break;
					}
					num2++;
					num3++;
				}
			}
			TimelineClip timelineClip5 = array[0];
			timelineClip5.SetPreExtrapolationTime(global::System.Math.Max(0.0, timelineClip5.start));
			int num7 = array.Length;
			if (num7 < 2)
			{
				return;
			}
			long num8 = 1L;
			int num9 = 0;
			int num10 = 1;
			while (true)
			{
				if (num7 == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num11 = 0L;
				int num12 = 0;
				bool flag = false;
				bool flag2 = true;
				int num13 = -1;
				double num14 = 0.0;
				double num18;
				while (true)
				{
					double end2 = array[(nint)num11].end;
					double start2 = array[(nint)num8].start;
					if (!(end2 > start2))
					{
						double end3 = array[(nint)num11].end;
						if (num9 != num12)
						{
							if ((uint)(num12 + 1) >= (uint)array.Length)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							ulong num15 = (uint)(num12 + 1);
							int num16 = num12 + 1;
							bool flag3 = (uint)(num12 + 1) >> 31 != 0;
							bool flag4 = ((!((num13 == -1) | (start2 - end3 < num14))) ? flag2 : flag);
							int num17 = ((!((num13 == -1) | (start2 - end3 < num14))) ? num13 : num12);
							num14 = ((!((num13 == -1) | (start2 - end3 < num14))) ? num14 : (start2 - end3));
							num13 = num17;
							flag2 = flag4;
							flag = flag3;
							num12 = num16;
							num11 = (long)num15;
							continue;
						}
						num18 = ((!((!((num13 == -1) | (start2 - end3 < num14))) ? flag2 : flag)) ? ((array[(!((num13 == -1) | (start2 - end3 < num14))) ? num13 : num12].postExtrapolationMode != TimelineClip.ClipExtrapolation.None) ? 0.0 : ((!((num13 == -1) | (start2 - end3 < num14))) ? num14 : (start2 - end3))) : ((!((num13 == -1) | (start2 - end3 < num14))) ? num14 : (start2 - end3)));
						break;
					}
					num18 = 0.0;
					break;
				}
				double num19 = kMinExtrapolationTime;
				num7 = array.Length;
				array[(nint)num8].SetPreExtrapolationTime((num18 <= num19) ? 0.0 : num18);
				if (num10 + 1 >= num7)
				{
					break;
				}
				num8 = (uint)(num10 + 1);
				num9++;
				num10++;
			}
		}

		private static TimelineClip[] SortClipsByStartTime(TimelineClip[] clips)
		{
			TimelineClip[] array = new TimelineClip[clips.Length];
			global::System.Array.Copy(clips, array, clips.Length);
			global::System.Array.Sort(array, (TimelineClip clip1, TimelineClip clip2) => clip1.start.CompareTo(clip2.start));
			return array;
		}
	}
}
