using System;
using UnityEngine;

namespace SRF.UI
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform))]
	[global::UnityEngine.AddComponentMenu("SRF/UI/Responsive (Enable)")]
	public class ResponsiveEnable : ResponsiveBase
	{
		public enum Modes
		{
			EnableAbove,
			EnableBelow
		}

		[global::System.SerializableAttribute]
		public struct Entry
		{
			public global::UnityEngine.Behaviour[] Components;

			public global::UnityEngine.GameObject[] GameObjects;

			public Modes Mode;

			public float ThresholdHeight;

			public float ThresholdWidth;
		}

		public Entry[] Entries = new Entry[0];

		protected override void Refresh()
		{
			global::UnityEngine.Rect rect = RectTransform.rect;
			Entry[] entries = Entries;
			long num = 0L;
			while (true)
			{
				if (num >= entries.Length)
				{
					return;
				}
				Modes mode = entries[(nint)num].Mode;
				global::UnityEngine.Behaviour[] components = entries[(nint)num].Components;
				global::UnityEngine.GameObject[] gameObjects = entries[(nint)num].GameObjects;
				float thresholdHeight = entries[(nint)num].ThresholdHeight;
				float thresholdWidth = entries[(nint)num].ThresholdWidth;
				sbyte b2;
				sbyte b3;
				sbyte active;
				if (mode != Modes.EnableBelow)
				{
					if (mode != Modes.EnableAbove)
					{
						break;
					}
					if (thresholdWidth > 0f)
					{
						byte b = (byte)(((rect.width >= thresholdWidth) ? 1u : 0u) & 1u);
						b2 = (sbyte)((byte)(((!(thresholdHeight > 0f)) ? 1 : 0) & 1) | (byte)(((rect.height >= thresholdHeight) ? 1 : 0) & 1));
						b3 = (sbyte)b;
						active = (sbyte)((byte)b3 & (byte)b2);
						goto IL_0271;
					}
					active = (sbyte)((byte)(((!(thresholdHeight > 0f)) ? 1 : 0) & 1) | (byte)(((rect.height >= thresholdHeight) ? 1 : 0) & 1));
				}
				else
				{
					if (thresholdWidth > 0f)
					{
						byte b4 = (byte)(((rect.width <= thresholdWidth) ? 1u : 0u) & 1u);
						b2 = (sbyte)((byte)(((!(thresholdHeight > 0f)) ? 1 : 0) & 1) | (byte)(((rect.height <= thresholdHeight) ? 1 : 0) & 1));
						b3 = (sbyte)b4;
						active = (sbyte)((byte)b3 & (byte)b2);
						goto IL_0271;
					}
					active = (sbyte)((byte)(((!(thresholdHeight > 0f)) ? 1 : 0) & 1) | (byte)(((rect.height <= thresholdHeight) ? 1 : 0) & 1));
				}
				IL_0271:
				if (gameObjects != null && gameObjects.Length >= 1)
				{
					long num2 = 0L;
					while (true)
					{
						global::UnityEngine.GameObject gameObject = gameObjects[(nint)num2];
						if (gameObject != null)
						{
							gameObject.SetActive((byte)active != 0);
						}
						if (num2 + 1L >= gameObjects.Length)
						{
							break;
						}
						num2++;
					}
				}
				if (components != null && components.Length >= 1)
				{
					long num3 = 0L;
					while (true)
					{
						global::UnityEngine.Behaviour behaviour = components[(nint)num3];
						if (behaviour != null)
						{
							behaviour.enabled = (byte)active != 0;
						}
						if (num3 + 1L >= components.Length)
						{
							break;
						}
						num3++;
					}
				}
				entries = Entries;
				num++;
			}
			throw new global::System.IndexOutOfRangeException();
		}
	}
}
