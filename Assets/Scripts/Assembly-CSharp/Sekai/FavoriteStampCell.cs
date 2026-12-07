using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class FavoriteStampCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader texLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject stampBody;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject whiteWrap;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage tex;

		private MasterStamp masterStamp;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedMark;

		public readonly global::UnityEngine.Vector2 StampSizeS = new global::UnityEngine.Vector2
		{
			x = 178f,
			y = 154f
		};

		public global::System.Action<int> OnClickCallback { get; set; }

		public int StampId { get; set; }

		public bool IsSelected { get; set; }

		public int ListNumber { get; set; }

		private void Start()
		{
			global::Sekai.UI.CustomButton customButton = button;
			IsSelected = false;
			customButton.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickCell);
		}

		public void Setup()
		{
			this.masterStamp = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterStamp(StampId);
			MasterStamp masterStamp = this.masterStamp;
			texLoader.Load(AssetBundleNames.GetStampBundleName(masterStamp.assetbundleName), this.masterStamp.assetbundleName, OnLoadSuccess);
			tex.rectTransform.sizeDelta = StampSizeS;
		}

		public void Clear()
		{
			RemoveStamp();
			texLoader.ClearTexture();
		}

		public void RemoveStamp()
		{
			stampBody.SetActive(value: false);
			whiteWrap.SetActive(value: false);
			StampId = -1;
		}

		public void SetSelected()
		{
			global::CP.SystemUtility.SafeCallback(OnClickCallback, ListNumber);
			global::UnityEngine.GameObject gameObject = selectedMark;
			IsSelected = true;
			gameObject.SetActive(value: true);
		}

		public void RemoveSelectMark()
		{
			global::UnityEngine.GameObject gameObject = selectedMark;
			IsSelected = false;
			gameObject.SetActive(value: false);
		}

		private void OnLoadSuccess(AssetManager.BundleElement _)
		{
			stampBody.SetActive(value: true);
			whiteWrap.SetActive(value: true);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickCell()
		{
			SetSelected();
		}
	}
}
