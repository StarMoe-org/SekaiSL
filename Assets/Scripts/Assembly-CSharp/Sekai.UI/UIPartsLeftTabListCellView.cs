using System;
using System.Collections.Generic;
using CP.Extensions;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsLeftTabListCellView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected internal global::UnityEngine.GameObject attentionBadge;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObj;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject lockObj;

		[global::UnityEngine.SerializeField]
		private CustomImage lineImage;

		[global::UnityEngine.SerializeField]
		protected CustomTextMesh text;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] subTabMarkObjects;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject[] subTabArrowObjects;

		[global::UnityEngine.SerializeField]
		private UIPartsCommonBalloon lockBalloon;

		[global::UnityEngine.SerializeField]
		private GraphicButtonTapEffect _tapEffect;

		private static readonly global::System.Lazy<global::System.Collections.Generic.Dictionary<bool, global::UnityEngine.Color>> ActiveTextColorTable = new global::System.Lazy<global::System.Collections.Generic.Dictionary<bool, global::UnityEngine.Color>>(() => new global::System.Collections.Generic.Dictionary<bool, global::UnityEngine.Color>
		{
			{
				true,
				global::Sekai.ColorUtility.FONT_COLOR_BLACK
			},
			{
				false,
				global::Sekai.ColorUtility.FONT_COLOR_WHITE
			}
		});

		public void SetAttentionBadge(bool showsBadge)
		{
			attentionBadge.SetActive(showsBadge);
		}

		public void SetLine(bool isSub)
		{
			lineImage.SetActive(active: true);
			CustomImage customImage = lineImage;
			global::UnityEngine.Color cOLOR_BASE_WH = global::Sekai.ColorUtility.COLOR_BASE_WH;
			global::UnityEngine.Color cOLOR_BASE_DBL = global::Sekai.ColorUtility.COLOR_BASE_DBL;
			customImage.color = ((!isSub) ? cOLOR_BASE_DBL : cOLOR_BASE_WH);
		}

		public void SetSubTabObject(bool hasSubData, bool isSelected, bool isDisplayingSubTab)
		{
			global::UnityEngine.GameObject[] array = subTabMarkObjects;
			if (hasSubData)
			{
				array[0].SetActive(!isSelected);
				subTabMarkObjects[1].SetActive(isSelected);
				global::UnityEngine.GameObject gameObject = subTabArrowObjects[0];
				if (gameObject is null)
				{
					throw new global::System.NullReferenceException();
				}
				gameObject.SetActive(!isSelected || !isDisplayingSubTab);
				global::UnityEngine.GameObject gameObject2 = subTabArrowObjects[1];
				if (gameObject2 is null)
				{
					throw new global::System.NullReferenceException();
				}
				gameObject2.SetActive(isSelected && isDisplayingSubTab);
				return;
			}
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].SetActive(value: false);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::UnityEngine.GameObject[] array2 = subTabArrowObjects;
			if (array2.Length < 1)
			{
				return;
			}
			long num3 = 0L;
			int num4 = 0;
			while (true)
			{
				array2[(nint)num3].SetActive(value: false);
				if (num4 + 1 >= array2.Length)
				{
					break;
				}
				num3 = (uint)(num4 + 1);
				num4++;
			}
		}

		public void SetText(string name)
		{
			text.SetText(name);
		}

		public void SetActiveText(bool isActive)
		{
			text.SetActive(isActive);
		}

		public virtual void SetSelected(bool isSelected)
		{
			selectedObj.SetActive(isSelected);
			global::UnityEngine.Color color = ActiveTextColorTable.Value[isSelected];
			_tapEffect.SetDefaultColor(color);
			if (isSelected)
			{
				_tapEffect.OnReleased();
			}
			else
			{
				text.color = color;
			}
		}

		public void SetLocked(bool isLocked)
		{
			if (!text.Text.IsNullOrEmpty())
			{
				text.ShowDisable(isLocked);
			}
			lockObj.SetActive(isLocked);
		}

		public void SetLockBalloon(bool showsBalloon, string text)
		{
			if (lockBalloon == null)
			{
				return;
			}
			global::UnityEngine.GameObject gameObject = lockBalloon.gameObject;
			if (showsBalloon)
			{
				if (!gameObject.activeSelf)
				{
					lockBalloon.gameObject.SetActive(value: true);
					lockBalloon.Initialize();
				}
				lockBalloon.Setup(text);
			}
			else
			{
				gameObject.SetActive(value: false);
			}
		}
	}
}
