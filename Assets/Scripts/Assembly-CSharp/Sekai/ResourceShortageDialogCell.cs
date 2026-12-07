using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class ResourceShortageDialogCell : global::Sekai.UI.ListViewItem
	{
		public class CellData
		{
			public UserResource UserResource { get; private set; }

			public int Quantity { get; private set; }

			public CellData(UserResource userResource, int quantity)
			{
				UserResource = userResource;
				Quantity = quantity;
			}
		}

		[global::UnityEngine.SerializeField]
		private UIPartsItemThumbnail _thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _shortageText;

		public void Setup(CellData data)
		{
			_thumbnail.Setup(data.UserResource);
			_thumbnail.VisibleInnerText = false;
			UserResource userResource = data.UserResource;
			_nameText.SetText(global::Sekai.Utility.UserResourceUtility.GetResourceName(userResource));
			global::Sekai.UI.CustomTextMesh shortageText = _shortageText;
			int quantity = data.Quantity;
			shortageText.SetText(((quantity < 0) ? (-quantity) : quantity).ToString());
		}
	}
}
