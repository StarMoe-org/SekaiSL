using System;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class SkillSpriteReferences : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class SkillSprite
		{
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Sprite baseSprite;

			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Sprite iconSprite;

			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Sprite textSprite;

			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Sprite effectPostfixSprites;

			public global::UnityEngine.Sprite BaseSprite => baseSprite;

			public global::UnityEngine.Sprite IconSprite => iconSprite;

			public global::UnityEngine.Sprite TextSprite => textSprite;
		}

		[global::System.SerializableAttribute]
		public class LevelSprite
		{
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Sprite textSprite;

			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Sprite shadowSprite;

			public global::UnityEngine.Sprite TextSprite => textSprite;

			public global::UnityEngine.Sprite ShadowSprite => shadowSprite;
		}

		[global::UnityEngine.SerializeField]
		private LevelSprite[] levelSprites;

		[global::UnityEngine.SerializeField]
		private SkillSprite[] skillSprites;

		public SkillSprite GetSkillSprite(global::Sekai.SkillSpriteType spriteType)
		{
			SkillSprite[] array = skillSprites;
			int num = array.Length;
			return array[(spriteType >= global::Sekai.SkillSpriteType.life_recovery) ? ((num >= (int)spriteType) ? ((int)spriteType) : num) : 0];
		}

		public LevelSprite GetLevelSprite(int skillLevel)
		{
			LevelSprite[] array = levelSprites;
			int num = array.Length;
			return array[(skillLevel + -1 >= 0) ? ((skillLevel + -1 <= num) ? (skillLevel + -1) : num) : 0];
		}
	}
}
