using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsBondsHonorImage : global::UnityEngine.MonoBehaviour, IUIPartsHonor
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage leftBgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage rightBgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage leftCharaIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage rightCharaIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage wordImage;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorLevel levelView;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorMedal _medalView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage patternImage;

		[global::UnityEngine.SerializeField]
		private float subSlotCharaScaleFactor = 0.77f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Mask[] subSlotMasks;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 mainSlotCharacterIconAnchoredPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 subSlotCharacterIconAnchoredPosition;

		private global::System.Collections.IEnumerator loadHandle;

		private global::System.Collections.IEnumerator medalLoadHandle;

		

		public MasterBondsHonor MasterData { get; private set; }

		public global::UnityEngine.GameObject Obj => gameObject;

		public int Id => MasterData?.id ?? 0;

		

		public bool IsLoading => loadHandle != null;

		public global::UnityEngine.Vector2 SizeDelta => (transform as global::UnityEngine.RectTransform).sizeDelta;

		public int WordId { get; private set; }

		

		public bool Enabled
		{
			get
			{
				return enabled;
			}
			set
			{
				enabled = value;
				bool flag = enabled;
				global::Sekai.UI.CustomImage customImage = frameImage;
				UIPartsHonorMedal medalView;
				float a;
				float b;
				float g;
				float r;
				if (flag)
				{
					customImage.color = ColorUtility.WHITE_ALPHA_1;
					levelView.Color = ColorUtility.WHITE_ALPHA_1;
					if (!(_medalView != null))
					{
						return;
					}
					medalView = _medalView;
					a = ColorUtility.WHITE_ALPHA_1.a;
					b = ColorUtility.WHITE_ALPHA_1.b;
					g = ColorUtility.WHITE_ALPHA_1.g;
					r = ColorUtility.WHITE_ALPHA_1.r;
				}
				else
				{
					
					
					if (!(_medalView != null))
					{
						return;
					}
					medalView = _medalView;
					
					
					
					
				}
				
			}
		}

		

		public void KillIfLoading()
		{
			if (loadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadHandle);
			}
			loadHandle = null;
			if (medalLoadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(medalLoadHandle);
			}
			medalLoadHandle = null;
		}

		

		public void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.Transform transform = base.transform;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			
			
		}

		public void Release()
		{
			KillIfLoading();
			UnityEngine.Object.Destroy(gameObject);
		}

		public void SetActive(bool acitve)
		{
			if (gameObject.activeSelf != acitve)
			{
				gameObject.SetActive(acitve);
			}
		}

		

		

		private global::System.Collections.IEnumerator LoadMedalAsync(int level, global::System.Action onCompleted)
		{
			yield return _medalView.LoadAsync(level);
			medalLoadHandle = null;
			onCompleted?.Invoke();
		}

		public void SetLeftImageSize(global::UnityEngine.Vector2 sizeDelta)
		{
			leftBgImage.rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x * 0.5f + 3f,
				y = sizeDelta.y
			};
			wordImage.rectTransform.sizeDelta = sizeDelta;
		}

		public UIPartsBondsHonorImage()
		{
			mainSlotCharacterIconAnchoredPosition.x = 0f;
			mainSlotCharacterIconAnchoredPosition.y = -12f;
			subSlotCharacterIconAnchoredPosition.x = 1f;
			subSlotCharacterIconAnchoredPosition.y = 0f;
		}
	}
}
