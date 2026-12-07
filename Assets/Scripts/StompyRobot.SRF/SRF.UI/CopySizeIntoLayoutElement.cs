using UnityEngine;
using UnityEngine.UI;

namespace SRF.UI
{
	[global::UnityEngine.AddComponentMenu("SRF/UI/Copy Size Into Layout Element")]
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform))]
	public class CopySizeIntoLayoutElement : global::UnityEngine.UI.LayoutElement
	{
		public global::UnityEngine.RectTransform CopySource;

		public float PaddingHeight;

		public float PaddingWidth;

		public bool SetPreferredSize;

		public bool SetMinimumSize;

		public override float preferredWidth
		{
			get
			{
				if (!SetPreferredSize)
				{
					return -1f;
				}
				if (CopySource == null)
				{
					return -1f;
				}
				if (!IsActive())
				{
					return -1f;
				}
				global::UnityEngine.Rect rect = CopySource.rect;
				float paddingWidth = PaddingWidth;
				return rect.width + paddingWidth;
			}
		}

		public override float preferredHeight
		{
			get
			{
				if (!SetPreferredSize)
				{
					return -1f;
				}
				if (CopySource == null)
				{
					return -1f;
				}
				if (!IsActive())
				{
					return -1f;
				}
				global::UnityEngine.Rect rect = CopySource.rect;
				float paddingHeight = PaddingHeight;
				return rect.height + paddingHeight;
			}
		}

		public override float minWidth
		{
			get
			{
				if (!SetMinimumSize)
				{
					return -1f;
				}
				if (CopySource == null)
				{
					return -1f;
				}
				if (!IsActive())
				{
					return -1f;
				}
				global::UnityEngine.Rect rect = CopySource.rect;
				float paddingWidth = PaddingWidth;
				return rect.width + paddingWidth;
			}
		}

		public override float minHeight
		{
			get
			{
				if (!SetMinimumSize)
				{
					return -1f;
				}
				if (CopySource == null)
				{
					return -1f;
				}
				if (!IsActive())
				{
					return -1f;
				}
				global::UnityEngine.Rect rect = CopySource.rect;
				float paddingHeight = PaddingHeight;
				return rect.height + paddingHeight;
			}
		}

		public override int layoutPriority => 2;
	}
}
