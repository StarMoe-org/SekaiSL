using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SRF
{
	public class Hierarchy
	{
		private static readonly char[] Seperator = new char[1] { '/' };

		private static readonly global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform> Cache = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Transform>();

		[global::System.ObsoleteAttribute("Use static Get() instead")]
		public global::UnityEngine.Transform this[string key] => Get(key);

		public static global::UnityEngine.Transform Get(string key)
		{
			global::UnityEngine.Transform transform;
			if (Cache.TryGetValue(key, out var value))
			{
				transform = value;
			}
			else
			{
				global::UnityEngine.GameObject gameObject = global::UnityEngine.GameObject.Find(key);
				if ((bool)gameObject)
				{
					transform = gameObject.transform;
					Cache.Add(key, transform);
				}
				else
				{
					string[] array = key.Split(Seperator, global::System.StringSplitOptions.RemoveEmptyEntries);
					transform = new global::UnityEngine.GameObject(array.Last()).transform;
					Cache.Add(key, transform);
					int num = array.Length;
					if (num != 1)
					{
						transform.parent = Get(string.Join("/", array, 0, num + -1));
					}
				}
			}
			return transform;
		}

		[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
		public static void RuntimeInitialize()
		{
			Cache.Clear();
		}
	}
}
