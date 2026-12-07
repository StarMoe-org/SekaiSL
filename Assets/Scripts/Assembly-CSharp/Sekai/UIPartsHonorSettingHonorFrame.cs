using System;
using UnityEngine;

namespace Sekai
{
	public class UIPartsHonorSettingHonorFrame : UIPartsHonorSettingCellBase<UIPartsHonorSettingHonorFrame>
	{
		public MasterHonor honor;

		public UserHonor userHonor;

		

		

		protected override void ShowReleaseInfoDialog()
		{
			
		}

		

		public override void SetScale(UIPartsHonorImage.Size sizeType)
		{
			global::UnityEngine.RectTransform rectTransform = contentRect;
			float x = global::UnityEngine.Vector3.one.x;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			
			
		}
	}
}
