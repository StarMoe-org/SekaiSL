using System;
using UnityEngine;

namespace Sekai.UI
{
	public class PresentHistoryCell : ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private PresentCellView view;

		private global::System.Action<string> onClickReceiveAction;

		public virtual void Initialize()
		{
		}

		public void Setup(global::Sekai.UserPresentHistoryData userPresentHistory)
		{
			view.SetThumbnail(userPresentHistory.UserResource);
			global::Sekai.UserResource userResource = userPresentHistory.UserResource;
			string number = ((userResource.quantity <= 1) ? "" : ("x " + userResource.quantity));
			view.SetName(userPresentHistory.UserResource, number);
			PresentCellView presentCellView = view;
			string reason = userPresentHistory.reason;
			presentCellView.SetExplanation((reason != null) ? reason : "");
			global::System.DateTime receiveDate = userPresentHistory.ReceiveDate;
			PresentCellView presentCellView2 = view;
			string text = $"{receiveDate:MM/dd HH:mm}";
			presentCellView2.SetReceiveDate((text != null) ? text : "");
		}
	}
}
