using System;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsWorldBloomSupportBonusTargetGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCharacterIcon _characterIcon;

		[global::UnityEngine.SerializeField]
		private CustomButton _infoButton;

		private global::System.Action _onClickInfoButton;

		public void Setup(int characterId, global::Sekai.UnitType unitType)
		{
			_infoButton.RemoveAllAndAddListener(() =>
			{
				_onClickInfoButton?.Invoke();
			});
			global::UnityEngine.Color color = global::Sekai.ColorUtility.UNIT_SHADOW_COLORS[unitType];
			_characterIcon.Setup(characterId, global::Sekai.UIPartsCharacterIcon.Size.Manual, color);
			_characterIcon.gameObject.SetActive(value: true);
		}

		public void SetOnClickInfoButton(global::System.Action action)
		{
			_onClickInfoButton = action;
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
		}
	}
}
