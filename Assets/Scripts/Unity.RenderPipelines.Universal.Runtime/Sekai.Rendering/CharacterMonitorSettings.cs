using UnityEngine;

namespace Sekai.Rendering
{
	public class CharacterMonitorSettings : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private float characterBoundSizeX = 2f;

		[global::UnityEngine.SerializeField]
		private float characterBoundSizeY = 2f;

		[global::UnityEngine.SerializeField]
		private float positionOffsetY;

		[global::UnityEngine.SerializeField]
		private float positionOffsetZ = 5f;

		public float CharacterBoundSizeX => characterBoundSizeX;

		public float CharacterBoundSizeY => characterBoundSizeY;

		public float PositionOffsetZ => positionOffsetZ;

		public float PositionOffsetY => positionOffsetY;
	}
}
