using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public class ConstantBuffer
	{
		private static global::System.Collections.Generic.List<global::UnityEngine.Rendering.ConstantBufferBase> m_RegisteredConstantBuffers = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.ConstantBufferBase>();

		public static void PushGlobal<CBType>(CommandBuffer cmd, in CBType data, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType> instance = ConstantBufferSingleton<CBType>.instance;
			instance.UpdateData(cmd, in data);
			instance.SetGlobal(cmd, shaderId);
		}

		public static void PushGlobal<CBType>(in CBType data, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType> instance = ConstantBufferSingleton<CBType>.instance;
			instance.UpdateData(in data);
			instance.SetGlobal(shaderId);
		}

		public static void Push<CBType>(CommandBuffer cmd, in CBType data, global::UnityEngine.ComputeShader cs, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType> instance = ConstantBufferSingleton<CBType>.instance;
			instance.UpdateData(cmd, in data);
			instance.Set(cmd, cs, shaderId);
		}

		public static void Push<CBType>(in CBType data, global::UnityEngine.ComputeShader cs, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType> instance = ConstantBufferSingleton<CBType>.instance;
			instance.UpdateData(in data);
			instance.Set(cs, shaderId);
		}

		public static void Push<CBType>(CommandBuffer cmd, in CBType data, global::UnityEngine.Material mat, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType> instance = ConstantBufferSingleton<CBType>.instance;
			instance.UpdateData(cmd, in data);
			instance.Set(mat, shaderId);
		}

		public static void Push<CBType>(in CBType data, global::UnityEngine.Material mat, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType> instance = ConstantBufferSingleton<CBType>.instance;
			instance.UpdateData(in data);
			instance.Set(mat, shaderId);
		}

		public static void UpdateData<CBType>(CommandBuffer cmd, in CBType data) where CBType : struct
		{
			ConstantBufferSingleton<CBType>.instance.UpdateData(cmd, in data);
		}

		public static void UpdateData<CBType>(in CBType data) where CBType : struct
		{
			ConstantBufferSingleton<CBType>.instance.UpdateData(in data);
		}

		public static void SetGlobal<CBType>(CommandBuffer cmd, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType>.instance.SetGlobal(cmd, shaderId);
		}

		public static void SetGlobal<CBType>(int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType>.instance.SetGlobal(shaderId);
		}

		public static void Set<CBType>(CommandBuffer cmd, global::UnityEngine.ComputeShader cs, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType>.instance.Set(cmd, cs, shaderId);
		}

		public static void Set<CBType>(global::UnityEngine.ComputeShader cs, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType>.instance.Set(cs, shaderId);
		}

		public static void Set<CBType>(global::UnityEngine.Material mat, int shaderId) where CBType : struct
		{
			ConstantBufferSingleton<CBType>.instance.Set(mat, shaderId);
		}

		public static void ReleaseAll()
		{
			foreach (ConstantBufferBase registeredConstantBuffer in m_RegisteredConstantBuffers)
			{
				registeredConstantBuffer.Release();
			}
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.ConstantBufferBase> registeredConstantBuffers = m_RegisteredConstantBuffers;
			int count = registeredConstantBuffers.Count;
			registeredConstantBuffers.Clear();
		}

		internal static void Register(ConstantBufferBase cb)
		{
			m_RegisteredConstantBuffers.Add(cb);
		}
	}
	public class ConstantBuffer<CBType> : ConstantBufferBase where CBType : struct
	{
		private global::System.Collections.Generic.HashSet<int> m_GlobalBindings = new global::System.Collections.Generic.HashSet<int>();

		private CBType[] m_Data = new CBType[1];

		private global::UnityEngine.ComputeBuffer m_GPUConstantBuffer;

		public ConstantBuffer()
		{
			m_GPUConstantBuffer = new global::UnityEngine.ComputeBuffer(1, 128, global::UnityEngine.ComputeBufferType.Constant);
		}

		public void UpdateData(CommandBuffer cmd, in CBType data)
		{
			m_Data[0] = data;
			cmd.SetBufferData(m_GPUConstantBuffer, m_Data);
		}

		public void UpdateData(in CBType data)
		{
			m_Data[0] = data;
			m_GPUConstantBuffer.SetData(m_Data);
		}

		public void SetGlobal(CommandBuffer cmd, int shaderId)
		{
			bool flag = m_GlobalBindings.Add(shaderId);
			global::UnityEngine.ComputeBuffer gPUConstantBuffer = m_GPUConstantBuffer;
			cmd.SetGlobalConstantBuffer(gPUConstantBuffer, shaderId, 0, gPUConstantBuffer.stride);
		}

		public void SetGlobal(int shaderId)
		{
			bool flag = m_GlobalBindings.Add(shaderId);
			global::UnityEngine.ComputeBuffer gPUConstantBuffer = m_GPUConstantBuffer;
			global::UnityEngine.Shader.SetGlobalConstantBuffer(shaderId, gPUConstantBuffer, 0, gPUConstantBuffer.stride);
		}

		public void Set(CommandBuffer cmd, global::UnityEngine.ComputeShader cs, int shaderId)
		{
			global::UnityEngine.ComputeBuffer gPUConstantBuffer = m_GPUConstantBuffer;
			cmd.SetComputeConstantBufferParam(cs, shaderId, gPUConstantBuffer, 0, gPUConstantBuffer.stride);
		}

		public void Set(global::UnityEngine.ComputeShader cs, int shaderId)
		{
			global::UnityEngine.ComputeBuffer gPUConstantBuffer = m_GPUConstantBuffer;
			cs.SetConstantBuffer(shaderId, gPUConstantBuffer, 0, gPUConstantBuffer.stride);
		}

		public void Set(global::UnityEngine.Material mat, int shaderId)
		{
			global::UnityEngine.ComputeBuffer gPUConstantBuffer = m_GPUConstantBuffer;
			mat.SetConstantBuffer(shaderId, gPUConstantBuffer, 0, gPUConstantBuffer.stride);
		}

		public void PushGlobal(CommandBuffer cmd, in CBType data, int shaderId)
		{
			UpdateData(cmd, in data);
			SetGlobal(cmd, shaderId);
		}

		public void PushGlobal(in CBType data, int shaderId)
		{
			UpdateData(in data);
			SetGlobal(shaderId);
		}

		public override void Release()
		{
			foreach (int globalBinding in m_GlobalBindings)
			{
				global::UnityEngine.Shader.SetGlobalConstantBuffer(globalBinding, (UnityEngine.ComputeBuffer)null, 0, 0);
			}
			m_GlobalBindings.Clear();
			CoreUtils.SafeRelease(m_GPUConstantBuffer);
		}
	}
}
