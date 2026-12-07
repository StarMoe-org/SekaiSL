namespace DG.Tweening.Core.Easing
{
	public static class Bounce
	{
		public static float EaseIn(float time, float duration, float unusedOvershootOrAmplitude, float unusedPeriod)
		{
			return 1f - EaseOut(duration - time, duration, unusedOvershootOrAmplitude, unusedPeriod);
		}

		public static float EaseOut(float time, float duration, float unusedOvershootOrAmplitude, float unusedPeriod)
		{
			if (time / duration < 372f / 1023f)
			{
				return time / duration * (time / duration * 7.5625f);
			}
			float num;
			float num2;
			if (time / duration < 744f / 1023f)
			{
				num = (time / duration + -558f / 1023f) * ((time / duration + -558f / 1023f) * 7.5625f);
				num2 = 0.75f;
			}
			else if (time / duration < 930f / 1023f)
			{
				num = (time / duration + -837f / 1023f) * ((time / duration + -837f / 1023f) * 7.5625f);
				num2 = 0.9375f;
			}
			else
			{
				num = (time / duration + -21f / 22f) * ((time / duration + -21f / 22f) * 7.5625f);
				num2 = 63f / 64f;
			}
			return num + num2;
		}

		public static float EaseInOut(float time, float duration, float unusedOvershootOrAmplitude, float unusedPeriod)
		{
			if (duration * 0.5f > time)
			{
				return (1f - EaseOut(duration - (time + time), duration, duration * 0.5f, unusedPeriod)) * 0.5f;
			}
			return EaseOut(time + time - duration, duration, duration * 0.5f, unusedPeriod) * 0.5f + 0.5f;
		}
	}
}
