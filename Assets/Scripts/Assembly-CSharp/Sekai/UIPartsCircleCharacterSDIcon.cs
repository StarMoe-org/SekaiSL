using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public sealed class UIPartsCircleCharacterSDIcon : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _iconImage;

		[global::UnityEngine.SerializeField]
		private int _gameCharacterUnitId;

		public void Setup(int gameCharacterUnitId)
		{
			_gameCharacterUnitId = gameCharacterUnitId;
			RefreshIcon();
		}

		public void RefreshIcon()
		{
			Character2DModel character2DModel = new Character2DModel(CharacterUtility.ConvertGameCharacterUnitToCharacter2D(_gameCharacterUnitId));
			if (character2DModel.Exist)
			{
				SDGameCharacterIconConfiguration sDGameCharacterIconConfiguration = new SDGameCharacterIconConfiguration(character2DModel, UIPartsCharacterIcon.Size.Manual, SDGameCharacterIconConfiguration.IconType.WithFrame);
				_iconImage.SpriteName = ((IUIPartsCharacterIconConfiguration)sDGameCharacterIconConfiguration).IconSpriteName;
				_iconImage.Show();
			}
			else
			{
				_iconImage.Hide();
			}
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			_iconImage.sprite = null;
		}
	}
}
