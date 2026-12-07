using System;
using System.Linq;
using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.Live;
using TMPro;
using UnityEngine;

namespace Sekai.Core.Live
{
	public class SkillTextViewAnimation : global::UnityEngine.MonoBehaviour
	{
		private static readonly float DURATION = 0.2f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform root;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform levelRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform skillEffectRoot;

		[global::UnityEngine.SerializeField]
		private global::TMPro.TextMeshPro skillEffectText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform iconRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer iconSprite;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform referenceTargetRoot;

		[global::UnityEngine.SerializeField]
		private SkillTextViewThumbnail referenceTargetThumbnail;

		[global::UnityEngine.SerializeField]
		private SkillTextViewThumbnail referenceTargetThumbnailForEncore;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer referenceSprite;

		private CP.Tween[] tweens;

		private global::DG.Tweening.Sequence animationSequence;

		private bool isReferenceSkill;

		private bool isEncore;

		private global::UnityEngine.SpriteRenderer[] spriteRenderers;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.SpriteRenderer[] excludeSpriteRenderers;

		private global::UnityEngine.SpriteRenderer[] levelSpriteRenderers;

		public void Initialize(bool isReferenceSkill = false)
		{
			transform.localScale = global::UnityEngine.Vector3.zero;
			animationSequence = global::DG.Tweening.DOTween.Sequence();
			this.isReferenceSkill = isReferenceSkill;
			CreateAnimation();
			spriteRenderers = (from x in transform.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>(includeInactive: true)
				where !excludeSpriteRenderers.Contains(x)
				select x).ToArray();
			levelSpriteRenderers = levelRoot.GetComponentsInChildren<global::UnityEngine.SpriteRenderer>(includeInactive: true);
		}

