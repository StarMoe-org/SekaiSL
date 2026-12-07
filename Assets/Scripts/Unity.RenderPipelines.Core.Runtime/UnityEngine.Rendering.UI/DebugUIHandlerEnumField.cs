using System;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerEnumField : DebugUIHandlerField<global::UnityEngine.Rendering.DebugUI.EnumField>
	{
		public override void OnIncrement(bool fast)
		{
			global::UnityEngine.Rendering.DebugUI.EnumField field = m_Field;
			int[] enumValues = field.enumValues;
			if (enumValues.Length == 0)
			{
				return;
			}
			int currentIndex = field.currentIndex;
			int num7;
			long num8;
			if (currentIndex != enumValues.Length + -1)
			{
				if (fast)
				{
					global::UnityEngine.Rendering.DebugUI.EnumField field2 = m_Field;
					int[] quickSeparators = field2.quickSeparators;
					if (quickSeparators == null)
					{
						field2.InitQuickSeparators();
						quickSeparators = m_Field.quickSeparators;
					}
					int num = quickSeparators.Length;
					int num2 = num & ~((int)((uint)num >> 31 << 31) >> 31);
					int num3;
					long num4;
					if (num < 1)
					{
						num3 = num2;
						num4 = (uint)num2;
					}
					else
					{
						num3 = 0;
						long num5 = 0L;
						while (true)
						{
							if (num == num3)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							if (currentIndex + 1 > quickSeparators[(nint)num5])
							{
								int num6 = num & ~((int)((uint)num >> 31 << 31) >> 31);
								if (num6 != num3 + 1)
								{
									num5 = (uint)(num3 + 1);
									num3++;
									continue;
								}
								num3 = num6;
								num4 = (uint)num6;
								break;
							}
							num4 = (uint)num3;
							break;
						}
					}
					if (num3 == num)
					{
						num7 = 0;
						num8 = 0L;
					}
					else
					{
						num7 = quickSeparators[(nint)num4];
						num8 = (uint)num7;
					}
				}
				else
				{
					num7 = currentIndex + 1;
					num8 = (uint)(currentIndex + 1);
				}
			}
			else
			{
				num7 = 0;
				num8 = 0L;
			}
			if ((uint)num7 >= (uint)enumValues.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			m_Field.SetValue(enumValues[(nint)num8]);
			m_Field.currentIndex = num7;
			UpdateValueLabel();
		}

		public override void OnDecrement(bool fast)
		{
			global::UnityEngine.Rendering.DebugUI.EnumField field = m_Field;
			int[] enumValues = field.enumValues;
			if (enumValues.Length == 0)
			{
				return;
			}
			int currentIndex = field.currentIndex;
			int num4;
			long num5;
			if (currentIndex != 0)
			{
				if (fast)
				{
					global::UnityEngine.Rendering.DebugUI.EnumField field2 = m_Field;
					int[] quickSeparators = field2.quickSeparators;
					if (quickSeparators == null)
					{
						field2.InitQuickSeparators();
						quickSeparators = m_Field.quickSeparators;
					}
					int num = quickSeparators.Length;
					int num2 = num;
					long num3;
					while (true)
					{
						if (num2 + -1 >= 1)
						{
							if (currentIndex <= quickSeparators[num2 + -1])
							{
								num2 += -1;
								continue;
							}
							num3 = (uint)(num2 + -1);
							break;
						}
						num3 = (uint)((num + -1) & ((int)((uint)(num + -1) >> 31 << 31) >> 31));
						break;
					}
					num4 = quickSeparators[(nint)num3];
					num5 = (uint)num4;
				}
				else
				{
					num4 = currentIndex + -1;
					num5 = (uint)(currentIndex + -1);
				}
			}
			else if (fast)
			{
				global::UnityEngine.Rendering.DebugUI.EnumField field3 = m_Field;
				int[] quickSeparators2 = field3.quickSeparators;
				if (quickSeparators2 == null)
				{
					field3.InitQuickSeparators();
					quickSeparators2 = m_Field.quickSeparators;
				}
				int num6 = quickSeparators2.Length;
				if (num6 == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				num4 = quickSeparators2[num6 + -1];
				num5 = (uint)num4;
			}
			else
			{
				int num7 = enumValues.Length;
				num4 = num7 + -1;
				num5 = (uint)(num7 + -1);
			}
			if ((uint)num4 >= (uint)enumValues.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			m_Field.SetValue(enumValues[(nint)num5]);
			m_Field.currentIndex = num4;
			UpdateValueLabel();
		}

		public override void UpdateValueLabel()
		{
			int currentIndex = m_Field.currentIndex;
			SetLabelText(m_Field.enumNames[currentIndex & ~((int)((uint)currentIndex >> 31 << 31) >> 31)].text);
		}
	}
}
