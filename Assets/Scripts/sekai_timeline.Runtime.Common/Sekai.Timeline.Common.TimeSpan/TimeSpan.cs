using System;
using UnityEngine;

namespace Sekai.Timeline.Common.TimeSpan
{
	[global::System.SerializableAttribute]
	public class TimeSpan : global::Sekai.Timeline.Common.IReferenceParam<global::Sekai.Timeline.Common.TimeSpan.TimeSpan>, global::Sekai.Timeline.Common.IDeepCopy<global::Sekai.Timeline.Common.TimeSpan.TimeSpan>
	{
		[global::UnityEngine.TooltipAttribute("時間指定タイプ")]
		[global::UnityEngine.SerializeField]
		private TimeSpanType timeSpanType;

		[global::UnityEngine.TooltipAttribute("BPMで時間指定する")]
		[global::UnityEngine.SerializeField]
		private float bpm = 60f;

		[global::UnityEngine.TooltipAttribute("秒数で時間指定する")]
		[global::UnityEngine.SerializeField]
		private float seconds = 1f;

		public TimeSpan(TimeSpanType type = TimeSpanType.Bpm, float value = 60f)
		{
			switch (type)
			{
			case TimeSpanType.Bpm:
				bpm = value;
				break;
			case TimeSpanType.Seconds:
				seconds = value;
				break;
			}
		}

		public float CalcDuration()
		{
			switch (timeSpanType)
			{
			default:
				return 0f;
			case TimeSpanType.Bpm:
			{
				float num = bpm;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				if (global::System.Math.Abs(num) <= epsilon)
				{
					return 0f;
				}
				return 60f / num;
			}
			case TimeSpanType.Seconds:
				return seconds;
			}
		}

		public TimeSpan DeepCopy()
		{
			TimeSpanType timeSpanType = this.timeSpanType;
			float num = bpm;
			float num2 = seconds;
			return new TimeSpan(timeSpanType, (timeSpanType != TimeSpanType.Bpm) ? num2 : num);
		}
	}
}
