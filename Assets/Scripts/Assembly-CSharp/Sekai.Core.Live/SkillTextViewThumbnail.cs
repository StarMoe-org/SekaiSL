using DG.Tweening;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class SkillTextViewThumbnail : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer thumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer frame;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer rarityFrame;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] raritySprites;

		public void Initialize(global::UnityEngine.Sprite thumbnailSprite, global::Sekai.CardRarityType rarityType, float size)
		{
			thumbnail.sprite = thumbnailSprite;
			global::UnityEngine.SpriteRenderer spriteRenderer = thumbnail;
			float x = global::UnityEngine.Vector2.one.x;
			float y = global::UnityEngine.Vector2.one.y;
			spriteRenderer.size = new global::UnityEngine.Vector2
			{
				x = x * size,
				y = y * size
			};
			rarityFrame.sprite = GetRaritySprite(rarityType);
			global::UnityEngine.SpriteRenderer spriteRenderer2 = rarityFrame;
			float x2 = global::UnityEngine.Vector2.one.x;
			float y2 = global::UnityEngine.Vector2.one.y;
			spriteRenderer2.size = new global::UnityEngine.Vector2
			{
				x = x2 * size,
				y = y2 * size
			};
		}

		public void SetFrameColor(global::UnityEngine.Color color)
		{
			frame.color = color;
		}

		private global::UnityEngine.Sprite GetRaritySprite(global::Sekai.CardRarityType rarityType)
		{
			global::UnityEngine.Sprite[] array = raritySprites;
			int num = array.Length;
			return array[(rarityType + -1 >= global::Sekai.CardRarityType.undefined) ? (((int)(rarityType + -1) <= num + -1) ? ((int)(rarityType + -1)) : (num + -1)) : 0];
		}

		public void SetActive(bool isActive)
		{
			thumbnail.gameObject.SetActive(isActive);
			frame.gameObject.SetActive(isActive);
			rarityFrame.gameObject.SetActive(isActive);
		}

		public global::DG.Tweening.Sequence FadeOut(float duration)
		{
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(thumbnail.DOFade(0f, duration));
			global::DG.Tweening.Sequence sequence3 = sequence.Join(frame.DOFade(0f, duration));
			global::DG.Tweening.Sequence sequence4 = sequence.Join(rarityFrame.DOFade(0f, duration));
			return sequence;
		}

		public global::DG.Tweening.Sequence FadeIn(float duration)
		{
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence2 = sequence.Append(thumbnail.DOFade(1f, duration));
			global::DG.Tweening.Sequence sequence3 = sequence.Join(frame.DOFade(1f, duration));
			global::DG.Tweening.Sequence sequence4 = sequence.Join(rarityFrame.DOFade(1f, duration));
			return sequence;
		}

		public void FadeInImmediate()
		{
			ChangeAllAlpha(1f);
		}

		public void FadeOutImmediate()
		{
			ChangeAllAlpha(0f);
		}

		internal void ChangeAllAlpha(float a)
		{
			global::UnityEngine.SpriteRenderer spriteRenderer = thumbnail;
			global::UnityEngine.Color color = spriteRenderer.color;
			global::UnityEngine.Color color2 = thumbnail.color;
			global::UnityEngine.Color color3 = thumbnail.color;
			spriteRenderer.color = new global::UnityEngine.Color
			{
				r = color.r,
				g = color2.g,
				b = color3.b,
				a = a
			};
			global::UnityEngine.SpriteRenderer spriteRenderer2 = frame;
			global::UnityEngine.Color color4 = spriteRenderer2.color;
			global::UnityEngine.Color color5 = frame.color;
			global::UnityEngine.Color color6 = frame.color;
			spriteRenderer2.color = new global::UnityEngine.Color
			{
				r = color4.r,
				g = color5.g,
				b = color6.b,
				a = a
			};
			global::UnityEngine.SpriteRenderer spriteRenderer3 = rarityFrame;
			global::UnityEngine.Color color7 = spriteRenderer3.color;
			global::UnityEngine.Color color8 = rarityFrame.color;
			global::UnityEngine.Color color9 = rarityFrame.color;
			spriteRenderer3.color = new global::UnityEngine.Color
			{
				r = color7.r,
				g = color8.g,
				b = color9.b,
				a = a
			};
		}
	}
}
