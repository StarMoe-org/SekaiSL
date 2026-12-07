using System;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ReferenceEnumParam<T> : EnumParam<T>, IReferenceParam<EnumParam<T>> where T : global::System.Enum
	{
		public ReferenceEnumParam(T d = default(T))
			: base(d)
		{
		}
	}
}
