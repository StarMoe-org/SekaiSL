using Sekai.Timeline.Common.TimeSpan;
using UnityEngine;

namespace Sekai.Timeline.Common.MoveOffset
{
	public interface IMoveOffset
	{
		MoveOffsetType MoveOffsetType { get; }

		Sekai.Timeline.Common.TimeSpan.TimeSpan OffsetCycleTimeSpan { get; }

		int LoopApplyPositionDivideAmount { get; }

		float BeginOffset { get; }

		float EndOffset { get; }

		global::UnityEngine.AnimationCurve GraphOffset { get; }
	}
}
