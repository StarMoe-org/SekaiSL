using System.Collections.Generic;

namespace Sekai.Timeline.Common
{
	public interface IControlGroupProcess<TValue>
	{
		void GetProcessResult(int groupCount, double loopedTime, global::System.Collections.Generic.List<int> rangeIndexes, global::System.Collections.Generic.List<TValue> processResults);
	}
}