		public void Execute(bool isEncore = false)
		{
			this.isEncore = isEncore;
			transform.localScale = global::UnityEngine.Vector3.one;
			animationSequence.Restart();
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayIngameSEOneShot(global::Sekai.Live.LiveSoundDefine.SE_LIVE_SKILL);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Clear()
		{
			Fade(spriteRenderers, 0f);
			skillEffectText.alpha = 0f;
			transform.transform.localScale = global::UnityEngine.Vector3.zero;
			referenceTargetThumbnail?.SetActive(isReferenceSkill);
			referenceTargetThumbnailForEncore?.SetActive(isReferenceSkill);
			referenceTargetThumbnail?.ChangeAllAlpha(0f);
			referenceTargetThumbnailForEncore?.ChangeAllAlpha(0f);
			referenceSprite.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
			iconSprite.color = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
		}

		private void Fade(global::UnityEngine.SpriteRenderer[] spriteRenderers, float value)
		{
			if (spriteRenderers.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::UnityEngine.Color color = spriteRenderers[(nint)num].color;
				if (!(global::System.Math.Abs(color.a - value) < 0.01f))
				{
					spriteRenderers[(nint)num].color = new global::UnityEngine.Color
					{
						r = color.r,
						g = color.g,
						b = color.b,
						a = value
					};
				}
				if (num2 + 1 >= spriteRenderers.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}

		private void CreateAnimation()
		{
			global::UnityEngine.Vector3 localPosition = root.localPosition;
			global::UnityEngine.Vector3 hidePosition = new global::UnityEngine.Vector3
			{
				x = localPosition.x + -0.6f,
				y = localPosition.y,
				z = localPosition.z
			};
			global::UnityEngine.Vector3 localPosition2 = skillEffectRoot.localPosition;
			global::UnityEngine.Vector3 skillEffectPosition = new global::UnityEngine.Vector3
			{
				x = 0.15f,
				y = localPosition2.y,
				z = localPosition2.z
			};
			global::UnityEngine.Vector3 iconRootPosition = iconRoot.localPosition;
			bool flag = isReferenceSkill;
			iconRootPosition.x = (flag ? 0.15f : 0f);
			global::DG.Tweening.Sequence sequence = animationSequence.OnPlay(() =>
			{
				skillEffectRoot.localPosition = skillEffectPosition;
				skillEffectText.alpha = 0f;
				levelRoot.gameObject.SetActive(value: true);
				root.localPosition = hidePosition;
				iconRoot.localPosition = iconRootPosition;
				SkillTextViewAnimation skillTextViewAnimation = this;
				SkillTextViewThumbnail skillTextViewThumbnail = skillTextViewAnimation.referenceTargetThumbnail;
				if (skillTextViewThumbnail is not null)
				{
					skillTextViewThumbnail.SetActive(skillTextViewAnimation.isReferenceSkill && !skillTextViewAnimation.isEncore);
					skillTextViewAnimation = this;
				}
				SkillTextViewThumbnail skillTextViewThumbnail2 = skillTextViewAnimation.referenceTargetThumbnailForEncore;
				if (skillTextViewThumbnail2 is not null)
				{
					skillTextViewThumbnail2.SetActive(skillTextViewAnimation.isReferenceSkill && skillTextViewAnimation.isEncore);
					skillTextViewAnimation = this;
				}
				SkillTextViewThumbnail skillTextViewThumbnail3 = skillTextViewAnimation.referenceTargetThumbnail;
				if (skillTextViewThumbnail3 is not null)
				{
					skillTextViewThumbnail3.ChangeAllAlpha(0f);
					skillTextViewAnimation = this;
				}
				SkillTextViewThumbnail skillTextViewThumbnail4 = skillTextViewAnimation.referenceTargetThumbnailForEncore;
				if (skillTextViewThumbnail4 is not null)
				{
					skillTextViewThumbnail4.ChangeAllAlpha(0f);
					skillTextViewAnimation = this;
				}
				skillTextViewAnimation.referenceTargetRoot.localPosition = global::UnityEngine.Vector3.zero;
				referenceSprite.color = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f
				};
				iconSprite.color = new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f
				};
			});
			global::DG.Tweening.Sequence sequence2 = animationSequence.Append(global::DG.Tweening.DOVirtual.Float(0f, 1f, DURATION, (float x) =>
			{
				this.Fade(spriteRenderers, x);
			}));
			global::DG.Tweening.Sequence sequence3 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, root.DOLocalMove(hidePosition, 0f));
			global::UnityEngine.Transform target = root;
			global::DG.Tweening.Sequence sequence4 = animationSequence.Join(global::DG.Tweening.ShortcutExtensions.DOLocalMove(target, localPosition, DURATION));
			bool flag2 = isReferenceSkill;
			global::DG.Tweening.Sequence s = animationSequence;
			global::UnityEngine.SpriteRenderer target2;
			if (flag2)
			{
				global::DG.Tweening.Sequence sequence5 = s.Join(referenceTargetThumbnail.FadeIn(DURATION));
				global::DG.Tweening.Sequence sequence6 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, referenceTargetThumbnailForEncore.FadeIn(DURATION));
				s = animationSequence;
				target2 = referenceSprite;
			}
			else
			{
				target2 = iconSprite;
			}
			global::DG.Tweening.Sequence sequence7 = s.Join(target2.DOFade(1f, DURATION));
			global::DG.Tweening.Sequence sequence8 = animationSequence.AppendInterval(1.7f);
			global::DG.Tweening.Sequence sequence9 = animationSequence.Append(global::DG.Tweening.DOVirtual.Float(1f, 0f, 0.1f, (float x) =>
			{
				this.Fade(levelSpriteRenderers, x);
			}));
			global::DG.Tweening.Sequence sequence10 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, levelRoot.DOLocalMoveX(-0.15f, 0.1f));
			if (isReferenceSkill)
			{
				global::DG.Tweening.Sequence sequence11 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, referenceTargetThumbnail.FadeOut(0.1f));
				global::DG.Tweening.Sequence sequence12 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, referenceTargetThumbnailForEncore.FadeOut(0.1f));
				global::DG.Tweening.Sequence sequence13 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, referenceSprite.DOFade(0f, 0.1f));
				global::DG.Tweening.Sequence sequence14 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, referenceTargetRoot.DOLocalMoveX(-0.15f, 0.1f));
				global::DG.Tweening.Sequence sequence15 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, iconSprite.DOFade(1f, 0.1f));
				global::DG.Tweening.Sequence sequence16 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, iconRoot.DOLocalMoveX(0f, 0.1f));
			}
			global::DG.Tweening.Sequence sequence17 = animationSequence.AppendCallback(() =>
			{
				levelRoot.gameObject.SetActive(value: false);
			});
			global::DG.Tweening.Sequence sequence18 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, skillEffectText.DOFade(1f, 0.1f));
			global::DG.Tweening.Sequence sequence19 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, skillEffectRoot.DOLocalMoveX(0f, 0.1f));
			global::DG.Tweening.Sequence sequence20 = animationSequence.AppendInterval(1.7f);
			global::DG.Tweening.Sequence sequence21 = animationSequence.Append(global::DG.Tweening.DOVirtual.Float(1f, 0f, DURATION, (float x) =>
			{
				this.Fade(spriteRenderers, x);
			}));
			global::DG.Tweening.Sequence sequence22 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, root.DOLocalMove(hidePosition, DURATION));
			global::DG.Tweening.Sequence sequence23 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, skillEffectText.DOFade(0f, DURATION));
			global::DG.Tweening.Sequence sequence24 = global::DG.Tweening.TweenSettingsExtensions.Join(animationSequence, iconSprite.DOFade(0f, 0.1f));
			global::DG.Tweening.Sequence sequence25 = animationSequence.Pause();
			animationSequence.SetAutoKill(autoKillOnCompletion: false);
		}
	}
}
