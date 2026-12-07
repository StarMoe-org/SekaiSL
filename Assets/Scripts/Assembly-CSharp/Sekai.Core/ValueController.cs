using CP.Easing;
using UnityEngine;

namespace Sekai.Core
{
	public class ValueController
	{
		private float interpolationTimer;

		private float interpolationTime;

		private float interpolationStartValue;

		private float interpolationEndValue;

		private float value;

		private global::CP.Easing.EaseFunc easingFunc;

		public float Value => value;

		public float EndValue => interpolationEndValue;

		public void Start(float start, float end, float time, global::CP.Easing.EaseFunc easeFunc)
		{
			easingFunc = easeFunc;
			interpolationTimer = 0f;
			interpolationTime = time;
			interpolationStartValue = start;
			interpolationEndValue = end;
			value = start;
		}

		public void Update()
		{
			float num = interpolationTimer;
			if (num < interpolationTime)
			{
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num2 = interpolationTime;
				interpolationTimer = num + deltaTime;
				float num5;
				if (!(num + deltaTime >= num2))
				{
					float num3 = easingFunc((num + deltaTime) / num2);
					float num4 = interpolationStartValue;
					num5 = num4 + num3 * (interpolationEndValue - num4);
				}
				else
				{
					num5 = interpolationEndValue;
				}
				value = num5;
			}
		}

		public void Clear()
		{
			interpolationTimer = 0f;
			interpolationTime = 0f;
		}

		public bool IsValid()
		{
			return interpolationTime != 0f;
		}

		public bool IsInterpolation()
		{
			return interpolationTimer < interpolationTime;
		}
	}
}
