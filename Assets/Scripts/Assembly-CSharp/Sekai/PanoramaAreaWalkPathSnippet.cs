using UnityEngine;

namespace Sekai
{
	public class PanoramaAreaWalkPathSnippet : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private float duration = 7f;

		[global::UnityEngine.SerializeField]
		private AreaObjectCharacter.CharacterDirection directionVertical;

		[global::UnityEngine.SerializeField]
		private AreaObjectCharacter.CharacterDirection directionHorizontal;

		[global::UnityEngine.SerializeField]
		private string overwriteAnimation;

		public float Duration => duration;

		public AreaObjectCharacter.CharacterDirection DirectionVertical => directionVertical;

		public AreaObjectCharacter.CharacterDirection DirectionHorizontal => directionHorizontal;

		public string OverwriteAnimation => overwriteAnimation;
	}
}
