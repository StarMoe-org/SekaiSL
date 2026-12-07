using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering
{
	public class BufferedRTHandleSystem : global::System.IDisposable
	{
		private global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.RTHandle[]> m_RTHandles = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Rendering.RTHandle[]>();

		private RTHandleSystem m_RTHandleSystem = new RTHandleSystem();

		private bool m_DisposedValue;

		public int maxWidth => m_RTHandleSystem.GetMaxWidth();

		public int maxHeight => m_RTHandleSystem.GetMaxHeight();

		public RTHandleProperties rtHandleProperties => m_RTHandleSystem.rtHandleProperties;

		public RTHandle GetFrameRT(int bufferId, int frameIndex)
		{
			if (m_RTHandles.ContainsKey(bufferId))
			{
				return m_RTHandles[bufferId][frameIndex];
			}
			return null;
		}

		public void AllocBuffer(int bufferId, global::System.Func<global::UnityEngine.Rendering.RTHandleSystem, int, global::UnityEngine.Rendering.RTHandle> allocator, int bufferCount)
		{
			RTHandle[] array = new RTHandle[bufferCount];
			m_RTHandles.Add(bufferId, array);
			RTHandle rTHandle = allocator(m_RTHandleSystem, 0);
			if (rTHandle == null || rTHandle is RTHandle)
			{
				array[0] = rTHandle;
				int num = array.Length;
				if (num < 2)
				{
					return;
				}
				int num2 = 1;
				long num3 = 1L;
				long num4 = 0L;
				while (true)
				{
					RTHandle rTHandle2 = allocator(m_RTHandleSystem, num2);
					if (rTHandle2 != null && !(rTHandle2 is RTHandle))
					{
						throw new global::System.ArrayTypeMismatchException();
					}
					if ((uint)num3 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					array[(nint)(num4 + 1L)] = rTHandle2;
					if ((uint)num3 >= (uint)array.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					RTHandleSystem rTHandleSystem = m_RTHandleSystem;
					if (rTHandleSystem == null)
					{
						throw new global::System.NullReferenceException();
					}
					rTHandleSystem.SwitchResizeMode(array[(nint)(num4 + 1L)], RTHandleSystem.ResizeMode.OnDemand);
					if ((uint)num == num3 + 1L)
					{
						break;
					}
					num2++;
					num3++;
					num4++;
				}
				return;
			}
			throw new global::System.ArrayTypeMismatchException();
		}

		public void ReleaseBuffer(int bufferId)
		{
			if (m_RTHandles.TryGetValue(bufferId, out var value))
			{
				int num = value.Length;
				bool flag;
				if (num < 1)
				{
					flag = m_RTHandles.Remove(bufferId);
					return;
				}
				long num2 = 0L;
				uint num3 = (uint)num;
				while (true)
				{
					if ((uint)num2 >= num3)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (m_RTHandleSystem == null)
					{
						throw new global::System.NullReferenceException();
					}
					value[(nint)num2]?.Release();
					int num4 = value.Length;
					if (num2 + 1L >= num4)
					{
						break;
					}
					num2++;
					num3 = (uint)num4;
				}
				flag = m_RTHandles.Remove(bufferId);
			}
			else
			{
				bool flag = m_RTHandles.Remove(bufferId);
			}
		}

		public void SwapAndSetReferenceSize(int width, int height)
		{
			Swap();
			m_RTHandleSystem.SetReferenceSize(width, height, reset: false);
		}

		public void ResetReferenceSize(int width, int height)
		{
			m_RTHandleSystem.ResetReferenceSize(width, height);
		}

		public int GetNumFramesAllocated(int bufferId)
		{
			if (m_RTHandles.ContainsKey(bufferId))
			{
				return m_RTHandles[bufferId].Length;
			}
			return 0;
		}

		public global::UnityEngine.Vector2 CalculateRatioAgainstMaxSize(int width, int height)
		{
			return m_RTHandleSystem.CalculateRatioAgainstMaxSize(new global::UnityEngine.Vector2Int(width, height));
		}

		private void Swap()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::UnityEngine.Rendering.RTHandle[]> rTHandle3 in m_RTHandles)
			{
				int num = rTHandle3.Value.Length;
				if (num < 2)
				{
					if (num == 0)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					RTHandleSystem rTHandleSystem = m_RTHandleSystem;
					if (rTHandleSystem == null)
					{
						throw new global::System.NullReferenceException();
					}
					rTHandleSystem.SwitchResizeMode(rTHandle3.Value[0], RTHandleSystem.ResizeMode.Auto);
					continue;
				}
				RTHandle rTHandle = rTHandle3.Value[(nint)(((num & 0x1FFFFFFFFFFFFFFFL) + 2305843009213693951L) & 0x1FFFFFFFFFFFFFFFL)];
				long num2 = 0L;
				int num3 = 0;
				while ((uint)(num + -1) != num2)
				{
					int num4 = rTHandle3.Value.Length;
					RTHandle rTHandle2 = rTHandle3.Value[(nint)num2];
					if (rTHandle2 != null)
					{
						object obj = rTHandle2;
						if (((!rTHandle3.Value.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
						num4 = rTHandle3.Value.Length;
					}
					if ((uint)(num2 + 1L) >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					rTHandle3.Value[num3 + 1] = rTHandle2;
					num2++;
					num3++;
				}
				if (rTHandle != null)
				{
					object obj2 = rTHandle;
					if (((!rTHandle3.Value.GetType().GetElementType().IsInstanceOfType(obj2)) ? null : obj2) == null)
					{
						throw new global::System.ArrayTypeMismatchException();
					}
				}
				rTHandle3.Value[0] = rTHandle;
				if (rTHandle3.Value.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				RTHandleSystem rTHandleSystem2 = m_RTHandleSystem;
				if (rTHandleSystem2 == null)
				{
					throw new global::System.NullReferenceException();
				}
				rTHandleSystem2.SwitchResizeMode(rTHandle3.Value[0], RTHandleSystem.ResizeMode.Auto);
				if (1u >= (uint)rTHandle3.Value.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				RTHandleSystem rTHandleSystem3 = m_RTHandleSystem;
				if (rTHandleSystem3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				rTHandleSystem3.SwitchResizeMode(rTHandle3.Value[1], RTHandleSystem.ResizeMode.OnDemand);
			}
		}

		private void Dispose(bool disposing)
		{
			if (!m_DisposedValue)
			{
				if (disposing)
				{
					ReleaseAll();
					m_RTHandleSystem.Dispose(disposing: true);
					m_RTHandleSystem = null;
				}
				m_DisposedValue = true;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
		}

		public void ReleaseAll()
		{
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::UnityEngine.Rendering.RTHandle[]> rTHandle in m_RTHandles)
			{
				int num = rTHandle.Value.Length;
				if (num < 1)
				{
					continue;
				}
				if ((long)(uint)num == 0L)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				long num2 = 0L;
				while (true)
				{
					if (m_RTHandleSystem == null)
					{
						throw new global::System.NullReferenceException();
					}
					rTHandle.Value[(nint)num2]?.Release();
					if ((uint)num + -1L == num2)
					{
						break;
					}
					if ((uint)(num2 + 1L) >= (uint)rTHandle.Value.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					num2++;
				}
			}
			m_RTHandles.Clear();
		}
	}
}
