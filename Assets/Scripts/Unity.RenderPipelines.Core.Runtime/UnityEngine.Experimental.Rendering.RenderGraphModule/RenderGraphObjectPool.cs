using System;
using System.Collections.Generic;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	public sealed class RenderGraphObjectPool
	{
		private abstract class SharedObjectPoolBase
		{
			protected static global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphObjectPool.SharedObjectPoolBase> s_AllocatedPools = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphObjectPool.SharedObjectPoolBase>();

			protected abstract void Clear();

			public static void ClearAll()
			{
				foreach (SharedObjectPoolBase s_AllocatedPool in s_AllocatedPools)
				{
					s_AllocatedPool.Clear();
				}
			}
		}

		private class SharedObjectPool<T> : SharedObjectPoolBase where T : new()
		{
			private global::System.Collections.Generic.Stack<T> m_Pool = new global::System.Collections.Generic.Stack<T>();

			private static readonly global::System.Lazy<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphObjectPool.SharedObjectPool<T>> s_Instance = new global::System.Lazy<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphObjectPool.SharedObjectPool<T>>(AllocatePool);

			public static SharedObjectPool<T> sharedPool => s_Instance.Value;

			public T Get()
			{
				global::System.Collections.Generic.Stack<T> pool = m_Pool;
				if (pool.Count != 0)
				{
					return pool.Pop();
				}
				return new T();
			}

			public void Release(T value)
			{
				m_Pool.Push(value);
			}

			private static SharedObjectPool<T> AllocatePool()
			{
				SharedObjectPool<T> sharedObjectPool = new SharedObjectPool<T>();
				SharedObjectPoolBase.s_AllocatedPools.Add(sharedObjectPool);
				return sharedObjectPool;
			}

			protected override void Clear()
			{
				m_Pool.Clear();
			}
		}

		private global::System.Collections.Generic.Dictionary<(global::System.Type, int), global::System.Collections.Generic.Stack<object>> m_ArrayPool = new global::System.Collections.Generic.Dictionary<(global::System.Type, int), global::System.Collections.Generic.Stack<object>>();

		private global::System.Collections.Generic.List<(object, (global::System.Type, int))> m_AllocatedArrays = new global::System.Collections.Generic.List<(object, (global::System.Type, int))>();

		private global::System.Collections.Generic.List<global::UnityEngine.MaterialPropertyBlock> m_AllocatedMaterialPropertyBlocks = new global::System.Collections.Generic.List<global::UnityEngine.MaterialPropertyBlock>();

		internal RenderGraphObjectPool()
		{
		}

		public T[] GetTempArray<T>(int size)
		{
			global::System.Collections.Generic.Dictionary<(global::System.Type, int), global::System.Collections.Generic.Stack<object>> arrayPool = m_ArrayPool;
			global::System.Type typeFromHandle = typeof(T);
			(global::System.Type, int) tuple = default;
			global::System.Collections.Generic.Stack<object> stack;
			if (arrayPool.TryGetValue((typeFromHandle, size), out var value))
			{
				stack = value;
			}
			else
			{
				stack = new global::System.Collections.Generic.Stack<object>();
				global::System.Collections.Generic.Dictionary<(global::System.Type, int), global::System.Collections.Generic.Stack<object>> arrayPool2 = m_ArrayPool;
				global::System.Type typeFromHandle2 = typeof(T);
				(global::System.Type, int) tuple2 = default;
				arrayPool2.Add((typeFromHandle2, size), stack);
			}
			T[] array;
			if (stack.Count > 0)
			{
				object obj = stack.Pop();
				if (obj != null)
				{
					array = obj as T[];
					if (array == null)
					{
						throw new global::System.InvalidCastException();
					}
				}
				else
				{
					array = null;
				}
			}
			else
			{
				array = new T[size];
			}
			global::System.Collections.Generic.List<(object, (global::System.Type, int))> allocatedArrays = m_AllocatedArrays;
			global::System.Type typeFromHandle3 = typeof(T);
			(global::System.Type, int) tuple3 = default;
			tuple3 = (typeFromHandle3, size);
			(object, (global::System.Type, int)) tuple4 = default;
			allocatedArrays.Add((array, tuple3));
			return array;
		}

		public global::UnityEngine.MaterialPropertyBlock GetTempMaterialPropertyBlock()
		{
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = SharedObjectPool<global::UnityEngine.MaterialPropertyBlock>.sharedPool.Get();
			materialPropertyBlock.Clear();
			m_AllocatedMaterialPropertyBlocks.Add(materialPropertyBlock);
			return materialPropertyBlock;
		}

		internal void ReleaseAllTempAlloc()
		{
			foreach (var allocatedArray in m_AllocatedArrays)
			{
				bool flag = m_ArrayPool.TryGetValue(allocatedArray.Item2, out var value);
				value.Push(allocatedArray.Item1);
			}
			global::System.Collections.Generic.List<(object, (global::System.Type, int))> allocatedArrays = m_AllocatedArrays;
			int count = allocatedArrays.Count;
			allocatedArrays.Clear();
			foreach (global::UnityEngine.MaterialPropertyBlock allocatedMaterialPropertyBlock in m_AllocatedMaterialPropertyBlocks)
			{
				SharedObjectPool<global::UnityEngine.MaterialPropertyBlock>.sharedPool.Release(allocatedMaterialPropertyBlock);
			}
			global::System.Collections.Generic.List<global::UnityEngine.MaterialPropertyBlock> allocatedMaterialPropertyBlocks = m_AllocatedMaterialPropertyBlocks;
			int count2 = allocatedMaterialPropertyBlocks.Count;
			allocatedMaterialPropertyBlocks.Clear();
		}

		internal T Get<T>() where T : new()
		{
			return SharedObjectPool<T>.sharedPool.Get();
		}

		internal void Release<T>(T value) where T : new()
		{
			SharedObjectPool<T>.sharedPool.Release(value);
		}

		internal void Cleanup()
		{
			global::System.Collections.Generic.List<(object, (global::System.Type, int))> allocatedArrays = m_AllocatedArrays;
			int count = allocatedArrays.Count;
			allocatedArrays.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.MaterialPropertyBlock> allocatedMaterialPropertyBlocks = m_AllocatedMaterialPropertyBlocks;
			int count2 = allocatedMaterialPropertyBlocks.Count;
			allocatedMaterialPropertyBlocks.Clear();
			m_ArrayPool.Clear();
			SharedObjectPoolBase.ClearAll();
		}
	}
}
