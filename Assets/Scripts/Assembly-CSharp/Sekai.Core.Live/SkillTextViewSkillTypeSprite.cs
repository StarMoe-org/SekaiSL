using UnityEngine;

namespace Sekai.Core.Live
{
	public class SkillTextViewSkillTypeSprite : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer baseSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer icon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer text;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer level;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer levelShadow;

		public void Initialize(global::UnityEngine.Sprite baseSprite, global::UnityEngine.Sprite iconSprite, global::UnityEngine.Sprite textSprite, global::UnityEngine.Sprite levelSprite, global::UnityEngine.Sprite levelShadowSprite)
		{
			this.baseSprite.sprite = baseSprite;
			icon.sprite = iconSprite;
			text.sprite = textSprite;
			level.sprite = levelSprite;
			levelShadow.sprite = levelShadowSprite;
		}
	}
}
