using System.Collections;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using UnityEngine;

namespace Sekai
{
	public class SoundTest : SceneEntryPoint
	{
		private bool stack;

		

		private uint sePlaybackId;

		protected override void Awake()
		{
			base.Awake();
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.Initialize();
		}

		protected override void Start()
		{
			
			
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.DownloadResourceList(OnFinishDownloadResourceList);
		}

		private void OnReadyOutgame()
		{
			ScreenManager.Instance.FadeOut(0f, 0f);
			ScreenManager.Instance.FadeIn(0f, 0.5f);
		}

		private void OnFinishDownloadResourceList(global::CP.HttpResult httpResult)
		{
			global::UnityEngine.Debug.Log("OnFinishDownloadResourceList");
			if (httpResult.HttpStatus == global::CP.HttpResult.Status.Success)
			{
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				list.Add("StartApp");
				list.Add("Tutorial");
				global::System.Collections.Generic.List<string> list2 = new global::System.Collections.Generic.List<string>();
				if (global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.InitCategoryDownloadInfo(list, list2) < 1)
				{
					ProcessAfterDownload();
					return;
				}
				
				
			}
			else
			{
				ProcessAfterDownload();
			}
		}

		private void OnFinishDownload(AssetBundleManager.DownloadInfo info)
		{
			ProcessAfterDownload();
		}

		private void OnErrorDownload(AssetBundleManager.DownloadInfo info)
		{
		}

		private void ProcessAfterDownload()
		{
			ScreenManager.Instance.ReleaseLoadingScreen(this);
			ScreenManager.Instance.FadeOut(0f, 0f);
			ScreenManager.Instance.FadeIn(0f, 0.5f);
		}

		private void Update()
		{
		}

		private void CreateScreen()
		{
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickBGM1()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM("BGM_AREA_2");
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickBGM2()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM("BGM_AREA_2");
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickBGM3()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM("BGM_AREA_2", 0.25f, isSameBGMRewind: true);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickPushPop()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PushBGM("BGM_TITLE");
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickPop()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PopBGM();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickSE()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("SE_DECIDE1");
		}

		public void OnClickFadeSEPlay()
		{
			if (sePlaybackId == 0)
			{
				sePlaybackId = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayEnvironmentSE("SE_GAUGE_UP", 1f, 0.5f);
			}
		}

		public void OnClickFadeSEStop()
		{
			if (sePlaybackId != 0)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.StopEnvironmentSE(1f);
				sePlaybackId = 0u;
			}
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickLoadAssetBundle()
		{
			StartCoroutine(LoadSoundAssetBundle());
		}

		private global::System.Collections.IEnumerator LoadSoundAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundleAsync(AssetBundleNames.GetScenarioBgmName("bgm00005"), OnFinishLoadSound);
			yield return null;
		}

		private void OnFinishLoadSound(bool isSucccess)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlayBGM("bgm00005bgm", 0.25f, isSameBGMRewind: true);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public void OnClickRemoveAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.UnloadSoundBundle(AssetBundleNames.GetScenarioBgmName("bgm00005"));
		}
	}
}
