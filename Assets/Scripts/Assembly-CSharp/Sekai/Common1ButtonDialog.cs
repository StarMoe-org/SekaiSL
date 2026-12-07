using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class Common1ButtonDialog : DialogBase
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton positiveButton;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomText positiveButtonLabel;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh positiveButtonLabelText;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomText messageBodyText;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh messageBodyTextMesh;

		protected global::Sekai.UI.ICustomText messageBodyTextInterFace;

		protected global::System.Action onClickOK;

		public string TitleText
		{
			get
			{
				return header.TitleText;
			}
			set
			{
				header.TitleText = value;
			}
		}

		public string TitleKey
		{
			get
			{
				return header.TitleKey;
			}
			set
			{
				header.TitleKey = value;
			}
		}

		public void Initialize(string messageBodyKey, string okButtonLabelKey, global::System.Action onClickOK, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true)
		{
			Initialize(dialogSize, allowCloseExternal);
			Initialize(messageBodyKey, okButtonLabelKey, onClickOK);
		}

		public void Initialize(string titleKey, string messageBodyKey, string okButtonLabelKey, global::System.Action onClickOK, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true)
		{
			Initialize(titleKey, dialogSize, allowCloseExternal);
			Initialize(messageBodyKey, okButtonLabelKey, onClickOK);
		}

		private void Initialize(string messageBodyKey, string okButtonLabelKey, global::System.Action onClickOK)
		{
			this.onClickOK = onClickOK;
			if (!string.IsNullOrEmpty(okButtonLabelKey))
			{
				if (positiveButtonLabelText != null)
				{
					positiveButtonLabelText.SetWordingText(okButtonLabelKey);
				}
				else if (positiveButtonLabel != null)
				{
					positiveButtonLabel.SetWordingText(okButtonLabelKey);
				}
			}
			positiveButton?.RemoveAllAndAddListener(OnClickOK);
			SetMessageBodyText();
			if (!string.IsNullOrEmpty(messageBodyKey))
			{
				SetWordingText(messageBodyKey);
			}
		}

		private void SetMessageBodyText()
		{
			global::UnityEngine.UI.MaskableGraphic maskableGraphic;
			if (messageBodyTextMesh != null)
			{
				maskableGraphic = messageBodyTextMesh;
			}
			else
			{
				if (!(messageBodyText != null))
				{
					return;
				}
				maskableGraphic = messageBodyText;
			}
			messageBodyTextInterFace = (global::Sekai.UI.ICustomText)maskableGraphic;
		}

		public void SetWordingText(string key, params object[] args)
		{
			global::Sekai.UI.ICustomText customText = messageBodyTextInterFace;
			if (customText != null)
			{
				customText.UseWordingKey = true;
				bool flag = args.IsNullOrEmpty();
				global::Sekai.UI.ICustomText customText2 = messageBodyTextInterFace;
				if (flag)
				{
					customText2.SetWordingText(key);
				}
				else
				{
					customText2.SetWordingText(key, args);
				}
			}
		}

		public void SetMessageBodyText(string messageBody)
		{
			global::Sekai.UI.ICustomText customText = messageBodyTextInterFace;
			if (customText != null)
			{
				customText.UseWordingKey = false;
				messageBodyTextInterFace.SetText(messageBody);
			}
		}

		public void ChangeWindowSizePreferredHeight(float width, float height)
		{
			ChangeWindowSize(width, messageBodyTextInterFace.PreferredHeight + height, 0f, 0f);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
			base.Open();
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		protected virtual void OnClickOK()
		{
			global::CP.SystemUtility.SafeCallback(onClickOK);
			Close();
		}

		protected override void OnCloseExternal()
		{
			base.OnCloseExternal();
			OnClickOK();
		}

		protected override void OnHardwareBackKeyProcess()
		{
			OnClickOK();
		}
	}
}
