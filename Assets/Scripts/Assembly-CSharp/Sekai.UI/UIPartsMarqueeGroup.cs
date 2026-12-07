using System;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsMarqueeGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private UIPartsMarquee[] marquees;

		[global::UnityEngine.SerializeField]
		private bool enableMarquee;

		public bool EnableMarquee
		{
			get
			{
				return enableMarquee;
			}
			set
			{
				UIPartsMarquee[] array = marquees;
				enableMarquee = value;
				int num = 0;
				long num2 = 0L;
				while (num < array.Length)
				{
					array[(nint)num2].EnableMarquee = enableMarquee;
					array = marquees;
					num++;
					num2++;
				}
			}
		}

		private void Awake()
		{
			UIPartsMarquee[] array = marquees;
			int num = array.Length;
			if (num < 1)
			{
				return;
			}
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				array[(nint)num2].IsMarqueeGroup = true;
				if (num3 + 1 >= num)
				{
					break;
				}
				num2 = (uint)(num3 + 1);
				num3++;
			}
		}

		private void Update()
		{
			if (enableMarquee)
			{
				UpdateMarquee();
			}
		}

		private void UpdateMarquee()
		{
			UIPartsMarquee[] array = marquees;
			int num = array.Length;
			if (num >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				bool flag = true;
				bool isMove;
				while (true)
				{
					isMove = array[(nint)num2].IsMove;
					if (num3 + 1 >= num)
					{
						break;
					}
					ulong num4 = (uint)(num3 + 1);
					int num5 = num3 + 1;
					flag = flag && !isMove;
					num3 = num5;
					num2 = (long)num4;
				}
				if (!flag || isMove)
				{
					return;
				}
			}
			if (num < 1)
			{
				return;
			}
			int num6 = 0;
			uint num7 = (uint)num;
			long num8 = 0L;
			while (true)
			{
				if ((uint)num6 >= num7)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num8].Restart();
				array = marquees;
				int num9 = array.Length;
				if (num6 + 1 >= num9)
				{
					break;
				}
				num7 = (uint)num9;
				num8 = (uint)(num6 + 1);
				num6++;
			}
		}
	}
}
