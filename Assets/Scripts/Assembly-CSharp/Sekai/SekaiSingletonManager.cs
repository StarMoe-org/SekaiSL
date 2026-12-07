using System;
using CP;
using Cysharp.Threading.Tasks;
using MessagePack.Resolvers;
using MessagePack.Unity;
using Sekai.Core.Rendering;
using Sekai.ImageCache;
using Sekai.Movie;


using UnityEngine;
using UnityEngine.EventSystems;

namespace Sekai
{
	public class SekaiSingletonManager : global::CP.SingletonManager
	{
		private const string EVENTSYSTEM_PREFAB_PATH = "Common/Input/EventSystem";

		private static float deltaK;

		private global::UnityEngine.EventSystems.EventSystem eventSystem;

		public static float DeltaTimeK => deltaK;

		internal static void RegisterFormatters()
		{
			if (ReferenceEquals(global::MessagePack.MessagePackSerializer.DefaultResolver, global::MessagePack.Resolvers.CompositeResolver.Instance)) return;
			global::MessagePack.Resolvers.CompositeResolver.RegisterAndSetAsDefault(global::MessagePack.Resolvers.GeneratedResolver.Instance, global::MessagePack.Unity.UnityResolver.Instance, global::MessagePack.Resolvers.BuiltinResolver.Instance, global::MessagePack.Resolvers.AttributeFormatterResolver.Instance, global::MessagePack.Resolvers.PrimitiveObjectResolver.Instance);
		}

		public override void OnInitialize()
		{
			RegisterFormatters();
			global::CP.FramerateUtility.SetFrameRate(60);
			if (eventSystem == null)
			{
				eventSystem = UnityEngine.Object.FindObjectOfType<global::UnityEngine.EventSystems.EventSystem>();
				if (eventSystem == null)
				{
					eventSystem = global::CP.GameObjectUtility.Instantiate<global::UnityEngine.EventSystems.EventSystem>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>("Common/Input/EventSystem"), transform);
					eventSystem.name = "EventSystem";
				}
			}
			global::Cysharp.Threading.Tasks.UniTaskScheduler.UnobservedExceptionWriteLogType = global::UnityEngine.LogType.Exception;
			global::CP.JWTSerializer.Initialize();
			global::CP.LogUtilityIO logUtilityIO = new global::CP.LogUtilityIO();
			logUtilityIO.LoadLogSettings();
			global::CP.LogUtility.Initialize(logUtilityIO, new LogTimeGetter());
			global::CP.LogUtility.OnError = LogUtilityHandle.HandleLogError;
			global::CP.LogUtility.OnErrorReport = LogUtilityHandle.HandleLogErrorReport;
			global::CP.LogUtility.OnException = LogUtilityHandle.HandleExceptionError;
			global::CP.LogUtility.PlayLogSE = LogUtilityHandle.PlayHandleExceptionSE;
			global::UnityEngine.Application.logMessageReceived += LogUtilityHandle.HandleException;
			EnvironmentConfig.SetupLogFliter();
			base.OnInitialize();
			Create<ApplicationLogger>();
			Create<SoundManager>();
			Create<APIManager>();
			Create<UserAccountManager>();
			Create<MasterDataManager>();
			Create<UserDataManager>();
			Create<AssetBundleManager>();
			Create<AssetManager>();
			Create<SceneManager>();
			Create<InputManager>();
			Create<global::Sekai.Movie.MovieManager>();
			Create<global::Sekai.ImageCache.ImageDownloaderManager>();
			
			
			global::CP.SingletonMonoBehaviour<global::Sekai.FontAssetManager>.Instance.SetupBuiltinFontAsset();
			bool screenFixed = ApplicationLocalSettings.LoadFromStorage().ScreenFixed;
			global::UnityEngine.Screen.autorotateToLandscapeLeft = !screenFixed;
			global::UnityEngine.Screen.autorotateToLandscapeRight = !screenFixed;
			EnvironmentConfig.VersionData = ApplicationLocalVersionData.LoadFromStorage();
			global::Sekai.Core.Rendering.RenderConfig.ApplyURP((global::CP.LogFilterType)0);
			global::UnityEngine.Canvas.GetDefaultCanvasMaterial().shader = global::UnityEngine.Shader.Find("UI/Default");
		}

		protected void Update()
		{
			float deltaTime = global::UnityEngine.Time.deltaTime;
			int targetFrameRate = global::UnityEngine.Application.targetFrameRate;
			deltaK = global::UnityEngine.Time.timeScale * (deltaTime * (float)targetFrameRate);
		}

		public override void OnFinalize()
		{
			base.OnFinalize();
			global::UnityEngine.Application.logMessageReceived -= LogUtilityHandle.HandleException;
		}

		private void OnApplicationQuit()
		{
			global::UnityEngine.Canvas.GetDefaultCanvasMaterial().shader = global::UnityEngine.Shader.Find("UI/Default");
			DestroyAll();
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				global::System.GC.Collect();
			}
		}
	}
}
