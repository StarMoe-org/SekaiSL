using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class PlayerFrameInfoSubWindowDialog : global::Sekai.SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _descriptionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.PlayerFrameCell _playerFrameCell;

		public void Setup(global::Sekai.PlayerFrameModel model)
		{
			_nameText.SetText(model.FrameName);
			_descriptionText.SetText(model.FrameDescription);
			_playerFrameCell.Setup(model);
		}

		protected override void OnClosed()
		{
			base.OnClosed();
			_playerFrameCell.Dispose();
		}
	}
}
