using System;
using CP;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Button))]
	public class SortDirectionButton : global::UnityEngine.MonoBehaviour
	{
		public enum OrderType
		{
			Ascending,
			Descending
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Button button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject upIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject downIcon;

		private OrderType currentOrder;

		public global::System.Action<global::Sekai.SortDirectionButton.OrderType> onChangeOrder;

		public bool IsIntractable { get; set; }

		public OrderType CurrentOrder
		{
			get
			{
				return currentOrder;
			}
			set
			{
				if (currentOrder != value)
				{
					currentOrder = value;
					OnChangeOrder();
				}
			}
		}

		private void OnChangeOrder()
		{
			UpdateIcon();
			global::CP.SystemUtility.SafeCallback(onChangeOrder, currentOrder);
		}

		private void UpdateIcon()
		{
			upIcon.SetActive(currentOrder == OrderType.Ascending);
			downIcon.SetActive(currentOrder == OrderType.Descending);
		}

		private void Awake()
		{
			currentOrder = OrderType.Ascending;
			IsIntractable = true;
			UpdateIcon();
			button.onClick.AddListener(() =>
			{
				if (IsIntractable)
				{
					currentOrder = (OrderType)(((currentOrder != OrderType.Descending) ? 1 : 0) & 1);
					OnChangeOrder();
				}
			});
		}

		private void OnDestroy()
		{
			button.onClick.RemoveAllListeners();
			onChangeOrder = null;
		}
	}
}
