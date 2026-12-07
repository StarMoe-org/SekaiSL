using System.Collections.Generic;

namespace Sekai.Timeline.Common
{
	public interface IControlGroupSingleLayerSequenceClip<TValue> : IControlGroupClip<TValue>
	{
		global::System.Collections.Generic.IReadOnlyList<global::Sekai.Timeline.Common.IControlGroupSingleLayerSequence<TValue>> Sequences { get; }
	}
}
