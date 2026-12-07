using System;

namespace UnityEngine.Rendering.UI
{
	public class DebugUIHandlerWidget : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Color colorDefault = new global::UnityEngine.Color
		{
			r = 0.8f,
			g = 0.8f,
			b = 0.8f,
			a = 1f
		};

		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Color colorSelected = new global::UnityEngine.Color
		{
			r = 0.25f,
			g = 0.65f,
			b = 0.8f,
			a = 1f
		};

		protected global::UnityEngine.Rendering.DebugUI.Widget m_Widget;

		public DebugUIHandlerWidget parentUIHandler { get; set; }

		public DebugUIHandlerWidget previousUIHandler { get; set; }

		public DebugUIHandlerWidget nextUIHandler { get; set; }

		protected virtual void OnEnable()
		{
		}

		internal virtual void SetWidget(global::UnityEngine.Rendering.DebugUI.Widget widget)
		{
			m_Widget = widget;
		}

		internal global::UnityEngine.Rendering.DebugUI.Widget GetWidget()
		{
			return m_Widget;
		}

		protected T CastWidget<T>() where T : global::UnityEngine.Rendering.DebugUI.Widget
		{
			global::UnityEngine.Rendering.DebugUI.Widget widget = m_Widget;
			T val2;
			if (widget is T val)
			{
				val2 = val;
				if (val2 == null)
				{
					throw new global::System.InvalidCastException();
				}
				if (widget == null)
				{
					goto IL_0087;
				}
			}
			else
			{
				if (widget == null)
				{
					val2 = null;
					goto IL_0087;
				}
				val2 = null;
			}
			string text = m_Widget.GetType().ToString();
			if (val2 != null)
			{
				return val2;
			}
			throw new global::System.InvalidOperationException("Can't cast " + text + " to " + typeof(T));
			IL_0087:
			if (val2 == null)
			{
				text = "null";
				throw new global::System.InvalidOperationException("Can't cast " + text + " to " + typeof(T));
			}
			return val2;
		}

		public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous)
		{
			return true;
		}

		public virtual void OnDeselection()
		{
		}

		public virtual void OnAction()
		{
		}

		public virtual void OnIncrement(bool fast)
		{
		}

		public virtual void OnDecrement(bool fast)
		{
		}

		public virtual DebugUIHandlerWidget Previous()
		{
			if (!(previousUIHandler != null))
			{
				if (!(parentUIHandler != null))
				{
					return null;
				}
				return parentUIHandler;
			}
			return previousUIHandler;
		}

		public virtual DebugUIHandlerWidget Next()
		{
			DebugUIHandlerWidget debugUIHandlerWidget;
			if (nextUIHandler != null)
			{
				debugUIHandlerWidget = nextUIHandler;
			}
			else if (!(parentUIHandler != null))
			{
				debugUIHandlerWidget = null;
			}
			else
			{
				DebugUIHandlerWidget debugUIHandlerWidget2 = parentUIHandler;
				while (true)
				{
					if (debugUIHandlerWidget2 != null)
					{
						debugUIHandlerWidget = debugUIHandlerWidget2.nextUIHandler;
						if (debugUIHandlerWidget != null)
						{
							break;
						}
						debugUIHandlerWidget2 = debugUIHandlerWidget2.parentUIHandler;
						continue;
					}
					debugUIHandlerWidget = null;
					break;
				}
			}
			return debugUIHandlerWidget;
		}
	}
}
