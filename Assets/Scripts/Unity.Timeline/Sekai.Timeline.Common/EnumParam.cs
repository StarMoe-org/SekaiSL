using System;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class EnumParam<T> : ParamBase<T> where T : global::System.Enum
	{
		public EnumParam(T d = default(T))
			: base(d)
		{
		}
	}
}
