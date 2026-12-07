using System;
using UnityEngine;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class ParamBase<T>
	{
		[global::UnityEngine.SerializeField]
		protected T param;

		public T Param => param;

		public ParamBase(T d = default(T))
		{
			param = d;
		}
	}
}
