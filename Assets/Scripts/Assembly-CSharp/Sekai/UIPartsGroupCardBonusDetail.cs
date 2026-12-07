using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Constants;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsGroupCardBonusDetail : global::UnityEngine.MonoBehaviour
	{
		

		[global::UnityEngine.SerializeField]
		private UIPartsCardBonusAnotherColor anotherColor;

		[global::UnityEngine.SerializeField]
		private UIPartsCardBonusWearableMember warelableMember;

		[global::UnityEngine.SerializeField]
		private UIPartsCardBonusAnotherCut anotherCutIn;

		[global::UnityEngine.SerializeField]
		private UIPartsCardBonusCardExtra[] avatarAccessories;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh situationName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh characterName;

		public void Setup(int cardId, global::System.Action<int> onClickAnotherColorInfo, global::System.Action<int, global::Sekai.MasterCostume3D> onClickHairPartInfo, global::System.Action<int> onClickWearableMemberInfo, global::System.Action<global::Sekai.MasterAnother3dmvCutIn> onClickAnotherCut, ResourceBoxDetail[] cardExtraResources)
		{
			MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(cardId);
			global::System.Collections.Generic.List<global::Sekai.MasterCardCostume3D> masterCardCostume3DList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCardCostume3DList(masterCard.id);
			MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
			MasterAnother3dmvCutIn masterAnother3dmvCutIn = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetAnother3DMVCutInsByCardId(masterCard.id).FirstOrDefault();
			bool flag;
			if (masterCardCostume3DList != null)
			{
				flag = masterCardCostume3DList.Any();
				if (masterAnother3dmvCutIn == null)
				{
					goto IL_010c;
				}
			}
			else
			{
				if (masterAnother3dmvCutIn == null)
				{
					flag = false;
					goto IL_010c;
				}
				flag = false;
			}
			goto IL_0160;
			IL_010c:
			if (!(flag || !cardExtraResources.IsNullOrEmpty()))
			{
				gameObject.SetActive(value: false);
				return;
			}
			IL_0160:
			situationName.text = masterCard.prefix;
			characterName.text = masterGameCharacter.FullName;
			SetupAnotherCutInUIParts(masterAnother3dmvCutIn, masterGameCharacter.FullName, onClickAnotherCut);
			SetupAvatarAccessoryUIParts(cardExtraResources);
			
			anotherColor.gameObject.SetActive(flag);
			warelableMember.gameObject.SetActive(flag);
			if (flag)
			{
				
				
				
				warelableMember.Setup(masterCard.id, masterGameCharacter.id, onClickWearableMemberInfo);
			}
		}

		private void SetupAnotherCutInUIParts(MasterAnother3dmvCutIn anotherCutInMaster, string fullName, global::System.Action<global::Sekai.MasterAnother3dmvCutIn> onClickAnotherCut)
		{
			UIPartsCardBonusAnotherCut uIPartsCardBonusAnotherCut = anotherCutIn;
			global::UnityEngine.GameObject gameObject;
			bool active;
			if (anotherCutInMaster != null)
			{
				uIPartsCardBonusAnotherCut.Setup(anotherCutInMaster, fullName, onClickAnotherCut);
				gameObject = anotherCutIn.gameObject;
				active = true;
			}
			else
			{
				gameObject = uIPartsCardBonusAnotherCut.gameObject;
				active = false;
			}
			gameObject.SetActive(active);
		}

		private void SetupAvatarAccessoryUIParts(ResourceBoxDetail[] cardExtraResources)
		{
			UIPartsCardBonusCardExtra[] array = avatarAccessories;
			if (array.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					array[(nint)num].gameObject.SetActive(value: false);
					if (num2 + 1 >= array.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			if (cardExtraResources.IsNullOrEmpty())
			{
				return;
			}
			ResourceBoxDetail[] array2 = cardExtraResources.OrderBy((ResourceBoxDetail x) =>
			{
				global::Sekai.Constants.ResourceType resourceType = x.ResourceType;
				if (resourceType != global::Sekai.Constants.ResourceType.stamp)
				{
					int result;
					switch (resourceType)
					{
					case global::Sekai.Constants.ResourceType.avatar_accessory:
						return 0;
					case global::Sekai.Constants.ResourceType.custom_profile_collection_resource:
						result = 2;
						break;
					default:
						result = 3;
						break;
					}
					return result;
				}
				return 1;
			}).ToArray();
			UIPartsCardBonusCardExtra[] array3 = avatarAccessories;
			int num3 = array2.Length;
			int num4 = array3.Length;
			if (((num3 >= num4) ? num4 : num3) < 1)
			{
				return;
			}
			int num5 = 0;
			long num6 = 0L;
			while (true)
			{
				if ((uint)num5 >= (uint)array3.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num5 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				UIPartsCardBonusCardExtra uIPartsCardBonusCardExtra = array3[(nint)num6];
				if (uIPartsCardBonusCardExtra is null)
				{
					throw new global::System.NullReferenceException();
				}
				uIPartsCardBonusCardExtra.Setup(array2[(nint)num6]);
				uIPartsCardBonusCardExtra.gameObject.SetActive(value: true);
				if (((num3 >= num4) ? num4 : num3) == num5 + 1)
				{
					break;
				}
				array3 = avatarAccessories;
				num6 = (uint)(num5 + 1);
				num5++;
			}
		}
	}
}
