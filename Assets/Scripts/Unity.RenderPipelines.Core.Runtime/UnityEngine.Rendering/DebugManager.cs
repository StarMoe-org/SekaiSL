using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.Rendering.UI;
using UnityEngine.UI;

namespace UnityEngine.Rendering
{
	public sealed class DebugManager
	{
		public enum UIMode
		{
			EditorMode,
			RuntimeMode
		}

		private class UIState
		{
			public UIMode mode;

			[global::UnityEngine.SerializeField]
			private bool m_Open;

			public bool open
			{
				get
				{
					return m_Open;
				}
				set
				{
					if (m_Open != value)
					{
						m_Open = value;
						global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool> windowStateChanged = DebugManager.m_windowStateChanged;
						if (windowStateChanged != null)
						{
							windowStateChanged(arg1: mode, arg2: m_Open);
						}
					}
				}
			}
		}

		private const string kEnableDebugBtn1 = "Enable Debug Button 1";

		private const string kEnableDebugBtn2 = "Enable Debug Button 2";

		private const string kDebugPreviousBtn = "Debug Previous";

		private const string kDebugNextBtn = "Debug Next";

		private const string kValidateBtn = "Debug Validate";

		private const string kPersistentBtn = "Debug Persistent";

		private const string kDPadVertical = "Debug Vertical";

		private const string kDPadHorizontal = "Debug Horizontal";

		private const string kMultiplierBtn = "Debug Multiplier";

		private const string kResetBtn = "Debug Reset";

		private const string kEnableDebug = "Enable Debug";

		private DebugActionDesc[] m_DebugActions;

		private DebugActionState[] m_DebugActionStates;

		private global::UnityEngine.InputSystem.InputActionMap debugActionMap = new global::UnityEngine.InputSystem.InputActionMap("Debug Menu");

		private static readonly global::System.Lazy<global::UnityEngine.Rendering.DebugManager> s_Instance = new global::System.Lazy<global::UnityEngine.Rendering.DebugManager>(() => new DebugManager());

		private global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.DebugUI.Panel> m_ReadOnlyPanels;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Panel> m_Panels = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Panel>();

		public event global::System.Action<bool> onDisplayRuntimeUIChanged = delegate
		{
		};

		public event global::System.Action onSetDirty = () =>
		{
		};

		public bool refreshEditorRequested;

		private int? m_RequestedPanelIndex;

		private global::UnityEngine.GameObject m_Root;

		private global::UnityEngine.Rendering.UI.DebugUIHandlerCanvas m_RootUICanvas;

		private global::UnityEngine.GameObject m_PersistentRoot;

		private global::UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas m_RootUIPersistentCanvas;

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private static global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool> m_windowStateChanged;

		private UIState editorUIState = new UIState
		{
			mode = UIMode.EditorMode
		};

		private bool m_EnableRuntimeUI = true;

		private UIState runtimeUIState = new UIState
		{
			mode = UIMode.RuntimeMode
		};

		public static DebugManager instance => s_Instance.Value;

		public global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.DebugUI.Panel> panels
		{
			get
			{
				global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.DebugUI.Panel> readOnlyPanels = m_ReadOnlyPanels;
				if (readOnlyPanels == null)
				{
					UpdateReadOnlyCollection();
					readOnlyPanels = m_ReadOnlyPanels;
				}
				return readOnlyPanels;
			}
		}

		public bool isAnyDebugUIActive
		{
			get
			{
				if (displayRuntimeUI)
				{
					return true;
				}
				return displayPersistentRuntimeUI;
			}
		}

		public bool displayEditorUI
		{
			get
			{
				return editorUIState.open;
			}
			set
			{
				editorUIState.open = value;
			}
		}

		public bool enableRuntimeUI
		{
			get
			{
				return m_EnableRuntimeUI;
			}
			set
			{
				if (m_EnableRuntimeUI != value)
				{
					m_EnableRuntimeUI = value;
					DebugUpdater.SetEnabled(value);
				}
			}
		}

