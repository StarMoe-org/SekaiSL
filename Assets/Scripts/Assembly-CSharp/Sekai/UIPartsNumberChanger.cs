using Sekai.UI;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UIPartsNumberChanger : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh numberBeforeTextMesh;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh numberAfterTextMesh;

		[global::UnityEngine.SerializeField]
		private bool overrideNumberAfterColor;

		[global::UnityEngine.SerializeField]
		private string numberAfterColorCode;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh numberBeforeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh numberAfterText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject arrow;

		[global::UnityEngine.SerializeField]
		private bool autoHideAfterDisplay;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemNameTextMesh;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText itemName;

		private string FormatEmpty => "<color=" + ((!overrideNumberAfterColor) ? PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_dbl) : numberAfterColorCode) + ">---</color>";

		public string ItemName
		{
			set
			{
				if (itemNameTextMesh != null)
				{
					itemNameTextMesh.SetText(value);
				}
				else if (itemName != null)
				{
					itemName.text = value;
				}
			}
		}

		private string NumberAfterColorCode
		{
			get
			{
				if (overrideNumberAfterColor)
				{
					return numberAfterColorCode;
				}
				return PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_dbl);
			}
		}

		public void SetUp(int numBefore, int numAfter)
		{
			SetText(numBefore, numAfter);
			if (autoHideAfterDisplay)
			{
				if (numBefore == numAfter)
				{
					HideAfterDisplay();
				}
				else
				{
					ShowAfterDisplay();
				}
			}
		}

		public void SetUp(string formatBefore, string formatAfter, int numBefore, int numAfter)
		{
			SetText(numBefore, numAfter, formatBefore, formatAfter);
			if (autoHideAfterDisplay)
			{
				if (numBefore == numAfter)
				{
					HideAfterDisplay();
				}
				else
				{
					ShowAfterDisplay();
				}
			}
		}

		public void SetText(string before, string after)
		{
			if (numberBeforeTextMesh != null)
			{
				numberBeforeTextMesh.SetText(before);
			}
			else if (numberBeforeText != null)
			{
				numberBeforeText.text = before;
			}
			if (numberAfterTextMesh != null)
			{
				numberAfterTextMesh.SetText(after);
			}
			else if (numberAfterText != null)
			{
				numberAfterText.text = after;
			}
		}

		private void SetText(int numBefore, int numAfter, string formatBefore = null, string formatAfter = null)
		{
			bool flag = string.IsNullOrEmpty(formatBefore);
			string text = ((int)numBefore).ToString();
			if (!flag)
			{
				text = string.Format(formatBefore, text);
			}
			if (numberBeforeTextMesh != null)
			{
				numberBeforeTextMesh.SetText(text);
			}
			else if (numberBeforeText != null)
			{
				numberBeforeText.text = text;
			}
			bool flag2 = string.IsNullOrEmpty(formatAfter);
			string text2 = ((int)numAfter).ToString();
			if (!flag2)
			{
				text2 = string.Format(formatAfter, text2);
			}
			if (numberAfterTextMesh != null)
			{
				numberAfterTextMesh.SetText(text2);
			}
			else if (numberAfterText != null)
			{
				numberAfterText.text = text2;
			}
		}

		public void SetUpChangeAfterColorFormat(int numBefore, int numAfter, bool activeEmptyFormat = false, bool isEmptyBefore = false, bool isEmptyAfter = false, bool addPlusMark = false)
		{
			string formatBefore = (activeEmptyFormat ? (isEmptyBefore ? FormatEmpty : "{0}") : "{0}");
			string formatAfter;
			if (activeEmptyFormat && isEmptyAfter)
			{
				formatAfter = FormatEmpty;
			}
			else
			{
				string text = ((!overrideNumberAfterColor) ? PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_dbl) : numberAfterColorCode);
				if (numBefore < numAfter)
				{
					text = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_pk);
				}
				else if (numBefore > numAfter)
				{
					text = PaletteUtility.GetColorCode(global::uPalette.Generated.ColorEntry.text_lbl);
				}
				formatAfter = "<color=" + text + ((!addPlusMark) ? ">{0}</color>" : ">+{0}</color>");
			}
			SetUp(formatBefore, formatAfter, numBefore, numAfter);
		}

		private void ShowAfterDisplay()
		{
			if (numberAfterTextMesh != null)
			{
				if (!numberAfterTextMesh.gameObject.activeSelf)
				{
					numberAfterTextMesh.gameObject.SetActive(value: true);
				}
			}
			else if (numberAfterText != null && !numberAfterText.gameObject.activeSelf)
			{
				numberAfterText.gameObject.SetActive(value: true);
			}
			if (!arrow.activeSelf)
			{
				arrow.SetActive(value: true);
			}
		}

		private void HideAfterDisplay()
		{
			if (numberAfterTextMesh != null)
			{
				if (numberAfterTextMesh.gameObject.activeSelf)
				{
					numberAfterTextMesh.gameObject.SetActive(value: false);
				}
			}
			else if (numberAfterText != null && numberAfterText.gameObject.activeSelf)
			{
				numberAfterText.gameObject.SetActive(value: false);
			}
			if (arrow.activeSelf)
			{
				arrow.SetActive(value: false);
			}
		}
	}
}
