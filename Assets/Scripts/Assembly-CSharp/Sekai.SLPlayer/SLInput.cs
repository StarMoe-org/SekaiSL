using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

namespace Sekai.SLPlayer
{
	/// <summary>
	/// The live reads only touches (LiveLogic.OnInput: EnhancedTouch's active touches). On a computer the Input System's
	/// TouchSimulation turns the mouse into one finger: click a note, hold, drag to flick. It is on for every non-mobile
	/// platform: Windows reports touch support for many laptops without a touch screen (Touchscreen.current is not null
	/// there), and a real touch screen keeps working, since the live reads every touch screen.
	/// TouchSimulation disables the Input System mouse device; the menus read the legacy Input (StandaloneInputModule,
	/// NativeInput.Touches, IMGUI), so they are not affected.
	/// </summary>
	public static class SLInput
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Init()
		{
			if (Application.isMobilePlatform)
			{
				return;
			}
			TouchSimulation.Enable();
			Debug.Log($"[SekaiSL] the mouse is a finger in the live (TouchSimulation); touch screens: {Touchscreen.current != null}");
		}
	}
}
