using System;
using System.Runtime.InteropServices;

namespace UnityEngine.Rendering.Universal
{
	internal class ShaderData : global::System.IDisposable
	{
		private static ShaderData m_Instance;

		private global::UnityEngine.ComputeBuffer m_LightDataBuffer;

		private global::UnityEngine.ComputeBuffer m_LightIndicesBuffer;

		private global::UnityEngine.ComputeBuffer m_AdditionalLightShadowParamsStructuredBuffer;

		private global::UnityEngine.ComputeBuffer m_AdditionalLightShadowSliceMatricesStructuredBuffer;

		internal static ShaderData instance
		{
			get
			{
				ShaderData shaderData = m_Instance;
				if (shaderData == null)
				{
					m_Instance = new ShaderData();
					shaderData = m_Instance;
				}
				return shaderData;
			}
		}

		private ShaderData()
		{
		}

		public void Dispose()
		{
			DisposeBuffer(ref m_LightDataBuffer);
			DisposeBuffer(ref m_LightIndicesBuffer);
			DisposeBuffer(ref m_AdditionalLightShadowParamsStructuredBuffer);
			DisposeBuffer(ref m_AdditionalLightShadowSliceMatricesStructuredBuffer);
		}

		internal global::UnityEngine.ComputeBuffer GetLightDataBuffer(int size)
		{
			return GetOrUpdateBuffer<ShaderInput.LightData>(ref m_LightDataBuffer, size);
		}

		internal global::UnityEngine.ComputeBuffer GetLightIndicesBuffer(int size)
		{
			return GetOrUpdateBuffer<int>(ref m_LightIndicesBuffer, size);
		}

		internal global::UnityEngine.ComputeBuffer GetAdditionalLightShadowParamsStructuredBuffer(int size)
		{
			return GetOrUpdateBuffer<global::UnityEngine.Vector4>(ref m_AdditionalLightShadowParamsStructuredBuffer, size);
		}

		internal global::UnityEngine.ComputeBuffer GetAdditionalLightShadowSliceMatricesStructuredBuffer(int size)
		{
			return GetOrUpdateBuffer<global::UnityEngine.Matrix4x4>(ref m_AdditionalLightShadowSliceMatricesStructuredBuffer, size);
		}

		private global::UnityEngine.ComputeBuffer GetOrUpdateBuffer<T>(ref global::UnityEngine.ComputeBuffer buffer, int size) where T : struct
		{
			global::UnityEngine.ComputeBuffer computeBuffer = buffer;
			if (computeBuffer != null)
			{
				if (computeBuffer.count < size)
				{
					buffer.Dispose();
					buffer = new global::UnityEngine.ComputeBuffer(size, global::System.Runtime.InteropServices.Marshal.SizeOf<T>());
				}
			}
			else
			{
				buffer = new global::UnityEngine.ComputeBuffer(size, global::System.Runtime.InteropServices.Marshal.SizeOf<T>());
			}
			return buffer;
		}

		private void DisposeBuffer(ref global::UnityEngine.ComputeBuffer buffer)
		{
			global::UnityEngine.ComputeBuffer computeBuffer = buffer;
			if (computeBuffer != null)
			{
				computeBuffer.Dispose();
				buffer = null;
			}
		}
	}
}
