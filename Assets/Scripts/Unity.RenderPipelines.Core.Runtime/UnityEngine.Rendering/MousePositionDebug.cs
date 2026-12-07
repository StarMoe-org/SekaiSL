using UnityEngine.InputSystem;

namespace UnityEngine.Rendering
{
	public class MousePositionDebug
	{
		private static MousePositionDebug s_Instance;

		public static MousePositionDebug instance
		{
			get
			{
				MousePositionDebug mousePositionDebug = s_Instance;
				if (mousePositionDebug == null)
				{
					s_Instance = new MousePositionDebug();
					mousePositionDebug = s_Instance;
				}
				return mousePositionDebug;
			}
		}

		public void Build()
		{
		}

		public void Cleanup()
		{
		}

		public global::UnityEngine.Vector2 GetMousePosition(float ScreenHeight, bool sceneView)
		{
			return GetInputMousePosition();
		}

		private global::UnityEngine.Vector2 GetInputMousePosition()
		{
			global::UnityEngine.InputSystem.Pointer current = global::UnityEngine.InputSystem.Pointer.current;
			float y;
			float x2;
			if (current != null)
			{
				global::UnityEngine.Vector2 vector = current.position.ReadValue();
				float x = vector.x;
				y = vector.y;
				x2 = x;
			}
			else
			{
				x2 = -1f;
				y = -1f;
			}
			return new global::UnityEngine.Vector2
			{
				x = x2,
				y = y
			};
		}

		public global::UnityEngine.Vector2 GetMouseClickPosition(float ScreenHeight)
		{
			return global::UnityEngine.Vector2.zero;
		}
	}
}
