namespace Sekai.Timeline.Common
{
	public interface IControlGroupApplyDefault<out TValue>
	{
		bool IsApplyDefault { get; }

		TValue Default { get; }
	}
}
