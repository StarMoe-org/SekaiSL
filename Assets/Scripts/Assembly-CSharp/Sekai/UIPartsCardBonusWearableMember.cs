using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIPartsCardBonusWearableMember : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.LayoutGroup _charaIconLayoutGroup;

		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon _charaIconPrefab;

		[global::UnityEngine.SerializeField]
		private CostumeWearableInfo wearableInfo;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton wearableMemberInfoButton;

		public void Setup(int cardId, int gameCharacterId, global::System.Action<int> onClickWearableMemberInfo)
		{
			wearableMemberInfoButton.RemoveAllAndAddListener(() =>
			{
				onClickWearableMemberInfo?.Invoke(cardId);
			});
			MasterGameCharacter masterCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(gameCharacterId);
			global::System.Linq.IOrderedEnumerable<int> collection = from id in (from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterList()
					where x.CostumeType == masterCharacter.CostumeType
					select x.id).Distinct()
				orderby id
				select id;
			global::System.Collections.Generic.List<int> wearableCharacters = CostumeUtility.GetWearableCharacters(cardId);
			if (wearableCharacters != null)
			{
				if (!new global::System.Collections.Generic.HashSet<int>(wearableCharacters).SetEquals(new global::System.Collections.Generic.HashSet<int>(collection)))
				{
					SetWearableInfoVisible(visible: false);
					GenerateCharacterIcons(wearableCharacters);
					return;
				}
				SetWearableInfoVisible(visible: true);
				MasterGameCharacter masterGameCharacter = masterCharacter;
				wearableInfo.Setup(masterGameCharacter.CostumeType);
				ClearCharacterIcons();
			}
			else
			{
				SetWearableInfoVisible(visible: false);
				GenerateCharacterIcons(wearableCharacters);
			}
		}

		private void SetWearableInfoVisible(bool visible)
		{
			if (wearableInfo == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "wearableInfo is null.");
			}
			else
			{
				wearableInfo.gameObject.SetActive(visible);
			}
		}

		private void ClearCharacterIcons()
		{
			if (_charaIconLayoutGroup == null)
			{
				global::CP.LogUtility.LogError((global::CP.LogFilterType)0, "_charaIconLayoutGroup is null.");
			}
			else
			{
				_charaIconLayoutGroup.transform.DestroyAllChildren();
			}
		}

		private void GenerateCharacterIcons(global::System.Collections.Generic.IEnumerable<int> characterIds)
		{
			ClearCharacterIcons();
			foreach (int characterId in characterIds)
			{
				UIPartsCharacterIcon uIPartsCharacterIcon = UnityEngine.Object.Instantiate(_charaIconPrefab, _charaIconLayoutGroup.transform);
				uIPartsCharacterIcon.CharacterId = characterId;
				uIPartsCharacterIcon.UpdateIcon();
				uIPartsCharacterIcon.UpdateSize();
			}
		}
	}
}
