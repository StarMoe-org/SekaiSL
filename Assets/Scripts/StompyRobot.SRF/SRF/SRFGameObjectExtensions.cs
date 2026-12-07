using System;
using UnityEngine;

namespace SRF
{
	public static class SRFGameObjectExtensions
	{
		public static T GetIComponent<T>(this global::UnityEngine.GameObject t) where T : class
		{
			T val2;
			if (t.GetComponent(typeof(T)) is T val)
			{
				val2 = val;
				if (val2 == null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val2 = null;
			}
			return val2;
		}

		public static T GetComponentOrAdd<T>(this global::UnityEngine.GameObject obj) where T : global::UnityEngine.Component
		{
			T component = obj.GetComponent<T>();
			if (component == null)
			{
				return obj.AddComponent<T>();
			}
			return component;
		}

		public static void RemoveComponentIfExists<T>(this global::UnityEngine.GameObject obj) where T : global::UnityEngine.Component
		{
			T component = obj.GetComponent<T>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
		}

		public static void RemoveComponentsIfExists<T>(this global::UnityEngine.GameObject obj) where T : global::UnityEngine.Component
		{
			T[] components = obj.GetComponents<T>();
			if (components.Length < 1)
			{
				return;
			}
			long num = 0L;
			while (true)
			{
				UnityEngine.Object.Destroy(components[(nint)num]);
				if (num + 1L >= components.Length)
				{
					break;
				}
				num++;
			}
		}

		public static bool EnableComponentIfExists<T>(this global::UnityEngine.GameObject obj, bool enable = true) where T : global::UnityEngine.MonoBehaviour
		{
			T component = obj.GetComponent<T>();
			bool flag = component == null;
			if (!flag)
			{
				component.enabled = enable;
			}
			return !flag;
		}

		public static void SetLayerRecursive(this global::UnityEngine.GameObject o, int layer)
		{
			SetLayerInternal(o.transform, layer);
		}

		private static void SetLayerInternal(global::UnityEngine.Transform t, int layer)
		{
			t.gameObject.layer = layer;
			foreach (object item in t)
			{
				if (item != null)
				{
					bool flag = item is global::UnityEngine.Transform;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
					global::UnityEngine.Transform transform = item as global::UnityEngine.Transform;
					if (!flag)
					{
						throw new global::System.InvalidCastException();
					}
				}
				SetLayerInternal(item as global::UnityEngine.Transform, layer);
			}
		}
	}
}
