using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Sekai.Rendering.Utility.System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.DefaultExecutionOrder(-1)]
	public sealed class LensFlareManager : global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Rendering.LensFlareManager>
	{
		private static readonly string occlusionComputeKernelName = "Update";

		private static readonly int flareDrawPassIndex = 0;

		private static readonly int shaderIdFlareMainTex = global::UnityEngine.Shader.PropertyToID("_MainTex");

		private static readonly int shaderIdFlareTransformMatrix = global::UnityEngine.Shader.PropertyToID("_TransformMatrix");

		private static readonly int shaderIdFlareInputBuffer = global::UnityEngine.Shader.PropertyToID("_FlareInputBuffer");

		private static readonly int shaderIdFlareProcessBuffer = global::UnityEngine.Shader.PropertyToID("_FlareProcessBuffer");

		private static readonly int shaderIdFlareElementBuffer = global::UnityEngine.Shader.PropertyToID("_FlareElementBuffer");

		private static readonly int shaderIdOcclusionParams = global::UnityEngine.Shader.PropertyToID("_OcclusionParams");

		private global::UnityEngine.Rendering.RTHandle cameraDepthTextureHandle;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Shader flareShader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ShaderVariantCollection flareShaderVariantCollection;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.ComputeShader occlusionComputeShader;

		[global::UnityEngine.SerializeField]
		private ProFlareAtlas flareAtlas;

		[global::UnityEngine.SerializeField]
		private int maxFlareSize = 32;

		[global::UnityEngine.SerializeField]
		private int maxFlareElemnetSize = 16;

		private bool isInitialized;

		private global::Unity.Collections.NativeArray<int> elementMeshIndexData;

		private global::UnityEngine.GraphicsBuffer elementMeshIndexBuffer;

		private global::UnityEngine.ComputeBuffer flareInputBuffer;

		private global::UnityEngine.ComputeBuffer flareProcessBuffer;

		private global::UnityEngine.ComputeBuffer flareElementBuffer;

		private global::UnityEngine.Material flareMaterial;

		private int occlusionComputeKernelIndex;

		private uint occlusionComputeKernelThreadGroupSize;

		private global::System.Collections.Generic.List<global::Sekai.Rendering.LensFlareSettings> drawTargetFlareList;

		private global::System.Collections.Generic.List<global::Sekai.Rendering.FlareInputData> flareInputDataList;

		private global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData> flareElementDataList;

		private global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.Rendering.LensFlareSettings>> currentFlareMap = new global::System.Collections.Generic.Dictionary<int, global::System.Collections.Generic.List<global::Sekai.Rendering.LensFlareSettings>>();

		public ProFlareAtlas FlareAtlas
		{
			set
			{
				flareAtlas = value;
			}
		}

		private int maxTotalElementSize
		{
			get
			{
				int num = maxFlareSize;
				return maxFlareElemnetSize * num;
			}
		}

		public void SetupHandler(global::UnityEngine.Rendering.RTHandle handle)
		{
			cameraDepthTextureHandle = handle;
		}

		public static bool IsAvailable()
		{
			return global::UnityEngine.SystemInfo.supportsComputeShaders;
		}

		public void WarmUpShader()
		{
			if (flareShaderVariantCollection == null)
			{
				global::UnityEngine.Debug.LogError("LensFlareManager : flareShaderVariantCollection is null.");
			}
			else if (!flareShaderVariantCollection.isWarmedUp)
			{
				flareShaderVariantCollection.WarmUp();
			}
		}

		public void SetComputeShader(global::UnityEngine.ComputeShader occlusionComputeShader)
		{
			this.occlusionComputeShader = occlusionComputeShader;
		}

		public void AddFlare(LensFlareSettings flare, int layer)
		{
			if (isInitialized && !(searchFlare(flare, layer) != null))
			{
				if (currentFlareMap.ContainsKey(layer))
				{
					currentFlareMap[layer].Add(flare);
					return;
				}
				global::System.Collections.Generic.List<global::Sekai.Rendering.LensFlareSettings> list = new global::System.Collections.Generic.List<global::Sekai.Rendering.LensFlareSettings>();
				list.Add(flare);
				currentFlareMap.Add(layer, list);
			}
		}

		public void RemoveFlare(LensFlareSettings flare, int layer)
		{
			if (isInitialized)
			{
				LensFlareSettings lensFlareSettings = searchFlare(flare, layer);
				if (!(lensFlareSettings == null))
				{
					currentFlareMap[layer].Remove(lensFlareSettings);
				}
			}
		}

		public void UpdateFlareElements(global::UnityEngine.Rendering.Universal.CameraData cameraData)
		{
			if (isInitialized)
			{
				flareInputDataList.Clear();
				flareElementDataList.Clear();
				setupTargetFlareList(cameraData.camera.cullingMask);
				if (drawTargetFlareList.Count >= 1)
				{
					updateFlareElements(cameraData.camera);
				}
			}
		}

		public void ComputeFlareOcclusion(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.Universal.CameraData cameraData)
		{
			if (!isInitialized)
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Rendering.FlareInputData> list = flareInputDataList;
			if (list.Count >= 1)
			{
				cmd.SetBufferData(flareInputBuffer, list);
				cmd.SetComputeBufferParam(occlusionComputeShader, occlusionComputeKernelIndex, shaderIdFlareInputBuffer, flareInputBuffer);
				cmd.SetComputeBufferParam(occlusionComputeShader, occlusionComputeKernelIndex, shaderIdFlareProcessBuffer, flareProcessBuffer);
				global::UnityEngine.Rendering.RTHandle rTHandle = cameraDepthTextureHandle;
				cmd.SetComputeTextureParam(occlusionComputeShader, occlusionComputeKernelIndex, rTHandle.name, rTHandle);
				float nearClipPlane = cameraData.camera.nearClipPlane;
				float farClipPlane = cameraData.camera.farClipPlane;
				float deltaTime = global::UnityEngine.Time.deltaTime;
				float num;
				float num2;
				float w;
				if (global::UnityEngine.SystemInfo.usesReversedZBuffer)
				{
					deltaTime = global::UnityEngine.Time.deltaTime;
					num = farClipPlane - nearClipPlane;
					num2 = farClipPlane;
					w = 0f;
				}
				else
				{
					num = 1f - farClipPlane;
					num2 = nearClipPlane;
					w = 1f;
				}
				cmd.SetComputeVectorParam(occlusionComputeShader, shaderIdOcclusionParams, new global::UnityEngine.Vector4
				{
					x = deltaTime,
					y = num / (nearClipPlane * farClipPlane),
					z = 1f / num2,
					w = w
				});
				int count = flareInputDataList.Count;
				uint num3 = occlusionComputeKernelThreadGroupSize;
				global::UnityEngine.ComputeShader computeShader = occlusionComputeShader;
				int kernelIndex = occlusionComputeKernelIndex;
				int threadGroupsX;
				if ((float)global::System.Math.Ceiling((float)count / (float)num3) == float.PositiveInfinity)
				{
					threadGroupsX = int.MinValue;
				}
				else
				{
					float num4 = (float)global::System.Math.Ceiling((float)count / (float)num3);
					threadGroupsX = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				cmd.DispatchCompute(computeShader, kernelIndex, threadGroupsX, 1, 1);
			}
		}

		public void DrawFlares(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.Universal.CameraData cameraData)
		{
			if (isInitialized)
			{
				cmd.SetBufferData<FlareElementData>(flareElementBuffer, flareElementDataList);
				flareMaterial.SetTexture(shaderIdFlareMainTex, flareAtlas.texture);
				flareMaterial.SetMatrix(shaderIdFlareTransformMatrix, cameraData.camera.transform.localToWorldMatrix);
				flareMaterial.SetBuffer(shaderIdFlareProcessBuffer, flareProcessBuffer);
				flareMaterial.SetBuffer(shaderIdFlareElementBuffer, flareElementBuffer);
				cmd.DrawProcedural(elementMeshIndexBuffer, global::UnityEngine.Matrix4x4.identity, flareMaterial, flareDrawPassIndex, global::UnityEngine.MeshTopology.Triangles, flareElementDataList.Count * 6);
			}
		}

		public override bool IsDontDestroy()
		{
			return false;
		}

		public void Setup()
		{
			if (!global::UnityEngine.SystemInfo.supportsComputeShaders || (isInitialized && drawTargetFlareList != null && flareInputDataList != null && flareElementDataList != null) || flareShader == null || occlusionComputeShader == null || flareAtlas == null)
			{
				return;
			}
			int kernelIndex = occlusionComputeShader.FindKernel(occlusionComputeKernelName);
			global::UnityEngine.ComputeShader computeShader = occlusionComputeShader;
			occlusionComputeKernelIndex = kernelIndex;
			computeShader.GetKernelThreadGroupSizes(kernelIndex, out occlusionComputeKernelThreadGroupSize, out var _, out var _);
			int num = maxFlareSize;
			if (num != 0)
			{
				uint num2 = occlusionComputeKernelThreadGroupSize;
				if (num2 != 0)
				{
					int num3 = num;
					int num4 = num;
					int num5 = (int)num2;
					int num6 = num4;
					if (num3 - num5 switch
					{
						0 => 0, 
						-1 => -num6, 
						_ => num6 / num5, 
					} * (int)num2 == 0)
					{
						if (flareMaterial == null)
						{
							flareMaterial = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(flareShader);
						}
						if (drawTargetFlareList == null)
						{
							drawTargetFlareList = new global::System.Collections.Generic.List<global::Sekai.Rendering.LensFlareSettings>(maxFlareSize);
						}
						if (flareInputDataList == null)
						{
							flareInputDataList = new global::System.Collections.Generic.List<global::Sekai.Rendering.FlareInputData>(maxFlareSize);
						}
						if (flareElementDataList == null)
						{
							int num7 = maxFlareSize;
							flareElementDataList = new global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData>(maxFlareElemnetSize * num7);
						}
						currentFlareMap.Clear();
						createBuffers();
						isInitialized = true;
						return;
					}
				}
			}
			global::UnityEngine.Debug.LogError("LensFlareManager : maxFlareSize is not a multiple of kernelThreadSizeX");
			drawTargetFlareList = null;
			flareInputDataList = null;
			flareElementDataList = null;
		}

		public override void OnFinalize()
		{
			if (!isInitialized)
			{
				return;
			}
			releaseBuffers();
			drawTargetFlareList = null;
			flareInputDataList = null;
			flareElementDataList = null;
			if (flareMaterial != null)
			{
				bool isPlaying = global::UnityEngine.Application.isPlaying;
				global::UnityEngine.Material obj = flareMaterial;
				if (isPlaying)
				{
					UnityEngine.Object.Destroy(obj);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(obj);
				}
				flareMaterial = null;
			}
			isInitialized = false;
		}

		private unsafe void createBuffers()
		{
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(elementMeshIndexData) == null)
			{
				int num = maxFlareSize;
				int num2 = maxFlareElemnetSize;
				global::Unity.Collections.NativeArray<int> nativeArray = default;
				elementMeshIndexData = new global::Unity.Collections.NativeArray<int>(num * num2 * 6, global::Unity.Collections.Allocator.Persistent);
				int num3 = maxFlareSize;
				if (maxFlareElemnetSize * num3 >= 1)
				{
					void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(elementMeshIndexData);
					int num4 = 0;
					int num5 = 0;
					long num6 = 0L;
					long num7 = 0L;
					while (true)
					{
						int num8 = 1 | ((int)(((ulong)num6 >> 1) & 0x7FFFFFFFL) << 1);
						*(int*)((byte*)unsafeBufferPointerWithoutChecks + (num4 & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num5;
						*(int*)((byte*)unsafeBufferPointerWithoutChecks + ((num4 + 1) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num8;
						*(int*)((byte*)unsafeBufferPointerWithoutChecks + ((num4 + 2) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num5 + 2;
						*(int*)((byte*)unsafeBufferPointerWithoutChecks + ((num4 + 3) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num5 + 2;
						*(int*)((byte*)unsafeBufferPointerWithoutChecks + ((num4 + 4) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(int)) = num8;
						*(int*)((byte*)unsafeBufferPointerWithoutChecks + (((num4 + 4) & 0x3FFFFFFFFFFFFFFFL) + 1L) * (uint)sizeof(int)) = 3 | ((int)(((ulong)num6 >> 2) & 0x3FFFFFFFL) << 2);
						int num9 = maxFlareSize;
						if (num7 + 1L >= maxFlareElemnetSize * num9)
						{
							break;
						}
						num4 += 6;
						num6 = (uint)(num5 + 4);
						num5 += 4;
						num7++;
					}
				}
			}
			if (elementMeshIndexBuffer == null)
			{
				elementMeshIndexBuffer = new global::UnityEngine.GraphicsBuffer(global::UnityEngine.GraphicsBuffer.Target.Index | global::UnityEngine.GraphicsBuffer.Target.Raw, maxFlareSize * maxFlareElemnetSize * 6, 4);
				elementMeshIndexBuffer.SetData(elementMeshIndexData);
			}
			if (flareInputBuffer == null)
			{
				flareInputBuffer = new global::UnityEngine.ComputeBuffer(maxFlareSize, global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(FlareInputData)), global::UnityEngine.ComputeBufferType.Structured);
				FlareInputData[] data = new FlareInputData[maxFlareSize];
				flareInputBuffer.SetData(data);
			}
			if (flareProcessBuffer == null)
			{
				flareProcessBuffer = new global::UnityEngine.ComputeBuffer(maxFlareSize, global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(FlareProcessData)), global::UnityEngine.ComputeBufferType.Structured);
				FlareProcessData[] data2 = new FlareProcessData[maxFlareSize];
				flareProcessBuffer.SetData(data2);
			}
			if (flareElementBuffer == null)
			{
				int num10 = maxFlareSize;
				flareElementBuffer = new global::UnityEngine.ComputeBuffer(maxFlareElemnetSize * num10, global::System.Runtime.InteropServices.Marshal.SizeOf(typeof(FlareElementData)), global::UnityEngine.ComputeBufferType.Structured);
				int num11 = maxFlareSize;
				FlareElementData[] data3 = new FlareElementData[maxFlareElemnetSize * num11];
				flareElementBuffer.SetData(data3);
			}
		}

		private unsafe void releaseBuffers()
		{
			flareElementBuffer?.Dispose();
			flareProcessBuffer?.Dispose();
			flareInputBuffer?.Dispose();
			elementMeshIndexBuffer?.Dispose();
			flareElementBuffer = null;
			flareProcessBuffer = null;
			flareInputBuffer = null;
			elementMeshIndexBuffer = null;
			if (global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(elementMeshIndexData) != null)
			{
				elementMeshIndexData.Dispose();
			}
			cameraDepthTextureHandle = null;
		}

		private LensFlareSettings searchFlare(LensFlareSettings target, int layer)
		{
			if (currentFlareMap.ContainsKey(layer))
			{
				return currentFlareMap[layer].FirstOrDefault((LensFlareSettings flare) => flare == target);
			}
			return null;
		}

		private void setupTargetFlareList(int cullingMask)
		{
			global::System.Collections.Generic.List<global::Sekai.Rendering.LensFlareSettings> list = drawTargetFlareList;
			int count = list.Count;
			list.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::System.Collections.Generic.List<global::Sekai.Rendering.LensFlareSettings>> item in currentFlareMap)
			{
				if (item.Value != null && item.Value.Count >= 1 && ((1 << item.Key) & cullingMask) >= 1)
				{
					drawTargetFlareList.AddRange(item.Value);
				}
			}
		}

		private void updateFlareElements(global::UnityEngine.Camera camera)
		{
			global::UnityEngine.Transform transform = camera.transform;
			global::UnityEngine.Vector3 position = transform.position;
			global::UnityEngine.Vector3 forward = transform.forward;
			int num = global::System.Math.Min(drawTargetFlareList.Count, maxFlareSize);
			if (num < 1)
			{
				return;
			}
			int num2 = 0;
			while (true)
			{
				LensFlareSettings lensFlareSettings = drawTargetFlareList[num2];
				if (!(lensFlareSettings == null))
				{
					lensFlareSettings.CreateRenderingData(flareInputDataList, flareElementDataList, camera, position, forward, maxFlareSize * maxFlareElemnetSize);
				}
				if (num == num2 + 1)
				{
					break;
				}
				num2++;
			}
		}
	}
}
