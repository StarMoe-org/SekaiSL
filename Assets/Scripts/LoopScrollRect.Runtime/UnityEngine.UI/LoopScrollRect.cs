using System;

namespace UnityEngine.UI
{
	public abstract class LoopScrollRect : LoopScrollRectBase
	{
		[global::System.NonSerializedAttribute]
		[global::UnityEngine.HideInInspector]
		public LoopScrollDataSource dataSource;

		protected override void ProvideData(global::UnityEngine.Transform transform, int index)
		{
			dataSource.ProvideData(transform, index);
		}

		protected override global::UnityEngine.RectTransform GetFromTempPool(int itemIdx)
		{
			int num = deletedItemTypeStart;
			global::UnityEngine.RectTransform rectTransform;
			int index;
			global::UnityEngine.Transform child;
			if (num >= 1)
			{
				rectTransform = m_Content;
				deletedItemTypeStart = num + -1;
				index = 0;
			}
			else
			{
				int num2 = deletedItemTypeEnd;
				if (num2 < 1)
				{
					child = prefabSource.GetObject(itemIdx).transform;
					(child as global::UnityEngine.RectTransform).transform.SetParent(m_Content, worldPositionStays: false);
					child.gameObject.SetActive(value: true);
					goto IL_017d;
				}
				rectTransform = m_Content;
				deletedItemTypeEnd = num2 + -1;
				index = rectTransform.childCount + -1;
			}
			child = rectTransform.GetChild(index);
			(child as global::UnityEngine.RectTransform).SetSiblingIndex(deletedItemTypeStart + itemIdx - itemTypeStart);
			IL_017d:
			ProvideData(child, itemIdx);
			return (global::UnityEngine.RectTransform)child;
		}

		protected override void ReturnToTempPool(bool fromStart, int count)
		{
			if (fromStart)
			{
				deletedItemTypeStart += count;
			}
			else
			{
				deletedItemTypeEnd += count;
			}
		}

		protected override void ClearTempPool()
		{
			int num = deletedItemTypeStart;
			if (num >= 1)
			{
				int num2 = num + -1;
				while (true)
				{
					global::UnityEngine.RectTransform rectTransform = m_Content;
					prefabSource.ReturnObject(rectTransform.GetChild(num2));
					if (num2 + -1 < 0)
					{
						break;
					}
					num2 += -1;
				}
				deletedItemTypeStart = 0;
			}
			if (deletedItemTypeEnd >= 1)
			{
				int childCount = m_Content.childCount;
				global::UnityEngine.RectTransform rectTransform2 = m_Content;
				int num3 = deletedItemTypeEnd;
				for (int num4 = rectTransform2.childCount + -1; num4 >= childCount - num3; num4 += -1)
				{
					global::UnityEngine.RectTransform rectTransform3 = m_Content;
					prefabSource.ReturnObject(rectTransform3.GetChild(num4));
				}
				deletedItemTypeEnd = 0;
			}
		}
	}
}
