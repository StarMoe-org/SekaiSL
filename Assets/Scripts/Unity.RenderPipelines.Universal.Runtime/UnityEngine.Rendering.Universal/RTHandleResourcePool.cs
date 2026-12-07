using System.Collections.Generic;
using System.Text;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	internal class RTHandleResourcePool
	{
		protected global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.SortedList<int, (global::UnityEngine.Rendering.RTHandle resource, int frameIndex)>> m_ResourcePool = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.SortedList<int, (global::UnityEngine.Rendering.RTHandle, int)>>();

		protected global::System.Collections.Generic.List<int> m_RemoveList = new global::System.Collections.Generic.List<int>(32);

		protected static int s_CurrentStaleResourceCount = 0;

		protected static int s_StaleResourceLifetime = 3;

		protected static int s_StaleResourceMaxCapacity = 32;

		internal int staleResourceCapacity
		{
			get
			{
				return s_StaleResourceMaxCapacity;
			}
			set
			{
				if (s_StaleResourceMaxCapacity != value)
				{
					s_StaleResourceMaxCapacity = value;
					Cleanup();
				}
			}
		}

		internal bool AddResourceToPool(in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc texDesc, global::UnityEngine.Rendering.RTHandle resource, int currentFrameIndex)
		{
			int num = s_CurrentStaleResourceCount;
			int num2 = s_StaleResourceMaxCapacity;
			if (num < num2)
			{
				int hashCodeWithNameHash = GetHashCodeWithNameHash(in texDesc);
				global::System.Collections.Generic.SortedList<int, (global::UnityEngine.Rendering.RTHandle, int)> sortedList;
				if (m_ResourcePool.TryGetValue(hashCodeWithNameHash, out global::System.Collections.Generic.SortedList<int, (global::UnityEngine.Rendering.RTHandle, int)> value))
				{
					sortedList = value;
				}
				else
				{
					sortedList = new global::System.Collections.Generic.SortedList<int, (global::UnityEngine.Rendering.RTHandle, int)>(s_StaleResourceMaxCapacity);
					m_ResourcePool.Add(hashCodeWithNameHash, sortedList);
				}
				int instanceID = resource.GetInstanceID();
				(global::UnityEngine.Rendering.RTHandle, int) tuple = default;
				sortedList.Add(instanceID, (resource, currentFrameIndex));
				s_CurrentStaleResourceCount++;
			}
			return num < num2;
		}

		internal bool TryGetResource(in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc texDesc, out global::UnityEngine.Rendering.RTHandle resource, bool usepool = true)
		{
			int hashCodeWithNameHash = GetHashCodeWithNameHash(in texDesc);
			if (usepool)
			{
				if (!m_ResourcePool.TryGetValue(hashCodeWithNameHash, out global::System.Collections.Generic.SortedList<int, (global::UnityEngine.Rendering.RTHandle, int)> value))
				{
					resource = null;
					return false;
				}
				if (value.Count < 1)
				{
					resource = null;
					return false;
				}
				resource = value.Values[value.Count + -1].Item1;
				int count = value.Count;
				value.RemoveAt(count + -1);
				s_CurrentStaleResourceCount += -1;
				return true;
			}
			resource = null;
			return false;
		}

		internal void Cleanup()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.SortedList<int, (global::UnityEngine.Rendering.RTHandle, int)>> item in m_ResourcePool)
			{
				foreach (global::System.Collections.Generic.KeyValuePair<int, (global::UnityEngine.Rendering.RTHandle, int)> item2 in item.Value)
				{
					item2.Value.Item1.Release();
				}
			}
			m_ResourcePool.Clear();
			s_CurrentStaleResourceCount = 0;
		}

		protected static bool ShouldReleaseResource(int lastUsedFrameIndex, int currentFrameIndex)
		{
			return s_StaleResourceLifetime + lastUsedFrameIndex < currentFrameIndex;
		}

		internal void PurgeUnusedResources(int currentFrameIndex)
		{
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
						if (ShouldReleaseResource(tuple.Item2, currentFrameIndex))
						{
							tuple.Item1.Release();
							m_RemoveList.Add(keys[num]);
							s_CurrentStaleResourceCount += -1;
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

		internal void LogDebugInfo()
		{
			global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
			global::System.Text.StringBuilder stringBuilder2 = stringBuilder.AppendFormat("RTHandleResourcePool for frame {0}, Total stale resources {1}", global::UnityEngine.Time.frameCount, s_CurrentStaleResourceCount);
			global::System.Text.StringBuilder stringBuilder3 = stringBuilder.AppendLine();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.SortedList<int, (global::UnityEngine.Rendering.RTHandle, int)>> item in m_ResourcePool)
			{
				global::System.Collections.Generic.IList<int> keys = item.Value.Keys;
				global::System.Collections.Generic.IList<(global::UnityEngine.Rendering.RTHandle, int)> values = item.Value.Values;
				if (item.Value.Count < 1)
				{
					continue;
				}
				int num = 0;
				while (true)
				{
					(global::UnityEngine.Rendering.RTHandle, int) tuple = values[num];
					global::System.Text.StringBuilder stringBuilder4 = stringBuilder.AppendFormat("Resrouce in pool: Name {0} Last active frame index {1} Size {2} x {3} x {4}", tuple.Item1.name, tuple.Item2, tuple.Item1.rt.descriptor.width, tuple.Item1.rt.descriptor.height, tuple.Item1.rt.descriptor.volumeDepth);
					global::System.Text.StringBuilder stringBuilder5 = stringBuilder.AppendLine();
					if (num + 1 >= item.Value.Count)
					{
						break;
					}
					num++;
				}
			}
			global::UnityEngine.Debug.Log(stringBuilder);
		}

		internal int GetHashCodeWithNameHash(in global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc texDesc)
		{
			int hashCode = texDesc.GetHashCode();
			return texDesc.name.GetHashCode() + hashCode * 23;
		}

		internal static global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc CreateTextureDesc(global::UnityEngine.RenderTextureDescriptor desc, global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode textureSizeMode = global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureSizeMode.Explicit, int anisoLevel = 1, float mipMapBias = 0f, global::UnityEngine.FilterMode filterMode = global::UnityEngine.FilterMode.Point, global::UnityEngine.TextureWrapMode wrapMode = global::UnityEngine.TextureWrapMode.Clamp, string name = "")
		{
			global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc textureDesc = default;
			textureDesc = new global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc(desc.width, desc.height);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = desc;
			int depthBufferBits = renderTextureDescriptor.depthBufferBits;
			global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = renderTextureDescriptor.graphicsFormat;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			bool enableRandomWrite = renderTextureDescriptor2.enableRandomWrite;
			bool useMipMap = renderTextureDescriptor2.useMipMap;
			bool autoGenerateMips = renderTextureDescriptor2.autoGenerateMips;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
			bool bindMS = renderTextureDescriptor3.bindMS;
			bool useDynamicScale = renderTextureDescriptor3.useDynamicScale;
			return new global::UnityEngine.Experimental.Rendering.RenderGraphModule.TextureDesc
			{
				sizeMode = textureSizeMode,
				width = textureDesc.width,
				height = textureDesc.height,
				slices = desc.volumeDepth,
				scale = textureDesc.scale,
				func = textureDesc.func,
				depthBufferBits = (global::UnityEngine.Rendering.DepthBits)depthBufferBits,
				colorFormat = graphicsFormat,
				filterMode = filterMode,
				wrapMode = wrapMode,
				dimension = renderTextureDescriptor.dimension,
				enableRandomWrite = enableRandomWrite,
				useMipMap = useMipMap,
				autoGenerateMips = autoGenerateMips,
				isShadowMap = (renderTextureDescriptor2.shadowSamplingMode != global::UnityEngine.Rendering.ShadowSamplingMode.None),
				anisoLevel = anisoLevel,
				mipMapBias = mipMapBias,
				msaaSamples = (global::UnityEngine.Rendering.MSAASamples)renderTextureDescriptor2.msaaSamples,
				bindTextureMS = bindMS,
				useDynamicScale = useDynamicScale,
				name = name,
				fastMemoryDesc = textureDesc.fastMemoryDesc,
				fallBackToBlackTexture = textureDesc.fallBackToBlackTexture,
				disableFallBackToImportedTexture = textureDesc.disableFallBackToImportedTexture,
				clearBuffer = textureDesc.clearBuffer,
				clearColor = textureDesc.clearColor
			};
		}
	}
}
