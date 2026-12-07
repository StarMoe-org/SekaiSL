namespace CP.Easing
{
	public static class EasingUtils
	{
		private static readonly EaseFunc easeLiner;

		static EasingUtils()
		{
			easeLiner = EaseLiner;
		}

		public static EaseFunc Get(EasingFunction function, EasingMode mode = EasingMode.EaseInOut)
		{
			if ((uint)function <= 5u)
			{
				switch (function)
				{
				case EasingFunction.Cubic:
					return Cubic.Get(mode);
				case EasingFunction.Quad:
				case EasingFunction.Quart:
				case EasingFunction.Quint:
					return Quad.Get(mode);
				case EasingFunction.Sign:
					return Sign.Get(mode);
				}
			}
			return easeLiner;
		}

		private static float EaseLiner(float t)
		{
			return t;
		}
	}
}
