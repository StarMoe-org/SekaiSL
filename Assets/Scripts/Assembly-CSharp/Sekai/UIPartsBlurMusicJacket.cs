using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Beebyte.Obfuscator;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai
{
	public class UIPartsBlurMusicJacket : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsThumbnail thumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader shader;

		private global::UnityEngine.RenderTexture renderTexture;

		private global::UnityEngine.Material material;

		private MasterMusicModel master;

		private MasterMusicVocalModel vocal;

		private global::System.Action _onChanged;

		private LruAssetCacheHandle<UnityEngine.Object> jacketCacheHandle;

		public void Initialize()
		{
			global::UnityEngine.Transform transform = thumbnail.transform;
			global::UnityEngine.Rect rect = (transform as global::UnityEngine.RectTransform).rect;
			global::UnityEngine.Rect rect2 = ((global::UnityEngine.RectTransform)transform).rect;
			global::UnityEngine.Vector2 holdedAspectScaleSize = UIUtility.GetHoldedAspectScaleSize(new global::UnityEngine.Vector2
			{
				x = rect.width,
				y = rect2.height
			}, new global::UnityEngine.Vector2
			{
				x = 1f,
				y = 1f
			}, toSmaller: false);
			transform.localScale = new global::UnityEngine.Vector3
			{
				x = holdedAspectScaleSize.x,
				y = holdedAspectScaleSize.y
			};
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void Change(MasterMusicAllModel all, global::System.Action onChanged = null)
		{
			int num = MusicSettingDataList.LoadFromStorage().GetOrCreateSettingData(all.Id).VocalId;
			if (num == 0)
			{
				num = MusicUtility.GetDefaultVocal(all).Id;
			}
			int vocalId = num;
			_onChanged = onChanged;
			MasterMusicModel music = all.Music;
			MasterMusicVocalModel masterMusicVocal = all.MusicVocals.FirstOrDefault((MasterMusicVocalModel masterVocal) => masterVocal.Id == vocalId);
			if (IsUpdateNeeded(music, masterMusicVocal))
			{
				master = music;
				vocal = masterMusicVocal;
				LoadJacketAsync(all).Forget();
			}
			else
			{
				global::CP.SystemUtility.SafeCallback(_onChanged);
			}
		}

		private bool IsUpdateNeeded(MasterMusicModel masterMusic, MasterMusicVocalModel masterMusicVocal)
		{
			MasterMusicModel masterMusicModel = master;
			if (masterMusicModel != null)
			{
				if (vocal == null)
				{
					return true;
				}
				int id = masterMusicModel.Id;
				if (masterMusic == null)
				{
					return true;
				}
				int id2 = masterMusic.Id;
				int? num = null;
				num = id2;
				if (!num.HasValue)
				{
					return true;
				}
				if (id != num.GetValueOrDefault())
				{
					return true;
				}
				int id3 = vocal.Id;
				int num3;
				bool flag;
				if (masterMusicVocal != null)
				{
					int id4 = masterMusicVocal.Id;
					int? num2 = null;
					num2 = id4;
					bool hasValue = num2.HasValue;
					num3 = num2.GetValueOrDefault();
					flag = hasValue;
				}
				else
				{
					flag = false;
					num3 = 0;
				}
				return !flag | (id3 != num3);
			}
			return true;
		}

		private async global::Cysharp.Threading.Tasks.UniTaskVoid LoadJacketAsync(MasterMusicAllModel masterMusicAll)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(MusicUtility).TypeHandle);
			(string, string) jacketResourceInfo = MusicUtility.GetJacketResourceInfo(masterMusicAll);
			await LoadJacketAsync(AssetBundleNames.GetMusicJacketThumbnailName(), jacketResourceInfo.Item2);
		}

		public async global::Cysharp.Threading.Tasks.UniTask LoadJacketAsync(string assetBundleName, string fileName)
		{
			jacketCacheHandle.Dispose();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(LruAssetCache).TypeHandle);
			jacketCacheHandle = LruAssetCache.MusicJacket.GetHandle((assetBundleName, fileName));
			LruAssetCacheHandle<UnityEngine.Object>.Result result = await jacketCacheHandle.GetResultAsync();
			if (!result.isError)
			{
				UnityEngine.Object loadedObjectWhenSucceeded = result.loadedObjectWhenSucceeded;
				global::UnityEngine.Texture2D texture2D = ((loadedObjectWhenSucceeded is null) ? null : (loadedObjectWhenSucceeded as global::UnityEngine.Texture2D));
				if (texture2D == null)
				{
					global::CP.LogUtility.LogError("textureを読み込めていない");
					return;
				}
				Blur(texture2D);
			}
			global::CP.SystemUtility.SafeCallback(_onChanged);
		}

		private void Blur(global::UnityEngine.Texture2D texture)
		{
			if (renderTexture == null)
			{
				renderTexture = new global::UnityEngine.RenderTexture(texture.width, texture.height, 0, global::UnityEngine.RenderTextureFormat.ARGB32);
			}
			if (material == null)
			{
				material = new global::UnityEngine.Material(shader);
				material.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
			}
			renderTexture.name = texture.name;
			global::UnityEngine.Graphics.Blit(texture, renderTexture, material);
			thumbnail.ThumbnailImage.texture = renderTexture;
		}

		public void Release()
		{
			jacketCacheHandle.Dispose();
			renderTexture?.Release();
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
				material = null;
			}
			master = null;
		}
	}
}
