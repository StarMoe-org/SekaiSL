using System;
using UnityEngine;

namespace Sekai.Extensions
{
	public static class GameObjectExtensions
	{
		public static void SetLayer(this global::UnityEngine.GameObject gameObject, int layer, bool needSetChildren = true)
		{
			if (gameObject == null)
			{
				return;
			}
			gameObject.layer = layer;
			if (!needSetChildren)
			{
				return;
			}
			foreach (global::UnityEngine.Transform item in gameObject.transform)
			{
				item.gameObject.SetLayer(layer);
			}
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

		public static T GetComponentOrAdd<T>(this global::UnityEngine.GameObject obj, global::System.Type type) where T : global::UnityEngine.Component
		{
			T val2;
			if (obj.GetComponent(type) is T val)
			{
				val2 = val;
				if (val2 is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val2 = null;
			}
			if (val2 == null)
			{
				if (obj.AddComponent(type) is T val3)
				{
					val2 = val3;
					if (val2 is null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					val2 = null;
				}
			}
			return val2;
		}

		public static void RemoveComponentIfExists<T>(this global::UnityEngine.GameObject obj) where T : global::UnityEngine.Component
		{
			T component = obj.GetComponent<T>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
		}
	}
}
