using System;
using UnityEngine;

namespace Sekai
{
	public class PlayerFrameListCell : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		public enum PlayerFrameListCellType
		{
			ranking,
			friend
		}

		[global::UnityEngine.SerializeField]
		private PlayerFrameSinglePartsView _singleFrameRoot;

		[global::UnityEngine.SerializeField]
		private PlayerFrameCombination6PartsView _combination6FrameRoot;

		[global::UnityEngine.SerializeField]
		private float _framePartsTopCenterXByRanking = 225f;

		[global::UnityEngine.SerializeField]
		private float _framePartsTopCenterXByFriend = 50f;

		public void Setup(PlayerFrameModel model, PlayerFrameListCellType type)
		{
			_singleFrameRoot.Hide();
			_combination6FrameRoot.Hide();
			ClearAllSprites();
			Hide();
			if (model == null || !model.ExistPlayerFrame || (model.IsCombination && !model.IsColorSettingCompleted))
			{
				return;
			}
			float framePartsTopCenterXByRanking = _framePartsTopCenterXByRanking;
			float framePartsTopCenterXByFriend = _framePartsTopCenterXByFriend;
			if (model.IsCombination)
			{
				PlayerFrameCombination6PartsView playerFrameCombination6PartsView = ((model.PartsCount != 6) ? null : _combination6FrameRoot);
				if (!(playerFrameCombination6PartsView == null))
				{
					Show();
					playerFrameCombination6PartsView.Show();
					playerFrameCombination6PartsView.Setup(model, PlayerFrameModel.PlayerFrameCellType.horizontal);
					playerFrameCombination6PartsView.SetTopCenterImageX((type != PlayerFrameListCellType.ranking) ? framePartsTopCenterXByFriend : framePartsTopCenterXByRanking);
				}
			}
			else
			{
				Show();
				_singleFrameRoot.Show();
				_singleFrameRoot.Setup(model, PlayerFrameModel.PlayerFrameCellType.horizontal);
				_singleFrameRoot.SetTopCenterImageX((type != PlayerFrameListCellType.ranking) ? framePartsTopCenterXByFriend : framePartsTopCenterXByRanking);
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

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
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

		private void OnDestroy()
		{
			Dispose();
		}
	}
}
