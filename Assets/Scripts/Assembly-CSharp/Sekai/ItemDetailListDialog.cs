using System.Collections.Generic;
using System.Linq;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class ItemDetailListDialog : Common1ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private FixedSizeReuseScroller scroller;

		private global::System.Collections.Generic.List<global::Sekai.UserResource> userResourceList;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect scrollRect;

		protected override void OnFinishOpenAnimation()
		{
			base.OnFinishOpenAnimation();
			scrollRect.movementType = global::UnityEngine.UI.ScrollRect.MovementType.Elastic;
		}

		protected override void Awake()
		{
			base.Awake();
			scroller.onUpdateItem.AddListener((int dataIndex, int itemIndex, global::UnityEngine.GameObject obj) =>
			{
				UserResource resource = userResourceList[dataIndex];
				obj.GetComponent<ItemDetailContent>().Setup(resource);
			});
		}

		public void Setup(MasterResourceBox masterResourceBox)
		{
			userResourceList = masterResourceBox.details.Select((ResourceBoxDetail detail) => new UserResource(detail)).ToList();
			positiveButton.RemoveAllAndAddListener(Close);
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = userResourceList;
			scroller.Refresh(list.Count);
			scrollRect.movementType = global::UnityEngine.UI.ScrollRect.MovementType.Clamped;
		}

		public void SetupScroller()
		{
			scroller.SetupPoolItems();
		}
	}
}
