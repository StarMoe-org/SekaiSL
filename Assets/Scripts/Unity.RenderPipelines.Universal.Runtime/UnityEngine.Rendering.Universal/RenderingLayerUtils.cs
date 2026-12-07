using System;
using System.Collections.Generic;
using Sekai.Rendering;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	internal static class RenderingLayerUtils
	{
		public enum Event
		{
			DepthNormalPrePass,
			Opaque
		}

		public enum MaskSize
		{
			Bits8,
			Bits16,
			Bits24,
			Bits32
		}

		public static void CombineRendererEvents(bool isDeferred, int msaaSampleCount, Event rendererEvent, ref Event combinedEvent)
		{
			Event obj;
			if (msaaSampleCount >= 2 && !isDeferred)
			{
				obj = Event.DepthNormalPrePass;
			}
			else
			{
				Event obj2 = combinedEvent;
				obj = ((obj2 >= rendererEvent) ? rendererEvent : obj2);
			}
			combinedEvent = obj;
		}

		public static bool RequireRenderingLayers(UniversalRendererData universalRendererData, int msaaSampleCount, out Event combinedEvent, out MaskSize combinedMaskSize)
		{
			combinedEvent = Event.Opaque;
			combinedMaskSize = MaskSize.Bits8;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRendererFeature> rendererFeatures = universalRendererData.m_RendererFeatures;
			RenderingMode renderingMode = universalRendererData.renderingMode;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRendererFeature>.Enumerator enumerator = rendererFeatures.GetEnumerator();
			bool flag = false;
			try
			{
				while (enumerator.MoveNext())
				{
					ScriptableRendererFeature current = enumerator.Current;
					if (current.isActive)
					{
						bool flag2 = current.RequireRenderingLayers(renderingMode == RenderingMode.Deferred, universalRendererData.accurateGbufferNormals, out var atEvent, out var maskSize);
						Event obj = combinedEvent;
						combinedEvent = ((obj >= atEvent) ? atEvent : obj);
						MaskSize maskSize2 = combinedMaskSize;
						combinedMaskSize = ((maskSize2 <= maskSize) ? maskSize : maskSize2);
						flag = flag || flag2;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			if (msaaSampleCount >= 2 && renderingMode != RenderingMode.Deferred && combinedEvent == Event.Opaque)
			{
				combinedEvent = Event.DepthNormalPrePass;
			}
			if ((bool)UniversalRenderPipelineGlobalSettings.instance)
			{
				int num = UniversalRenderPipelineGlobalSettings.instance.renderingLayerMaskNames.Length;
				int num2 = (((uint)((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3) > 4u) ? 3 : (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 != 0) ? (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 != 1) ? (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 == 2) ? 1 : (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 != 3) ? 3 : 2)) : 0) : 0));
				MaskSize maskSize3 = combinedMaskSize;
				combinedMaskSize = (((int)maskSize3 <= num2) ? ((MaskSize)num2) : maskSize3);
			}
			return flag;
		}

		public static bool RequireRenderingLayers(UniversalRenderer universalRenderer, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRendererFeature> rendererFeatures, int msaaSampleCount, out Event combinedEvent, out MaskSize combinedMaskSize)
		{
			combinedEvent = Event.Opaque;
			combinedMaskSize = MaskSize.Bits8;
			RenderingMode renderingModeActual = universalRenderer.renderingModeActual;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRendererFeature>.Enumerator enumerator = rendererFeatures.GetEnumerator();
			bool flag = false;
			try
			{
				while (enumerator.MoveNext())
				{
					ScriptableRendererFeature current = enumerator.Current;
					if (current.isActive)
					{
						bool flag2 = current.RequireRenderingLayers(renderingModeActual == RenderingMode.Deferred, universalRenderer.accurateGbufferNormals, out var atEvent, out var maskSize);
						Event obj = combinedEvent;
						combinedEvent = ((obj >= atEvent) ? atEvent : obj);
						MaskSize maskSize2 = combinedMaskSize;
						combinedMaskSize = ((maskSize2 <= maskSize) ? maskSize : maskSize2);
						flag = flag || flag2;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			if (msaaSampleCount >= 2 && combinedEvent == Event.Opaque)
			{
				combinedEvent = Event.DepthNormalPrePass;
			}
			if ((bool)UniversalRenderPipelineGlobalSettings.instance)
			{
				int num = UniversalRenderPipelineGlobalSettings.instance.renderingLayerMaskNames.Length;
				int num2 = (((uint)((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3) > 4u) ? 3 : (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 != 0) ? (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 != 1) ? (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 == 2) ? 1 : (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 != 3) ? 3 : 2)) : 0) : 0));
				MaskSize maskSize3 = combinedMaskSize;
				combinedMaskSize = (((int)maskSize3 <= num2) ? ((MaskSize)num2) : maskSize3);
			}
			return flag;
		}

		public static bool RequireRenderingLayers(global::Sekai.Rendering.SekaiRenderer universalRenderer, global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRendererFeature> rendererFeatures, int msaaSampleCount, out Event combinedEvent, out MaskSize combinedMaskSize)
		{
			combinedEvent = Event.Opaque;
			combinedMaskSize = MaskSize.Bits8;
			RenderingMode renderingModeActual = universalRenderer.renderingModeActual;
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.Universal.ScriptableRendererFeature>.Enumerator enumerator = rendererFeatures.GetEnumerator();
			bool flag = false;
			try
			{
				while (enumerator.MoveNext())
				{
					ScriptableRendererFeature current = enumerator.Current;
					if (current.isActive)
					{
						bool flag2 = current.RequireRenderingLayers(renderingModeActual == RenderingMode.Deferred, universalRenderer.accurateGbufferNormals, out var atEvent, out var maskSize);
						Event obj = combinedEvent;
						combinedEvent = ((obj >= atEvent) ? atEvent : obj);
						MaskSize maskSize2 = combinedMaskSize;
						combinedMaskSize = ((maskSize2 <= maskSize) ? maskSize : maskSize2);
						flag = flag || flag2;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
			if (msaaSampleCount >= 2 && combinedEvent == Event.Opaque)
			{
				combinedEvent = Event.DepthNormalPrePass;
			}
			if ((bool)UniversalRenderPipelineGlobalSettings.instance)
			{
				int num = UniversalRenderPipelineGlobalSettings.instance.renderingLayerMaskNames.Length;
				int num2 = (((uint)((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3) > 4u) ? 3 : (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 != 0) ? (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 != 1) ? (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 == 2) ? 1 : (((int)((uint)((num + 7 >= 0) ? (num + 7) : (num + 14)) >> 3 << 3) >> 3 != 3) ? 3 : 2)) : 0) : 0));
				MaskSize maskSize3 = combinedMaskSize;
				combinedMaskSize = (((int)maskSize3 <= num2) ? ((MaskSize)num2) : maskSize3);
			}
			return flag;
		}

		public static void SetupProperties(global::UnityEngine.Rendering.CommandBuffer cmd, MaskSize maskSize)
		{
			int bits = GetBits(maskSize);
			cmd.SetGlobalInt(ShaderPropertyId.renderingLayerMaxInt, (bits != 32) ? (~(-1 << bits)) : (-1));
			cmd.SetGlobalFloat(ShaderPropertyId.renderingLayerRcpMaxInt, 1f / (float)((bits != 32) ? ((uint)(~(-1 << bits))) : uint.MaxValue));
		}

		public static global::UnityEngine.Experimental.Rendering.GraphicsFormat GetFormat(MaskSize maskSize)
		{
			if ((uint)maskSize < 4u)
			{
				return maskSize switch
				{
					MaskSize.Bits8 => global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm, 
					MaskSize.Bits16 => global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_UNorm, 
					_ => global::UnityEngine.Experimental.Rendering.GraphicsFormat.R32_SFloat, 
				};
			}
			throw new global::System.NotImplementedException();
		}

		public static uint ToValidRenderingLayers(uint renderingLayers)
		{
			if (!UniversalRenderPipelineGlobalSettings.instance)
			{
				return renderingLayers;
			}
			return UniversalRenderPipelineGlobalSettings.instance.validRenderingLayers & renderingLayers;
		}

		private static MaskSize GetMaskSize(int bits)
		{
			if ((uint)((int)((uint)((bits + 7 >= 0) ? (bits + 7) : (bits + 14)) >> 3 << 3) >> 3) <= 4u)
			{
				return ((int)((uint)((bits + 7 >= 0) ? (bits + 7) : (bits + 14)) >> 3 << 3) >> 3 != 0) ? (((int)((uint)((bits + 7 >= 0) ? (bits + 7) : (bits + 14)) >> 3 << 3) >> 3 != 1) ? (((int)((uint)((bits + 7 >= 0) ? (bits + 7) : (bits + 14)) >> 3 << 3) >> 3 == 2) ? MaskSize.Bits16 : (((int)((uint)((bits + 7 >= 0) ? (bits + 7) : (bits + 14)) >> 3 << 3) >> 3 != 3) ? MaskSize.Bits32 : MaskSize.Bits24)) : MaskSize.Bits8) : MaskSize.Bits8;
			}
			return MaskSize.Bits32;
		}

		private static int GetBits(MaskSize maskSize)
		{
			if ((uint)maskSize < 4u)
			{
				return ((int)(maskSize & (MaskSize)0x1FFFFFFF) << 3) + 8;
			}
			throw new global::System.NotImplementedException();
		}

		private static Event Combine(Event a, Event b)
		{
			return (a >= b) ? b : a;
		}

		private static MaskSize Combine(MaskSize a, MaskSize b)
		{
			return (a <= b) ? b : a;
		}
	}
}
