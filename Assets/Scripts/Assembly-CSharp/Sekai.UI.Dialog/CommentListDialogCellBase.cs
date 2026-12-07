using System;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI.Dialog
{
	public abstract class CommentListDialogCellBase : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh userNameText;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh bodyText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton toggleButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage openToggleImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage closeToggleImage;

		private bool isOpen;

		private string baseBodyText;

		private const int SloppyTextCount = 40;

		public global::System.Action<bool> OnChangeToggleButton { get; set; }

		public bool isDrag { get; set; }

		protected virtual void Awake()
		{
			if (toggleButton != null)
			{
				toggleButton.RemoveAllAndAddListener(() =>
				{
					SetCommentToggle(!isOpen);
				});
			}
		}

		protected virtual void SetCommentToggle(bool isOpen)
		{
			if (isDrag)
			{
				isDrag = false;
				return;
			}
			this.isOpen = isOpen;
			bool? flag = null;
			SetupToggle(isOpen);
			OnChangeToggleButton?.Invoke(isOpen);
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		protected virtual void SetupToggle(bool? toggleArrowStatus)
		{
			if (openToggleImage == null && closeToggleImage == null)
			{
				return;
			}
			if (toggleArrowStatus.HasValue)
			{
				global::Sekai.UI.CustomImage customImage = openToggleImage;
				bool? flag;
				if (customImage is null)
				{
					flag = toggleArrowStatus;
				}
				else
				{
					global::UnityEngine.GameObject gameObject = customImage.gameObject;
					flag = toggleArrowStatus;
					gameObject.SetActive(!flag.Value);
				}
				closeToggleImage?.gameObject.SetActive(flag.Value);
			}
			else
			{
				toggleButton.enabled = false;
				UnityEngine.Object.Destroy(openToggleImage?.gameObject);
				UnityEngine.Object.Destroy(closeToggleImage?.gameObject);
			}
		}

		public void SetUserNameText(string userName)
		{
			bool flag = string.IsNullOrEmpty(userName);
			global::Sekai.UI.CustomTextMesh customTextMesh = userNameText;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (flag)
			{
				if (customTextMesh is null)
				{
					return;
				}
				gameObject = customTextMesh.gameObject;
				active = false;
			}
			else
			{
				customTextMesh.SetText(userName);
				gameObject = userNameText.gameObject;
				active = true;
			}
			gameObject.SetActive(active);
		}

		public void SetBodyText(string body)
		{
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (string.IsNullOrEmpty(body))
			{
				gameObject = bodyText.gameObject;
				active = false;
			}
			else
			{
				baseBodyText = body;
				bodyText.SetText(baseBodyText);
				gameObject = bodyText.gameObject;
				active = true;
			}
			gameObject.SetActive(active);
		}

		public void SetBodyTextHorizontalOverflow(global::UnityEngine.HorizontalWrapMode wrapMode)
		{
			if (wrapMode == global::UnityEngine.HorizontalWrapMode.Overflow)
			{
				SetOverflowText();
			}
		}

		private void SetOverflowText()
		{
			if (baseBodyText == null)
			{
				return;
			}
			global::UnityEngine.UI.LayoutElement component = bodyText.GetComponent<global::UnityEngine.UI.LayoutElement>();
			if (bodyText.preferredWidth < component.minWidth)
			{
				return;
			}
			string text = baseBodyText;
			if (text.Length >= 41)
			{
				text = text.Substring(0, 40);
			}
			string text2 = text + global::Sekai.WordingManager.Get("WORD_THREE_POINT_LEADER");
			int length = text2.Length;
			bool flag = (uint)(length + -1) >> 31 != 0;
			int num = length + -1;
			int num2 = 0 - length;
			int num3 = num;
			bool flag2 = flag;
			while (!flag2)
			{
				text2 = text2.Remove(num3, num2 + text2.Length);
				bodyText.SetText(text2);
				if (bodyText.preferredWidth <= component.minWidth)
				{
					break;
				}
				bool flag3 = (uint)(num3 + -1) >> 31 != 0;
				int num4 = num3 + -1;
				num2++;
				num3 = num4;
				flag2 = flag3;
			}
		}
	}
}
