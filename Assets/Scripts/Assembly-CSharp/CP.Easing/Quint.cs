namespace CP.Easing
{
	public static class Quint
	{
		private static readonly EaseFunc easeIn;

		private static readonly EaseFunc easeOut;

		private static readonly EaseFunc easeInOut;

		static Quint()
		{
			easeIn = EaseIn;
			easeOut = EaseOut;
			easeInOut = EaseInOut;
		}

		public static EaseFunc Get(EasingMode pattern)
		{
			return pattern switch
			{
				EasingMode.EaseIn => easeIn, 
				EasingMode.EaseOut => easeOut, 
				_ => easeInOut, 
			};
		}

		public static float EaseIn(float t)
		{
			return t * t * t * t * t;
		}

		public static float EaseOut(float t)
		{
			return (t + -1f) * ((t + -1f) * ((t + -1f) * ((t + -1f) * (t + -1f)))) + 1f;
		}

		public static float EaseInOut(float t)
		{
			if (t < 0.5f)
			{
				return (t + t) * ((t + t) * ((t + t) * ((t + t) * ((t + t) * 0.5f))));
			}
			return (t + -1f + (t + -1f)) * ((t + -1f + (t + -1f)) * ((t + -1f + (t + -1f)) * ((t + -1f + (t + -1f)) * ((t + -1f + (t + -1f)) * 0.5f)))) + 1f;
		}

		public static float EaseInOutQuad(float t)
		{
			if (t < 0.5f)
			{
				return (t + t) * t;
			}
			return (2f - (t + t)) * (2f - (t + t)) * -0.5f + 1f;
		}
	}
}
