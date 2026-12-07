using Sekai.Constants;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class LiveCostumeInfoDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh costumeName;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform designerContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh designerName;

		public void Setup(MasterCostume3DShopItem item)
		{
			int headCostume3dId = item.headCostume3dId;
			MasterCostume3DDataModel costume3D;
			if (headCostume3dId != 0)
			{
				UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(new UserResource(headCostume3dId, "costume_3d", 1, 1), thumbnailRoot);
				costume3D = new MasterCostume3DDataModel(item.headCostume3dId);
			}
			else
			{
				costume3D = null;
			}
			int bodyCostume3dId = item.bodyCostume3dId;
			if (bodyCostume3dId != 0)
			{
				UIPartsThumbnail uIPartsThumbnail2 = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(new UserResource(bodyCostume3dId, "costume_3d", 1, 1), thumbnailRoot);
				costume3D = new MasterCostume3DDataModel(item.bodyCostume3dId);
			}
			string text = item.name;
			costumeName.text = text.Replace(" ", "\u00a0");
			SetupDesigner(costume3D);
		}

		public void Setup(MasterCostume3DDataModel costume3D, UnitType selectUnitType)
		{
			UserResource resource = new UserResource(costume3D.Id, global::Sekai.Constants.ResourceType.costume_3d, 1, 1);
			UnitType? unitType = null;
			unitType = selectUnitType;
			UIPartsThumbnail uIPartsThumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoot, UIPartsThumbnail.Size.L, new UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = unitType
			});
			costumeName.text = costume3D.Name;
			SetupDesigner(costume3D);
		}

		private void SetupDesigner(MasterCostume3DDataModel costume3D)
		{
			if (costume3D != null && !string.IsNullOrEmpty(costume3D.Designer))
			{
				designerContent.gameObject.SetActive(value: true);
				designerName.text = costume3D.Designer;
				return;
			}
			designerContent.gameObject.SetActive(value: false);
			global::UnityEngine.Transform transform = windowObject.transform;
			global::UnityEngine.Vector2 sizeDelta = (transform as global::UnityEngine.RectTransform).sizeDelta;
			((global::UnityEngine.RectTransform)transform).sizeDelta = new global::UnityEngine.Vector2
			{
				x = sizeDelta.x,
				y = 562f
			};
		}
	}
}
