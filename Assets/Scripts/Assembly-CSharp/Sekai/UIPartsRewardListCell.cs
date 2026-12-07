using CP;
using Sekai.Constants;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsRewardListCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _titleText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _rewardInfoCell;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _cellRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _getImage;

		public float CellHeight => _cellRoot.rect.height;

		public bool IsGetEnable => _getImage.enabled;

		public void CreateCell(string purpose, int resourceBoxId, string title, bool isShowGetIcon)
		{
			if (resourceBoxId < 1)
			{
				return;
			}
			MasterResourceBox masterResourceBox = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterResourceBox(purpose, resourceBoxId);
			if (masterResourceBox == null || !masterResourceBox.IsExistDetails())
			{
				return;
			}
			if (masterResourceBox.resourceBoxType == "expand")
			{
				ResourceBoxDetail[] details = masterResourceBox.details;
				if (details.Length < 1)
				{
					return;
				}
				long num = 0L;
				while (true)
				{
					AddCell(details[(nint)num], title, isShowGetIcon);
					if (num + 1L >= details.Length)
					{
						break;
					}
					num++;
				}
			}
			else
			{
				AddCell(masterResourceBox, title, isShowGetIcon);
			}
		}

		public void CreateCell(string assetBundleName, string fileName, string description, string title, bool isShowGetIcon)
		{
			CloneCell().Setup(assetBundleName, fileName, description);
			InitializeCellView(title, isShowGetIcon);
		}

		public void CreateCell(UserResource resource, string title, bool isShowGetIcon, int quantity = 0)
		{
			UIPartsRewardListInfoCell uIPartsRewardListInfoCell = CloneCell();
			switch (resource.ResourceType)
			{
			case global::Sekai.Constants.ResourceType.bonds_honor:
				uIPartsRewardListInfoCell.Setup(resource, BondsUtility.GetBondHonorRewardName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonor(resource.resourceId), resource.resourceLevel));
				break;
			default:
				if (quantity >= 1)
				{
					uIPartsRewardListInfoCell.Setup(resource, quantity);
				}
				else
				{
					uIPartsRewardListInfoCell.Setup(resource);
				}
				break;
			case global::Sekai.Constants.ResourceType.bonds_honor_word:
				uIPartsRewardListInfoCell.Setup(resource, BondsUtility.GetBondHonorWordRewardName(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterBondsHonorWord(resource.resourceId)));
				break;
			}
			InitializeCellView(title, isShowGetIcon);
		}

		private void AddCell(ResourceBoxDetail detail, string title, bool isShowGetIcon)
		{
			CreateCell(new UserResource(detail), title, isShowGetIcon);
		}

		private void AddCell(MasterResourceBox box, string title, bool isShowGetIcon)
		{
			CloneCell().Setup(box);
			InitializeCellView(title, isShowGetIcon);
		}

		private UIPartsRewardListInfoCell CloneCell()
		{
			return global::CP.GameObjectUtility.Instantiate<UIPartsRewardListInfoCell>(_rewardInfoCell, _cellRoot);
		}

		private void InitializeCellView(string title, bool isShowGetIcon)
		{
			_titleText.SetText(title);
			_getImage.enabled = isShowGetIcon;
		}
	}
}
