namespace DG.Tweening.Core
{
	internal class SequenceCallback : ABSSequentiable
	{
		public SequenceCallback(float sequencedPosition, global::DG.Tweening.TweenCallback callback)
		{
			onStart = callback;
			tweenType = global::DG.Tweening.TweenType.Callback;
			base.sequencedPosition = sequencedPosition;
		}
	}
}