		public bool displayRuntimeUI
		{
			get
			{
				if (m_Root != null)
				{
					return m_Root.activeInHierarchy;
				}
				return false;
			}
			set
			{
				if (value)
				{
					m_Root = global::UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.Transform>("DebugUICanvas")).gameObject;
					m_Root.name = "[Debug Canvas]";
					m_Root.transform.localPosition = global::UnityEngine.Vector3.zero;
					m_RootUICanvas = m_Root.GetComponent<global::UnityEngine.Rendering.UI.DebugUIHandlerCanvas>();
					m_Root.GetComponent<global::UnityEngine.UI.CanvasScaler>().uiScaleMode = global::UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
					m_Root.SetActive(value: true);
				}
				else
				{
					CoreUtils.Destroy(m_Root);
					m_Root = null;
					m_RootUICanvas = null;
				}
				this.onDisplayRuntimeUIChanged(value);
				DebugUpdater.HandleInternalEventSystemComponents(value);
				runtimeUIState.open = m_Root != null && m_Root.activeInHierarchy;
			}
		}

		public bool displayPersistentRuntimeUI
		{
			get
			{
				if (m_RootUIPersistentCanvas != null)
				{
					return m_PersistentRoot.activeInHierarchy;
				}
				return false;
			}
			set
			{
				if (!value)
				{
					CoreUtils.Destroy(m_PersistentRoot);
					m_PersistentRoot = null;
					m_RootUIPersistentCanvas = null;
				}
				else
				{
					EnsurePersistentCanvas();
				}
			}
		}

		private event global::System.Action resetData;

