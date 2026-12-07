using System;
using UnityEngine;

namespace Sekai.Extensions
{
	[global::System.SerializableAttribute]
	public class SerializableKeyPair<TKey, TValue>
	{
		[global::UnityEngine.SerializeField]
		private TKey key;

		[global::UnityEngine.SerializeField]
		private TValue value;

		public TKey Key => key;

		public TValue Value => value;
	}
}
