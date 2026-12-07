using System;
using Sekai.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI.Dialog
{
	public class StoryIntroductionCommentListDialogCell : CommentListDialogCellBase
	{
		private const int contentCloseSizeMax = 552;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.ContentSizeFitter contentSizeFitter;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh cautionExistsSpoilerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton communityReportButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh communityReportButtonText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomScrollRect scrollRect;

		protected override void Awake()
		{
			base.Awake();
			scrollRect.OnBeginDragEvent = () =>
			{
				isDrag = true;
			};
			scrollRect.OnEndDragEvent = () =>
			{
				isDrag = false;
			};
		}

		public void SetupFavoriteCommentView()
		{
			bool? flag = null;
			SetupToggle(false);
			OnChangeToggleButton?.Invoke(obj: false);
		}

		public void ContentResize()
		{
			global::UnityEngine.Transform transform = this.contentSizeFitter.transform;
			global::UnityEngine.RectTransform rectTransform = ((transform is null) ? null : (transform as global::UnityEngine.RectTransform));
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			global::UnityEngine.Vector2 sizeDelta = rectTransform.sizeDelta;
			global::UnityEngine.UI.ContentSizeFitter contentSizeFitter = this.contentSizeFitter;
			if (sizeDelta.y > 552f)
			{
				contentSizeFitter.enabled = false;
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = sizeDelta.x,
					y = 552f
				};
			}
			else
			{
				contentSizeFitter.enabled = true;
			}
		}

		public void SetupOutlineView(string outline)
		{
			SetBodyText(outline);
			ContentResize();
		}

		protected override void SetupToggle(bool? toggleArrowStatus)
		{
			if (!isDrag)
			{
				base.SetupToggle(toggleArrowStatus);
			}
		}

		protected override void SetCommentToggle(bool isOpen)
		{
			if (isOpen)
			{
				SetupToggle(null);
			}
			base.SetCommentToggle(isOpen);
		}

		public void SetActiveCautionExistsSpoilerText(bool active)
		{
			cautionExistsSpoilerText?.gameObject.SetActive(active);
		}

		public void SetActiveCommunityReportButton(bool active)
		{
			communityReportButton.transform.parent.gameObject.SetActive(active);
		}

		public void SetOnClickCommunityReportButton(global::System.Action action)
		{
			communityReportButton.RemoveAllAndAddListener(action);
		}

		public void SetCommunityReportButtonText(string text)
		{
			communityReportButtonText.SetWordingKey(text);
		}

		public void SetEnableCommunityReportButton(bool enable)
		{
			communityReportButton.enabled = enable;
		}
	}
}
