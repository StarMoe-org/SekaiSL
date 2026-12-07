using System;
using System.Text;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class LobbyChatLogCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public string UserId { get; set; }

			public string UserName { get; set; }

			public string Message { get; set; }

			public long PostedAt { get; set; }
		}

		private const float SPASE_SIZE = 32f;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage nameLabelSprite;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh messageText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh userNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh blockedText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton tapButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage tapImage;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform buttonRootRectTransform;

		public global::System.Action<string> OnClick;

		private global::UnityEngine.Vector2 contentSize = global::UnityEngine.Vector2.zero;

		private bool isMine;

		private bool isBlock;

		public bool selected;

		public bool Selected
		{
			get
			{
				return selected;
			}
			set
			{
				global::Sekai.UI.CustomImage graphic = tapImage;
				selected = value;
				graphic.SetOpacity((!value) ? 0f : 0.6f);
			}
		}

		public global::UnityEngine.Vector3 ButtonRootPosition => buttonRootRectTransform.position;

		public void Setup(ViewData data)
		{
			isMine = data.UserId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId.ToString();
			SetupName(data.UserName);
			SetupContent(data.Message);
			SetButton(data.UserId);
			SetupColor();
		}

		private void SetupName(string nameText)
		{
			userNameText.text = nameText;
			float preferredWidth = userNameText.preferredWidth;
			global::UnityEngine.RectTransform rectTransform = nameLabelSprite.rectTransform;
			global::UnityEngine.Vector2 sizeDelta = nameLabelSprite.rectTransform.sizeDelta;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = preferredWidth + 32f,
				y = sizeDelta.y
			};
		}

		private void SetupContent(string message)
		{
			float preferredWidth = userNameText.preferredWidth;
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			int num;
			if ((float)global::System.Math.Ceiling((preferredWidth + 32f) * (1f / 32f)) == float.PositiveInfinity)
			{
				num = int.MinValue;
			}
			else
			{
				float num2 = (float)global::System.Math.Ceiling((preferredWidth + 32f) * (1f / 32f));
				num = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
			}
			if (num >= 1)
			{
				int num3;
				if ((float)global::System.Math.Ceiling((preferredWidth + 32f) * (1f / 32f)) == float.PositiveInfinity)
				{
					num3 = int.MinValue;
				}
				else
				{
					float num4 = (float)global::System.Math.Ceiling((preferredWidth + 32f) * (1f / 32f));
					num3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				int num5 = num3;
				while (true)
				{
					global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append("\u3000");
					if (num5 == 1)
					{
						break;
					}
					num5 += -1;
				}
			}
			global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append(message);
			messageText.text = stringBuilder.ToString();
			float preferredHeight = messageText.preferredHeight;
			global::UnityEngine.RectTransform rectTransform = messageText.rectTransform;
			global::UnityEngine.Vector2 sizeDelta = messageText.rectTransform.sizeDelta;
			float preferredHeight2 = messageText.preferredHeight;
			rectTransform.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x,
				y = preferredHeight2
			};
			global::UnityEngine.RectTransform rectTransform2 = tapImage.rectTransform;
			global::UnityEngine.Vector2 sizeDelta2 = tapImage.rectTransform.sizeDelta;
			rectTransform2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta2.x,
				y = preferredHeight + 32f
			};
			global::UnityEngine.RectTransform rectTransform3 = userNameText.rectTransform;
			float preferredWidth2 = userNameText.preferredWidth;
			float preferredHeight3 = userNameText.preferredHeight;
			rectTransform3.sizeDelta = new global::UnityEngine.Vector2
			{
				x = preferredWidth2,
				y = preferredHeight3
			};
			float x = SizeX;
			contentSize = new global::UnityEngine.Vector2
			{
				x = x,
				y = preferredHeight + 32f
			};
		}

		private void SetupColor()
		{
			bool flag = isMine;
			userNameText.color = ColorUtility.FONT_COLOR_BLACK;
			global::Sekai.UI.CustomImage customImage = nameLabelSprite;
			if (flag)
			{
				customImage.color = ColorUtility.COLOR_BASE_GN;
				messageText.color = ColorUtility.FONT_COLOR_WHITE;
			}
			else
			{
				customImage.color = ColorUtility.COLOR_BASE_WH;
				messageText.color = ColorUtility.FONT_COLOR_WHITE;
			}
		}

		private void SetButton(string userId)
		{
			tapImage.Alpha = 0f;
			bool flag = userId == global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userRegistration.userId.ToString();
			global::Sekai.UI.CustomButton customButton = tapButton;
			if (flag)
			{
				customButton.enabled = false;
				return;
			}
			customButton.enabled = true;
			tapButton.onClick.RemoveAllListeners();
			tapButton.onClick.AddListener(() =>
			{
				LobbyChatLogCell lobbyChatLogCell = this;
				bool flag2 = lobbyChatLogCell.selected;
				global::Sekai.UI.CustomImage graphic = lobbyChatLogCell.tapImage;
				lobbyChatLogCell.selected = (byte)(sbyte)((flag2 ? 1u : 0u) ^ 1u) != 0;
				graphic.SetOpacity(flag2 ? 0f : 0.6f);
				OnClick?.Invoke(userId);
			});
		}

		public void ChangeTapImageAlpha(float alpha)
		{
			tapImage.SetOpacity(alpha);
		}

		public void ChangeBlockStatus(bool enable)
		{
			global::Sekai.UI.CustomImage customImage = nameLabelSprite;
			isBlock = enable;
			customImage.gameObject.SetActive(!isBlock);
			messageText.gameObject.SetActive(!isBlock);
			blockedText.gameObject.SetActive(isBlock);
			global::Sekai.UI.CustomTextMesh customTextMesh = messageText;
			global::UnityEngine.RectTransform rectTransform2;
			float y;
			float x2;
			if (isBlock)
			{
				global::UnityEngine.RectTransform rectTransform = customTextMesh.rectTransform;
				global::UnityEngine.Vector2 sizeDelta = messageText.rectTransform.sizeDelta;
				float preferredHeight = messageText.preferredHeight;
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta.x,
					y = preferredHeight
				};
				rectTransform2 = tapImage.rectTransform;
				float x = tapImage.rectTransform.sizeDelta.x;
				y = 44f;
				x2 = x;
			}
			else
			{
				float preferredHeight2 = customTextMesh.preferredHeight;
				global::UnityEngine.RectTransform rectTransform3 = messageText.rectTransform;
				global::UnityEngine.Vector2 sizeDelta2 = messageText.rectTransform.sizeDelta;
				float preferredHeight3 = messageText.preferredHeight;
				rectTransform3.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta2.x,
					y = preferredHeight3
				};
				rectTransform2 = tapImage.rectTransform;
				float x3 = tapImage.rectTransform.sizeDelta.x;
				y = preferredHeight2 + 32f;
				x2 = x3;
			}
			rectTransform2.sizeDelta = new global::UnityEngine.Vector2
			{
				x = x2,
				y = y
			};
		}

		public float GetCellHeight()
		{
			return contentSize.y;
		}
	}
}
