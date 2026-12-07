using CP;
using UnityEngine;
using UnityEngine.Scripting;

namespace Sekai.MusicScoreMaker.Ingame.Presenters
{
	public class MusicScoreMakerEntryPoint : global::Sekai.SceneEntryPoint
	{
		public class MusicScoreMakerBootData
		{
			public ScreenLayerMusicScoreMaker.BootArg bootData { get; set; }
		}

		public static MusicScoreMakerBootData BootData { get; set; }

		public global::Sekai.ApplicationLocalSettings LocalSettings { get; set; }

		protected override void Awake()
		{
			global::CP.LogUtility.WriteLog((global::CP.LogFilterType)0, "譜面ツールへ遷移しました");
			base.Awake();
			global::CP.FramerateUtility.SetFrameRate(60);
			global::ReSekai.ReSekaiWeb.SetGCMode(global::UnityEngine.Scripting.GarbageCollector.Mode.Enabled);
			if (BootData == null)
			{
				BootData = new MusicScoreMakerBootData();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleMetaManager>.Instance.Initialize();
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.AssetBundleManager>.Instance.Initialize();
			global::Sekai.SoundUtility.SetupGlobalSeSettings(global::Sekai.GlobalSeSettings.Normal);
		}

		protected override void Start()
		{
			LocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = LocalSettings;
			if (applicationLocalSettings.LiveVolume == null)
			{
				applicationLocalSettings.LiveVolume = applicationLocalSettings.SetupLiveVolume();
			}
			global::Sekai.SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			global::Sekai.VolumeSettingData systemVolume = LocalSettings.SystemVolume;
			instance.SetupVolume(1f, systemVolume.Bgm, systemVolume.Se, systemVolume.Voice);
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsLoadedSoundBundle("sound/menu/menu_common"))
			{
				bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.LoadSoundBundle("sound/menu/menu_common");
			}
			global::UnityEngine.Camera camera = global::Sekai.ScreenManager.Instance.CreateEmptyBaseCamera();
			global::Sekai.SceneManager.Scene prevScene = global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>.Instance.PrevScene;
			global::Sekai.ScreenManager instance2 = global::Sekai.ScreenManager.Instance;
			float duration;
			if (prevScene == global::Sekai.SceneManager.Scene.TransitionBlank)
			{
				instance2.SetScreenCoverDirect(new global::UnityEngine.Color
				{
					a = 1f
				});
				instance2 = global::Sekai.ScreenManager.Instance;
				duration = 0.3f;
			}
			else
			{
				duration = 0f;
			}
			instance2.FadeIn(0f, duration);
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.Header);
			global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.TouchEffect);
			// SekaiSL: no InsertNoti (friend requests, invitations and other server notices are cropped).
			MusicScoreMakerBootData musicScoreMakerBootData = BootData;
			if (musicScoreMakerBootData != null)
			{
				ScreenLayerMusicScoreMaker.BootArg bootData = musicScoreMakerBootData.bootData;
				if (bootData == null)
				{
					global::Sekai.LiveTransitioner.SafeForceFinish();
				}
				else if (bootData.FinishTransitionCallback == null)
				{
					global::Sekai.LiveTransitioner.SafeForceFinish();
				}
			}
			else
			{
				global::Sekai.LiveTransitioner.SafeForceFinish();
			}
			MusicScoreMakerBootData musicScoreMakerBootData2 = BootData;
			ScreenLayerMusicScoreMaker.BootArg bootArg;
			if (musicScoreMakerBootData2 != null)
			{
				bootArg = musicScoreMakerBootData2.bootData;
				if (bootArg != null)
				{
					goto IL_033c;
				}
			}
			bootArg = new ScreenLayerMusicScoreMaker.BootArg();
			bootArg.musicId = 0;
			bootArg.difficulty = "EXPERT";
			bootArg.vocalId = 0;
			bootArg.MusicScoreMakerData = null;
			bootArg.FinishTransitionCallback = null;
			IL_033c:
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MusicScoreMaker, bootArg);
		}

		protected override void ExitScene()
		{
			base.ExitScene();
		}

		public void OnApplicationPause(bool pause)
		{
			global::Sekai.SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			if (pause)
			{
				instance.Pause();
			}
			else
			{
				instance.Resume();
			}
		}
	}
}
