namespace Sekai.Timeline.Common
{
	public interface IControlGroupProcessor<TValue>
	{
		ControlGroupLayerType LayerType { get; }

		IControlGroupRange Range { get; }

		IControlGroupProcess<TValue> Process { get; }
	}
}
