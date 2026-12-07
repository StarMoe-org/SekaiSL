namespace Sekai.Timeline.Common
{
	public interface IControlGroupClip<TValue>
	{
		double GetLoopedTime(double timeFromClipStart);

		void GetSequenceAndLoopedTimeFromSequenceStart(double loopedTime, out IControlGroupProcessor<TValue> processor, out double loopedTimeFromSequenceStart);
	}
}
