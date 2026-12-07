using Sekai.Timeline.Common.TimeSpan;

namespace Sekai.Timeline.Common.ControlGroupDefaultRange
{
	public interface IDefaultRangeMoveOffset
	{
		DefaultRangeMoveOffsetType RangeOffsetType { get; }

		int BeginOffsetIndex { get; }

		int EndOffsetIndex { get; }

		Sekai.Timeline.Common.TimeSpan.TimeSpan OffsetTimeSpan { get; }
	}
}
