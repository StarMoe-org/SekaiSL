using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UISoftMask
{
	public class GraphicConnector
	{
		private static readonly global::System.Collections.Generic.List<global::Coffee.UISoftMask.GraphicConnector> s_Connectors = new global::System.Collections.Generic.List<global::Coffee.UISoftMask.GraphicConnector>();

		private static readonly global::System.Collections.Generic.Dictionary<global::System.Type, global::Coffee.UISoftMask.GraphicConnector> s_ConnectorMap = new global::System.Collections.Generic.Dictionary<global::System.Type, global::Coffee.UISoftMask.GraphicConnector>();

		private static readonly GraphicConnector s_EmptyConnector = new GraphicConnector();

		protected virtual int priority => -1;

		[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void Init()
		{
			AddConnector(new GraphicConnector());
		}

		protected static void AddConnector(GraphicConnector connector)
		{
			s_Connectors.Add(connector);
			s_Connectors.Sort((GraphicConnector x, GraphicConnector y) => y.priority - x.priority);
		}

		public static GraphicConnector FindConnector(global::UnityEngine.UI.Graphic graphic)
		{
			if ((bool)graphic)
			{
				global::System.Type type = graphic.GetType();
				if (s_ConnectorMap.TryGetValue(type, out var value))
				{
					return value;
				}
				global::System.Collections.Generic.List<global::Coffee.UISoftMask.GraphicConnector>.Enumerator enumerator = s_Connectors.GetEnumerator();
				while (true)
				{
					try
					{
						if (enumerator.MoveNext())
						{
							if (!enumerator.Current.IsValid(graphic))
							{
								continue;
							}
							s_ConnectorMap.Add(type, enumerator.Current);
							goto IL_0138;
						}
					}
					catch (global::System.Exception ex)
					{
						enumerator.Dispose();
						if (ex == null)
						{
							break;
						}
						throw;
					}
					enumerator.Dispose();
					break;
					IL_0138:
					((global::System.Collections.Generic.List<global::Coffee.UISoftMask.GraphicConnector>.Enumerator)enumerator).Dispose();
					return enumerator.Current;
				}
			}
			return s_EmptyConnector;
		}

		public virtual bool IsValid(global::UnityEngine.UI.Graphic graphic)
		{
			return true;
		}

		public virtual void SetVerticesDirty(global::UnityEngine.UI.Graphic graphic)
		{
			if ((bool)graphic)
			{
				graphic.SetVerticesDirty();
			}
		}

		public virtual void SetMaterialDirty(global::UnityEngine.UI.Graphic graphic)
		{
			if ((bool)graphic)
			{
				graphic.SetMaterialDirty();
			}
		}
	}
}
