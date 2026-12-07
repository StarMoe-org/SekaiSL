using Sekai.UI;
using Sekai.Utility;
using UnityEngine;
using uPalette.Generated;

namespace Sekai
{
	public class UserResourcePriceCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh amount;

		private UIPartsThumbnail thumbnail;

		private int current;

		private int require;

		public bool IsValid { get; private set; }

		public void Setup(UserResource userResource)
		{
			int haveQuantity = global::Sekai.Utility.UserDataUtility.GetHaveQuantity(userResource);
			global::UnityEngine.Transform transform = thumbnailRoot;
			int quantity = userResource.quantity;
			thumbnail = global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(userResource, transform);
			thumbnail.Stretch();
			thumbnail.VisibleInnerText = true;
			(thumbnail as UIPartsItemThumbnail).Interactable = true;
			IsValid = haveQuantity >= quantity;
			string colorCode = PaletteUtility.GetColorCode((haveQuantity >= quantity) ? global::uPalette.Generated.ColorEntry.text_wh : global::uPalette.Generated.ColorEntry.text_rd);
			thumbnail.Enabled = true;
			amount.SetText(string.Format("<color={0}>{1}</color>", colorCode, haveQuantity, quantity));
		}
	}
}
