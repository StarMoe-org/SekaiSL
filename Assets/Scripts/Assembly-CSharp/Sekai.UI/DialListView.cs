using System;
using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	public class DialListView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private ListViewItem listViewItemPrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform contentRoot;

		[global::UnityEngine.SerializeField]
		private bool isClockwise = true;

		[global::UnityEngine.SerializeField]
		private float interval = 45f;

		[global::UnityEngine.SerializeField]
		private float radius = 200f;

		[global::UnityEngine.SerializeField]
		private float startAngle;

		private global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> listViewItems = new global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem>();

		public global::System.Action<global::Sekai.UI.ListViewItem> OnInstantiate { get; set; }

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCell { get; set; }

		public bool IsClockwise => isClockwise;

		public float Interval => interval;

		public float Radius => radius;

		public global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> Items => listViewItems;

		public void CreateViewItem(int dataNum)
		{
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			int count = list.Count;
			if (count != 0)
			{
				if (count == dataNum)
				{
					if (dataNum >= 1)
					{
						int num = 0;
						while (true)
						{
							if (!list[num].gameObject.activeSelf)
							{
								listViewItems[num].gameObject.SetActive(value: true);
							}
							if (dataNum + -1 == num)
							{
								break;
							}
							list = listViewItems;
							num++;
						}
					}
				}
				else if (count < dataNum)
				{
					if (dataNum >= 1)
					{
						int num2 = 0;
						while (true)
						{
							if (num2 < count)
							{
								if (!list[num2].gameObject.activeSelf)
								{
									listViewItems[num2].gameObject.SetActive(value: true);
								}
							}
							else
							{
								list.Add(global::CP.GameObjectUtility.Instantiate(listViewItemPrefab.gameObject, contentRoot).GetComponent<ListViewItem>());
								OnInstantiateCallback(listViewItems[num2]);
							}
							if (dataNum + -1 == num2)
							{
								break;
							}
							list = listViewItems;
							num2++;
						}
					}
				}
				else
				{
					if (dataNum >= 1)
					{
						int num3 = 0;
						while (true)
						{
							if (!list[num3].gameObject.activeSelf)
							{
								listViewItems[num3].gameObject.SetActive(value: true);
							}
							if (dataNum + -1 == num3)
							{
								break;
							}
							list = listViewItems;
							num3++;
						}
					}
					if (count > dataNum)
					{
						int num4 = dataNum;
						while (true)
						{
							if (listViewItems[num4].gameObject.activeSelf)
							{
								listViewItems[num4].gameObject.SetActive(value: false);
							}
							if (count == num4 + 1)
							{
								break;
							}
							num4++;
						}
					}
				}
			}
			else if (dataNum >= 1)
			{
				ListViewItem listViewItem = listViewItemPrefab;
				int num5 = 0;
				while (true)
				{
					list.Add(global::CP.GameObjectUtility.Instantiate(listViewItem.gameObject, contentRoot).GetComponent<ListViewItem>());
					OnInstantiateCallback(listViewItems[num5]);
					if (dataNum + -1 == num5)
					{
						break;
					}
					listViewItem = listViewItemPrefab;
					list = listViewItems;
					num5++;
				}
			}
			RefreshListViewItemAll();
		}

		private void OnInstantiateCallback(ListViewItem listViewItem)
		{
			global::CP.SystemUtility.SafeCallback(OnInstantiate, listViewItem);
		}

		private void OnCreateCellCallback(ListViewItem listViewItem, int dataIndex)
		{
			global::CP.SystemUtility.SafeCallback(OnCreateCell, listViewItem, dataIndex);
		}

		private void RefreshListViewItemAll()
		{
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num].gameObject.activeSelf)
				{
					SetListViewItem(listViewItems[num], num);
				}
				list = listViewItems;
			}
		}

		private void SetListViewItem(ListViewItem listViewItem, int dataIndex)
		{
			global::UnityEngine.Transform transform = listViewItem.transform;
			if (transform is not null && transform is global::UnityEngine.RectTransform)
			{
				global::UnityEngine.RectTransform rectTransform = transform as global::UnityEngine.RectTransform;
				rectTransform.anchoredPosition = GetItemPosition(dataIndex);
				global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
				listViewItem.SettingAnchoredPosition = new global::UnityEngine.Vector3
				{
					x = anchoredPosition.x,
					y = anchoredPosition.y
				};
				listViewItem.SetData(dataIndex);
				OnCreateCellCallback(listViewItem, dataIndex);
				return;
			}
			global::UnityEngine.Vector2 itemPosition = GetItemPosition(dataIndex);
			throw new global::System.NullReferenceException();
		}

		public float CalcAngle(int index)
		{
			float num = interval;
			float num2 = startAngle;
			return isClockwise ? (-(num2 + num * (float)index)) : (num2 + num * (float)index);
		}

		private global::UnityEngine.Vector2 GetItemPosition(int index, float rate = 1f)
		{
			float num = interval;
			float num2 = startAngle;
			bool flag = isClockwise;
			global::UnityEngine.Quaternion quaternion = global::UnityEngine.Quaternion.Euler(0f, 0f, flag ? (-(num2 + num * (float)index)) : (num2 + num * (float)index));
			float x = global::UnityEngine.Vector2.up.x;
			float y = global::UnityEngine.Vector2.up.y;
			global::UnityEngine.Vector3 vector = quaternion * new global::UnityEngine.Vector3
			{
				x = x,
				y = y
			};
			float num3 = radius;
			return new global::UnityEngine.Vector2
			{
				x = vector.x * num3 * rate,
				y = vector.y * num3 * rate
			};
		}

		private void SetItemPosition(int index, float rate = 1f)
		{
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			if ((uint)index >> 31 << 31 == 0 && list.Count > index)
			{
				SetItemPositionForced(index, GetItemPosition(index, rate));
				(listViewItems[index].transform as global::UnityEngine.RectTransform).localScale = new global::UnityEngine.Vector3
				{
					x = rate,
					y = rate,
					z = 1f
				};
			}
		}

		public void SetItemPositionAll(float rate)
		{
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			for (int num = 0; num < list.Count; num++)
			{
				SetItemPosition(num, rate);
				list = listViewItems;
			}
		}

		private void OnValidate()
		{
			SetItemPositionAll(1f);
		}

		public void SetItemPositionForced(int index, global::UnityEngine.Vector2 anchoredPosition)
		{
			global::System.Collections.Generic.List<global::Sekai.UI.ListViewItem> list = listViewItems;
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			if ((uint)index >> 31 << 31 == 0 && list.Count > index)
			{
				ListViewItem listViewItem = list[index];
				global::UnityEngine.Transform transform = listViewItem.transform;
				(transform as global::UnityEngine.RectTransform).anchoredPosition = anchoredPosition;
				global::UnityEngine.Vector2 anchoredPosition2 = ((global::UnityEngine.RectTransform)transform).anchoredPosition;
				listViewItem.SettingAnchoredPosition = new global::UnityEngine.Vector3
				{
					x = anchoredPosition2.x,
					y = anchoredPosition2.y
				};
			}
		}
	}
}
