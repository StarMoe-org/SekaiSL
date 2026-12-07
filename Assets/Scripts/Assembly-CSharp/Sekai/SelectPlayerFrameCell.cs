using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class SelectPlayerFrameCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private PlayerFrameCell _playerFrameCell;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _playerFrameCellBase;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _noneObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selectFrameObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _settingIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _colorUnsetLabel;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _selectButton;

		public void Setup(PlayerFrameModel model, bool isSelect, global::System.Action<int> onTap, global::System.Action<int> onLongPress)
		{
			PlayerFrameModel playerFrameModel = model;
			_settingIcon.SetActive(playerFrameModel.IsSetting && model.ExistPlayerFrame);
			PlayerFrameModel playerFrameModel2 = model;
			_colorUnsetLabel.SetActive(playerFrameModel2.ExistPlayerFrame && model.IsCombination && !model.IsColorSettingCompleted);
			_selectFrameObject.SetActive(isSelect);
			bool existPlayerFrame = model.ExistPlayerFrame;
			global::UnityEngine.GameObject noneObject = _noneObject;
			if (existPlayerFrame)
			{
				noneObject.SetActive(value: false);
				_playerFrameCellBase.SetActive(value: true);
				PlayerFrameModel model2 = model;
				_playerFrameCell.Setup(PlayerFrameUtility.CreateDisplayModel(model2));
			}
			else
			{
				noneObject.SetActive(value: true);
				_playerFrameCellBase.SetActive(value: false);
			}
			_selectButton.RemoveAllAndAddListener(() =>
			{
				onTap?.Invoke(model.PlayerFrameId);
			});
			_selectButton.OnLongPressEvent = () =>
			{
				onLongPress?.Invoke(model.PlayerFrameId);
			};
		}

		public void SetupSelectFrame(bool isSelect)
		{
			_selectFrameObject.SetActive(isSelect);
		}

		private void OnDestroy()
		{
			_playerFrameCell.Dispose();
			_selectButton.RemoveAllListeners();
		}
	}
}