		public static event global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool> windowStateChanged
		{
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			add
			{
				global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool> action = DebugManager.m_windowStateChanged;
				while (true)
				{
					global::System.Delegate obj = global::System.Delegate.Combine(action, value);
					global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool> action2;
					if (obj is not null)
					{
						action2 = obj as global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool>;
						if (action2 == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						action2 = null;
					}
					global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool> action3 = global::System.Threading.Interlocked.CompareExchange(ref DebugManager.m_windowStateChanged, action2, action);
					if ((object)action == action3)
					{
						break;
					}
					action = action3;
				}
			}
			[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
			remove
			{
				global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool> action = DebugManager.m_windowStateChanged;
				while (true)
				{
					global::System.Delegate obj = global::System.Delegate.Remove(action, value);
					global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool> action2;
					if (obj is not null)
					{
						action2 = obj as global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool>;
						if (action2 == null)
						{
							throw new global::System.InvalidCastException();
						}
					}
					else
					{
						action2 = null;
					}
					global::System.Action<global::UnityEngine.Rendering.DebugManager.UIMode, bool> action3 = global::System.Threading.Interlocked.CompareExchange(ref DebugManager.m_windowStateChanged, action2, action);
					if ((object)action == action3)
					{
						break;
					}
					action = action3;
				}
			}
		}

		private void RegisterActions()
		{
			m_DebugActions = new DebugActionDesc[9];
			m_DebugActionStates = new DebugActionState[9];
			DebugActionDesc debugActionDesc = new DebugActionDesc();
			debugActionDesc.buttonAction = debugActionMap.FindAction("Enable Debug");
			debugActionDesc.repeatMode = DebugActionRepeatMode.Never;
			AddAction(DebugAction.EnableDebugMenu, debugActionDesc);
			DebugActionDesc debugActionDesc2 = new DebugActionDesc();
			debugActionDesc2.buttonAction = debugActionMap.FindAction("Debug Reset");
			debugActionDesc2.repeatMode = DebugActionRepeatMode.Never;
			AddAction(DebugAction.ResetAll, debugActionDesc2);
			DebugActionDesc debugActionDesc3 = new DebugActionDesc();
			debugActionDesc3.buttonAction = debugActionMap.FindAction("Debug Next");
			debugActionDesc3.repeatMode = DebugActionRepeatMode.Never;
			AddAction(DebugAction.NextDebugPanel, debugActionDesc3);
			DebugActionDesc debugActionDesc4 = new DebugActionDesc();
			debugActionDesc4.buttonAction = debugActionMap.FindAction("Debug Previous");
			debugActionDesc4.repeatMode = DebugActionRepeatMode.Never;
			AddAction(DebugAction.PreviousDebugPanel, debugActionDesc4);
			DebugActionDesc debugActionDesc5 = new DebugActionDesc();
			debugActionDesc5.buttonAction = debugActionMap.FindAction("Debug Validate");
			debugActionDesc5.repeatMode = DebugActionRepeatMode.Never;
			AddAction(DebugAction.Action, debugActionDesc5);
			DebugActionDesc debugActionDesc6 = new DebugActionDesc();
			debugActionDesc6.buttonAction = debugActionMap.FindAction("Debug Persistent");
			debugActionDesc6.repeatMode = DebugActionRepeatMode.Never;
			AddAction(DebugAction.MakePersistent, debugActionDesc6);
			DebugActionDesc debugActionDesc7 = new DebugActionDesc();
			debugActionDesc7.buttonAction = debugActionMap.FindAction("Debug Multiplier");
			debugActionDesc7.repeatMode = DebugActionRepeatMode.Delay;
			debugActionDesc5.repeatDelay = 0f;
			AddAction(DebugAction.Multiplier, debugActionDesc7);
			DebugActionDesc debugActionDesc8 = new DebugActionDesc();
			debugActionDesc8.buttonAction = debugActionMap.FindAction("Debug Vertical");
			debugActionDesc8.repeatMode = DebugActionRepeatMode.Delay;
			debugActionDesc8.repeatDelay = 0.16f;
			AddAction(DebugAction.MoveVertical, debugActionDesc8);
			DebugActionDesc debugActionDesc9 = new DebugActionDesc();
			debugActionDesc9.buttonAction = debugActionMap.FindAction("Debug Horizontal");
			debugActionDesc9.repeatMode = DebugActionRepeatMode.Delay;
			debugActionDesc9.repeatDelay = 0.16f;
			AddAction(DebugAction.MoveHorizontal, debugActionDesc9);
		}

		internal void EnableInputActions()
		{
			foreach (global::UnityEngine.InputSystem.InputAction item in debugActionMap)
			{
				item.Enable();
			}
		}

		private void AddAction(DebugAction action, DebugActionDesc desc)
		{
			DebugActionDesc[] debugActions = m_DebugActions;
			if (debugActions == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (desc != null)
			{
				if (((!debugActions.GetType().GetElementType().IsInstanceOfType(desc)) ? null : desc) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			debugActions[(int)action] = desc;
			DebugActionState[] debugActionStates = m_DebugActionStates;
			DebugActionState debugActionState = new DebugActionState();
			if (debugActionStates == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (debugActionState != null)
			{
				object obj = debugActionState;
				if (((!debugActionStates.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				debugActionStates[(int)action] = debugActionState;
			}
			else
			{
				debugActionStates[(int)action] = debugActionState;
			}
		}

		private void SampleAction(int actionIndex)
		{
			DebugActionDesc[] debugActions = m_DebugActions;
			if ((uint)actionIndex >= (uint)debugActions.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			DebugActionState debugActionState = m_DebugActionStates[actionIndex];
			if (debugActionState.runningAction)
			{
				return;
			}
			DebugActionDesc debugActionDesc = debugActions[actionIndex];
			global::UnityEngine.InputSystem.InputAction buttonAction = debugActionDesc.buttonAction;
			if (buttonAction != null)
			{
				float num = buttonAction.ReadValue<float>();
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				float num2 = global::System.Math.Abs(0f - num);
				float num3 = global::System.Math.Abs(num);
				float num4 = 0f;
				float num5 = num3;
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				float num13;
				if (((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 & num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num7)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : ((!(num5 > num4)) ? num4 : num5)))))) * 1E-06f > epsilon * 8f)
				{
					float num8 = global::System.Math.Abs(num);
					float num9 = 0f;
					float num10 = num8;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num12)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : ((!(num10 > num9)) ? num9 : num10)))))) * 1E-06f;
				}
				else
				{
					num13 = epsilon * 8f;
				}
				if (!(num2 < num13))
				{
					debugActionState.TriggerWithButton(debugActionDesc.buttonAction, num);
				}
			}
		}

