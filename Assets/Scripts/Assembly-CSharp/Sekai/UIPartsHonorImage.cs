using System;
using System.Collections;
using Beebyte.Obfuscator;
using CP;
using CP.Extensions;
using Sekai.ApiData;

using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsHonorImage : global::UnityEngine.MonoBehaviour, IUIPartsHonor
	{
		public enum Size
		{
			S,
			M,
			L,
			LL,
			Manual
		}

		private const int EFFECT_BASE_ORDER_IN_LAYER = 200;

		private const string CORE_IMAGE_MAIN = "degree_main.png";

		private const string CORE_IMAGE_SUB = "degree_sub.png";

		private const string CORE_IMAGE_SCROLL = "scroll.png";

		private const string RANK_IMAGE_MAIN = "rank_main.png";

		private const string RANK_IMAGE_SUB = "rank_sub.png";

		private const string EFFECT_MAIN = "effect_main.prefab";

		private const string EFFECT_SUB = "effect_sub.prefab";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage coreImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage wordImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage frameSprite;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage rankImage;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorLevel levelView;

		[global::UnityEngine.SerializeField]
		private UIPartsHonorMedal _medalView;

		[global::UnityEngine.SerializeField]
		private UIPartsUniqueHonorLevel _uniqueLevelView;

		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _liveMasterLevelMainPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _liveMasterLevelSubPosition;

		private global::UnityEngine.GameObject effectObject;

		private MasterHonor masterData;

		private int level;

		private int _clearCount;

		private bool enable = true;

		private Size imageSize;

		

		

		private global::System.Collections.IEnumerator loadSlotHandle;

		public bool IsLoading => loadSlotHandle != null;

		public global::UnityEngine.Vector2 SizeDelta => (transform as global::UnityEngine.RectTransform).sizeDelta;

		public MasterHonor MasterData => masterData;

		public int Id => masterData?.id ?? 0;

		public global::UnityEngine.GameObject Obj => gameObject;

		

		public bool Enabled
		{
			get
			{
				return enable;
			}
			set
			{
				enable = value;
				if (coreImage == null)
				{
					return;
				}
				bool flag = enable;
				global::Sekai.UI.CustomRawImage customRawImage = coreImage;
				UIPartsHonorMedal medalView;
				float a;
				float b;
				float g;
				float r;
				if (flag)
				{
					customRawImage.color = ColorUtility.WHITE_ALPHA_1;
					frameSprite.color = ColorUtility.WHITE_ALPHA_1;
					levelView.Color = ColorUtility.WHITE_ALPHA_1;
					
					if (wordImage != null)
					{
						wordImage.color = ColorUtility.WHITE_ALPHA_1;
					}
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
					
					
					
					
					if (wordImage != null)
					{
						
					}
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
			if (loadSlotHandle != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.StopCoroutine(loadSlotHandle);
			}
			loadSlotHandle = null;
			
		}

		

		public void SetScale(Size size)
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

		public void SetActive(bool active)
		{
			if (gameObject.activeSelf != active)
			{
				gameObject.SetActive(active);
			}
		}

		

		private string GetCoreImageAssetBundleName(string honorAssetBundleName, string honorType)
		{
			if (honorType == "character")
			{
				global::Sekai.ApiData.MasterHonorBackground masterHonorBackground;
				
				
				
				
				
				return AssetBundleNames.GetHonorBundleName(honorAssetBundleName);
			}
			return AssetBundleNames.GetHonorBundleName(honorAssetBundleName);
		}

		

		

		

		private global::System.Collections.IEnumerator LoadMedalAsync(MasterHonor masterHonor)
		{
			UIPartsHonorImage uIPartsHonorImage = this;
			if (!(uIPartsHonorImage._medalView == null))
			{
				{
					uIPartsHonorImage._medalView.Active = false;
				}
			}
		 return default; }
	}
}
