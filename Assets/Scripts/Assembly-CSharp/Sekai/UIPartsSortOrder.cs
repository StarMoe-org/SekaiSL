using System;
using CP;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::Sekai.UI.CustomButton))]
	public class UIPartsSortOrder : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage ascImage;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomImage descImage;

		private global::System.Action<global::Sekai.SortOrderBy> onChangeSortOrderBy;

		private global::Sekai.UI.CustomButton button;

		public SortOrderBy SortOrderBy { get; private set; }

		public void Initialize(global::System.Action<global::Sekai.SortOrderBy> onChangeSortOrderBy)
		{
			this.onChangeSortOrderBy = onChangeSortOrderBy;
			_button.RemoveAllAndAddListener(OnClickSortOrderBy);
		}

		public void Setup(SortOrderBy initOrder, global::System.Action<global::Sekai.SortOrderBy> onChangeSortOrderBy)
		{
			this.onChangeSortOrderBy = onChangeSortOrderBy;
			SortOrderBy = initOrder;
			try
			{
				SetupButton();
				UpdateSortOrder();
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		private void SetupButton()
		{
			button = GetComponent<global::Sekai.UI.CustomButton>();
			button.RemoveAllAndAddListener(OnClickSortOrderBy);
		}

		public void SetSortOrder(SortOrderBy sortOrder)
		{
			SortOrderBy = sortOrder;
			UpdateSortOrder();
		}

		public void EnableClick()
		{
			_button.interactable = true;
		}

		public void DisableClick()
		{
			_button.interactable = false;
		}

		private void UpdateSortOrder()
		{
			global::Sekai.UI.CustomImage customImage;
			bool flag;
			switch (SortOrderBy)
			{
			default:
				return;
			case SortOrderBy.Asc:
				ascImage.enabled = true;
				customImage = descImage;
				flag = false;
				break;
			case SortOrderBy.Desc:
				ascImage.enabled = false;
				customImage = descImage;
				flag = true;
				break;
			}
			customImage.enabled = flag;
		}

		private void OnClickSortOrderBy()
		{
			switch (SortOrderBy)
			{
			case SortOrderBy.Desc:
				SortOrderBy = SortOrderBy.Asc;
				break;
			case SortOrderBy.Asc:
				SortOrderBy = SortOrderBy.Desc;
				break;
			}
			UpdateSortOrder();
			onChangeSortOrderBy?.Invoke(SortOrderBy);
		}

		public void SetIntractable(bool interactable)
		{
			button.interactable = interactable;
		}
	}
}
