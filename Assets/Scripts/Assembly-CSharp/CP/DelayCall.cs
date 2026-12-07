namespace CP
{
	public class DelayCall : Tween
	{
		private Callback callback;

		public static DelayCall Reserve(float time, Callback callback)
		{
			DelayCall delayCall = new DelayCall(time, callback);
			delayCall.Start();
			return delayCall;
		}

		public DelayCall(float time, Callback callback)
		{
			this.callback = callback;
			duration = time;
		}

		protected override void OnComplete()
		{
			callback?.Invoke();
		}

		protected override void OnValueChanged()
		{
		}

		protected override void UpdateValue(float progress)
		{
		}
	}
}
