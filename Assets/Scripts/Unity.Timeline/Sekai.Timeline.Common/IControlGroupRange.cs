using System.Collections.Generic;

namespace Sekai.Timeline.Common
{
	public interface IControlGroupRange
	{
		void GetRangeIndexes(int groupCount, double loopedTime, global::System.Collections.Generic.List<int> rangeIndexes);
	}
}
