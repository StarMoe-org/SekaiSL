using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public sealed class VolumeProfile : global::UnityEngine.ScriptableObject
	{
		public global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> components = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent>();

		[global::System.NonSerializedAttribute]
		public bool isDirty = true;

		private void OnEnable()
		{
			components.RemoveAll((VolumeComponent x) => x == null);
		}

		internal void OnDisable()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> list = components;
			if (list == null)
			{
				return;
			}
			for (int num = 0; num < list.Count; num++)
			{
				if (list[num] != null)
				{
					components[num].Release();
				}
				list = components;
			}
		}

		public void Reset()
		{
			isDirty = true;
		}

		public T Add<T>(bool overrides = false) where T : VolumeComponent
		{
			VolumeComponent volumeComponent = Add(typeof(T), overrides);
			T val;
			if (volumeComponent is not null)
			{
				val = volumeComponent as T;
				if (val is null)
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				val = null;
			}
			return val;
		}

		public VolumeComponent Add(global::System.Type type, bool overrides = false)
		{
			if (!Has(type))
			{
				VolumeComponent volumeComponent = (VolumeComponent)global::UnityEngine.ScriptableObject.CreateInstance(type);
				volumeComponent.SetOverridesTo(volumeComponent.parameterList, overrides);
				components.Add(volumeComponent);
				isDirty = true;
				return volumeComponent;
			}
			throw new global::System.InvalidOperationException("Component already exists in the volume");
		}

		public void Remove<T>() where T : VolumeComponent
		{
			Remove(typeof(T));
		}

		public void Remove(global::System.Type type)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> list = components;
			int num = 0;
			bool flag = false;
			while (true)
			{
				if (num >= list.Count)
				{
					return;
				}
				if (list[num].GetType() == type)
				{
					break;
				}
				list = components;
				int num2 = num + 1;
				flag = (uint)(num + 1) >> 31 != 0;
				num = num2;
			}
			if (!flag)
			{
				components.RemoveAt(num);
				isDirty = true;
			}
		}

		public bool Has<T>() where T : VolumeComponent
		{
			return Has(typeof(T));
		}

		public bool Has(global::System.Type type)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent>.Enumerator enumerator = components.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (!(enumerator.Current.GetType() == type))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public bool HasSubclassOf(global::System.Type type)
		{
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent>.Enumerator enumerator = components.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					if (!enumerator.Current.GetType().IsSubclassOf(type))
					{
						continue;
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public bool TryGet<T>(out T component) where T : VolumeComponent
		{
			return TryGet<T>(typeof(T), out component);
		}

		public bool TryGet<T>(global::System.Type type, out T component) where T : VolumeComponent
		{
			component = null;
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent>.Enumerator enumerator = components.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					VolumeComponent current = enumerator.Current;
					if (!(current.GetType() == type))
					{
						continue;
					}
					if (!(current is T val))
					{
						throw new global::System.InvalidCastException();
					}
					component = val;
					if (!(current is T))
					{
						throw new global::System.InvalidCastException();
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public bool TryGetSubclassOf<T>(global::System.Type type, out T component) where T : VolumeComponent
		{
			component = null;
			bool flag;
			int num;
			using (global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent>.Enumerator enumerator = components.GetEnumerator())
			{
				while (true)
				{
					flag = enumerator.MoveNext();
					if (!flag)
					{
						num = 5;
						break;
					}
					VolumeComponent current = enumerator.Current;
					if (!current.GetType().IsSubclassOf(type))
					{
						continue;
					}
					if (!(current is T val))
					{
						throw new global::System.InvalidCastException();
					}
					component = val;
					if (!(current is T))
					{
						throw new global::System.InvalidCastException();
					}
					num = 4;
					break;
				}
			}
			return flag && num == 4;
		}

		public bool TryGetAllSubclassOf<T>(global::System.Type type, global::System.Collections.Generic.List<T> result) where T : VolumeComponent
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> list = components;
			int count = result.Count;
			foreach (VolumeComponent item2 in list)
			{
				if (item2.GetType().IsSubclassOf(type))
				{
					if (!(item2 is T item))
					{
						throw new global::System.InvalidCastException();
					}
					result.Add(item);
				}
			}
			return count != result.Count;
		}

		public override int GetHashCode()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> list = components;
			int num = 0;
			int num2 = 17;
			while (num < list.Count)
			{
				int hashCode = list[num].GetHashCode();
				list = components;
				num++;
				num2 = hashCode + num2 * 23;
			}
			return num2;
		}

		internal int GetComponentListHashCode()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> list = components;
			int num = 0;
			int num2 = 17;
			while (num < list.Count)
			{
				int hashCode = list[num].GetType().GetHashCode();
				list = components;
				num++;
				num2 = hashCode + num2 * 23;
			}
			return num2;
		}

		internal void Sanitize()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.VolumeComponent> list = components;
			int count = list.Count;
			if (count + -1 < 0)
			{
				return;
			}
			int num = count + -1;
			while (true)
			{
				if (list[num] == null)
				{
					components.RemoveAt(num);
				}
				if (num + -1 < 0)
				{
					break;
				}
				list = components;
				num += -1;
			}
		}
	}
}
