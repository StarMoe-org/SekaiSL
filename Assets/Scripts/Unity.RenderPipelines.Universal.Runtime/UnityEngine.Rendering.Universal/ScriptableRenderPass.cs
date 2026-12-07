using System;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.Collections;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Experimental.Rendering.RenderGraphModule;

namespace UnityEngine.Rendering.Universal
{
	public abstract class ScriptableRenderPass
	{
		public static global::UnityEngine.Rendering.RTHandle k_CameraTarget = global::UnityEngine.Rendering.RTHandles.Alloc(global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget);

		private global::UnityEngine.Rendering.RenderBufferStoreAction[] m_ColorStoreActions = new global::UnityEngine.Rendering.RenderBufferStoreAction[1];

		private global::UnityEngine.Rendering.RenderBufferStoreAction m_DepthStoreAction;

		private bool[] m_OverriddenColorStoreActions = new bool[1];

		private bool m_OverriddenDepthStoreAction;

		internal global::Unity.Collections.NativeArray<int> m_ColorAttachmentIndices;

		internal global::Unity.Collections.NativeArray<int> m_InputAttachmentIndices;

		internal bool m_UsesRTHandles;

		private global::UnityEngine.Rendering.RTHandle[] m_ColorAttachments;

		private global::UnityEngine.Rendering.RenderTargetIdentifier[] m_ColorAttachmentIds;

		internal global::UnityEngine.Rendering.RTHandle[] m_InputAttachments = new global::UnityEngine.Rendering.RTHandle[8];

		internal bool[] m_InputAttachmentIsTransient = new bool[8];

		private global::UnityEngine.Rendering.RTHandle m_DepthAttachment;

		private global::UnityEngine.Rendering.RenderTargetIdentifier m_DepthAttachmentId;

		private ScriptableRenderPassInput m_Input;

		private global::UnityEngine.Rendering.ClearFlag m_ClearFlag;

		private global::UnityEngine.Color m_ClearColor = new global::UnityEngine.Color
		{
			a = 1f
		};

		public RenderPassEvent renderPassEvent { get; set; }

		[global::System.ObsoleteAttribute("Use colorAttachmentHandles")]
		public global::UnityEngine.Rendering.RenderTargetIdentifier[] colorAttachments => m_ColorAttachmentIds;

		[global::System.ObsoleteAttribute("Use colorAttachmentHandle")]
		public global::UnityEngine.Rendering.RenderTargetIdentifier colorAttachment
		{
			get
			{
				global::UnityEngine.Rendering.RenderTargetIdentifier[] colorAttachmentIds = m_ColorAttachmentIds;
				if (colorAttachmentIds.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return colorAttachmentIds[0];
			}
		}

		[global::System.ObsoleteAttribute("Use depthAttachmentHandle")]
		public global::UnityEngine.Rendering.RenderTargetIdentifier depthAttachment
		{
			get
			{
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier;
				if (m_UsesRTHandles)
				{
					global::UnityEngine.Rendering.RenderTargetIdentifier nameID = m_DepthAttachment.nameID;
					renderTargetIdentifier = default;
					renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID, 0, global::UnityEngine.CubemapFace.Unknown, -1);
				}
				else
				{
					renderTargetIdentifier = m_DepthAttachmentId;
				}
				return renderTargetIdentifier;
			}
		}

		public global::UnityEngine.Rendering.RTHandle[] colorAttachmentHandles => m_ColorAttachments;

		public global::UnityEngine.Rendering.RTHandle colorAttachmentHandle => m_ColorAttachments[0];

		public global::UnityEngine.Rendering.RTHandle depthAttachmentHandle => m_DepthAttachment;

		public global::UnityEngine.Rendering.RenderBufferStoreAction[] colorStoreActions => m_ColorStoreActions;

		public global::UnityEngine.Rendering.RenderBufferStoreAction depthStoreAction => m_DepthStoreAction;

		internal bool[] overriddenColorStoreActions => m_OverriddenColorStoreActions;

