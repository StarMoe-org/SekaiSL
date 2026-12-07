using System;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerFoldout : DebugUIHandlerWidget
	{
		public global::UnityEngine.UI.Text nameLabel;

		public UIFoldout valueToggle;

		private global::UnityEngine.Rendering.DebugUI.Foldout m_Field;

		private DebugUIHandlerContainer m_Container;

		private const float k_FoldoutXOffset = 215f;

		private const float k_XOffset = 230f;

		internal override void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
			m_Field = CastWidget<global::UnityEngine.Rendering.DebugUI.Foldout>();
			m_Container = GetComponent<DebugUIHandlerContainer>();
			global::UnityEngine.Rendering.DebugUI.Foldout field = m_Field;
			nameLabel.text = field.displayName;
			string[] columnLabels = m_Field.columnLabels;
			if (columnLabels != null)
			{
				int num = columnLabels.Length;
				if (num < 1)
				{
					UpdateValue();
					return;
				}
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(nameLabel.gameObject, GetComponent<DebugUIHandlerContainer>().contentHolder);
					gameObject.AddComponent<global::UnityEngine.UI.LayoutElement>().ignoreLayout = true;
					global::UnityEngine.Transform transform = gameObject.transform;
					global::UnityEngine.Transform transform2 = nameLabel.transform;
					global::UnityEngine.RectTransform rectTransform;
					if (transform2 is not null)
					{
						rectTransform = transform2 as global::UnityEngine.RectTransform;
						if (transform is null)
						{
							throw new global::System.NullReferenceException();
						}
					}
					else
					{
						if (transform is null)
						{
							throw new global::System.NullReferenceException();
						}
						rectTransform = null;
					}
					(transform as global::UnityEngine.RectTransform).anchorMin = new global::UnityEngine.Vector2
					{
						y = 1f
					};
					((global::UnityEngine.RectTransform)transform).anchorMax = new global::UnityEngine.Vector2
					{
						y = 1f
					};
					((global::UnityEngine.RectTransform)transform).sizeDelta = new global::UnityEngine.Vector2
					{
						x = 100f,
						y = 26f
					};
					global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
					((global::UnityEngine.RectTransform)transform).anchoredPosition = new global::UnityEngine.Vector2
					{
						x = 230f / (float)num * (float)(num2 + 1) + 215f + anchoredPosition.x,
						y = anchoredPosition.y
					};
					((global::UnityEngine.RectTransform)transform).pivot = new global::UnityEngine.Vector2
					{
						y = 0.5f
					};
					transform.eulerAngles = new global::UnityEngine.Vector3
					{
						z = 13f
					};
					global::UnityEngine.UI.Text component = gameObject.GetComponent<global::UnityEngine.UI.Text>();
					component.fontSize = 15;
					component.text = m_Field.columnLabels[(nint)num3];
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				UpdateValue();
			}
			else
			{
				UpdateValue();
			}
		}

		public override bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			if (!fromNext)
			{
				if (!valueToggle.isOn)
				{
					nameLabel.color = colorSelected;
				}
				else if (m_Container.IsDirectChild(previous))
				{
					nameLabel.color = colorSelected;
				}
				else
				{
					DebugUIHandlerWidget lastItem = m_Container.GetLastItem();
					global::UnityEngine.Rendering.DebugManager.instance.ChangeSelection(lastItem, fromNext: false);
				}
			}
			else
			{
				nameLabel.color = colorSelected;
			}
			return true;
		}

		public override void OnDeselection()
		{
			nameLabel.color = colorDefault;
		}

		public override void OnIncrement(bool fast)
		{
			m_Field.opened = true;
			UpdateValue();
		}

		public override void OnDecrement(bool fast)
		{
			m_Field.opened = false;
			UpdateValue();
		}

		public override void OnAction()
		{
			global::UnityEngine.Rendering.DebugUI.Foldout field = m_Field;
			field.opened = (byte)(sbyte)((field.opened ? 1u : 0u) ^ 1u) != 0;
			UpdateValue();
		}

		private void UpdateValue()
		{
			global::UnityEngine.Rendering.DebugUI.Foldout field = m_Field;
			valueToggle.isOn = field.opened;
		}

		public override DebugUIHandlerWidget Next()
		{
			if (m_Field.opened)
			{
				if (m_Container == null)
				{
					return base.Next();
				}
				DebugUIHandlerWidget firstItem = m_Container.GetFirstItem();
				if (firstItem == null)
				{
					return base.Next();
				}
				return firstItem;
			}
			return base.Next();
		}
	}
}
