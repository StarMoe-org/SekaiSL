using System;
using UnityEngine.Playables;

namespace UnityEngine.Timeline
{
	[global::System.SerializableAttribute]
	[NotKeyable]
	internal class AudioClipProperties : global::UnityEngine.Playables.PlayableBehaviour
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float volume = 1f;
	}
}
