using System;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class Common2ButtonDialog : DialogBase
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton positiveButton;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh positiveButtonLabelMesh;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomText positiveButtonLabel;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton negativeButton;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh negativeButtonLabelMesh;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomText negativeButtonLabel;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh messageBodyTextMesh;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomText messageBodyText;

		protected global::Sekai.UI.ICustomText messageBodyTextInterFace;

		protected internal global::System.Action onClickOK;

		protected global::System.Action onClickCancel;

		public virtual void Initialize(string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, global::System.Action onClickOK, global::System.Action onClickCancel, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true)
		{
			Initialize(dialogSize, allowCloseExternal);
			Initialize(messageBodyKey, okButtonLabelKey, cancelButtonLabelKey, onClickOK, onClickCancel);
		}

		public virtual void Initialize(string titleKey, string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, global::System.Action onClickOK, global::System.Action onClickCancel, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true)
		{
			Initialize(titleKey, dialogSize, allowCloseExternal);
			Initialize(messageBodyKey, okButtonLabelKey, cancelButtonLabelKey, onClickOK, onClickCancel);
		}

		private void Initialize(string messageBodyKey, string okButtonLabelKey, string cancelButtonLabelKey, global::System.Action onClickOK, global::System.Action onClickCancel)
		{
			this.onClickOK = onClickOK;
			this.onClickCancel = onClickCancel;
			if (!string.IsNullOrEmpty(okButtonLabelKey))
			{
				if (positiveButtonLabelMesh != null)
				{
					positiveButtonLabelMesh.SetWordingText(okButtonLabelKey);
				}
				else if (positiveButtonLabel != null)
				{
					positiveButtonLabel.SetWordingText(okButtonLabelKey);
				}
			}
			positiveButton.RemoveAllAndAddListener(OnClickOK);
			if (!string.IsNullOrEmpty(cancelButtonLabelKey))
			{
				if (negativeButtonLabelMesh != null)
				{
					negativeButtonLabelMesh.SetWordingText(cancelButtonLabelKey);
				}
				else if (negativeButtonLabel != null)
				{
					negativeButtonLabel.SetWordingText(cancelButtonLabelKey);
				}
			}
			negativeButton.RemoveAllAndAddListener(OnClickCancel);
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
			messageBodyTextInterFace.UseWordingKey = false;
			messageBodyTextInterFace.SetText(messageBody);
		}

		[global::Beebyte.Obfuscator.SkipAttribute]
		public override void Open()
		{
			base.Open();
		}

		protected virtual void OnClickOK()
		{
			global::CP.SystemUtility.SafeCallback(onClickOK);
			Close();
		}

		protected virtual void OnClickCancel()
		{
			global::CP.SystemUtility.SafeCallback(onClickCancel);
			Close();
		}

		protected override void OnCloseExternal()
		{
			base.OnCloseExternal();
			OnClickCancel();
		}

		protected override void OnHardwareBackKeyProcess()
		{
			OnClickCancel();
		}
	}
}
