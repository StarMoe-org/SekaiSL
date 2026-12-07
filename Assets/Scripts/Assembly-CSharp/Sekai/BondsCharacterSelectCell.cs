using UnityEngine;

namespace Sekai
{
	public class BondsCharacterSelectCell : CharacterSelectCellBase
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject bondsStatusObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject disableMaskObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObj;

		[global::UnityEngine.SerializeField]
		private BondsExpGauge bondsInfo;

		public bool IsEnable
		{
			get
			{
				return !disableMaskObj.activeSelf;
			}
			set
			{
				disableMaskObj.SetActive(!value);
			}
		}

		public bool IsSelected
		{
			get
			{
				return selectedObj.activeSelf;
			}
			set
			{
				selectedObj.SetActive(value);
			}
		}

		public bool IsShowStatus
		{
			get
			{
				return bondsStatusObj.activeSelf;
			}
			set
			{
				bondsStatusObj.SetActive(value);
			}
		}

		public bool IsClickable
		{
			get
			{
				return button.enabled;
			}
			set
			{
				button.enabled = value;
			}
		}

		public override void Setup(MasterGameCharacter master, int index)
		{
			base.index = index;
			SetupCharacterInfo(master, ImageSize.M, showsLogo: true);
			disableMaskObj.SetActive(value: false);
			button.enabled = true;
			bondsStatusObj.SetActive(value: false);
			selectedObj.SetActive(value: false);
			unitLogoPlateLoader.gameObject.SetActive(value: true);
		}

		public void ShowMainCharacterCell()
		{
			disableMaskObj.SetActive(value: false);
			button.enabled = true;
			bondsStatusObj.SetActive(value: false);
			selectedObj.SetActive(value: false);
			unitLogoPlateLoader.gameObject.SetActive(value: true);
		}

		public void ShowPartnerCharacterCell(int partnerCharacterId)
		{
			int id = master.id;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (id == partnerCharacterId)
			{
				disableMaskObj.SetActive(value: false);
				button.enabled = true;
				bondsStatusObj.SetActive(value: false);
				gameObject = selectedObj;
				active = true;
			}
			else
			{
				MasterBond masterBond = BondsUtility.FindMasterBondPair(id, partnerCharacterId);
				global::UnityEngine.GameObject gameObject2 = disableMaskObj;
				if (masterBond != null)
				{
					gameObject2.SetActive(value: false);
					button.enabled = true;
					bondsStatusObj.SetActive(value: true);
					selectedObj.SetActive(value: false);
					unitLogoPlateLoader.gameObject.SetActive(value: false);
					UserBonds userBond = BondsUtility.GetUserBond(masterBond.groupId);
					BondsExpGauge bondsExpGauge = bondsInfo;
					int rank;
					int exp;
					if (userBond != null)
					{
						rank = userBond.rank;
						exp = userBond.exp;
					}
					else
					{
						rank = 1;
						exp = 0;
					}
					bondsExpGauge.Setup(rank, exp);
					return;
				}
				gameObject2.SetActive(value: true);
				button.enabled = false;
				bondsStatusObj.SetActive(value: false);
				gameObject = selectedObj;
				active = false;
			}
			gameObject.SetActive(active);
			unitLogoPlateLoader.gameObject.SetActive(value: false);
		}
	}
}
