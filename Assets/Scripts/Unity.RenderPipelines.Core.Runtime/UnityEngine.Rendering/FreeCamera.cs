using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace UnityEngine.Rendering
{
	public class FreeCamera : global::UnityEngine.MonoBehaviour
	{
		private const float k_MouseSensitivityMultiplier = 0.01f;

		public float m_LookSpeedController = 120f;

		public float m_LookSpeedMouse = 4f;

		public float m_MoveSpeed = 10f;

		public float m_MoveSpeedIncrement = 2.5f;

		public float m_Turbo = 10f;

		private global::UnityEngine.InputSystem.InputAction lookAction;

		private global::UnityEngine.InputSystem.InputAction moveAction;

		private global::UnityEngine.InputSystem.InputAction speedAction;

		private global::UnityEngine.InputSystem.InputAction yMoveAction;

		private float inputRotateAxisX;

		private float inputRotateAxisY;

		private float inputChangeSpeed;

		private float inputVertical;

		private float inputHorizontal;

		private float inputYAxis;

		private bool leftShiftBoost;

		private bool leftShift;

		private bool fire1;

		private void OnEnable()
		{
			RegisterInputs();
		}

		private void RegisterInputs()
		{
			global::UnityEngine.InputSystem.InputActionMap map = new global::UnityEngine.InputSystem.InputActionMap("Free Camera");
			lookAction = map.AddAction("look", global::UnityEngine.InputSystem.InputActionType.Value, "<Mouse>/delta");
			moveAction = map.AddAction("move", global::UnityEngine.InputSystem.InputActionType.Value, "<Gamepad>/leftStick");
			speedAction = map.AddAction("speed", global::UnityEngine.InputSystem.InputActionType.Value, "<Gamepad>/dpad");
			yMoveAction = map.AddAction("yMove");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.BindingSyntax bindingSyntax = lookAction.AddBinding("<Gamepad>/rightStick").WithProcessor("scaleVector2(x=15, y=15)");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.CompositeSyntax compositeSyntax = moveAction.AddCompositeBinding("Dpad").With("Up", "<Keyboard>/w").With("Up", "<Keyboard>/upArrow")
				.With("Down", "<Keyboard>/s")
				.With("Down", "<Keyboard>/downArrow")
				.With("Left", "<Keyboard>/a")
				.With("Left", "<Keyboard>/leftArrow")
				.With("Right", "<Keyboard>/d")
				.With("Right", "<Keyboard>/rightArrow");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.CompositeSyntax compositeSyntax2 = speedAction.AddCompositeBinding("Dpad").With("Up", "<Keyboard>/home").With("Down", "<Keyboard>/end");
			global::UnityEngine.InputSystem.InputActionSetupExtensions.CompositeSyntax compositeSyntax3 = yMoveAction.AddCompositeBinding("Dpad").With("Up", "<Keyboard>/pageUp").With("Down", "<Keyboard>/pageDown")
				.With("Up", "<Keyboard>/e")
				.With("Down", "<Keyboard>/q")
				.With("Up", "<Gamepad>/rightshoulder")
				.With("Down", "<Gamepad>/leftshoulder");
			moveAction.Enable();
			lookAction.Enable();
			speedAction.Enable();
			yMoveAction.Enable();
		}

		private void UpdateInputs()
		{
			global::UnityEngine.InputSystem.InputAction inputAction = lookAction;
			inputRotateAxisX = 0f;
			inputRotateAxisY = 0f;
			leftShiftBoost = false;
			fire1 = false;
			global::UnityEngine.Vector2 vector = inputAction.ReadValue<global::UnityEngine.Vector2>();
			float lookSpeedMouse = m_LookSpeedMouse;
			inputRotateAxisX = vector.x * lookSpeedMouse * 0.01f;
			inputRotateAxisY = vector.y * lookSpeedMouse * 0.01f;
			global::UnityEngine.InputSystem.Keyboard current = global::UnityEngine.InputSystem.Keyboard.current;
			bool flag;
			if (current != null)
			{
				global::UnityEngine.InputSystem.Controls.KeyControl leftShiftKey = current.leftShiftKey;
				if (leftShiftKey == null)
				{
					flag = false;
				}
				else
				{
					bool isPressed = leftShiftKey.isPressed;
					bool? flag2 = null;
					flag2 = isPressed;
					flag = (uint)((flag2.HasValue ? 1 : 0) | (int)(((flag2 == true) ? 1u : 0u) << 8)) > 255u;
				}
			}
			else
			{
				flag = false;
			}
			leftShift = flag;
			global::UnityEngine.InputSystem.Mouse current2 = global::UnityEngine.InputSystem.Mouse.current;
			sbyte b;
			if (current2 != null)
			{
				global::UnityEngine.InputSystem.Controls.ButtonControl leftButton = current2.leftButton;
				if (leftButton != null)
				{
					bool isPressed2 = leftButton.isPressed;
					bool? flag3 = null;
					flag3 = isPressed2;
					if (flag3.HasValue && (uint)((flag3.HasValue ? 1 : 0) | (int)(((flag3 == true) ? 1u : 0u) << 8)) > 255u)
					{
						b = 1;
						goto IL_0354;
					}
				}
			}
			global::UnityEngine.InputSystem.Gamepad current3 = global::UnityEngine.InputSystem.Gamepad.current;
			if (current3 != null)
			{
				global::UnityEngine.InputSystem.Controls.ButtonControl xButton = current3.xButton;
				sbyte b3;
				sbyte b4;
				if (xButton != null)
				{
					bool isPressed3 = xButton.isPressed;
					bool? flag4 = null;
					flag4 = isPressed3;
					byte b2 = (byte)((flag4.HasValue ? 1u : 0u) & 1u);
					b3 = (sbyte)(byte)((((uint)((flag4.HasValue ? 1 : 0) | (int)(((flag4 == true) ? 1u : 0u) << 8)) > 255u) ? 1 : 0) & 1);
					b4 = (sbyte)b2;
				}
				else
				{
					b4 = 0;
					b3 = 0;
				}
				b = (sbyte)((byte)b4 & (byte)b3);
			}
			else
			{
				b = 0;
			}
			IL_0354:
			global::UnityEngine.InputSystem.InputAction inputAction2 = speedAction;
			fire1 = (byte)b != 0;
			global::UnityEngine.Vector2 vector2 = inputAction2.ReadValue<global::UnityEngine.Vector2>();
			global::UnityEngine.InputSystem.InputAction inputAction3 = moveAction;
			inputChangeSpeed = vector2.y;
			global::UnityEngine.Vector2 vector3 = inputAction3.ReadValue<global::UnityEngine.Vector2>();
			global::UnityEngine.InputSystem.InputAction inputAction4 = yMoveAction;
			inputVertical = vector3.y;
			inputHorizontal = vector3.x;
			inputYAxis = inputAction4.ReadValue<global::UnityEngine.Vector2>().y;
		}

		private void Update()
		{
			if (DebugManager.instance.displayRuntimeUI)
			{
				return;
			}
			UpdateInputs();
			float num = inputChangeSpeed;
			if (num != 0f)
			{
				float moveSpeed = m_MoveSpeed;
				float moveSpeedIncrement = m_MoveSpeedIncrement;
				m_MoveSpeed = moveSpeed + num * moveSpeedIncrement;
				if (moveSpeed + num * moveSpeedIncrement < moveSpeedIncrement)
				{
					m_MoveSpeed = moveSpeedIncrement;
				}
			}
			if (inputRotateAxisX == 0f && inputRotateAxisY == 0f && inputVertical == 0f && inputHorizontal == 0f && inputYAxis == 0f)
			{
				return;
			}
			global::UnityEngine.Vector3 localEulerAngles = base.transform.localEulerAngles;
			global::UnityEngine.Vector3 localEulerAngles2 = base.transform.localEulerAngles;
			float num2 = inputRotateAxisY;
			float num3;
			if (!(localEulerAngles.x <= 90f))
			{
				num3 = localEulerAngles.x - num2;
			}
			else if (!(localEulerAngles.x - num2 >= 0f))
			{
				num3 = localEulerAngles.x - num2;
			}
			else
			{
				if (localEulerAngles.x - num2 < 0f)
				{
					num3 = ((((localEulerAngles.x - num2 >= 0f) ? localEulerAngles.x : 0f) >= 270f) ? 270f : 0f);
					goto IL_0595;
				}
				float num4 = localEulerAngles.x - num2;
				float num5 = 90f;
				float num6 = num4;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				num3 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
			}
			if (localEulerAngles.x >= 270f)
			{
				if (num3 < 270f)
				{
					num3 = 270f;
				}
				else
				{
					float num9 = num3;
					float num10 = 360f;
					float num11 = num9;
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num11);
					uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					num3 = ((num11 == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | num13)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : ((!(num11 < num10)) ? num10 : num11))))));
				}
			}
			IL_0595:
			float num14 = inputRotateAxisX;
			global::UnityEngine.Transform transform = base.transform;
			global::UnityEngine.Vector3 localEulerAngles3 = base.transform.localEulerAngles;
			transform.localRotation = global::UnityEngine.Quaternion.Euler(num3, localEulerAngles2.y + num14, localEulerAngles3.z);
			float deltaTime = global::UnityEngine.Time.deltaTime;
			float moveSpeed2 = m_MoveSpeed;
			float num15 = (fire1 ? (deltaTime * moveSpeed2 * m_Turbo) : (leftShiftBoost ? ((!leftShift) ? (deltaTime * moveSpeed2) : (deltaTime * moveSpeed2 * m_Turbo)) : (deltaTime * moveSpeed2)));
			global::UnityEngine.Transform transform2 = base.transform;
			global::UnityEngine.Vector3 position = transform2.position;
			global::UnityEngine.Vector3 forward = base.transform.forward;
			float num16 = inputVertical;
			transform2.position = new global::UnityEngine.Vector3
			{
				x = position.x + num16 * (num15 * forward.x),
				y = position.y + num16 * (num15 * forward.y),
				z = position.z + num16 * (num15 * forward.z)
			};
			global::UnityEngine.Transform transform3 = base.transform;
			global::UnityEngine.Vector3 position2 = transform3.position;
			global::UnityEngine.Vector3 right = base.transform.right;
			float num17 = inputHorizontal;
			transform3.position = new global::UnityEngine.Vector3
			{
				x = position2.x + num17 * (num15 * right.x),
				y = position2.y + num17 * (num15 * right.y),
				z = position2.z + num17 * (num15 * right.z)
			};
			global::UnityEngine.Transform transform4 = base.transform;
			global::UnityEngine.Vector3 position3 = transform4.position;
			float num18 = inputYAxis;
			float x = global::UnityEngine.Vector3.up.x;
			float y = global::UnityEngine.Vector3.up.y;
			float z = global::UnityEngine.Vector3.up.z;
			transform4.position = new global::UnityEngine.Vector3
			{
				x = position3.x + num15 * x * num18,
				y = position3.y + num15 * y * num18,
				z = position3.z + num15 * z * num18
			};
		}
	}
}
