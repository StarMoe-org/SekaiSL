using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class BondResultExpCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon character1Icon;

		[global::UnityEngine.SerializeField]
		private UIPartsCharacterIcon character2Icon;

		

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject bondHideObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _notSettingCharacterTextObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _notSettingCharacter2IconObject;

		public void Setup(int character1Id, int character2Id, UpdateExpResult expResult, MasterBond bond)
		{
			if (character1Id != 0)
			{
				if (character2Id != 0)
				{
					character1Icon.SetGrayMask(bond == null);
					character2Icon.SetGrayMask(bond == null);
					bondHideObj.SetActive(bond == null);
					
					if (bond != null)
					{
						
					}
					character1Icon.Setup(character1Id, UIPartsCharacterIcon.Size.L);
					character2Icon.Setup(character2Id, UIPartsCharacterIcon.Size.L);
				}
				else
				{
					_notSettingCharacterTextObj.SetActive(value: true);
					_notSettingCharacter2IconObject.SetActive(value: true);
					bondHideObj.SetActive(value: false);
					
					character2Icon.Setup(0, UIPartsCharacterIcon.Size.L);
					character1Icon.Setup(character1Id, UIPartsCharacterIcon.Size.L);
					character2Icon.HideAssetBundleIconImage();
				}
				return;
			}
			throw new global::System.Exception("character1Id is 0");
		}
	}
}
