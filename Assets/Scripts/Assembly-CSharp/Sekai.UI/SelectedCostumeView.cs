using Sekai.Constants;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class SelectedCostumeView : global::UnityEngine.MonoBehaviour
	{
		public class ViewModel
		{
			public int BodyId;

			public int AccessoryId;

			public int HairId;

			public global::Sekai.UnitType SelectUnitType;
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform bodyThumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform accessoryThumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform hairThumbnailRoot;

		public void SetUp(ViewModel viewModel)
		{
			global::Sekai.UnitType selectUnitType = viewModel.SelectUnitType;
			SetThumbnail(viewModel.BodyId, selectUnitType, bodyThumbnailRoot);
			SetThumbnail(viewModel.AccessoryId, selectUnitType, accessoryThumbnailRoot);
			SetThumbnail(viewModel.HairId, selectUnitType, hairThumbnailRoot);
		}

		private void SetThumbnail(int id, global::Sekai.UnitType selectUnitType, global::UnityEngine.Transform root)
		{
			global::Sekai.UserResource resource = new global::Sekai.UserResource(id, global::Sekai.Constants.ResourceType.costume_3d, 1, 1);
			global::Sekai.UnitType? unitType = null;
			unitType = selectUnitType;
			global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, root, global::Sekai.UIPartsThumbnail.Size.Manual, new global::Sekai.UserResourceFactory.ResourceSetting.Setting
			{
				CostumeModelUnit = unitType
			}).Stretch();
		}
	}
}