		private void UpdateAction(int actionIndex)
		{
			DebugActionDesc[] debugActions = m_DebugActions;
			if ((uint)actionIndex >= (uint)debugActions.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			DebugActionState debugActionState = m_DebugActionStates[actionIndex];
			if (debugActionState.runningAction)
			{
				debugActionState.Update(debugActions[actionIndex]);
			}
		}

		internal void UpdateActions()
		{
			DebugActionDesc[] debugActions = m_DebugActions;
			for (int num = 0; num < debugActions.Length; num++)
			{
				UpdateAction(num);
				SampleAction(num);
				debugActions = m_DebugActions;
			}
		}

		internal float GetAction(DebugAction action)
		{
			return m_DebugActionStates[(int)action].actionState;
		}

		internal bool GetActionToggleDebugMenuWithTouch()
		{
			global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.EnhancedTouch.Touch>.Enumerator enumerator = default;
			if (global::UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.enabled)
			{
				global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.EnhancedTouch.Touch> activeTouches = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;
				if ((long)(uint)activeTouches.Count != 3L)
				{
					return false;
				}
				enumerator = activeTouches.GetEnumerator();
				UnityEngine.InputSystem.TouchPhase? touchPhase = null;
				bool flag = false;
				bool flag2;
				int num;
				while (true)
				{
					int tapCount;
					try
					{
						flag2 = enumerator.MoveNext();
						if (flag2)
						{
							UnityEngine.InputSystem.EnhancedTouch.Touch current = enumerator.Current;
							if (flag && current.phase != touchPhase.Value)
							{
								flag = touchPhase.HasValue;
								continue;
							}
							tapCount = current.tapCount;
							goto IL_0196;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							flag2 = false;
							num = 0;
							break;
						}
						throw;
					}
					num = 3;
					IL_01e0:
					enumerator.Dispose();
					break;
					IL_0196:
					if (tapCount != 2)
					{
						flag = touchPhase.HasValue;
						continue;
					}
					num = 7;
					goto IL_01e0;
				}
				return flag2 && num == 7;
			}
			return false;
		}

		internal bool GetActionReleaseScrollTarget()
		{
			global::UnityEngine.InputSystem.Mouse current = global::UnityEngine.InputSystem.Mouse.current;
			sbyte b;
			if (current != null)
			{
				global::UnityEngine.Vector2 vector = current.scroll.ReadValue();
				float x = global::UnityEngine.Vector2.zero.x;
				float y = global::UnityEngine.Vector2.zero.y;
				b = (sbyte)(byte)(((!((vector.x - x) * (vector.x - x) + (vector.y - y) * (vector.y - y) < 9.9999994E-11f)) ? 1 : 0) & 1);
			}
			else
			{
				b = 0;
			}
			return (byte)(sbyte)((byte)b | (byte)(((global::UnityEngine.InputSystem.Touchscreen.current != null) ? 1 : 0) & 1)) != 0;
		}

		private void RegisterInputs()
		{
			global::UnityEngine.InputSystem.InputActionSetupExtensions.CompositeSyntax compositeSyntax = debugActionMap.AddAction("Enable Debug", global::UnityEngine.InputSystem.InputActionType.Button).AddCompositeBinding("ButtonWithOneModifier").With("Modifier", "<Gamepad>/rightStickPress")
				.With("Button", "<Gamepad>/leftStickPress")
				.With("Modifier", "<Keyboard>/leftCtrl")
				.With("Button", "<Keyboard>/backspace");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.CompositeSyntax compositeSyntax2 = debugActionMap.AddAction("Debug Reset", global::UnityEngine.InputSystem.InputActionType.Button).AddCompositeBinding("ButtonWithOneModifier").With("Modifier", "<Gamepad>/rightStickPress")
				.With("Button", "<Gamepad>/b")
				.With("Modifier", "<Keyboard>/leftAlt")
				.With("Button", "<Keyboard>/backspace");
			global::UnityEngine.InputSystem.InputAction action = debugActionMap.AddAction("Debug Next", global::UnityEngine.InputSystem.InputActionType.Button);
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax = action.AddBinding("<Keyboard>/pageDown");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax2 = action.AddBinding("<Gamepad>/rightShoulder");
			global::UnityEngine.InputSystem.InputAction action2 = debugActionMap.AddAction("Debug Previous", global::UnityEngine.InputSystem.InputActionType.Button);
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax3 = action2.AddBinding("<Keyboard>/pageUp");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax4 = action2.AddBinding("<Gamepad>/leftShoulder");
			global::UnityEngine.InputSystem.InputAction action3 = debugActionMap.AddAction("Debug Validate", global::UnityEngine.InputSystem.InputActionType.Button);
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax5 = action3.AddBinding("<Keyboard>/enter");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax6 = action3.AddBinding("<Gamepad>/a");
			global::UnityEngine.InputSystem.InputAction action4 = debugActionMap.AddAction("Debug Persistent", global::UnityEngine.InputSystem.InputActionType.Button);
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax7 = action4.AddBinding("<Keyboard>/rightShift");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax8 = action4.AddBinding("<Gamepad>/x");
			global::UnityEngine.InputSystem.InputAction action5 = debugActionMap.AddAction("Debug Multiplier");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax9 = action5.AddBinding("<Keyboard>/leftShift");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax10 = action5.AddBinding("<Gamepad>/y");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.CompositeSyntax compositeSyntax3 = debugActionMap.AddAction("Debug Vertical").AddCompositeBinding("1DAxis").With("Positive", "<Gamepad>/dpad/up")
				.With("Negative", "<Gamepad>/dpad/down")
				.With("Positive", "<Keyboard>/upArrow")
				.With("Negative", "<Keyboard>/downArrow");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.CompositeSyntax compositeSyntax4 = debugActionMap.AddAction("Debug Horizontal").AddCompositeBinding("1DAxis").With("Positive", "<Gamepad>/dpad/right")
				.With("Negative", "<Gamepad>/dpad/left")
				.With("Positive", "<Keyboard>/rightArrow")
				.With("Negative", "<Keyboard>/leftArrow");
		}

		private void UpdateReadOnlyCollection()
		{
			m_Panels.Sort();
			m_ReadOnlyPanels = m_Panels.AsReadOnly();
		}

		private DebugManager()
		{
		}

		public void RefreshEditor()
		{
			refreshEditorRequested = true;
		}

		public void Reset()
		{
			this.resetData?.Invoke();
			ReDrawOnScreenDebug();
		}

		public void ReDrawOnScreenDebug()
		{
			if (displayRuntimeUI)
			{
				m_RootUICanvas?.RequestHierarchyReset();
			}
		}

		public void RegisterData(IDebugData data)
		{
			resetData += data.GetReset();
		}

		public void UnregisterData(IDebugData data)
		{
			resetData -= data.GetReset();
		}

		public int GetState()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Panel>.Enumerator enumerator = m_Panels.GetEnumerator();
			int num = 17;
			try
			{
				while (enumerator.MoveNext())
				{
					num = enumerator.Current.GetHashCode() + num * 23;
				}
				return num;
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		internal void RegisterRootCanvas(global::UnityEngine.Rendering.UI.DebugUIHandlerCanvas root)
		{
			m_Root = root.gameObject;
			m_RootUICanvas = root;
		}

		internal void ChangeSelection(global::UnityEngine.Rendering.UI.DebugUIHandlerWidget widget, bool fromNext)
		{
			m_RootUICanvas.ChangeSelection(widget, fromNext);
		}

		internal void SetScrollTarget(global::UnityEngine.Rendering.UI.DebugUIHandlerWidget widget)
		{
			if (m_RootUICanvas != null)
			{
				m_RootUICanvas.SetScrollTarget(widget);
			}
		}

		private void EnsurePersistentCanvas()
		{
			if (m_RootUIPersistentCanvas == null)
			{
				global::UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas debugUIHandlerPersistentCanvas = global::UnityEngine.Object.FindObjectOfType<global::UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas>();
				if (debugUIHandlerPersistentCanvas == null)
				{
					m_PersistentRoot = global::UnityEngine.Object.Instantiate(global::UnityEngine.Resources.Load<global::UnityEngine.Transform>("DebugUIPersistentCanvas")).gameObject;
					m_PersistentRoot.name = "[Debug Canvas - Persistent]";
					m_PersistentRoot.transform.localPosition = global::UnityEngine.Vector3.zero;
				}
				else
				{
					m_PersistentRoot = debugUIHandlerPersistentCanvas.gameObject;
				}
				m_RootUIPersistentCanvas = m_PersistentRoot.GetComponent<global::UnityEngine.Rendering.UI.DebugUIHandlerPersistentCanvas>();
			}
		}

		internal void TogglePersistent(DebugUI.Widget widget, int? forceTupleIndex = null)
		{
			if (widget == null)
			{
				return;
			}
			EnsurePersistentCanvas();
			if (widget is DebugUI.Value)
			{
				m_RootUIPersistentCanvas.Toggle(widget as DebugUI.Value);
				return;
			}
			if (widget is DebugUI.ValueTuple)
			{
				m_RootUIPersistentCanvas.Toggle(widget as DebugUI.ValueTuple, forceTupleIndex);
				return;
			}
			if (widget is DebugUI.Container)
			{
				DebugUI.Container container = widget as DebugUI.Container;
				int value = container.children.Max((DebugUI.Widget w) => (w != null) ? ((!(w is DebugUI.ValueTuple)) ? (-1) : (w as DebugUI.ValueTuple).pinnedElementIndex) : (-1));
				{
					foreach (DebugUI.Widget child in container.children)
					{
						if (child == null)
						{
							continue;
						}
						bool flag = child is DebugUI.Value;
						if (!flag || !flag)
						{
							bool flag2 = child is DebugUI.ValueTuple;
							if (!flag2 || !flag2)
							{
								continue;
							}
						}
						int? num = null;
						TogglePersistent(child, value);
					}
					return;
				}
			}
			global::UnityEngine.Debug.Log("Only readonly items can be made persistent.");
		}

		private void OnPanelDirty(DebugUI.Panel panel)
		{
			this.onSetDirty();
		}

		public int PanelIndex([global::System.Diagnostics.CodeAnalysis.DisallowNullAttribute] string displayName)
		{
			string text = ((displayName == null) ? string.Empty : displayName);
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Panel> list = m_Panels;
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					if (text.Equals(list[num].displayName, global::System.StringComparison.InvariantCultureIgnoreCase))
					{
						break;
					}
					list = m_Panels;
					num++;
					continue;
				}
				num = -1;
				break;
			}
			return num;
		}

