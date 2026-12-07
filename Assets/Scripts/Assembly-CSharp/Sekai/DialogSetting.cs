using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class DialogSetting : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private DialogSizeFitter sizeFitter;

		[global::UnityEngine.SerializeField]
		private UIPartsDialogTabGroup tabGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsDialogButtonGroup buttonGroup;

		[global::UnityEngine.SerializeField]
		private DialogSize dialogSize;

		[global::UnityEngine.SerializeField]
		private int tabCount;

		[global::UnityEngine.SerializeField]
		private int buttonCount;

		public DialogSizeFitter SizeFitter => sizeFitter;

		public global::Sekai.UI.CustomIndexToggleGroup ToggleGroup => tabGroup.ToggleGroup;

		public void Execute()
		{
			SetTab(tabCount);
			SetButton(buttonCount);
			SetSize();
		}

		public void SetSize(DialogSize size)
		{
			dialogSize = size;
			SetSize();
		}

		public void SetSize()
		{
			sizeFitter.Setup(dialogSize, (DialogSizeFitter.ViewType)(((tabCount > 0) ? 1 : 0) & 1));
		}

		public void SetTab(int count)
		{
			UIPartsDialogTabGroup uIPartsDialogTabGroup = tabGroup;
			tabCount = count;
			uIPartsDialogTabGroup.Setup(count);
			tabGroup.gameObject.SetActive(count > 0);
		}

		public void SetButton(int count)
		{
			UIPartsDialogButtonGroup uIPartsDialogButtonGroup = buttonGroup;
			buttonCount = count;
			uIPartsDialogButtonGroup.Setup(count);
		}

		public void SetButtonSize(global::Sekai.UI.UIPartsCommonButton.SizeEnum size)
		{
			buttonGroup.SetButtonSize(size);
		}
	}
}
