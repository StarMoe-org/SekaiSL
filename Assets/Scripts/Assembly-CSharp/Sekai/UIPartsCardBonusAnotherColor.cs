using System;
using System.Collections.Generic;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsCardBonusAnotherColor : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private IconLayout anotherContentView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton anotherColorInfoButton;

		private global::System.Action<int> onClickAnotherColorInfo;

		private int cardId;

		public void Setup(int cardId, int gameCharacterId, int costume3dGroupId, int colorId, global::System.Action<int> onClickAnotherColorInfo)
		{
			int cardId2 = cardId;
			this.cardId = cardId;
			anotherColorInfoButton.RemoveAllAndAddListener(() =>
			{
				onClickAnotherColorInfo?.Invoke(cardId2);
			});
			global::System.Collections.Generic.List<global::Sekai.MasterCostume3D> masterCostume3DList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCostume3DList(costume3dGroupId, gameCharacterId, "body");
			global::System.Collections.Generic.List<global::Sekai.IconLayout.IconData> list = new global::System.Collections.Generic.List<global::Sekai.IconLayout.IconData>();
			global::System.Collections.Generic.List<global::Sekai.MasterCostume3D>.Enumerator enumerator = masterCostume3DList.GetEnumerator();
			UIPartsIcon.IconSetting.Setting value = default;
			try
			{
				while (enumerator.MoveNext())
				{
					MasterCostume3D current = enumerator.Current;
					if (current.colorId != colorId)
					{
						UserResource resource = new UserResource(current.id, "costume_3d", 1, 1);
						value = new UIPartsIcon.IconSetting.Setting(visibleInnerText: false, new global::UnityEngine.Vector2
						{
							y = 8f
						}, -4);
						string colorName = current.colorName;
						UIPartsIcon.IconSetting.Setting? setting = null;
						list.Add(new IconLayout.IconData(resource, colorName, value));
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			anotherContentView.SetIcon(list.ToArray());
		}
	}
}
