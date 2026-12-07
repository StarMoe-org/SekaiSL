using System;
using UnityEngine.InputSystem;

namespace UnityEngine.Rendering
{
	internal class DebugActionState
	{
		private enum DebugActionKeyType
		{
			Button,
			Axis,
			Key
		}

		private DebugActionKeyType m_Type;

		private global::UnityEngine.InputSystem.InputAction inputAction;

		private bool[] m_TriggerPressedUp;

		private float m_Timer;

		internal bool runningAction { get; private set; }

		internal float actionState { get; private set; }

		private void Trigger(int triggerCount, float state)
		{
			actionState = state;
			runningAction = true;
			m_Timer = 0f;
			m_TriggerPressedUp = new bool[triggerCount];
			bool[] triggerPressedUp = m_TriggerPressedUp;
			int num = triggerPressedUp.Length;
			if ((long)((ulong)(uint)num << 32) < 1L)
			{
				return;
			}
			long num2 = 0L;
			int num3 = -32;
			while (true)
			{
				if ((uint)num2 >= (uint)num)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				triggerPressedUp[(nint)(num3 + 32L)] = false;
				if (num2 + 1L >= num)
				{
					break;
				}
				num2++;
				num3++;
			}
		}

		public void TriggerWithButton(global::UnityEngine.InputSystem.InputAction action, float state)
		{
			inputAction = action;
			Trigger(action.bindings.Count, state);
		}

		private void Reset()
		{
			m_TriggerPressedUp = null;
			runningAction = false;
			m_Timer = 0f;
		}

		public void Update(DebugActionDesc desc)
		{
			bool[] triggerPressedUp = m_TriggerPressedUp;
			actionState = 0f;
			if (triggerPressedUp == null)
			{
				return;
			}
			float timer = m_Timer;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			bool[] triggerPressedUp2 = m_TriggerPressedUp;
			m_Timer = timer + deltaTime;
			long num = 0L;
			int num2 = -32;
			int num3;
			while (true)
			{
				num3 = triggerPressedUp2.Length;
				if (num >= num3)
				{
					break;
				}
				global::UnityEngine.InputSystem.InputAction inputAction = this.inputAction;
				if (inputAction != null)
				{
					if ((uint)num >= (uint)num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool flag = triggerPressedUp2[(nint)(num2 + 32L)];
					float num4 = inputAction.ReadValue<float>();
					float epsilon = global::UnityEngine.Mathf.Epsilon;
					bool[] array = triggerPressedUp2;
					nint num5 = (nint)(num2 + 32L);
					bool b = flag;
					float num6 = global::System.Math.Abs(0f - num4);
					float num7 = global::System.Math.Abs(num4);
					float num8 = 0f;
					float num9 = num7;
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					float num17;
					if (((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f > epsilon * 8f)
					{
						float num12 = global::System.Math.Abs(num4);
						float num13 = 0f;
						float num14 = num12;
						uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
						uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
						num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num16)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : ((!(num14 > num13)) ? num13 : num14)))))) * 1E-06f;
					}
					else
					{
						num17 = epsilon * 8f;
					}
					array[num5] = b | (num6 < num17);
					triggerPressedUp2 = m_TriggerPressedUp;
				}
				num++;
				num2++;
			}
			if (num3 >= 1)
			{
				int num18 = -32;
				long num19 = (uint)num3;
				bool flag2 = true;
				bool flag3;
				while (true)
				{
					flag3 = triggerPressedUp2[(nint)(num18 + 32L)];
					if (num19 == 1L)
					{
						break;
					}
					int num20 = num18 + 1;
					long num21 = num19 + -1L;
					flag2 = flag2 && flag3;
					num19 = num21;
					num18 = num20;
				}
				if (flag2 && flag3)
				{
					runningAction = false;
					m_Timer = 0f;
					m_TriggerPressedUp = null;
				}
				else if (m_Timer > desc.repeatDelay && desc.repeatMode == DebugActionRepeatMode.Delay)
				{
					runningAction = false;
					m_Timer = 0f;
					m_TriggerPressedUp = null;
				}
			}
			else
			{
				runningAction = false;
				m_Timer = 0f;
				m_TriggerPressedUp = null;
			}
		}
	}
}
