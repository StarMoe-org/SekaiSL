using Beebyte.Obfuscator;
using CP;
using DG.Tweening;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CharacterIntroduction : global::UnityEngine.MonoBehaviour
	{
		private static float AUTO_CHANGE_DELAY = 8f;

		private const float VALUES_MAX = 10f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Sprite[] sprites;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage bgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton leftArrow;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton rightArrow;

		[global::UnityEngine.SerializeField]
		private UIPartsGauge progressGauge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture2D maskTexNext;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Texture2D maskTexPrev;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh progressText;

		private int currentIndex;

		private bool isAnimationRunning;

		private DG.Tweening.Tween autoChangeTweenHandle;

		private float _swapValue;

		public global::UnityEngine.Material BgMaterial
		{
			get
			{
				global::Sekai.UI.CustomImage customImage = bgImage;
				return customImage.GetModifiedMaterial(customImage.material);
			}
		}

		public void Setup()
		{
			currentIndex = 0;
			sprites = new global::UnityEngine.Sprite[6];
			sprites[0] = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>("Loading/longLoading_bg_vertualsinger");
			sprites[1] = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>("Loading/longLoading_bg_leoneed");
			sprites[2] = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>("Loading/longLoading_bg_moremorejump");
			sprites[3] = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>("Loading/longLoading_bg_vividbadsquad");
			sprites[4] = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>("Loading/longLoading_bg_wonderlands");
			sprites[5] = global::UnityEngine.Resources.Load<global::UnityEngine.Sprite>("Loading/longLoading_bg_nightcode");
			global::UnityEngine.Material bgMaterial = BgMaterial;
			bgMaterial.SetTexture(ShaderPropertyID.FRONT_TEX_ID, sprites[currentIndex].texture);
			bgMaterial.SetTexture(ShaderPropertyID.BACK_TEX_ID, sprites[currentIndex].texture);
			UpdateProgressGauge(0f, 1f);
			isAnimationRunning = false;
			StopAutoChange();
			StartAutoChange();
		}

		public void UpdateProgressGauge(float currentVal, float maxVal)
		{
			progressGauge.Setup(currentVal, maxVal);
			progressText.text = (currentVal * 100f).ToString("F2") + "%";
		}

		public void Unload()
		{
			global::UnityEngine.Material bgMaterial = BgMaterial;
			bgMaterial.SetTexture(ShaderPropertyID.FRONT_TEX_ID, null);
			bgMaterial.SetTexture(ShaderPropertyID.BACK_TEX_ID, null);
			global::UnityEngine.Sprite[] array = sprites;
			for (long num = 0L; num < array.Length; num++)
			{
				global::UnityEngine.Sprite sprite = array[(nint)num];
				if (!(sprite == null))
				{
					sprites[(nint)num] = null;
					global::UnityEngine.Resources.UnloadAsset(sprite);
				}
				array = sprites;
			}
		}

		private void SetSwapValue(float val)
		{
			_swapValue = val;
			BgMaterial.SetFloat(ShaderPropertyID.ALPHA_ID, _swapValue);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Next()
		{
			if (isAnimationRunning)
			{
				return;
			}
			global::DG.Tweening.Sequence t = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = t.OnStart(() =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SCROLL");
				int num = currentIndex;
				isAnimationRunning = true;
				global::UnityEngine.Sprite[] source = sprites;
				currentIndex = num + 1;
				int num2 = source.Count();
				int num3 = currentIndex;
				if (num2 + -1 < num3)
				{
					currentIndex = num3 - sprites.Count();
				}
				global::UnityEngine.Material bgMaterial = BgMaterial;
				if (_swapValue <= 0f)
				{
					_swapValue = 10f;
					bgMaterial.SetTexture(ShaderPropertyID.FRONT_TEX_ID, bgMaterial.GetTexture(ShaderPropertyID.BACK_TEX_ID));
				}
				bgMaterial.SetTexture(ShaderPropertyID.BACK_TEX_ID, sprites[currentIndex].texture);
				bgMaterial.SetTexture(ShaderPropertyID.MASK_TEX_ID, maskTexNext);
				bgMaterial.SetFloat(ShaderPropertyID.ALPHA_ID, _swapValue);
			}).Append(global::DG.Tweening.DOTween.To(() => _swapValue, (float val) =>
			{
				SetSwapValue(val);
			}, 0f, 0.5f).SetEase(global::DG.Tweening.Ease.OutCubic)).OnComplete(() =>
			{
				SetSwapValue(0f);
				isAnimationRunning = false;
			});
			global::DG.Tweening.Sequence sequence2 = t.Play();
			StopAutoChange();
			StartAutoChange();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Prev()
		{
			if (isAnimationRunning)
			{
				return;
			}
			global::DG.Tweening.Sequence t = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = t.OnStart(() =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SCROLL");
				int num = currentIndex;
				isAnimationRunning = true;
				currentIndex = num + -1;
				if (num + -1 < 0)
				{
					currentIndex = sprites.Count() + (num + -1);
				}
				global::UnityEngine.Material bgMaterial = BgMaterial;
				if (_swapValue <= 0f)
				{
					_swapValue = 10f;
					bgMaterial.SetTexture(ShaderPropertyID.FRONT_TEX_ID, bgMaterial.GetTexture(ShaderPropertyID.BACK_TEX_ID));
				}
				bgMaterial.SetTexture(ShaderPropertyID.BACK_TEX_ID, sprites[currentIndex].texture);
				bgMaterial.SetTexture(ShaderPropertyID.MASK_TEX_ID, maskTexPrev);
				bgMaterial.SetFloat(ShaderPropertyID.ALPHA_ID, _swapValue);
			}).Append(global::DG.Tweening.DOTween.To(() => _swapValue, (float val) =>
			{
				SetSwapValue(val);
			}, 0f, 0.5f).SetEase(global::DG.Tweening.Ease.OutCubic)).OnComplete(() =>
			{
				SetSwapValue(0f);
				isAnimationRunning = false;
			});
			global::DG.Tweening.Sequence sequence2 = t.Play();
			StopAutoChange();
			StartAutoChange();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnFlick(PointerGestureData gestureData)
		{
			if (gestureData.IsFlickRight)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SWIPE");
				Prev();
			}
			else if (gestureData.IsFlickLeft)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_UI_SWIPE");
				Next();
			}
		}

		private void StartAutoChange()
		{
			autoChangeTweenHandle.Kill();
			autoChangeTweenHandle = global::DG.Tweening.DOVirtual.DelayedCall(AUTO_CHANGE_DELAY, () =>
			{
				Next();
				StartAutoChange();
			});
		}

		public void StopAutoChange()
		{
			DG.Tweening.Tween tween = autoChangeTweenHandle;
			if (tween != null)
			{
				tween.Kill();
				autoChangeTweenHandle = null;
			}
		}

		private void ResetAutoChange()
		{
			StopAutoChange();
			StartAutoChange();
		}
	}
}
