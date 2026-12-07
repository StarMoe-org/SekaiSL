using Sekai.UI;
using UnityEngine;

namespace Sekai.Dialog
{
	public class PlayerFrameColorConfirmPartItem : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _partLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.PlayerFrameColorPaletteCell _colorCell;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _separatorObj;

		public void Setup(int partIndex, int gameCharacterId, bool isLast)
		{
			_partLabel.SetWordingText("WORD_PLAYER_FRAME_PART", partIndex + 1);
			_colorCell.Setup(gameCharacterId, isSelected: false, null);
			_separatorObj.SetActive(!isLast);
		}
	}
}
