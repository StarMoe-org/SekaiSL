using UnityEngine.InputSystem;

namespace UnityEngine.Rendering
{
	public static class ShaderDebugPrintInputProducer
	{
		public static ShaderDebugPrintInput Get()
		{
			global::UnityEngine.Vector3 mousePosition = global::UnityEngine.Input.mousePosition;
			bool mouseButton = global::UnityEngine.Input.GetMouseButton(0);
			bool mouseButton2 = global::UnityEngine.Input.GetMouseButton(1);
			bool mouseButton3 = global::UnityEngine.Input.GetMouseButton(2);
			global::UnityEngine.InputSystem.Mouse current = global::UnityEngine.InputSystem.Mouse.current;
			global::UnityEngine.Vector2 pos = current.position.ReadValue();
			bool isPressed = current.leftButton.isPressed;
			bool isPressed2 = current.rightButton.isPressed;
			bool isPressed3 = current.middleButton.isPressed;
			return new ShaderDebugPrintInput
			{
				pos = pos,
				leftDown = isPressed,
				rightDown = isPressed2,
				middleDown = isPressed3
			};
		}
	}
}
