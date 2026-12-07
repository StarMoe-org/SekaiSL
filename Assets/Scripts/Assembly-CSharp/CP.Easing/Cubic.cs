namespace CP.Easing
{
	public static class Cubic
	{
		private static readonly EaseFunc easeIn;

		private static readonly EaseFunc easeOut;

		private static readonly EaseFunc easeInOut;

		static Cubic()
		{
			easeIn = EaseIn;
			easeOut = EaseOut;
			easeInOut = EaseInOut;
		}

		public static EaseFunc Get(EasingMode mode)
		{
			return mode switch
			{
				EasingMode.EaseIn => easeIn, 
				EasingMode.EaseOut => easeOut, 
				_ => easeInOut, 
			};
		}

		public static float EaseIn(float t)
		{
			return t * t * t;
		}

		public static float EaseOut(float t)
		{
			return (t + -1f) * ((t + -1f) * (t + -1f)) + 1f;
		}

		public static float EaseInOut(float t)
		{
			if (t < 0.5f)
			{
				return (t + t) * ((t + t) * ((t + t) * 0.5f));
			}
			return (t + -1f + (t + -1f)) * ((t + -1f + (t + -1f)) * ((t + -1f + (t + -1f)) * 0.5f)) + 1f;
		}
	}
}
