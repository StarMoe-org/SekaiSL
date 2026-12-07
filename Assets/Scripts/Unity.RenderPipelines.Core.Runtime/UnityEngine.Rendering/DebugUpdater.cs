using System;
using System.Collections;
using System.Reflection;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.UI;

namespace UnityEngine.Rendering
{
	internal class DebugUpdater : global::UnityEngine.MonoBehaviour
	{
		private static DebugUpdater s_Instance;

		private global::UnityEngine.ScreenOrientation m_Orientation;

		private bool m_RuntimeUiWasVisibleLastFrame;

		[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void RuntimeInit()
		{
		}

		internal static void SetEnabled(bool enabled)
		{
			if (enabled)
			{
				EnableRuntime();
			}
			else
			{
				DisableRuntime();
			}
		}

		private static void EnableRuntime()
		{
			if (!(s_Instance != null))
			{
				global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject();
				gameObject.name = "[Debug Updater]";
				s_Instance = gameObject.AddComponent<DebugUpdater>();
				s_Instance.m_Orientation = global::UnityEngine.Screen.orientation;
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				DebugManager.instance.EnableInputActions();
				global::UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Enable();
			}
		}

		private static void DisableRuntime()
		{
			DebugManager instance = DebugManager.instance;
			instance.displayRuntimeUI = false;
			instance.displayPersistentRuntimeUI = false;
			if (s_Instance != null)
			{
				CoreUtils.Destroy(s_Instance.gameObject);
				s_Instance = null;
			}
		}

		internal static void HandleInternalEventSystemComponents(bool uiEnabled)
		{
			if (!(s_Instance == null))
			{
				DebugUpdater debugUpdater = s_Instance;
				if (uiEnabled)
				{
					debugUpdater.EnsureExactlyOneEventSystem();
				}
				else
				{
					debugUpdater.DestroyDebugEventSystem();
				}
			}
		}

		private void EnsureExactlyOneEventSystem()
		{
			global::UnityEngine.EventSystems.EventSystem[] array = global::UnityEngine.Object.FindObjectsOfType<global::UnityEngine.EventSystems.EventSystem>();
			global::UnityEngine.EventSystems.EventSystem component = GetComponent<global::UnityEngine.EventSystems.EventSystem>();
			int num = array.Length;
			if (num >= 2)
			{
				if (component != null)
				{
					global::UnityEngine.Debug.Log("More than one EventSystem detected in scene. Destroying EventSystem owned by DebugUpdater.");
					DestroyDebugEventSystem();
					return;
				}
				num = array.Length;
			}
			if (num != 0)
			{
				StartCoroutine(DoAfterInputModuleUpdated(CheckInputModuleExists));
				return;
			}
			global::UnityEngine.Debug.Log("No EventSystem available. Creating a new EventSystem to enable Rendering Debugger runtime UI.");
			CreateDebugEventSystem();
		}

		private global::System.Collections.IEnumerator DoAfterInputModuleUpdated(global::System.Action action)
		{
			yield return new global::UnityEngine.WaitForEndOfFrame();
			yield return new global::UnityEngine.WaitForEndOfFrame();
			action();
		}

		private void CheckInputModuleExists()
		{
			if (global::UnityEngine.EventSystems.EventSystem.current != null && global::UnityEngine.EventSystems.EventSystem.current.currentInputModule == null)
			{
				global::UnityEngine.Debug.LogWarning("Found a game object with EventSystem component but no corresponding BaseInputModule component - Debug UI input might not work correctly.");
			}
		}

		private void AssignDefaultActions()
		{
			if (global::UnityEngine.EventSystems.EventSystem.current != null)
			{
				global::UnityEngine.EventSystems.BaseInputModule currentInputModule = global::UnityEngine.EventSystems.EventSystem.current.currentInputModule;
				if (currentInputModule is null)
				{
					CheckInputModuleExists();
					return;
				}
				if (!(currentInputModule is global::UnityEngine.InputSystem.UI.InputSystemUIInputModule))
				{
					CheckInputModuleExists();
					return;
				}
				global::UnityEngine.InputSystem.UI.InputSystemUIInputModule inputSystemUIInputModule = currentInputModule as global::UnityEngine.InputSystem.UI.InputSystemUIInputModule;
				global::System.Reflection.MethodInfo method = inputSystemUIInputModule.GetType().GetMethod("AssignDefaultActions");
				if (!(method != null))
				{
					CheckInputModuleExists();
					return;
				}
				object obj = method.Invoke(inputSystemUIInputModule, null);
			}
			CheckInputModuleExists();
		}

		private void CreateDebugEventSystem()
		{
			global::UnityEngine.EventSystems.EventSystem eventSystem = gameObject.AddComponent<global::UnityEngine.EventSystems.EventSystem>();
			global::UnityEngine.InputSystem.UI.InputSystemUIInputModule inputSystemUIInputModule = gameObject.AddComponent<global::UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
			StartCoroutine(DoAfterInputModuleUpdated(AssignDefaultActions));
		}

		private void DestroyDebugEventSystem()
		{
			global::UnityEngine.EventSystems.EventSystem component = GetComponent<global::UnityEngine.EventSystems.EventSystem>();
			global::UnityEngine.InputSystem.UI.InputSystemUIInputModule component2 = GetComponent<global::UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
			if ((bool)component2)
			{
				CoreUtils.Destroy(component2);
				global::UnityEngine.Coroutine coroutine = StartCoroutine(DoAfterInputModuleUpdated(AssignDefaultActions));
			}
			CoreUtils.Destroy(component);
		}

		private void Update()
		{
			DebugManager instance = DebugManager.instance;
			if (m_RuntimeUiWasVisibleLastFrame != instance.displayRuntimeUI)
			{
				HandleInternalEventSystemComponents(instance.displayRuntimeUI);
			}
			instance.UpdateActions();
			if (instance.GetAction(DebugAction.EnableDebugMenu) == 0f)
			{
				if (instance.GetActionToggleDebugMenuWithTouch())
				{
					instance.displayRuntimeUI = !instance.displayRuntimeUI;
				}
			}
			else
			{
				instance.displayRuntimeUI = !instance.displayRuntimeUI;
			}
			if (instance.displayRuntimeUI)
			{
				if (instance.GetAction(DebugAction.ResetAll) != 0f)
				{
					instance.Reset();
				}
				if (instance.GetActionReleaseScrollTarget())
				{
					instance.SetScrollTarget(null);
				}
			}
			if (m_Orientation != global::UnityEngine.Screen.orientation)
			{
				global::UnityEngine.Coroutine coroutine = StartCoroutine(RefreshRuntimeUINextFrame());
				m_Orientation = global::UnityEngine.Screen.orientation;
			}
			m_RuntimeUiWasVisibleLastFrame = instance.displayRuntimeUI;
		}

		private static global::System.Collections.IEnumerator RefreshRuntimeUINextFrame()
		{
			yield return null;
			DebugManager.instance.ReDrawOnScreenDebug();
		}
	}
}
