namespace Sekai.Timeline.Common
{
	public interface IControlGroupSingleLayerSequence<TValue> : IControlGroupDuration
	{
		IControlGroupProcessor<TValue> Processor { get; }
	}
}
