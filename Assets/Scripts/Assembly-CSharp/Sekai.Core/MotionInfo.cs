using System;
using UnityEngine;

namespace Sekai.Core
{
	[global::System.SerializableAttribute]
	public struct MotionInfo
	{
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		private MotionType motionType;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private int[] uniqueCharacterIds;

		public MotionType MotionType => motionType;

		public int[] UniqueCharacterIds => uniqueCharacterIds;
	}
}
