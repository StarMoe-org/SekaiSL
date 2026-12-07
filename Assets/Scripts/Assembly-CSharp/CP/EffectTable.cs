using System;
using UnityEngine;

namespace CP
{
	[global::System.SerializableAttribute]
	public class EffectTable : SerializableDictionary<string, UnityEngine.Object, EffectPair>
	{
	}
}
