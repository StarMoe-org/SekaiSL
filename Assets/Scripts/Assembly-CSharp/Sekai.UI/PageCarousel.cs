using System.Collections.Generic;
using CP;
using UnityEngine;

namespace Sekai.UI
{
	public class PageCarousel : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject dotBasePrefab;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject dotSelectedPrefab;

		[global::UnityEngine.SerializeField]
		private float spacing = 24f;

		private global::UnityEngine.Transform root;

		private PageChanger pageChanger;

		private global::System.Collections.Generic.List<global::UnityEngine.GameObject> dotObjectList = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();

		private global::UnityEngine.GameObject selectedObject;

		public void Setup(PageChanger pageChanger)
		{
			this.pageChanger = pageChanger;
			Clear();
			Create(pageChanger.PageNum);
		}

		public void Setup(int itemCount, int defaultIndex)
		{
			Clear();
			Create(itemCount);
			ChangeCell(defaultIndex);
		}

		private void Clear()
		{
			if (root != null)
			{
				global::UnityEngine.Object.Destroy(root.gameObject);
			}
			root = new global::UnityEngine.GameObject("root").transform;
			root.SetParent(transform);
			root.localPosition = global::UnityEngine.Vector3.zero;
			root.localScale = global::UnityEngine.Vector3.one;
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = dotObjectList;
			int count = list.Count;
			list.Clear();
		}

		private void Create(int itemCount)
		{
			if (itemCount >= 1)
			{
				int num = itemCount + -1;
				float num2 = (float)(num & ~((int)((uint)num >> 31 << 31) >> 31)) * spacing * -0.5f;
				int num3 = itemCount;
				while (true)
				{
					global::UnityEngine.GameObject gameObject = global::CP.GameObjectUtility.Instantiate(dotBasePrefab, root);
					global::UnityEngine.Transform transform = gameObject.transform;
					float y = global::UnityEngine.Vector3.right.y;
					float z = global::UnityEngine.Vector3.right.z;
					float x = global::UnityEngine.Vector3.right.x;
					transform.localPosition = new global::UnityEngine.Vector3
					{
						x = num2 * x,
						y = num2 * y,
						z = num2 * z
					};
					dotObjectList.Add(gameObject);
					gameObject.SetActive(value: true);
					float num4 = spacing;
					if (num3 == 1)
					{
						break;
					}
					num2 += num4;
					num3 += -1;
				}
			}
			int num5 = itemCount + -1;
			num5 &= ~((int)((uint)num5 >> 31 << 31) >> 31);
			global::UnityEngine.Vector2 sizeDelta = (base.transform as global::UnityEngine.RectTransform).sizeDelta;
			float num6 = spacing;
			(base.transform as global::UnityEngine.RectTransform).sizeDelta = new global::UnityEngine.Vector2
			{
				x = num6 * (float)num5 + 48f,
				y = sizeDelta.y
			};
			selectedObject = global::CP.GameObjectUtility.Instantiate(dotSelectedPrefab, root);
			selectedObject.SetActive(value: true);
		}

		public void ChangeCell(int index)
		{
			if (selectedObject != null && dotObjectList.Count > index)
			{
				selectedObject.transform.localPosition = dotObjectList[index].transform.localPosition;
			}
		}
	}
}
