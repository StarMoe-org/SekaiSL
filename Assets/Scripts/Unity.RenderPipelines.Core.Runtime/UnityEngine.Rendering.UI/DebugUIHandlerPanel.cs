using System;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerPanel : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.UI.Text nameLabel;

		public global::UnityEngine.UI.ScrollRect scrollRect;

		public global::UnityEngine.RectTransform viewport;

		public DebugUIHandlerCanvas Canvas;

		private global::UnityEngine.RectTransform m_ScrollTransform;

		private global::UnityEngine.RectTransform m_ContentTransform;

		private global::UnityEngine.RectTransform m_MaskTransform;

		private DebugUIHandlerWidget m_ScrollTarget;

		protected internal global::UnityEngine.Rendering.DebugUI.Panel m_Panel;

		private void OnEnable()
		{
			m_ScrollTransform = scrollRect.GetComponent<global::UnityEngine.RectTransform>();
			m_ContentTransform = GetComponent<DebugUIHandlerContainer>().contentHolder;
			m_MaskTransform = GetComponentInChildren<global::UnityEngine.UI.Mask>(includeInactive: true).rectTransform;
		}

		internal void SetPanel(global::UnityEngine.Rendering.DebugUI.Panel panel)
		{
			m_Panel = panel;
			nameLabel.text = panel.displayName;
		}

		internal global::UnityEngine.Rendering.DebugUI.Panel GetPanel()
		{
			return m_Panel;
		}

		public void SelectNextItem()
		{
			Canvas.SelectNextPanel();
		}

		public void SelectPreviousItem()
		{
			Canvas.SelectPreviousPanel();
		}

		public void OnScrollbarClicked()
		{
			global::UnityEngine.Rendering.DebugManager.instance.SetScrollTarget(null);
		}

		internal void SetScrollTarget(DebugUIHandlerWidget target)
		{
			m_ScrollTarget = target;
		}

		internal void UpdateScroll()
		{
			if (!(m_ScrollTarget == null))
			{
				float yPosInScroll = GetYPosInScroll(m_ScrollTarget.GetComponent<global::UnityEngine.RectTransform>());
				float yPosInScroll2 = GetYPosInScroll(m_MaskTransform);
				global::UnityEngine.Rect rect = m_ContentTransform.rect;
				global::UnityEngine.Rect rect2 = m_ScrollTransform.rect;
				float verticalNormalizedPosition = this.scrollRect.verticalNormalizedPosition;
				global::UnityEngine.UI.ScrollRect scrollRect = this.scrollRect;
				float verticalNormalizedPosition2 = scrollRect.verticalNormalizedPosition;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num6;
				if (!(verticalNormalizedPosition - (yPosInScroll2 - yPosInScroll) / (rect.height - rect2.height) < 0f))
				{
					float num = verticalNormalizedPosition - (yPosInScroll2 - yPosInScroll) / (rect.height - rect2.height);
					float num2 = 1f;
					float num3 = num;
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
					uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
				}
				else
				{
					num6 = 0f;
				}
				float num7 = num6 - verticalNormalizedPosition2;
				float num13;
				if (!(deltaTime * 10f < 0f))
				{
					float num8 = deltaTime * 10f;
					float num9 = 1f;
					float num10 = num8;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
				}
				else
				{
					num13 = 0f;
				}
				scrollRect.verticalNormalizedPosition = verticalNormalizedPosition2 + num7 * num13;
			}
		}

		private float GetYPosInScroll(global::UnityEngine.RectTransform target)
		{
			global::UnityEngine.Vector2 pivot = target.pivot;
			global::UnityEngine.Rect rect = target.rect;
			global::UnityEngine.Vector2 pivot2 = target.pivot;
			global::UnityEngine.Rect rect2 = target.rect;
			global::UnityEngine.Vector3 localPosition = target.localPosition;
			global::UnityEngine.Vector3 position = target.parent.TransformPoint(new global::UnityEngine.Vector3
			{
				x = (0.5f - pivot.x) * rect.width + localPosition.x,
				y = localPosition.y + (0.5f - pivot2.y) * rect2.height,
				z = localPosition.z + 0f
			});
			return m_ScrollTransform.TransformPoint(position).y;
		}

		internal DebugUIHandlerWidget GetFirstItem()
		{
			return GetComponent<DebugUIHandlerContainer>().GetFirstItem();
		}

		public void ResetDebugManager()
		{
			global::UnityEngine.Rendering.DebugManager.instance.Reset();
		}
	}
}
