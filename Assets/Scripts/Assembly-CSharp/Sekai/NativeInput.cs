using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.InputSystem.Utilities;

namespace Sekai
{
	public static class NativeInput
	{
		private static readonly UnityEngine.Touch[] NoTouches;

		private static readonly UnityEngine.Touch[] PcTouches;

		public static global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.EnhancedTouch.Touch> ActiveTouches => UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches;

		public static global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.EnhancedTouch.Finger> Fingers => UnityEngine.InputSystem.EnhancedTouch.Touch.fingers;

		// SekaiCP: fingers of the remote control (SLRemoteInput) while a gesture runs, null otherwise.
		public static UnityEngine.Touch[] Injected;

		// SekaiCP: on PC there are no touches; the left mouse button acts as one finger.
		public static UnityEngine.Touch[] Touches
		{
			get
			{
				if (Injected != null)
				{
					return Injected;
				}
				if (global::UnityEngine.Input.touchCount > 0 || !global::UnityEngine.Input.mousePresent)
				{
					return global::UnityEngine.Input.touches;
				}
				return MouseTouches();
			}
		}

		private static int pcFrame = -1;

		private static bool pcActive;

		private static global::UnityEngine.Vector2 pcLast;

		private static UnityEngine.Touch[] MouseTouches()
		{
			int frame = global::UnityEngine.Time.frameCount;
			if (frame == pcFrame)
			{
				return pcActive ? PcTouches : NoTouches;
			}
			pcFrame = frame;
			bool down = global::UnityEngine.Input.GetMouseButtonDown(0);
			bool held = global::UnityEngine.Input.GetMouseButton(0);
			bool up = global::UnityEngine.Input.GetMouseButtonUp(0);
			global::UnityEngine.Vector2 pos = global::UnityEngine.Input.mousePosition;
			if (!down && !held && !up)
			{
				pcActive = false;
				return NoTouches;
			}
			global::UnityEngine.TouchPhase phase = down ? global::UnityEngine.TouchPhase.Began
				: (up ? global::UnityEngine.TouchPhase.Ended
				: (pos != pcLast ? global::UnityEngine.TouchPhase.Moved : global::UnityEngine.TouchPhase.Stationary));
			PcTouches[0].fingerId = 0;
			PcTouches[0].position = pos;
			PcTouches[0].rawPosition = pos;
			PcTouches[0].deltaPosition = down ? global::UnityEngine.Vector2.zero : pos - pcLast;
			PcTouches[0].deltaTime = global::UnityEngine.Time.unscaledDeltaTime;
			PcTouches[0].tapCount = 1;
			PcTouches[0].phase = phase;
			PcTouches[0].type = global::UnityEngine.TouchType.Direct;
			pcLast = pos;
			pcActive = true;
			return PcTouches;
		}

		static NativeInput()
		{
			NoTouches = new UnityEngine.Touch[0];
			PcTouches = new UnityEngine.Touch[1];
			PcTouches[0].fingerId = 0;
		}

		public static void Enable()
		{
			global::UnityEngine.InputSystem.Utilities.ReadOnlyArray<global::UnityEngine.InputSystem.InputDevice>.Enumerator enumerator = default;
			global::UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Enable();
			global::UnityEngine.Input.ResetInputAxes();
			foreach (global::UnityEngine.InputSystem.InputDevice device in global::UnityEngine.InputSystem.InputSystem.devices)
			{
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::UnityEngine.InputSystem.InputSystem).TypeHandle);
				global::UnityEngine.InputSystem.InputSystem.ResetDevice(device);
			}
		}

		public static void Disable()
		{
			global::UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport.Disable();
		}
	}
}
