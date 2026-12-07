namespace Sekai.Timeline.Common.ArrangeOffset
{
	public interface IArrangeOffset
	{
		ArrangeOffsetType ArrangeOffsetType { get; }

		int DivideGroupSize { get; }
	}
}
