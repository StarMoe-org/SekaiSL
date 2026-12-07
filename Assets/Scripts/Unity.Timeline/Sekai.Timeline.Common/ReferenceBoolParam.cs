using System;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ReferenceBoolParam : BoolParam, IReferenceParam<BoolParam>
	{
		public ReferenceBoolParam(bool d = false)
			: base(d)
		{
		}
	}
}
