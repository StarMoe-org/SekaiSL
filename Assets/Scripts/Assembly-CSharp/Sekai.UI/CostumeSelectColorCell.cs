using System;
using CP;
using Sekai.Constants;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.UI
{
	public class CostumeSelectColorCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public global::Sekai.MasterCostume3DDataModel MasterData { get; set; }

			public global::Sekai.UserCostume3DStatus UserData { get; set; }

			public bool IsSelected { get; set; }

			public bool IsLocked { get; set; }

			public global::System.Action<global::Sekai.UI.CostumeSelectColorCell.ViewData> OnClick { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject unreleasedObject;

		[global::UnityEngine.SerializeField]
		private CustomButton button;

		[global::UnityEngine.SerializeField]
		private UIPartsReleaseConditionsBalloon releaseConditionsBalloon;

		private ViewData viewData;

		

		public void Refresh()
		{
			ViewData viewData = this.viewData;
			selectedObject.SetActive(viewData.IsSelected);
		}

		private void OnClickInnerCell()
		{
			ViewData viewData = this.viewData;
			if (viewData.IsLocked)
			{
				(global::Sekai.CostumeReleaseConditionType, string) releaseCondition = global::Sekai.CostumeUtility.GetReleaseCondition(viewData.MasterData, viewData.UserData);
				UIPartsReleaseConditionsBalloon.ViewData viewData2 = new UIPartsReleaseConditionsBalloon.ViewData(onTransition: (releaseCondition.Item1 == global::Sekai.CostumeReleaseConditionType.CostumeShop) ? new global::System.Action(global::Sekai.Utility.ScreenUtility.ToCostumeShop) : null, description: releaseCondition.Item2);
				releaseConditionsBalloon.Setup(viewData2);
				viewData = this.viewData;
			}
			global::CP.SystemUtility.SafeCallback(viewData.OnClick, viewData);
		}
	}
}
