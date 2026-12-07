using System;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ReferenceFloatBlend : FloatBlend, IReferenceParam<FloatBlend>
	{
		public ReferenceFloatBlend(float d = 0f)
			: base(d)
		{
		}
	}
}