		internal bool overriddenDepthStoreAction => m_OverriddenDepthStoreAction;

		public ScriptableRenderPassInput input => m_Input;

		public global::UnityEngine.Rendering.ClearFlag clearFlag => m_ClearFlag;

		public global::UnityEngine.Color clearColor => m_ClearColor;

		protected internal global::UnityEngine.Rendering.ProfilingSampler profilingSampler { get; set; }

		internal bool overrideCameraTarget { get; set; }

		internal bool isBlitRenderPass { get; set; }

		internal bool useNativeRenderPass { get; set; }

		internal int renderPassQueueIndex { get; set; }

		internal global::UnityEngine.Experimental.Rendering.GraphicsFormat[] renderTargetFormat { get; set; }

		[global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Never)]
		public virtual void FrameCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
			OnCameraCleanup(cmd);
		}

		internal static DebugHandler GetActiveDebugHandler(ref RenderingData renderingData)
		{
			DebugHandler debugHandler = renderingData.cameraData.renderer.DebugHandler;
			while (true)
			{
				if (debugHandler != null)
				{
					if (!debugHandler.IsActiveForCamera(ref renderingData.cameraData))
					{
						debugHandler = null;
						continue;
					}
					break;
				}
				debugHandler = null;
				break;
			}
			return debugHandler;
		}

		public ScriptableRenderPass()
		{
			m_UsesRTHandles = true;
			renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
			m_ColorAttachments = new global::UnityEngine.Rendering.RTHandle[8] { k_CameraTarget, null, null, null, null, null, null, null };
			m_InputAttachments = new global::UnityEngine.Rendering.RTHandle[8];
			m_InputAttachmentIsTransient = new bool[8];
			m_DepthAttachment = k_CameraTarget;
			m_ColorStoreActions = new global::UnityEngine.Rendering.RenderBufferStoreAction[8];
			m_DepthStoreAction = global::UnityEngine.Rendering.RenderBufferStoreAction.Store;
			m_OverriddenColorStoreActions = new bool[8];
			m_OverriddenDepthStoreAction = false;
			m_DepthAttachment = k_CameraTarget;
			m_DepthAttachmentId = m_DepthAttachment.nameID;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] array = new global::UnityEngine.Rendering.RenderTargetIdentifier[8]
			{
				k_CameraTarget.nameID,
				default,
				default,
				default,
				default,
				default,
				default,
				default
			};
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = 0;
			int num = array.Length;
			array[1] = renderTargetIdentifier;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = 0;
			int num2 = array.Length;
			array[2] = renderTargetIdentifier2;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier3 = 0;
			int num3 = array.Length;
			array[3] = renderTargetIdentifier3;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier4 = 0;
			int num4 = array.Length;
			array[4] = renderTargetIdentifier4;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier5 = 0;
			int num5 = array.Length;
			array[5] = renderTargetIdentifier5;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier6 = 0;
			int num6 = array.Length;
			array[6] = renderTargetIdentifier6;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier7 = 0;
			int num7 = array.Length;
			array[7] = renderTargetIdentifier7;
			m_ColorAttachmentIds = array;
			m_ClearColor.g = 0f;
			m_ClearColor.b = 0f;
			m_ClearFlag = global::UnityEngine.Rendering.ClearFlag.None;
			m_ClearColor.r = 0f;
			m_ClearColor.a = 1f;
			overrideCameraTarget = false;
			isBlitRenderPass = false;
			profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Unnamed_ScriptableRenderPass");
			useNativeRenderPass = true;
			renderPassQueueIndex = -1;
			renderTargetFormat = new global::UnityEngine.Experimental.Rendering.GraphicsFormat[8];
		}

		public void ConfigureInput(ScriptableRenderPassInput passInput)
		{
			m_Input = passInput;
		}

		public void ConfigureColorStoreAction(global::UnityEngine.Rendering.RenderBufferStoreAction storeAction, uint attachmentIndex = 0u)
		{
			m_ColorStoreActions[attachmentIndex] = storeAction;
			m_OverriddenColorStoreActions[attachmentIndex] = true;
		}

		public void ConfigureColorStoreActions(global::UnityEngine.Rendering.RenderBufferStoreAction[] storeActions)
		{
			int num = global::System.Math.Min(storeActions.Length, m_ColorStoreActions.Length);
			if (num < 1)
			{
				return;
			}
			global::UnityEngine.Rendering.RenderBufferStoreAction[] array = m_ColorStoreActions;
			int num2 = storeActions.Length;
			long num3 = 0L;
			int num4 = -32;
			while (true)
			{
				if ((uint)num2 == num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num3 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num3] = storeActions[(nint)num3];
				bool[] array2 = m_OverriddenColorStoreActions;
				if ((uint)num3 >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[(nint)(num4 + 32L)] = true;
				if (num == num3 + 1L)
				{
					break;
				}
				num3++;
				num4++;
			}
		}

		public void ConfigureDepthStoreAction(global::UnityEngine.Rendering.RenderBufferStoreAction storeAction)
		{
			m_DepthStoreAction = storeAction;
			m_OverriddenDepthStoreAction = true;
		}

		internal void ConfigureInputAttachments(global::UnityEngine.Rendering.RTHandle input, bool isTransient = false)
		{
			global::UnityEngine.Rendering.RTHandle[] inputAttachments = m_InputAttachments;
			if (inputAttachments == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (input != null)
			{
				if (((!inputAttachments.GetType().GetElementType().IsInstanceOfType(input)) ? null : input) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
				inputAttachments[0] = input;
				m_InputAttachmentIsTransient[0] = isTransient;
			}
			else
			{
				inputAttachments[0] = input;
				m_InputAttachmentIsTransient[0] = isTransient;
			}
		}

		internal void ConfigureInputAttachments(global::UnityEngine.Rendering.RTHandle[] inputs)
		{
			m_InputAttachments = inputs;
		}

		internal void ConfigureInputAttachments(global::UnityEngine.Rendering.RTHandle[] inputs, bool[] isTransient)
		{
			m_InputAttachments = inputs;
			m_InputAttachmentIsTransient = isTransient;
		}

		internal void SetInputAttachmentTransient(int idx, bool isTransient)
		{
			m_InputAttachmentIsTransient[idx] = isTransient;
		}

		internal bool IsInputAttachmentTransient(int idx)
		{
			return m_InputAttachmentIsTransient[idx];
		}

		public void ResetTarget()
		{
			overrideCameraTarget = false;
			m_UsesRTHandles = true;
			global::UnityEngine.Rendering.RenderTargetIdentifier depthAttachmentId = -1;
			m_DepthAttachment = null;
			m_DepthAttachmentId = depthAttachmentId;
			m_ColorAttachments[0] = null;
			m_ColorAttachmentIds[0] = -1;
			global::UnityEngine.Rendering.RTHandle[] array = m_ColorAttachments;
			long num = 0L;
			while (true)
			{
				if (num + 1L >= array.Length)
				{
					return;
				}
				array[(nint)(num + 1L)] = null;
				global::UnityEngine.Rendering.RenderTargetIdentifier[] colorAttachmentIds = m_ColorAttachmentIds;
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = 0;
				if ((uint)(num + 1L) >= (uint)colorAttachmentIds.Length)
				{
					break;
				}
				colorAttachmentIds[(nint)(num + 1L)] = renderTargetIdentifier;
				array = m_ColorAttachments;
				num++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		[global::System.ObsoleteAttribute("Use RTHandles for colorAttachment and depthAttachment")]
		public void ConfigureTarget(global::UnityEngine.Rendering.RenderTargetIdentifier colorAttachment, global::UnityEngine.Rendering.RenderTargetIdentifier depthAttachment)
		{
			m_DepthAttachmentId = depthAttachment;
			m_DepthAttachment = null;
			ConfigureTarget(colorAttachment);
		}

		public void ConfigureTarget(global::UnityEngine.Rendering.RTHandle colorAttachment, global::UnityEngine.Rendering.RTHandle depthAttachment)
		{
			m_DepthAttachment = depthAttachment;
			m_DepthAttachmentId = m_DepthAttachment.nameID;
			ConfigureTarget(colorAttachment);
		}

		[global::System.ObsoleteAttribute("Use RTHandles for colorAttachments and depthAttachment")]
		public void ConfigureTarget(global::UnityEngine.Rendering.RenderTargetIdentifier[] colorAttachments, global::UnityEngine.Rendering.RenderTargetIdentifier depthAttachment)
		{
			m_UsesRTHandles = false;
			overrideCameraTarget = true;
			uint validColorBufferCount = RenderingUtils.GetValidColorBufferCount(colorAttachments);
			int supportedRenderTargetCount = global::UnityEngine.SystemInfo.supportedRenderTargetCount;
			if (validColorBufferCount > supportedRenderTargetCount)
			{
				global::UnityEngine.Debug.LogError("Trying to set " + validColorBufferCount + " renderTargets, which is more than the maximum supported:" + global::UnityEngine.SystemInfo.supportedRenderTargetCount);
			}
			m_ColorAttachmentIds = colorAttachments;
			m_DepthAttachmentId = depthAttachment;
		}

		public void ConfigureTarget(global::UnityEngine.Rendering.RTHandle[] colorAttachments, global::UnityEngine.Rendering.RTHandle depthAttachment)
		{
			m_UsesRTHandles = true;
			overrideCameraTarget = true;
			uint validColorBufferCount = RenderingUtils.GetValidColorBufferCount(colorAttachments);
			int supportedRenderTargetCount = global::UnityEngine.SystemInfo.supportedRenderTargetCount;
			if (validColorBufferCount > supportedRenderTargetCount)
			{
				global::UnityEngine.Debug.LogError("Trying to set " + validColorBufferCount + " renderTargets, which is more than the maximum supported:" + global::UnityEngine.SystemInfo.supportedRenderTargetCount);
			}
			m_ColorAttachments = colorAttachments;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] colorAttachmentIds = m_ColorAttachmentIds;
			global::UnityEngine.Rendering.RTHandle[] array = m_ColorAttachments;
			int num = colorAttachmentIds.Length;
			int num2 = array.Length;
			if (num != num2)
			{
				m_ColorAttachmentIds = new global::UnityEngine.Rendering.RenderTargetIdentifier[num2];
				colorAttachmentIds = m_ColorAttachmentIds;
			}
			int num3 = 0;
			long num4 = 0L;
			long num5 = 0L;
			while (num3 < colorAttachmentIds.Length)
			{
				if ((uint)num3 >= (uint)colorAttachments.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::UnityEngine.Rendering.RenderTargetIdentifier nameID = colorAttachments[(nint)num4].nameID;
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
				renderTargetIdentifier = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID, 0, global::UnityEngine.CubemapFace.Unknown, -1);
				if ((uint)num3 >= (uint)colorAttachmentIds.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				colorAttachmentIds[(nint)num5] = renderTargetIdentifier;
				colorAttachmentIds = m_ColorAttachmentIds;
				num3++;
				num4++;
				num5++;
			}
			global::UnityEngine.Rendering.RenderTargetIdentifier nameID2 = depthAttachment.nameID;
			m_DepthAttachment = depthAttachment;
			m_DepthAttachmentId = nameID2;
		}

		internal void ConfigureTarget(global::UnityEngine.Rendering.RTHandle[] colorAttachments, global::UnityEngine.Rendering.RTHandle depthAttachment, global::UnityEngine.Experimental.Rendering.GraphicsFormat[] formats)
		{
			ConfigureTarget(colorAttachments, depthAttachment);
			int num = formats.Length;
			if ((long)((ulong)(uint)num << 32) < 1L)
			{
				return;
			}
			global::UnityEngine.Experimental.Rendering.GraphicsFormat[] array = renderTargetFormat;
			long num2 = 0L;
			while (true)
			{
				if ((uint)num == num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ((uint)num2 >= (uint)array.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = formats[(nint)num2];
				if (num == num2 + 1L)
				{
					break;
				}
				num2++;
			}
		}

		[global::System.ObsoleteAttribute("Use RTHandle for colorAttachment")]
		public void ConfigureTarget(global::UnityEngine.Rendering.RenderTargetIdentifier colorAttachment)
		{
			m_UsesRTHandles = false;
			overrideCameraTarget = true;
			m_ColorAttachmentIds[0] = colorAttachment;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] colorAttachmentIds = m_ColorAttachmentIds;
			long num = 1L;
			long num2 = 0L;
			while (true)
			{
				if (num >= colorAttachmentIds.Length)
				{
					return;
				}
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = 0;
				if ((uint)num >= (uint)colorAttachmentIds.Length)
				{
					break;
				}
				colorAttachmentIds[(nint)(num2 + 1L)] = renderTargetIdentifier;
				colorAttachmentIds = m_ColorAttachmentIds;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		public void ConfigureTarget(global::UnityEngine.Rendering.RTHandle colorAttachment)
		{
			global::UnityEngine.Rendering.RTHandle[] array = m_ColorAttachments;
			m_UsesRTHandles = true;
			overrideCameraTarget = true;
			if (array == null)
			{
				throw new global::System.NullReferenceException();
			}
			if (colorAttachment != null)
			{
				if (((!array.GetType().GetElementType().IsInstanceOfType(colorAttachment)) ? null : colorAttachment) == null)
				{
					throw new global::System.ArrayTypeMismatchException();
				}
			}
			array[0] = colorAttachment;
			global::UnityEngine.Rendering.RenderTargetIdentifier nameID = colorAttachment.nameID;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] colorAttachmentIds = m_ColorAttachmentIds;
			global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
			colorAttachmentIds[0] = new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID, 0, global::UnityEngine.CubemapFace.Unknown, -1);
			global::UnityEngine.Rendering.RTHandle[] array2 = m_ColorAttachments;
			long num = 0L;
			while (true)
			{
				if (num + 1L >= array2.Length)
				{
					return;
				}
				array2[(nint)(num + 1L)] = null;
				global::UnityEngine.Rendering.RenderTargetIdentifier[] colorAttachmentIds2 = m_ColorAttachmentIds;
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier2 = 0;
				if ((uint)(num + 1L) >= (uint)colorAttachmentIds2.Length)
				{
					break;
				}
				colorAttachmentIds2[(nint)(num + 1L)] = renderTargetIdentifier2;
				array2 = m_ColorAttachments;
				num++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		[global::System.ObsoleteAttribute("Use RTHandles for colorAttachments")]
		public void ConfigureTarget(global::UnityEngine.Rendering.RenderTargetIdentifier[] colorAttachments)
		{
			ConfigureTarget(colorAttachments, k_CameraTarget.nameID);
		}

		public void ConfigureTarget(global::UnityEngine.Rendering.RTHandle[] colorAttachments)
		{
			ConfigureTarget(colorAttachments, k_CameraTarget);
		}

		public void ConfigureClear(global::UnityEngine.Rendering.ClearFlag clearFlag, global::UnityEngine.Color clearColor)
		{
			m_ClearFlag = clearFlag;
			m_ClearColor = clearColor;
		}

		public virtual void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData)
		{
		}

		public virtual void Configure(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.RenderTextureDescriptor cameraTextureDescriptor)
		{
		}

		public virtual void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
		}

		public virtual void OnFinishCameraStackRendering(global::UnityEngine.Rendering.CommandBuffer cmd)
		{
		}

		public abstract void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData);

		internal virtual void RecordRenderGraph(global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraph renderGraph, ref RenderingData renderingData)
		{
			global::UnityEngine.Debug.LogWarning("RecordRenderGraph is not implemented, the pass " + ToString() + " won't be recorded in the current RenderGraph.");
		}

		[global::System.ObsoleteAttribute("Use RTHandles for source and destination")]
		public void Blit(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RenderTargetIdentifier source, global::UnityEngine.Rendering.RenderTargetIdentifier destination, global::UnityEngine.Material material = null, int passIndex = 0)
		{
			ScriptableRenderer.SetRenderTarget(cmd, destination, global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget, m_ClearFlag, m_ClearColor);
			cmd.Blit(source, destination, material, passIndex);
		}

		public void Blit(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Rendering.RTHandle destination, global::UnityEngine.Material material = null, int passIndex = 0)
		{
			if (material == null)
			{
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, 0f, source.rt.filterMode == global::UnityEngine.FilterMode.Bilinear);
			}
			else
			{
				global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, source, destination, material, passIndex);
			}
		}

		public void Blit(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData data, global::UnityEngine.Material material, int passIndex = 0)
		{
			ScriptableRenderer renderer = data.cameraData.renderer;
			Blit(cmd, renderer.cameraColorTargetHandle, renderer.GetCameraColorFrontBuffer(cmd), material, passIndex);
			renderer.SwapColorBuffer(cmd);
		}

		public void Blit(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData data, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.Material material, int passIndex = 0)
		{
			Blit(cmd, source, data.cameraData.renderer.cameraColorTargetHandle, material, passIndex);
		}

		public global::UnityEngine.Rendering.DrawingSettings CreateDrawingSettings(global::UnityEngine.Rendering.ShaderTagId shaderTagId, ref RenderingData renderingData, global::UnityEngine.Rendering.SortingCriteria sortingCriteria)
		{
			return RenderingUtils.CreateDrawingSettings(shaderTagId, ref renderingData, sortingCriteria);
		}

		public global::UnityEngine.Rendering.DrawingSettings CreateDrawingSettings(global::System.Collections.Generic.List<global::UnityEngine.Rendering.ShaderTagId> shaderTagIdList, ref RenderingData renderingData, global::UnityEngine.Rendering.SortingCriteria sortingCriteria)
		{
			return RenderingUtils.CreateDrawingSettings(shaderTagIdList, ref renderingData, sortingCriteria);
		}

		public static bool operator <(ScriptableRenderPass lhs, ScriptableRenderPass rhs)
		{
			return lhs.renderPassEvent < rhs.renderPassEvent;
		}

		public static bool operator >(ScriptableRenderPass lhs, ScriptableRenderPass rhs)
		{
			return lhs.renderPassEvent > rhs.renderPassEvent;
		}

		internal static int GetRenderPassEventRange(RenderPassEvent renderPassEvent)
		{
			int num = RenderPassEventsEnumValues.values.Length;
			int num3;
			if (num >= 1)
			{
				long num2 = 0L;
				num3 = 0;
				while (RenderPassEventsEnumValues.values[(nint)num2] != (int)renderPassEvent)
				{
					if (num != num3 + 1)
					{
						num2 = (uint)(num3 + 1);
						num3++;
						continue;
					}
					global::UnityEngine.Debug.LogError("GetRenderPassEventRange: invalid renderPassEvent value cannot be found in the RenderPassEvent enumeration");
					return 0;
				}
			}
			else
			{
				num3 = 0;
			}
			if (num3 >= num)
			{
				global::UnityEngine.Debug.LogError("GetRenderPassEventRange: invalid renderPassEvent value cannot be found in the RenderPassEvent enumeration");
				return 0;
			}
			if (num3 + 1 < num)
			{
				int[] values = RenderPassEventsEnumValues.values;
				if ((uint)(num3 + 1) >= (uint)values.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return (int)(values[(nint)(((num3 & 0x3FFFFFFFFFFFFFFFL) + 1L) & 0x3FFFFFFFFFFFFFFFL)] - renderPassEvent);
			}
			return 50;
		}
	}
}
