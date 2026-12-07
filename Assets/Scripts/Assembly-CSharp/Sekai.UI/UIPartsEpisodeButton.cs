using System;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai.UI
{
	public class UIPartsEpisodeButton : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public string Title { get; }

			public bool IsLocked { get; }

			public bool ShowsBalloon { get; }

			public bool ShowsBadge { get; }

			public bool IsSkipped { get; }

			public global::System.Action OnClickCallback { get; }

			public ViewData(string title, bool isLocked, bool showsBalloon, bool showsBadge, bool isSkipped, global::System.Action onClickCallback)
			{
				Title = title;
				OnClickCallback = onClickCallback;
				IsLocked = isLocked;
				ShowsBalloon = showsBalloon;
				ShowsBadge = showsBadge;
				IsSkipped = isSkipped;
			}
		}

		[global::UnityEngine.SerializeField]
		private CustomButton rootButton;

		[global::UnityEngine.SerializeField]
		private CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject balloonObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject lockObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject badgeObj;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject skipObj;

		public void SetActive(bool active, bool enableButton)
		{
			if (rootButton.gameObject.activeSelf != active)
			{
				rootButton.gameObject.SetActive(active);
			}
			rootButton.enabled = enableButton;
		}

		public void Setup(ViewData viewData)
		{
			CustomTextMesh customTextMesh = nameText;
			if (!customTextMesh.UseWordingKey)
			{
				customTextMesh.SetText(viewData.Title);
			}
			bool activeSelf = lockObj.activeSelf;
			bool isLocked = viewData.IsLocked;
			if (activeSelf != isLocked)
			{
				lockObj.SetActive(isLocked);
			}
			bool activeSelf2 = balloonObj.activeSelf;
			bool showsBalloon = viewData.ShowsBalloon;
			if (activeSelf2 != showsBalloon)
			{
				balloonObj.SetActive(showsBalloon);
			}
			bool activeSelf3 = badgeObj.activeSelf;
			ViewData viewData2 = viewData;
			bool showsBadge = viewData2.ShowsBadge;
			if (activeSelf3 != showsBadge)
			{
				badgeObj.SetActive(showsBadge);
				viewData2 = viewData;
			}
			skipObj.SetActive(viewData2.IsSkipped);
			rootButton.RemoveAllAndAddListener(() =>
			{
				viewData.OnClickCallback?.Invoke();
			});
		}

		public void SetActiveSkipBalloon(bool active)
		{
			skipObj.SetActive(active);
		}
	}
}
