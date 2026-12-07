using System.Collections.Generic;
using UnityEngine.Profiling;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class TexturePool : RenderGraphResourcePool<global::UnityEngine.Rendering.RTHandle>
	{
		protected override void ReleaseInternalResource(global::UnityEngine.Rendering.RTHandle res)
		{
			res.Release();
		}

		protected override string GetResourceName(global::UnityEngine.Rendering.RTHandle res)
		{
			return res.m_RT.name;
		}

		protected override long GetResourceSize(global::UnityEngine.Rendering.RTHandle res)
		{
			return global::UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(res.m_RT);
		}

		protected override string GetResourceTypeName()
		{
			return "Texture";
		}

		protected override int GetSortIndex(global::UnityEngine.Rendering.RTHandle res)
		{
			return res.GetInstanceID();
		}

		public override void PurgeUnusedResources(int currentFrameIndex)
		{
			RenderGraphResourcePool<global::UnityEngine.Rendering.RTHandle>.s_CurrentFrameIndex = currentFrameIndex;
			m_RemoveList.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.SortedList<int, (global::UnityEngine.Rendering.RTHandle, int)>> item in m_ResourcePool)
			{
				global::System.Collections.Generic.IList<int> keys = item.Value.Keys;
				global::System.Collections.Generic.IList<(global::UnityEngine.Rendering.RTHandle, int)> values = item.Value.Values;
				if (item.Value.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						(global::UnityEngine.Rendering.RTHandle, int) tuple = values[num];
						if (RenderGraphResourcePool<global::UnityEngine.Rendering.RTHandle>.ShouldReleaseResource(lastUsedFrameIndex: tuple.Item2, currentFrameIndex: RenderGraphResourcePool<global::UnityEngine.Rendering.RTHandle>.s_CurrentFrameIndex))
						{
							tuple.Item1.Release();
							m_RemoveList.Add(keys[num]);
						}
						if (num + 1 >= item.Value.Count)
						{
							break;
						}
						num++;
					}
				}
				foreach (int remove in m_RemoveList)
				{
					bool flag = item.Value.Remove(remove);
				}
			}
		}
	}
}
