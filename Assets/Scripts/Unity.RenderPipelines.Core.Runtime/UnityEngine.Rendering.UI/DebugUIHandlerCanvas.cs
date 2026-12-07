using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerCanvas : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::UnityEngine.Rendering.DebugUI.Widget, bool> _003C_003E9__12_0;

			public static global::System.Action<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel> _003C_003E9__15_0;

			internal bool _003CRebuild_003Eb__12_0(global::UnityEngine.Rendering.DebugUI.Widget x)
			{
				if (x.isEditorOnly)
				{
					return false;
				}
				return !x.isHidden;
			}

			internal void _003CActivatePanel_003Eb__15_0(DebugUIHandlerPanel p)
			{
				p.gameObject.SetActive(value: false);
			}
		}

		private int m_DebugTreeState;

		private global::System.Collections.Generic.Dictionary<global::System.Type, global::UnityEngine.Transform> m_PrefabsMap;

		public global::UnityEngine.Transform panelPrefab;

		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIPrefabBundle> prefabs;

		private global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel> m_UIPanels;

		private int m_SelectedPanel;

		private DebugUIHandlerWidget m_SelectedWidget;

		private string m_CurrentQueryPath;

		private void OnEnable()
		{
			if (prefabs == null)
			{
				prefabs = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIPrefabBundle>();
			}
			if (m_PrefabsMap == null)
			{
				m_PrefabsMap = new global::System.Collections.Generic.Dictionary<global::System.Type, global::UnityEngine.Transform>();
			}
			if (m_UIPanels == null)
			{
				m_UIPanels = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel>();
			}
			global::UnityEngine.Rendering.DebugManager.instance.RegisterRootCanvas(this);
		}

		private void Update()
		{
			int state = global::UnityEngine.Rendering.DebugManager.instance.GetState();
			if (m_DebugTreeState != state)
			{
				ResetAllHierarchy();
			}
			HandleInput();
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel> uIPanels = m_UIPanels;
			if (uIPanels != null)
			{
				int selectedPanel = m_SelectedPanel;
				if (selectedPanel < uIPanels.Count && uIPanels[selectedPanel] != null)
				{
					m_UIPanels[m_SelectedPanel].UpdateScroll();
				}
			}
		}

		internal void RequestHierarchyReset()
		{
			m_DebugTreeState = -1;
		}

		private void ResetAllHierarchy()
		{
			foreach (global::UnityEngine.Transform item in transform)
			{
				global::UnityEngine.Rendering.CoreUtils.Destroy(item.gameObject);
			}
			Rebuild();
		}

		private void Rebuild()
		{
			m_PrefabsMap.Clear();
			foreach (DebugUIPrefabBundle prefab in prefabs)
			{
				global::System.Type type = global::System.Type.GetType(prefab.type);
				if (type != null && prefab.prefab != null)
				{
					m_PrefabsMap.Add(type, prefab.prefab);
				}
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel> uIPanels = m_UIPanels;
			int count = uIPanels.Count;
			uIPanels.Clear();
			m_DebugTreeState = global::UnityEngine.Rendering.DebugManager.instance.GetState();
			global::System.Collections.ObjectModel.ReadOnlyCollection<global::UnityEngine.Rendering.DebugUI.Panel> panels = global::UnityEngine.Rendering.DebugManager.instance.panels;
			global::UnityEngine.Rect rect = GetComponentInParent<global::UnityEngine.RectTransform>().rect;
			float num = global::System.Math.Min(rect.width, rect.height);
			int num2 = global::System.Math.Min(global::UnityEngine.Screen.height, global::UnityEngine.Screen.width);
			global::UnityEngine.Rect safeArea = global::UnityEngine.Screen.safeArea;
			global::System.Collections.Generic.IEnumerator<global::UnityEngine.Rendering.DebugUI.Panel> enumerator2 = panels.GetEnumerator();
			DebugUIHandlerWidget debugUIHandlerWidget = null;
			DebugUIHandlerWidget selectedWidget;
			try
			{
				while (true)
				{
					selectedWidget = null;
					selectedWidget = debugUIHandlerWidget;
					if (!enumerator2.MoveNext())
					{
						break;
					}
					selectedWidget = debugUIHandlerWidget;
					global::UnityEngine.Rendering.DebugUI.Panel current2 = enumerator2.Current;
					selectedWidget = debugUIHandlerWidget;
					selectedWidget = debugUIHandlerWidget;
					if (current2.isEditorOnly)
					{
						continue;
					}
					global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children = current2.children;
					global::System.Func<global::UnityEngine.Rendering.DebugUI.Widget, bool> func = _003C_003Ec._003C_003E9__12_0;
					if (func == null)
					{
						_003C_003Ec CS_0024_003C_003E8__locals0 = _003C_003Ec._003C_003E9;
						selectedWidget = debugUIHandlerWidget;
						func = (global::UnityEngine.Rendering.DebugUI.Widget x) => !x.isEditorOnly && !x.isHidden;
						selectedWidget = debugUIHandlerWidget;
						_003C_003Ec._003C_003E9__12_0 = func;
						selectedWidget = debugUIHandlerWidget;
					}
					selectedWidget = debugUIHandlerWidget;
					if (children.Count(func) != 0)
					{
						global::UnityEngine.Transform original = panelPrefab;
						selectedWidget = debugUIHandlerWidget;
						global::UnityEngine.Transform parent = base.transform;
						selectedWidget = debugUIHandlerWidget;
						global::UnityEngine.Transform transform = global::UnityEngine.Object.Instantiate(original, parent, worldPositionStays: false);
						selectedWidget = debugUIHandlerWidget;
						selectedWidget = debugUIHandlerWidget;
						global::UnityEngine.GameObject gameObject = transform.gameObject;
						selectedWidget = debugUIHandlerWidget;
						string displayName = current2.displayName;
						selectedWidget = debugUIHandlerWidget;
						gameObject.name = displayName;
						selectedWidget = debugUIHandlerWidget;
						global::UnityEngine.RectTransform component = gameObject.GetComponent<global::UnityEngine.RectTransform>();
						selectedWidget = debugUIHandlerWidget;
						selectedWidget = debugUIHandlerWidget;
						component.anchoredPosition = new global::UnityEngine.Vector2
						{
							x = safeArea.x * (num / (float)num2) + 5f,
							y = num / (float)num2 * -safeArea.y + 5f
						};
						selectedWidget = debugUIHandlerWidget;
						component.SetSizeWithCurrentAnchors(global::UnityEngine.RectTransform.Axis.Vertical, safeArea.height * (num / (float)num2) + (num / (float)num2 * -safeArea.y + num / (float)num2 * -safeArea.y));
						selectedWidget = debugUIHandlerWidget;
						DebugUIHandlerPanel component2 = gameObject.GetComponent<DebugUIHandlerPanel>();
						selectedWidget = debugUIHandlerWidget;
						selectedWidget = debugUIHandlerWidget;
						component2.SetPanel(current2);
						component2.Canvas = this;
						selectedWidget = debugUIHandlerWidget;
						global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel> uIPanels2 = m_UIPanels;
						selectedWidget = debugUIHandlerWidget;
						selectedWidget = debugUIHandlerWidget;
						uIPanels2.Add(component2);
						selectedWidget = debugUIHandlerWidget;
						DebugUIHandlerContainer component3 = gameObject.GetComponent<DebugUIHandlerContainer>();
						selectedWidget = debugUIHandlerWidget;
						global::UnityEngine.RectTransform contentHolder = component3.contentHolder;
						DebugUIHandlerWidget selectedHandler = null;
						selectedWidget = debugUIHandlerWidget;
						Traverse(current2, contentHolder, null, ref selectedHandler);
						selectedWidget = debugUIHandlerWidget;
						if (selectedHandler != null)
						{
							selectedWidget = debugUIHandlerWidget;
							global::UnityEngine.Rendering.DebugUI.Widget widget = selectedHandler.GetWidget();
							selectedWidget = debugUIHandlerWidget;
							string queryPath = widget.queryPath;
							selectedWidget = debugUIHandlerWidget;
							string queryPath2 = current2.queryPath;
							selectedWidget = debugUIHandlerWidget;
							selectedWidget = debugUIHandlerWidget;
							debugUIHandlerWidget = ((!queryPath.Contains(queryPath2)) ? debugUIHandlerWidget : selectedHandler);
						}
					}
				}
				selectedWidget = debugUIHandlerWidget;
			}
			finally
			{
				enumerator2?.Dispose();
			}
			ActivatePanel(m_SelectedPanel, selectedWidget);
		}

		private void Traverse(global::UnityEngine.Rendering.DebugUI.IContainer container, global::UnityEngine.Transform parentTransform, DebugUIHandlerWidget parentUIHandler, ref DebugUIHandlerWidget selectedHandler)
		{
			int num = 0;
			global::System.Type type = null;
			DebugUIHandlerWidget debugUIHandlerWidget = null;
			global::System.Type type2 = null;
			for (; num < container.children.Count; num++)
			{
				global::UnityEngine.Rendering.DebugUI.Widget widget = container.children[num];
				if (widget.isEditorOnly || widget.isHidden)
				{
					continue;
				}
				string text;
				string text2;
				if (m_PrefabsMap.TryGetValue(widget.GetType(), out var value))
				{
					global::UnityEngine.GameObject gameObject = global::UnityEngine.Object.Instantiate(value, parentTransform, worldPositionStays: false).gameObject;
					gameObject.name = widget.displayName;
					DebugUIHandlerWidget component = gameObject.GetComponent<DebugUIHandlerWidget>();
					if (!(component == null))
					{
						if (!string.IsNullOrEmpty(m_CurrentQueryPath) && widget.queryPath.Equals(m_CurrentQueryPath))
						{
							selectedHandler = component;
						}
						if (debugUIHandlerWidget != null)
						{
							debugUIHandlerWidget.nextUIHandler = component;
						}
						component.previousUIHandler = debugUIHandlerWidget;
						component.parentUIHandler = parentUIHandler;
						component.SetWidget(widget);
						DebugUIHandlerContainer component2 = gameObject.GetComponent<DebugUIHandlerContainer>();
						if (component2 != null && widget is global::UnityEngine.Rendering.DebugUI.IContainer container2)
						{
							Traverse(container2, component2.contentHolder, component, ref selectedHandler);
						}
						debugUIHandlerWidget = component;
						continue;
					}
					global::System.Type type3 = widget.GetType();
					if (type3 is null)
					{
						type = ((type3 is not null) ? type3 : type);
						text = "DebugUI prefab is missing a DebugUIHandler for: ";
						text2 = null;
						goto IL_0423;
					}
					text2 = ((type3 is not null) ? type3 : type).ToString();
					type = ((type3 is not null) ? type3 : type);
					text = "DebugUI prefab is missing a DebugUIHandler for: ";
				}
				else
				{
					global::System.Type type4 = widget.GetType();
					if (type4 is null)
					{
						type2 = ((type4 is not null) ? type4 : type2);
						text = "DebugUI widget doesn't have a prefab: ";
						text2 = null;
						goto IL_0423;
					}
					text2 = ((type4 is not null) ? type4 : type2).ToString();
					type2 = ((type4 is not null) ? type4 : type2);
					text = "DebugUI widget doesn't have a prefab: ";
				}
				IL_0423:
				global::UnityEngine.Debug.LogWarning(text + text2);
			}
		}

		private DebugUIHandlerWidget GetWidgetFromPath(string queryPath)
		{
			if (string.IsNullOrEmpty(queryPath))
			{
				return null;
			}
			return m_UIPanels[m_SelectedPanel].GetComponentsInChildren<DebugUIHandlerWidget>().FirstOrDefault((DebugUIHandlerWidget w) => w.GetWidget().queryPath == queryPath);
		}

		private void ActivatePanel(int index, DebugUIHandlerWidget selectedWidget = null)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel> uIPanels = m_UIPanels;
			int count = uIPanels.Count;
			if (count != 0)
			{
				uIPanels.ForEach((DebugUIHandlerPanel p) =>
				{
					p.gameObject.SetActive(value: false);
				});
				m_UIPanels[(count <= index) ? (count + -1) : index].gameObject.SetActive(value: true);
				m_SelectedPanel = ((count <= index) ? (count + -1) : index);
				ChangeSelection((selectedWidget == null) ? m_UIPanels[(count <= index) ? (count + -1) : index].GetFirstItem() : selectedWidget, fromNext: true);
			}
		}

		internal void ChangeSelection(DebugUIHandlerWidget widget, bool fromNext)
		{
			if (widget == null)
			{
				return;
			}
			if (m_SelectedWidget != null)
			{
				m_SelectedWidget.OnDeselection();
			}
			DebugUIHandlerWidget selectedWidget = m_SelectedWidget;
			m_SelectedWidget = widget;
			SetScrollTarget(widget);
			if (m_SelectedWidget.OnSelection(fromNext, selectedWidget))
			{
				string currentQueryPath;
				if (!(m_SelectedWidget == null))
				{
					global::UnityEngine.Rendering.DebugUI.Widget widget2 = m_SelectedWidget.GetWidget();
					currentQueryPath = ((widget2 != null) ? widget2.queryPath : string.Empty);
				}
				else
				{
					currentQueryPath = string.Empty;
				}
				m_CurrentQueryPath = currentQueryPath;
			}
			else if (fromNext)
			{
				SelectNextItem();
			}
			else
			{
				SelectPreviousItem();
			}
		}

		internal void SelectPreviousItem()
		{
			if (!(m_SelectedWidget == null))
			{
				DebugUIHandlerWidget debugUIHandlerWidget = m_SelectedWidget.Previous();
				if (debugUIHandlerWidget != null)
				{
					ChangeSelection(debugUIHandlerWidget, fromNext: false);
				}
			}
		}

		internal void SelectNextPanel()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel> uIPanels = m_UIPanels;
			int selectedPanel = m_SelectedPanel;
			int count = uIPanels.Count;
			ActivatePanel((((selectedPanel + 1 < count && selectedPanel + 1 != 0) ? 1 : 0) >= (false ? 1 : 0)) ? ((((selectedPanel + 1 < count) ? (selectedPanel + 1) : 0) > count + -1) ? (count + -1) : ((selectedPanel + 1 < count) ? (selectedPanel + 1) : 0)) : 0);
		}

		internal void SelectPreviousPanel()
		{
			int selectedPanel = m_SelectedPanel;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel> uIPanels = m_UIPanels;
			int num = ((selectedPanel + -1 < 0) ? (uIPanels.Count + -1) : (selectedPanel + -1));
			int count = uIPanels.Count;
			ActivatePanel((num >= 0) ? ((num <= count + -1) ? num : (count + -1)) : 0);
		}

		internal void SelectNextItem()
		{
			if (!(m_SelectedWidget == null))
			{
				DebugUIHandlerWidget debugUIHandlerWidget = m_SelectedWidget.Next();
				if (debugUIHandlerWidget != null)
				{
					ChangeSelection(debugUIHandlerWidget, fromNext: true);
				}
			}
		}

		private void ChangeSelectionValue(float multiplier)
		{
			if (!(m_SelectedWidget == null))
			{
				float action = global::UnityEngine.Rendering.DebugManager.instance.GetAction(global::UnityEngine.Rendering.DebugAction.Multiplier);
				DebugUIHandlerWidget selectedWidget = m_SelectedWidget;
				if (multiplier < 0f)
				{
					selectedWidget.OnDecrement(action != 0f);
				}
				else
				{
					selectedWidget.OnIncrement(action != 0f);
				}
			}
		}

		private void ActivateSelection()
		{
			if (!(m_SelectedWidget == null))
			{
				m_SelectedWidget.OnAction();
			}
		}

		private void HandleInput()
		{
			if (global::UnityEngine.Rendering.DebugManager.instance.GetAction(global::UnityEngine.Rendering.DebugAction.PreviousDebugPanel) != 0f)
			{
				SelectPreviousPanel();
			}
			if (global::UnityEngine.Rendering.DebugManager.instance.GetAction(global::UnityEngine.Rendering.DebugAction.NextDebugPanel) != 0f)
			{
				SelectNextPanel();
			}
			if (global::UnityEngine.Rendering.DebugManager.instance.GetAction(global::UnityEngine.Rendering.DebugAction.Action) != 0f)
			{
				ActivateSelection();
			}
			if (global::UnityEngine.Rendering.DebugManager.instance.GetAction(global::UnityEngine.Rendering.DebugAction.MakePersistent) != 0f && m_SelectedWidget != null)
			{
				global::UnityEngine.Rendering.DebugManager.instance.TogglePersistent(m_SelectedWidget.GetWidget());
			}
			float action = global::UnityEngine.Rendering.DebugManager.instance.GetAction(global::UnityEngine.Rendering.DebugAction.MoveHorizontal);
			if (action != 0f)
			{
				ChangeSelectionValue(action);
			}
			float action2 = global::UnityEngine.Rendering.DebugManager.instance.GetAction(global::UnityEngine.Rendering.DebugAction.MoveVertical);
			if (action2 != 0f)
			{
				if (action2 < 0f)
				{
					SelectNextItem();
				}
				else
				{
					SelectPreviousItem();
				}
			}
		}

		internal void SetScrollTarget(DebugUIHandlerWidget widget)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.UI.DebugUIHandlerPanel> uIPanels = m_UIPanels;
			if (uIPanels != null)
			{
				int selectedPanel = m_SelectedPanel;
				if (selectedPanel < uIPanels.Count && uIPanels[selectedPanel] != null)
				{
					m_UIPanels[m_SelectedPanel].SetScrollTarget(widget);
				}
			}
		}
	}
}
