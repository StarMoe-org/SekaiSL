using System;
using System.Collections.Generic;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal abstract class RenderGraphResourcePool<Type> : IRenderGraphResourcePool where Type : class
	{
		internal struct ResourceLogInfo
		{
			public string name;

			public long size;
		}

		protected global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.SortedList<int, (Type resource, int frameIndex)>> m_ResourcePool = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.SortedList<int, (Type, int)>>();

		protected global::System.Collections.Generic.List<int> m_RemoveList = new global::System.Collections.Generic.List<int>(32);

		private global::System.Collections.Generic.List<(int, Type)> m_FrameAllocatedResources = new global::System.Collections.Generic.List<(int, Type)>();

		protected static int s_CurrentFrameIndex;

		private const int kStaleResourceLifetime = 10;

		protected abstract void ReleaseInternalResource(Type res);

		protected abstract string GetResourceName(Type res);

		protected abstract long GetResourceSize(Type res);

		protected abstract string GetResourceTypeName();

		protected abstract int GetSortIndex(Type res);

		public void ReleaseResource(int hash, Type resource, int currentFrameIndex)
		{
			global::System.Collections.Generic.SortedList<int, (Type, int)> sortedList;
			if (m_ResourcePool.TryGetValue(hash, out global::System.Collections.Generic.SortedList<int, (Type, int)> value))
			{
				sortedList = value;
			}
			else
			{
				sortedList = new global::System.Collections.Generic.SortedList<int, (Type, int)>();
				m_ResourcePool.Add(hash, sortedList);
			}
			int sortIndex = GetSortIndex(resource);
			(Type, int) tuple = default;
			sortedList.Add(sortIndex, (resource, currentFrameIndex));
		}

		public bool TryGetResource(int hashCode, out Type resource)
		{
			if (m_ResourcePool.TryGetValue(hashCode, out global::System.Collections.Generic.SortedList<int, (Type, int)> value))
			{
				if (value.Count < 1)
				{
					resource = null;
					return false;
				}
				resource = value.Values[value.Count + -1].Item1;
				int count = value.Count;
				value.RemoveAt(count + -1);
				return true;
			}
			resource = null;
			return false;
		}

		public override void Cleanup()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.SortedList<int, (Type, int)>> item in m_ResourcePool)
			{
				foreach (global::System.Collections.Generic.KeyValuePair<int, (Type, int)> item2 in item.Value)
				{
					ReleaseInternalResource(item2.Value.Item1);
				}
			}
		}

		public void RegisterFrameAllocation(int hash, Type value)
		{
			if (hash != -1)
			{
				global::System.Collections.Generic.List<(int, Type)> frameAllocatedResources = m_FrameAllocatedResources;
				(int, Type) tuple = default;
				frameAllocatedResources.Add((hash, value));
			}
		}

		public void UnregisterFrameAllocation(int hash, Type value)
		{
			if (hash != -1)
			{
				global::System.Collections.Generic.List<(int, Type)> frameAllocatedResources = m_FrameAllocatedResources;
				(int, Type) tuple = default;
				bool flag = frameAllocatedResources.Remove((hash, value));
			}
		}

		public override void CheckFrameAllocation(bool onException, int frameIndex)
		{
			global::System.Collections.Generic.List<(int, Type)> frameAllocatedResources = m_FrameAllocatedResources;
			if (frameAllocatedResources.Count != 0)
			{
				string text;
				if (onException)
				{
					text = "";
				}
				else
				{
					text = "RenderGraph: Not all resources of type " + GetResourceTypeName() + " were released. This can be caused by a resources being allocated but never read by any pass.";
					frameAllocatedResources = m_FrameAllocatedResources;
				}
				foreach (var item in frameAllocatedResources)
				{
					if (!onException)
					{
						text = text + "\n\t" + GetResourceName(item.Item2);
					}
					ReleaseResource(item.Item1, item.Item2, frameIndex);
				}
				global::UnityEngine.Debug.LogWarning(text);
				frameAllocatedResources = m_FrameAllocatedResources;
			}
			int count = frameAllocatedResources.Count;
			frameAllocatedResources.Clear();
		}

		public override void LogResources(RenderGraphLogger logger)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourcePool<Type>.ResourceLogInfo> list = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourcePool<Type>.ResourceLogInfo>();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.SortedList<int, (Type, int)>> item in m_ResourcePool)
			{
				foreach (global::System.Collections.Generic.KeyValuePair<int, (Type, int)> item2 in item.Value)
				{
					string resourceName = GetResourceName(item2.Value.Item1);
					long resourceSize = GetResourceSize(item2.Value.Item1);
					list.Add(new ResourceLogInfo
					{
						name = resourceName,
						size = resourceSize
					});
				}
			}
			logger.LogLine("== " + GetResourceTypeName() + " Resources ==");
			list.Sort((ResourceLogInfo a, ResourceLogInfo b) => (a.size < b.size) ? 1 : (-1));
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourcePool<Type>.ResourceLogInfo>.Enumerator enumerator3 = list.GetEnumerator();
			int num = 0;
			float num2 = 0f;
			float num3;
			try
			{
				while (true)
				{
					num3 = num2;
					if (!enumerator3.MoveNext())
					{
						break;
					}
					ResourceLogInfo current2 = enumerator3.Current;
					num3 = num2 + (float)current2.size * (1f / 1048576f);
					object arg = num;
					num3 = num2 + (float)current2.size * (1f / 1048576f);
					object arg2 = (float)current2.size * (1f / 1048576f);
					num3 = num2 + (float)current2.size * (1f / 1048576f);
					string format = $"[{arg:D2}]\t[{arg2:0.00} MB]\t{current2.name}";
					object[] args = global::System.Array.Empty<object>();
					num3 = num2 + (float)current2.size * (1f / 1048576f);
					logger.LogLine(format, args);
					int num4 = num + 1;
					num2 += (float)current2.size * (1f / 1048576f);
					num = num4;
				}
				num3 = num2;
			}
			finally
			{
				enumerator3.Dispose();
			}
			logger.LogLine($"\nTotal Size [{num3:0.00}]");
		}

		protected static bool ShouldReleaseResource(int lastUsedFrameIndex, int currentFrameIndex)
		{
			return lastUsedFrameIndex + 10 < currentFrameIndex;
		}
	}
}
