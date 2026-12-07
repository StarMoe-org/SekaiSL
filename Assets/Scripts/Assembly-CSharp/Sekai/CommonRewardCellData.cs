using System;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class CommonRewardCellData : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh itemName;

		[global::UnityEngine.SerializeField]
		private UIPartsIcon icon;

		public void Setup(UserResource userResource, bool isDisplayQuantity)
		{
			UIPartsIcon uIPartsIcon = icon;
			if (uIPartsIcon is null)
			{
				throw new global::System.NullReferenceException();
			}
			uIPartsIcon.Setup(userResource, default(UIPartsIcon.IconSetting.Setting));
			string resourceName = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(userResource, useFreeJewelText: true);
			global::Sekai.UI.CustomTextMesh customTextMesh = itemName;
			string text;
			if (isDisplayQuantity)
			{
				object[] array = new object[2] { resourceName, null };
				object obj = userResource.quantity;
				if (obj != null)
				{
					array[1] = obj;
					text = WordingManager.GetFormat("WORD_MULTIPLE_ITEM_SPACE_FORMAT", array);
				}
				else
				{
					array[1] = obj;
					text = WordingManager.GetFormat("WORD_MULTIPLE_ITEM_SPACE_FORMAT", array);
				}
			}
			else
			{
				text = ((resourceName != null) ? resourceName : "");
			}
			customTextMesh.text = text;
		}
	}
}
