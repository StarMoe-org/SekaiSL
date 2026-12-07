using System.Collections.Generic;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class ComputeBufferPool : RenderGraphResourcePool<global::UnityEngine.ComputeBuffer>
	{
		protected override void ReleaseInternalResource(global::UnityEngine.ComputeBuffer res)
		{
			res.Release();
		}

		protected override string GetResourceName(global::UnityEngine.ComputeBuffer res)
		{
			return "ComputeBufferNameNotAvailable";
		}

		protected override long GetResourceSize(global::UnityEngine.ComputeBuffer res)
		{
			int count = res.count;
			return res.stride * count;
		}

		protected override string GetResourceTypeName()
		{
			return "ComputeBuffer";
		}

		protected override int GetSortIndex(global::UnityEngine.ComputeBuffer res)
		{
			return res.GetHashCode();
		}

		public override void PurgeUnusedResources(int currentFrameIndex)
		{
			RenderGraphResourcePool<global::UnityEngine.ComputeBuffer>.s_CurrentFrameIndex = currentFrameIndex;
			m_RemoveList.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.SortedList<int, (global::UnityEngine.ComputeBuffer, int)>> item in m_ResourcePool)
			{
				global::System.Collections.Generic.IList<int> keys = item.Value.Keys;
				global::System.Collections.Generic.IList<(global::UnityEngine.ComputeBuffer, int)> values = item.Value.Values;
				if (item.Value.Count >= 1)
				{
					int num = 0;
					while (true)
					{
						(global::UnityEngine.ComputeBuffer, int) tuple = values[num];
						if (RenderGraphResourcePool<global::UnityEngine.ComputeBuffer>.ShouldReleaseResource(lastUsedFrameIndex: tuple.Item2, currentFrameIndex: RenderGraphResourcePool<global::UnityEngine.ComputeBuffer>.s_CurrentFrameIndex))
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
