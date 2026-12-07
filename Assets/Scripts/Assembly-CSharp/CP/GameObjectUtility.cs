using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using Sekai;
using Unity.Mathematics;
using UnityEngine;

namespace CP
{
	public static class GameObjectUtility
	{
		public static global::UnityEngine.GameObject Instantiate(global::UnityEngine.GameObject prefab)
		{
			return UnityEngine.Object.Instantiate(prefab);
		}

		public static global::UnityEngine.GameObject Instantiate(global::UnityEngine.GameObject prefab, global::UnityEngine.Transform parent)
		{
			return UnityEngine.Object.Instantiate(prefab, parent);
		}

		public static global::UnityEngine.GameObject Instantiate(global::UnityEngine.GameObject prefab, global::UnityEngine.Vector3 createPosition, global::UnityEngine.Transform parent)
		{
			return UnityEngine.Object.Instantiate(prefab, createPosition, global::Unity.Mathematics.quaternion.identity, parent);
		}

		public static global::UnityEngine.GameObject Instantiate(global::UnityEngine.GameObject prefab, global::UnityEngine.Transform parent, string name)
		{
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(prefab, parent);
			gameObject.name = name;
			return gameObject;
		}

		public static T Instantiate<T>(global::UnityEngine.GameObject prefab) where T : global::UnityEngine.MonoBehaviour
		{
			return UnityEngine.Object.Instantiate(prefab).GetComponent<T>();
		}

		public static T Instantiate<T>(global::UnityEngine.GameObject prefab, global::UnityEngine.Transform parent) where T : global::UnityEngine.MonoBehaviour
		{
			return UnityEngine.Object.Instantiate(prefab, parent).GetComponent<T>();
		}

		public static T Instantiate<T>(global::UnityEngine.GameObject prefab, global::UnityEngine.Vector3 createPosition, global::UnityEngine.Transform parent) where T : global::UnityEngine.MonoBehaviour
		{
			return UnityEngine.Object.Instantiate(prefab, createPosition, global::Unity.Mathematics.quaternion.identity, parent).GetComponent<T>();
		}

		public static T Instantiate<T>(global::UnityEngine.GameObject prefab, global::UnityEngine.Transform parent, string name) where T : global::UnityEngine.MonoBehaviour
		{
			global::UnityEngine.GameObject gameObject = UnityEngine.Object.Instantiate(prefab, parent);
			gameObject.name = name;
			return gameObject.GetComponent<T>();
		}

		public static T Instantiate<T>(T prefab, global::UnityEngine.Transform parent) where T : global::UnityEngine.MonoBehaviour
		{
			return Instantiate<T>(prefab.gameObject, parent);
		}

		public static global::UnityEngine.GameObject Instantiate(global::UnityEngine.GameObject prefab, global::UnityEngine.Transform parent, bool isWorldSpace)
		{
			return UnityEngine.Object.Instantiate(prefab, parent, isWorldSpace);
		}

		public static global::UnityEngine.GameObject Instantiate(global::UnityEngine.GameObject prefab, global::UnityEngine.Vector3 parent, global::UnityEngine.Quaternion quaternion)
		{
			return UnityEngine.Object.Instantiate(prefab, parent, quaternion);
		}

		public static void DestroyInTransform(global::UnityEngine.Transform target)
		{
			foreach (global::UnityEngine.Transform item in target)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		public static void Destroy(global::UnityEngine.GameObject gameObject, bool isImmediate = false)
		{
			if (gameObject == null)
			{
				return;
			}
			if (!isImmediate)
			{
				if (!global::UnityEngine.Application.isPlaying)
				{
					UnityEngine.Object.DestroyImmediate(gameObject);
				}
				else
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
		}

		public static void ChangeLayer(global::UnityEngine.GameObject targetObject, int layerIndex, bool includeChildren)
		{
			targetObject.layer = layerIndex;
			if (includeChildren && targetObject.transform.childCount >= 1)
			{
				ChangeLayerChildren(targetObject.transform, layerIndex);
			}
		}

		public static void ChangeLayerToMainCamera(global::UnityEngine.GameObject targetObject, bool includeChildren)
		{
			ChangeLayer(targetObject, global::Sekai.LayerID.MainCamera, includeChildren);
		}

		private static void ChangeLayerChildren(global::UnityEngine.Transform targetTrans, int layerId)
		{
			if (targetTrans.childCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				global::UnityEngine.Transform child = targetTrans.GetChild(num);
				child.gameObject.layer = layerId;
				if (child.childCount >= 1)
				{
					ChangeLayerChildren(child, layerId);
				}
				if (num + 1 >= targetTrans.childCount)
				{
					break;
				}
				num++;
			}
		}

		public static void ExecuteProcessRecursion<T>(global::UnityEngine.Transform targetTrans, global::System.Action<T> process) where T : UnityEngine.Object
		{
			ExecuteProcessRecursionCore(targetTrans, process);
		}

		private static void ExecuteProcessRecursionCore<T>(global::UnityEngine.Transform targetTrans, global::System.Action<T> process) where T : UnityEngine.Object
		{
			T component = targetTrans.GetComponent<T>();
			bool flag = component != null;
			if (process != null && flag)
			{
				process(component);
			}
			if (targetTrans.childCount < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				ExecuteProcessRecursionCore(targetTrans.GetChild(num), process);
				if (num + 1 >= targetTrans.childCount)
				{
					break;
				}
				num++;
			}
		}

		public static string GetHierarchyPath(global::UnityEngine.Transform target)
		{
			string text = target.gameObject.name;
			global::UnityEngine.Transform transform = target;
			while (true)
			{
				transform = transform.parent;
				if (!(transform != null))
				{
					break;
				}
				text = transform.name + "/" + text;
			}
			return text;
		}

		public static global::System.Collections.Generic.List<global::UnityEngine.GameObject> GetAllChildren(global::UnityEngine.GameObject obj)
		{
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> list = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
			global::System.Collections.Generic.List<global::UnityEngine.GameObject> allChildren = list;
			GetAllChildren(obj, ref allChildren);
			return list;
		}

		public static void GetAllChildren(global::UnityEngine.GameObject obj, ref global::System.Collections.Generic.List<global::UnityEngine.GameObject> allChildren)
		{
			global::UnityEngine.Transform componentInChildren = obj.GetComponentInChildren<global::UnityEngine.Transform>();
			if (componentInChildren.childCount == 0)
			{
				return;
			}
			foreach (global::UnityEngine.Transform item in componentInChildren)
			{
				allChildren.Add(item.gameObject);
				GetAllChildren(item.gameObject, ref allChildren);
			}
		}

		[global::JetBrains.Annotations.ContractAnnotationAttribute("obj:null => true; obj:notnull => false")]
		public static bool IsNull<T>(T obj) where T : class
		{
			if (obj != null)
			{
				if (obj is UnityEngine.Object)
				{
					return obj as UnityEngine.Object == null;
				}
				return false;
			}
			return true;
		}
	}
}
