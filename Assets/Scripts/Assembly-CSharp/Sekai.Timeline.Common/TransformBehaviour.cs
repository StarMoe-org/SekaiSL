using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Timeline.Common
{
	[global::System.SerializableAttribute]
	public class TransformBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::System.SerializableAttribute]
		public class Data
		{
			[CustomLabel("座標")]
			public global::UnityEngine.Vector3 position = global::UnityEngine.Vector3.zero;

			[CustomLabel("角度")]
			public global::UnityEngine.Vector3 rotation = global::UnityEngine.Vector3.zero;

			[CustomLabel("スケール")]
			public global::UnityEngine.Vector3 scale = global::UnityEngine.Vector3.one;
		}

		public Data data = new Data();
	}
}
