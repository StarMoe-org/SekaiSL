using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SignTokenIssueDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform webViewRect;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomWebView webView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputFieldTextMesh tokenInput;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton openURLButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton pasteButton;
	}
}