		public string PanelDiplayName([global::System.Diagnostics.CodeAnalysis.DisallowNullAttribute] int panelIndex)
		{
			if ((uint)panelIndex >> 31 << 31 == 0)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Panel> list = m_Panels;
				if (list.Count + -1 < panelIndex)
				{
					return string.Empty;
				}
				return list[panelIndex].displayName;
			}
			return string.Empty;
		}

		public void RequestEditorWindowPanelIndex(int index)
		{
			int? num = null;
			m_RequestedPanelIndex = index;
		}

		internal int? GetRequestedEditorWindowPanelIndex()
		{
			int? requestedPanelIndex = m_RequestedPanelIndex;
			m_RequestedPanelIndex = null;
			return requestedPanelIndex;
		}

		public DebugUI.Panel GetPanel(string displayName, bool createIfNull = false, int groupIndex = 0, bool overrideIfExist = false)
		{
			int num = PanelIndex(displayName);
			DebugUI.Panel panel;
			if ((uint)num >> 31 << 31 == 0)
			{
				panel = m_Panels[num];
				if (panel != null)
				{
					if (!overrideIfExist)
					{
						return panel;
					}
					panel.onSetDirty -= OnPanelDirty;
					RemovePanel(panel);
				}
			}
			if (createIfNull)
			{
				panel = new DebugUI.Panel();
				panel.displayName = displayName;
				panel.groupIndex = groupIndex;
				panel.onSetDirty += OnPanelDirty;
				m_Panels.Add(panel);
				UpdateReadOnlyCollection();
			}
			else
			{
				panel = null;
			}
			return panel;
		}

		public int FindPanelIndex(string displayName)
		{
			return m_Panels.FindIndex((DebugUI.Panel p) => p.displayName == displayName);
		}

		public void RemovePanel(string displayName)
		{
			DebugUI.Panel panel;
			using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Panel>.Enumerator enumerator = m_Panels.GetEnumerator())
			{
				while (true)
				{
					if (!enumerator.MoveNext())
					{
						panel = null;
						break;
					}
					DebugUI.Panel current = enumerator.Current;
					if (!(current.displayName == displayName))
					{
						continue;
					}
					current.onSetDirty -= OnPanelDirty;
					panel = current;
					break;
				}
			}
			RemovePanel(panel);
		}

		public void RemovePanel(DebugUI.Panel panel)
		{
			if (panel != null)
			{
				bool flag = m_Panels.Remove(panel);
				UpdateReadOnlyCollection();
			}
		}

		public DebugUI.Widget[] GetItems(DebugUI.Flags flags)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget> value;
			using (ListPool<DebugUI.Widget>.Get(out value))
			{
				foreach (DebugUI.Panel panel in m_Panels)
				{
					DebugUI.Widget[] itemsFromContainer = GetItemsFromContainer(flags, panel);
					value.AddRange(itemsFromContainer);
				}
				return value.ToArray();
			}
		}

		internal DebugUI.Widget[] GetItemsFromContainer(DebugUI.Flags flags, DebugUI.IContainer container)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget> value;
			using (ListPool<DebugUI.Widget>.Get(out value))
			{
				foreach (DebugUI.Widget child in container.children)
				{
					if ((flags & ~child.flags) == 0)
					{
						value.Add(child);
					}
					else if (child is DebugUI.IContainer container2)
					{
						DebugUI.Widget[] itemsFromContainer = GetItemsFromContainer(flags, container2);
						value.AddRange(itemsFromContainer);
					}
				}
				return value.ToArray();
			}
		}

		public DebugUI.Widget GetItem(string queryPath)
		{
			DebugUI.Widget widget;
			using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Panel>.Enumerator enumerator = m_Panels.GetEnumerator())
			{
				do
				{
					if (!enumerator.MoveNext())
					{
						widget = null;
						break;
					}
					widget = GetItem(queryPath, enumerator.Current);
				}
				while (widget == null);
			}
			return widget;
		}

		private DebugUI.Widget GetItem(string queryPath, DebugUI.IContainer container)
		{
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Rendering.DebugUI.Widget> enumerator = container.children.GetEnumerator();
			DebugUI.Widget widget;
			global::System.Exception ex2;
			try
			{
				while (enumerator.MoveNext())
				{
					widget = enumerator.Current;
					if (!(widget.queryPath == queryPath))
					{
						if (!(widget is DebugUI.IContainer container2))
						{
							continue;
						}
						widget = GetItem(queryPath, container2);
						if (widget == null)
						{
							continue;
						}
					}
					goto IL_00e4;
				}
			}
			catch (global::System.Exception ex)
			{
				ex2 = ex;
				goto IL_011a;
			}
			ex2 = null;
			IL_011a:
			if (enumerator != null)
			{
				widget = null;
				goto IL_013c;
			}
			widget = null;
			goto IL_014b;
			IL_00e4:
			if (enumerator != null)
			{
				ex2 = null;
				goto IL_013c;
			}
			ex2 = null;
			IL_014b:
			if (ex2 == null)
			{
				return widget;
			}
			throw ex2;
			IL_013c:
			enumerator.Dispose();
			goto IL_014b;
		}

		[global::System.ObsoleteAttribute("Use DebugManager.instance.displayEditorUI.open property instead. #from(23.1)")]
		public void ToggleEditorUI(bool open)
		{
			editorUIState.open = open;
		}
	}
}
