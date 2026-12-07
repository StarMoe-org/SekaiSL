using System;

namespace UnityEngine.Rendering.Universal
{
	internal sealed class MotionVectorsPersistentData
	{
		private const int k_EyeCount = 2;

		private readonly global::UnityEngine.Matrix4x4[] m_ViewProjection = new global::UnityEngine.Matrix4x4[2];

		private readonly global::UnityEngine.Matrix4x4[] m_PreviousViewProjection = new global::UnityEngine.Matrix4x4[2];

		private readonly int[] m_LastFrameIndex = new int[2];

		private readonly float[] m_PrevAspectRatio = new float[2];

		internal int lastFrameIndex => m_LastFrameIndex[0];

		internal global::UnityEngine.Matrix4x4 viewProjection
		{
			get
			{
				global::UnityEngine.Matrix4x4[] array = m_ViewProjection;
				if (array.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return array[0];
			}
		}

		internal global::UnityEngine.Matrix4x4 previousViewProjection
		{
			get
			{
				global::UnityEngine.Matrix4x4[] array = m_PreviousViewProjection;
				if (array.Length == 0)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				return array[0];
			}
		}

		internal global::UnityEngine.Matrix4x4[] viewProjectionStereo => m_ViewProjection;

		internal global::UnityEngine.Matrix4x4[] previousViewProjectionStereo => m_PreviousViewProjection;

		internal MotionVectorsPersistentData()
		{
			Reset();
		}

		public void Reset()
		{
			global::UnityEngine.Matrix4x4[] array = m_ViewProjection;
			long num = 8L;
			long num2 = 0L;
			while (true)
			{
				if (num + -8L >= array.Length)
				{
					return;
				}
				int num3 = array.Length;
				global::UnityEngine.Matrix4x4 identity = global::UnityEngine.Matrix4x4.identity;
				if ((uint)(num + -8L) >= (uint)num3)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[(nint)num2] = identity;
				global::UnityEngine.Matrix4x4 identity2 = global::UnityEngine.Matrix4x4.identity;
				global::UnityEngine.Matrix4x4[] array2 = m_PreviousViewProjection;
				if ((uint)(num + -8L) >= (uint)array2.Length)
				{
					break;
				}
				array2[(nint)num2] = identity2;
				m_LastFrameIndex[(nint)(num + -8L)] = -1;
				m_PrevAspectRatio[(nint)(num + -8L)] = -1f;
				array = m_ViewProjection;
				num++;
				num2++;
			}
			throw new global::System.IndexOutOfRangeException();
		}

		internal int GetXRMultiPassId(ref CameraData cameraData)
		{
			if (cameraData.xr.enabled)
			{
				return cameraData.xr.multipassId;
			}
			return 0;
		}

		public void Update(ref CameraData cameraData)
		{
			int xRMultiPassId = GetXRMultiPassId(ref cameraData);
			float[] prevAspectRatio = m_PrevAspectRatio;
			if ((uint)xRMultiPassId >= (uint)prevAspectRatio.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int[] array = m_LastFrameIndex;
			if ((uint)xRMultiPassId >= (uint)array.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			float aspectRatio = cameraData.aspectRatio;
			float num = prevAspectRatio[xRMultiPassId];
			int num2 = array[xRMultiPassId];
			int frameCount = global::UnityEngine.Time.frameCount;
			if (num == aspectRatio && num2 == frameCount)
			{
				return;
			}
			if (cameraData.xr.enabled && cameraData.xr.singlePassEnabled)
			{
				global::UnityEngine.Matrix4x4 matrix4x = global::UnityEngine.GL.GetGPUProjectionMatrix(cameraData.GetProjectionMatrixNoJitter(), renderIntoTexture: true) * cameraData.GetViewMatrix();
				global::UnityEngine.Matrix4x4 matrix4x2 = global::UnityEngine.GL.GetGPUProjectionMatrix(cameraData.GetProjectionMatrixNoJitter(1), renderIntoTexture: true) * cameraData.GetViewMatrix(1);
				m_PreviousViewProjection[0] = ((num == aspectRatio) ? m_ViewProjection[0] : matrix4x);
				global::UnityEngine.Matrix4x4[] array2 = m_PreviousViewProjection;
				float m16;
				float m17;
				float m18;
				float m19;
				float m20;
				float m21;
				float m22;
				float m23;
				float m24;
				float m25;
				float m26;
				float m27;
				float m28;
				float m29;
				float m30;
				float m31;
				if (num != aspectRatio)
				{
					float m = matrix4x2.m00;
					float m2 = matrix4x2.m10;
					float m3 = matrix4x2.m20;
					float m4 = matrix4x2.m30;
					float m5 = matrix4x2.m01;
					float m6 = matrix4x2.m11;
					float m7 = matrix4x2.m21;
					float m8 = matrix4x2.m31;
					float m9 = matrix4x2.m02;
					float m10 = matrix4x2.m12;
					float m11 = matrix4x2.m22;
					float m12 = matrix4x2.m32;
					float m13 = matrix4x2.m03;
					float m14 = matrix4x2.m13;
					float m15 = matrix4x2.m23;
					m16 = matrix4x2.m33;
					m17 = m15;
					m18 = m14;
					m19 = m13;
					m20 = m12;
					m21 = m11;
					m22 = m10;
					m23 = m9;
					m24 = m8;
					m25 = m7;
					m26 = m6;
					m27 = m5;
					m28 = m4;
					m29 = m3;
					m30 = m2;
					m31 = m;
				}
				else
				{
					global::UnityEngine.Matrix4x4[] array3 = m_ViewProjection;
					if (1u >= (uint)array3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					m23 = array3[1].m02;
					m22 = array3[1].m12;
					m21 = array3[1].m22;
					m20 = array3[1].m32;
					m19 = array3[1].m03;
					m18 = array3[1].m13;
					m17 = array3[1].m23;
					m16 = array3[1].m33;
					m31 = array3[1].m00;
					m30 = array3[1].m10;
					m29 = array3[1].m20;
					m28 = array3[1].m30;
					m27 = array3[1].m01;
					m26 = array3[1].m11;
					m25 = array3[1].m21;
					m24 = array3[1].m31;
				}
				if (1u >= (uint)array2.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array2[1] = new global::UnityEngine.Matrix4x4
				{
					m00 = m31,
					m10 = m30,
					m20 = m29,
					m30 = m28,
					m01 = m27,
					m11 = m26,
					m21 = m25,
					m31 = m24,
					m02 = m23,
					m12 = m22,
					m22 = m21,
					m32 = m20,
					m03 = m19,
					m13 = m18,
					m23 = m17,
					m33 = m16
				};
				m_ViewProjection[0] = matrix4x;
				global::UnityEngine.Matrix4x4[] array4 = m_ViewProjection;
				int num3 = array4.Length;
				array4[1] = matrix4x2;
			}
			else
			{
				global::UnityEngine.Matrix4x4 matrix4x3 = global::UnityEngine.GL.GetGPUProjectionMatrix(cameraData.GetProjectionMatrixNoJitter(), renderIntoTexture: true) * cameraData.GetViewMatrix();
				global::UnityEngine.Matrix4x4[] array5 = m_PreviousViewProjection;
				global::UnityEngine.Matrix4x4 matrix4x4;
				if (num != aspectRatio)
				{
					matrix4x4 = matrix4x3;
				}
				else
				{
					global::UnityEngine.Matrix4x4[] array6 = m_ViewProjection;
					int num4 = array6.Length;
					matrix4x4 = array6[xRMultiPassId];
				}
				int num5 = array5.Length;
				array5[xRMultiPassId] = matrix4x4;
				global::UnityEngine.Matrix4x4[] array7 = m_ViewProjection;
				int num6 = array7.Length;
				array7[xRMultiPassId] = matrix4x3;
			}
			m_LastFrameIndex[xRMultiPassId] = global::UnityEngine.Time.frameCount;
			float[] prevAspectRatio2 = m_PrevAspectRatio;
			if ((uint)xRMultiPassId >= (uint)prevAspectRatio2.Length)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			prevAspectRatio2[xRMultiPassId] = cameraData.aspectRatio;
		}
	}
}
