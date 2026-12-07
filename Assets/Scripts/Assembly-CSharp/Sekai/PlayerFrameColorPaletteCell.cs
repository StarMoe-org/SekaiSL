using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class PlayerFrameColorPaletteCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _colorImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _characterIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selectFrame;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		public void Setup(int gameCharacterId, bool isSelected, global::System.Action<int> onTap)
		{
			int gameCharacterId2 = gameCharacterId;
			_colorImage.color = ColorUtility.GetCharacterColor(gameCharacterId);
			_selectFrame.SetActive(isSelected);
			int gameCharacterId3 = gameCharacterId2;
			_characterIcon.SpriteName = GetCharacterIconSpriteName(gameCharacterId3);
			_button.enabled = onTap != null;
			_button.RemoveAllAndAddListener(() =>
			{
				onTap?.Invoke(gameCharacterId2);
			});
		}

		private string GetCharacterIconSpriteName(int gameCharacterId)
		{
			if (gameCharacterId != 0)
			{
				return $"chr_ts_90_{gameCharacterId}_g2";
			}
			return string.Empty;
		}
	}
}
