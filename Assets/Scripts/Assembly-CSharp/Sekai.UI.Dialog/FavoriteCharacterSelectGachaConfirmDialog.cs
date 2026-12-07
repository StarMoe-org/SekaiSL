using UnityEngine;

namespace Sekai.UI.Dialog
{
	public class FavoriteCharacterSelectGachaConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCharacterIcon _characterIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		public void Setup(int characterId, string characterName)
		{
			if (_characterIcon != null)
			{
				_characterIcon.CharacterId = characterId;
			}
			if (_nameText != null)
			{
				_nameText.text = characterName;
			}
		}
	}
}
