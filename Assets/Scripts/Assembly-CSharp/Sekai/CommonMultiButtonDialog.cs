using System;
using System.Collections.Generic;
using Beebyte.Obfuscator;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class CommonMultiButtonDialog : DialogBase
	{
		[global::UnityEngine.SerializeField]
		protected global::System.Collections.Generic.List<global::Sekai.CommonMultiButtonDialogObjects> dialogButtonObjectList;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh messageBodyTextMesh;

		protected global::Sekai.UI.ICustomText messageBodyTextInterFace;

		public CommonMultiButtonDialogObjects GetButton(string key)
		{
			return dialogButtonObjectList.FirstOrDefault((CommonMultiButtonDialogObjects x) => x.Key == key);
		}

		public virtual void Initialize(global::System.Collections.Generic.Dictionary<string, global::System.Action> actionDic, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true)
		{
			Initialize(dialogSize, allowCloseExternal);
			global::System.Collections.Generic.List<global::Sekai.CommonMultiButtonDialogObjects> list = dialogButtonObjectList;
			if (list == null)
			{
				return;
			}
			foreach (CommonMultiButtonDialogObjects item in list)
			{
				if (actionDic.TryGetValue(item.Key, out var callback))
				{
					item.DialogButton.RemoveAllAndAddListener(() =>
					{
						global::CP.SystemUtility.SafeCallback(callback);
						Close();
					});
				}
				else
				{
					global::CP.LogUtility.LogError("actionDicに{0}がない", item.Key);
				}
			}
		}

		public void Initialize(string messageBodyKey, global::System.Collections.Generic.Dictionary<string, string> labelKeyDic, global::System.Collections.Generic.Dictionary<string, global::System.Action> actionDic, DialogSize dialogSize = DialogSize.Manual, bool allowCloseExternal = true)
		{
			Initialize(dialogSize, allowCloseExternal);
			foreach (CommonMultiButtonDialogObjects dialogButtonObject in dialogButtonObjectList)
			{
				CommonMultiButtonDialogObjects buttonObject = dialogButtonObject;
				if (labelKeyDic.ContainsKey(buttonObject.Key))
				{
					CommonMultiButtonDialogObjects commonMultiButtonDialogObjects = buttonObject;
					commonMultiButtonDialogObjects.DialogButtonLabelMesh.SetWordingText(labelKeyDic[commonMultiButtonDialogObjects.Key]);
				}
				CommonMultiButtonDialogObjects commonMultiButtonDialogObjects2 = buttonObject;
				if (actionDic.ContainsKey(commonMultiButtonDialogObjects2.Key))
				{
					buttonObject.DialogButton.RemoveAllAndAddListener(() =>
					{
						CommonMultiButtonDialogObjects commonMultiButtonDialogObjects3 = buttonObject;
						global::CP.SystemUtility.SafeCallback(actionDic[commonMultiButtonDialogObjects3.Key]);
						Close();
					});
				}
			}
			SetMessageBodyText();
			if (!string.IsNullOrEmpty(messageBodyKey))
			{
				SetWordingText(messageBodyKey);
			}
		}

		private void SetMessageBodyText()
		{
			if (messageBodyTextMesh != null)
			{
				messageBodyTextInterFace = messageBodyTextMesh;
			}
		}

		public void SetWordingText(string key, params object[] args)
		{
			messageBodyTextInterFace.UseWordingKey = true;
			bool flag = args.IsNullOrEmpty();
			global::Sekai.UI.ICustomText customText = messageBodyTextInterFace;
			if (flag)
			{
				customText.SetWordingText(key);
			}
			else
			{
				customText.SetWordingText(key, args);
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

		protected override void OnCloseExternal()
		{
			base.OnCloseExternal();
			Close();
		}
	}
}
