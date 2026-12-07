using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai.Core.Live
{
	[global::System.SerializableAttribute]
	public class LutBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
		public global::UnityEngine.Texture3D texture3D;

		public bool isWholeLut = true;

		public global::UnityEngine.Vector2 lutPosition;

		public global::UnityEngine.Vector2 nonLutPosition;
	}
}
