using System;
using UnityEngine;

namespace CP
{
	[global::System.SerializableAttribute]
	public class EffectPair : KeyAndValue<string, UnityEngine.Object>
	{
		public EffectPair(string key, UnityEngine.Object value)
			: base(key, value)
		{
		}
	}
}
