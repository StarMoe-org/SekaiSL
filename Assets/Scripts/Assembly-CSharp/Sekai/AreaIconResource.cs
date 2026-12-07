using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class AreaIconResource : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected AreaSpriteRenderer bodySprite;

		[global::UnityEngine.SerializeField]
		protected global::System.Collections.Generic.List<global::Sekai.AreaSpriteRenderer> contentSprites;

		public ICustomSpriteRenderer IBodySprite => bodySprite;

		public AreaSpriteRenderer BodySprite => bodySprite;

		public AreaSpriteRenderer GetContentSprite(string spriteObjectName)
		{
			return contentSprites?.FirstOrDefault((AreaSpriteRenderer x) => x.name == spriteObjectName);
		}
	}
}
