using System;
using System.Collections;
using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsBondsHonorSettingCharacter : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage leftBgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage rightBgImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage leftCharaIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage rightCharaIconImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage patternImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 mainLeftBgImageSize;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 subLeftBgImageSize;

		[global::UnityEngine.SerializeField]
		private float subSlotCharaScaleFactor = 0.77f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Mask[] subSlotMasks;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 mainSlotCharacterIconAnchoredPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 subSlotCharacterIconAnchoredPosition;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject currentObject;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		private global::System.Collections.IEnumerator loadHandle;

		

		public int CharacterId1 { get; private set; }

		public int CharacterId2 { get; private set; }

		public bool IsSelected
		{
			get
			{
				return currentObject.activeSelf;
			}
			set
			{
				currentObject.SetActive(value);
			}
		}

		public global::System.Action<global::Sekai.UIPartsBondsHonorSettingCharacter> OnClick { get; set; }

		

		private void OnClickCell()
		{
			OnClick?.Invoke(this);
		}

		public void KillIfLoading()
		{
			if (loadHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadHandle);
			}
			loadHandle = null;
		}

		

		public void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.RectTransform rectTransform = contentRect;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			
			
		}

		public void Release()
		{
			KillIfLoading();
			UnityEngine.Object.Destroy(gameObject);
		}

		

		public UIPartsBondsHonorSettingCharacter()
		{
			mainLeftBgImageSize.x = 202f;
			mainLeftBgImageSize.y = 80f;
			subLeftBgImageSize.x = 101f;
			subLeftBgImageSize.y = 80f;
			mainSlotCharacterIconAnchoredPosition.x = 0f;
			mainSlotCharacterIconAnchoredPosition.y = -12f;
			subSlotCharacterIconAnchoredPosition.x = 5f;
			subSlotCharacterIconAnchoredPosition.y = 0f;
		}
	}
}
