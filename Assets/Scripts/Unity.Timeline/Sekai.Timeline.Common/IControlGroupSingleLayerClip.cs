namespace Sekai.Timeline.Common
{
	public interface IControlGroupSingleLayerClip<TValue> : IControlGroupClip<TValue>
	{
		IControlGroupSingleLayerSequence<TValue> Sequence { get; }
	}
}
