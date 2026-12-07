using System;
using UnityEngine;

namespace Sekai
{
	public class PlayerFrameCell : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private PlayerFrameSinglePartsView _singleFrameRoot;

		[global::UnityEngine.SerializeField]
		private PlayerFrameCombination6PartsView _combination6FrameRoot;

		public void Setup(PlayerFrameModel model, PlayerFrameModel.PlayerFrameCellType type = PlayerFrameModel.PlayerFrameCellType.vertical)
		{
			_singleFrameRoot.Hide();
			_combination6FrameRoot.Hide();
			ClearAllSprites();
			if (model == null || !model.ExistPlayerFrame)
			{
				return;
			}
			if (model.IsCombination)
			{
				PlayerFrameCombination6PartsView playerFrameCombination6PartsView = ((model.PartsCount != 6) ? null : _combination6FrameRoot);
				if (model.IsColorSettingCompleted && !(playerFrameCombination6PartsView == null))
				{
					playerFrameCombination6PartsView.Show();
					playerFrameCombination6PartsView.Setup(model, type);
				}
			}
			else
			{
				_singleFrameRoot.Show();
				_singleFrameRoot.Setup(model, type);
			}
		}

		private PlayerFrameCombination6PartsView GetCombinationPartsView(int partsCount)
		{
			if (partsCount == 6)
			{
				return _combination6FrameRoot;
			}
			return null;
		}

		private void ClearAllSprites()
		{
			if (_singleFrameRoot != null)
			{
				_singleFrameRoot.ClearSprites();
			}
			if (_combination6FrameRoot != null)
			{
				PlayerFrameUtility.ClearImages(_combination6FrameRoot.GetAllImages());
			}
		}

		public void Dispose()
		{
			if (_singleFrameRoot != null)
			{
				_singleFrameRoot.Dispose();
			}
			if (_combination6FrameRoot != null)
			{
				_combination6FrameRoot.Dispose();
			}
		}

		public void HideTopCenterImage()
		{
			if (_singleFrameRoot != null)
			{
				_singleFrameRoot.HideTopCenterImage();
			}
			if (_combination6FrameRoot != null)
			{
				_combination6FrameRoot.HideTopCenterImage();
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void OnDestroy()
		{
			Dispose();
		}
	}
}
