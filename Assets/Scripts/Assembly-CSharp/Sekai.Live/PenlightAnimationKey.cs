using Beebyte.Obfuscator;
using UnityEngine;

namespace Sekai.Live
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class PenlightAnimationKey : PenlightKey
	{
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		public float armPitch;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		public float armRoll;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		public float handPitch;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		public float handRoll;

		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		public float yawOffset;

		public global::UnityEngine.Vector3 elbowPosition;

		public global::UnityEngine.Vector2 centerPosition;

		public global::UnityEngine.Vector2 armRandomness;

		public global::UnityEngine.Vector2 handRandomness;

		public float yawRandomness;

		[global::UnityEngine.RangeAttribute(0f, 1.5f)]
		public float armLength;

		[global::UnityEngine.RangeAttribute(0f, 0.5f)]
		public float handLength;

		public PenlightAnimationKey()
		{
			centerPosition.y = 0f;
			elbowPosition.z = 0f;
			centerPosition.x = 0f;
			elbowPosition.x = 0f;
			elbowPosition.y = 1f;
			armLength = 1f;
			handLength = 0.2f;
		}
	}
}
