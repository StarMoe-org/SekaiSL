using System;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class BoolParam : ParamBase<bool>
	{
		public BoolParam(bool d = false)
			: base(d)
		{
		}
	}
}
