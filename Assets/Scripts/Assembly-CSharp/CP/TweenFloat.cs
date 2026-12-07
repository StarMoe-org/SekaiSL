namespace CP
{
	public class TweenFloat : Tween
	{
		public delegate void ValueChangeCallback(float value);

		public float from;

		public float to;

		protected float value;

		public ValueChangeCallback onValueChanged;

		public TweenFloat()
		{
		}

		public TweenFloat(float from, float to, float duration, float delay = 0f)
		{
			this.from = from;
			this.to = to;
			base.delay = delay;
			base.duration = duration;
		}

		public TweenFloat(float from, float to, float duration, ValueChangeCallback onValueChanged, float delay = 0f)
		{
			this.onValueChanged = onValueChanged;
			this.from = from;
			this.to = to;
			base.duration = duration;
			base.delay = delay;
		}

		protected override void OnValueChanged()
		{
			onValueChanged?.Invoke(value);
		}

		protected override void UpdateValue(float progress)
		{
			float num = from;
			value = num + (to - num) * progress;
		}
	}
}
