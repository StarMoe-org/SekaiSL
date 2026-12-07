using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Timeline;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public abstract class BlendBase<T>
	{
		[global::UnityEngine.SerializeField]
		protected InClipBlendType blendType;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.AnimationCurve blendCurve;

		[global::UnityEngine.SerializeField]
		protected T beginValue;

		[global::UnityEngine.SerializeField]
		protected T endValue;

		private double _RuntimeBeginTimeStamp;

		private double _RuntimeEndTimeStamp;

		public InClipBlendType BlendType => blendType;

		public global::UnityEngine.AnimationCurve BlendCurve => blendCurve;

		public T BeginValue => beginValue;

		public T EndValue => endValue;

		public double RuntimeBeginTimeStamp
		{
			get
			{
				return _RuntimeBeginTimeStamp;
			}
			private set
			{
				_RuntimeBeginTimeStamp = value;
			}
		}

		public double RuntimeEndTimeStamp
		{
			get
			{
				return _RuntimeEndTimeStamp;
			}
			private set
			{
				_RuntimeEndTimeStamp = value;
			}
		}

		protected BlendBase(T d = default(T))
		{
			T val = default;
			beginValue = (endValue = d);
		}

		public T CalcBlend(double timelineTimeStamp)
		{
			if (blendType != InClipBlendType.Const)
			{
				double runtimeEndTimeStamp = RuntimeEndTimeStamp;
				double runtimeBeginTimeStamp = RuntimeBeginTimeStamp;
				if (runtimeEndTimeStamp - runtimeBeginTimeStamp <= (double)global::UnityEngine.Mathf.Epsilon)
				{
					return beginValue;
				}
				double runtimeBeginTimeStamp2 = RuntimeBeginTimeStamp;
				return CalcLerp(t: blendCurve?.Evaluate((float)((timelineTimeStamp - runtimeBeginTimeStamp2) / (runtimeEndTimeStamp - runtimeBeginTimeStamp))) ?? ((float)((timelineTimeStamp - runtimeBeginTimeStamp2) / (runtimeEndTimeStamp - runtimeBeginTimeStamp))), begin: beginValue, end: endValue);
			}
			return beginValue;
		}

		protected abstract T CalcLerp(T begin, T end, float t);

		public static bool Setup(BlendBase<T>[] blends, global::UnityEngine.Timeline.TimelineClip[] timelineClips)
		{
			bool flag = SetupRuntimeTimeStamp(blends, timelineClips);
			if (!flag)
			{
				global::UnityEngine.Debug.LogError("[Setup " + typeof(BlendBase<T>).Name + "] 時刻のセットアップに失敗しました");
			}
			return flag;
		}

		private static bool SetupRuntimeTimeStamp(BlendBase<T>[] blends, global::UnityEngine.Timeline.TimelineClip[] timelineClips)
		{
			if (blends == null)
			{
				return false;
			}
			if (timelineClips == null)
			{
				return false;
			}
			int num = blends.Length;
			if (num == timelineClips.Length)
			{
				bool flag = blends.Any((BlendBase<T> b) => b == null);
				bool flag2 = timelineClips.Any((global::UnityEngine.Timeline.TimelineClip c) => c == null);
				if (flag || flag2)
				{
					return false;
				}
				if (num >= 1)
				{
					int num2 = 0;
					long num3 = 0L;
					while (true)
					{
						if ((uint)num2 >= (uint)blends.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Timeline.TimelineClip timelineClip = timelineClips[(nint)num3];
						if (timelineClip == null)
						{
							throw new global::System.NullReferenceException();
						}
						BlendBase<T> blendBase = blends[(nint)num3];
						if (blendBase == null)
						{
							throw new global::System.NullReferenceException();
						}
						blendBase.RuntimeBeginTimeStamp = timelineClip.start;
						blendBase.RuntimeEndTimeStamp = timelineClip.end;
						if (num == num2 + 1)
						{
							break;
						}
						num3 = (uint)(num2 + 1);
						num2++;
					}
					return true;
				}
				return true;
			}
			return false;
		}
	}
}
