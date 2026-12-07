using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sekai
{
	public class SceneManager : global::CP.SingletonMonoBehaviour<global::Sekai.SceneManager>
	{
		public enum Scene
		{
			Title,
			OutGame,
			VRMode,
			TransitionBlank,
			Core,
			VirtualLiveLobby,
			Splash,
			SuperVirtualLiveLobby,
			Mysekai,
			MusicScoreMaker
		}

		public global::System.Action OnPushedScene;

		public global::System.Action OnPoppedScene;

		public global::System.Collections.Generic.List<string> poppedActiveObjectNameList;

		public Scene CurrentScene { get; private set; }

		public Scene PrevScene { get; private set; }

		public Scene NextScene { get; private set; }

		public Scene SubScene { get; private set; }

		public event global::System.Action OnExitScene;

		public override void OnInitialize()
		{
			string text = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
			foreach (object value in global::System.Enum.GetValues(typeof(Scene)))
			{
				if (value == null)
				{
					throw new global::System.NullReferenceException();
				}
				Scene scene = (Scene)value;
				if (!(text == scene.ToString()))
				{
					continue;
				}
				CurrentScene = scene;
				break;
			}
			PrevScene = CurrentScene;
			poppedActiveObjectNameList = new global::System.Collections.Generic.List<string>();
		}

		public void RequestScene(Scene scene)
		{
			// SekaiMV (from SekaiCP): Title (the start panel), OutGame (costume screen, live loading) and Core (the MV). No transition scene in between.
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ResetUpdateHandler();
			NextScene = scene;
			if (scene == Scene.Title)
			{
				global::CP.FramerateUtility.SetFrameRate(60);
			}
			if (ScreenManager.ExistsInstance)
			{
				ScreenManager.Instance.ExitScene();
			}
			global::CP.SystemUtility.SafeCallback(this.OnExitScene);
			UnityEngine.SceneManagement.SceneManager.LoadScene(scene.ToString());
			PrevScene = CurrentScene;
			CurrentScene = scene;
		}

		public async void AddScene(Scene scene)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.ResetUpdateHandler();
			NextScene = scene;
			await UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(scene.ToString(), global::UnityEngine.SceneManagement.LoadSceneMode.Additive);
			global::System.Collections.Generic.List<string> list = poppedActiveObjectNameList;
			_ = list.Count;
			list.Clear();
			global::UnityEngine.GameObject[] rootGameObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
			if (rootGameObjects.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.GameObject gameObject = rootGameObjects[(nint)num];
					if (gameObject.activeSelf)
					{
						poppedActiveObjectNameList.Add(gameObject.name);
					}
					gameObject.SetActive(value: false);
					if (num2 + 1 >= rootGameObjects.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(UnityEngine.SceneManagement.SceneManager.GetSceneByName(scene.ToString()));
			PrevScene = (SubScene = CurrentScene);
			global::System.Action onPushedScene = OnPushedScene;
			CurrentScene = scene;
			onPushedScene?.Invoke();
		}

		public async void RemoveScene(Scene scene)
		{
			UnityEngine.SceneManagement.Scene sceneByName = UnityEngine.SceneManagement.SceneManager.GetSceneByName(SubScene.ToString());
			global::UnityEngine.GameObject[] rootGameObjects = sceneByName.GetRootGameObjects();
			if (rootGameObjects.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::UnityEngine.GameObject gameObject = rootGameObjects[(nint)num];
					gameObject.SetActive(poppedActiveObjectNameList.Contains(gameObject.name));
					if (num2 + 1 >= rootGameObjects.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::System.Collections.Generic.List<string> list = poppedActiveObjectNameList;
			_ = list.Count;
			list.Clear();
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(sceneByName);
			await UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(scene.ToString());
			CurrentScene = PrevScene;
			global::System.Action onPoppedScene = OnPoppedScene;
			PrevScene = scene;
			onPoppedScene?.Invoke();
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		public T GetActiveSceneComponent<T>(bool validInactive = false) where T : SceneEntryPoint
		{
			global::UnityEngine.GameObject[] rootGameObjects = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
			T val;
			if (rootGameObjects.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					val = rootGameObjects[(nint)num].GetComponentInChildren<T>(validInactive);
					if (val != null)
					{
						break;
					}
					if (num2 + 1 < rootGameObjects.Length)
					{
						num = (uint)(num2 + 1);
						num2++;
						continue;
					}
					val = null;
					break;
				}
			}
			else
			{
				val = null;
			}
			return val;
		}
	}
}
