using System;
using System.Runtime.CompilerServices;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	[global::System.SerializableAttribute]
	public class TextureCurve : global::System.IDisposable
	{
		private const int k_Precision = 128;

		private const float k_Step = 1f / 128f;

		[global::UnityEngine.SerializeField]
		private bool m_Loop;

		[global::UnityEngine.SerializeField]
		private float m_ZeroValue;

		[global::UnityEngine.SerializeField]
		private float m_Range;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve m_Curve;

		private global::UnityEngine.AnimationCurve m_LoopingCurve;

		private global::UnityEngine.Texture2D m_Texture;

		private bool m_IsCurveDirty;

		private bool m_IsTextureDirty;

		[field: global::UnityEngine.SerializeField]
		public int length { get; private set; }

		public global::UnityEngine.Keyframe this[int index] => m_Curve[index];

		public TextureCurve(global::UnityEngine.AnimationCurve baseCurve, float zeroValue, bool loop, in global::UnityEngine.Vector2 bounds)
			: this(baseCurve.keys, zeroValue, loop, in bounds)
		{
		}

		public TextureCurve(global::UnityEngine.Keyframe[] keys, float zeroValue, bool loop, in global::UnityEngine.Vector2 bounds)
		{
			m_Curve = new global::UnityEngine.AnimationCurve(keys);
			m_ZeroValue = zeroValue;
			m_Loop = loop;
			float x = bounds.x;
			float y = bounds.y;
			m_Range = (float)global::System.Math.Sqrt(x * x + y * y);
			int num = keys.Length;
			m_IsCurveDirty = true;
			m_IsTextureDirty = true;
			length = num;
		}

		~TextureCurve()
		{
		}

		[global::System.ObsoleteAttribute("Please use Release() instead.")]
		public void Dispose()
		{
		}

		public void Release()
		{
			CoreUtils.Destroy(m_Texture);
			m_Texture = null;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SetDirty()
		{
			m_IsCurveDirty = true;
			m_IsTextureDirty = true;
		}

		private static global::UnityEngine.Experimental.Rendering.GraphicsFormat GetTextureFormat()
		{
			if (global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_SFloat, global::UnityEngine.Experimental.Rendering.FormatUsage.SetPixels))
			{
				return global::UnityEngine.Experimental.Rendering.GraphicsFormat.R16_SFloat;
			}
			return (!global::UnityEngine.SystemInfo.IsFormatSupported(global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm, global::UnityEngine.Experimental.Rendering.FormatUsage.SetPixels)) ? global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm : global::UnityEngine.Experimental.Rendering.GraphicsFormat.R8_UNorm;
		}

		public global::UnityEngine.Texture2D GetTexture()
		{
			if (m_Texture == null)
			{
				m_Texture = new global::UnityEngine.Texture2D(128, 1, GetTextureFormat(), global::UnityEngine.Experimental.Rendering.TextureCreationFlags.None);
				m_Texture.name = "CurveTexture";
				m_Texture.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
				m_Texture.filterMode = global::UnityEngine.FilterMode.Bilinear;
				m_Texture.wrapMode = global::UnityEngine.TextureWrapMode.Clamp;
				m_Texture.anisoLevel = 0;
				m_IsTextureDirty = true;
			}
			else if (!m_IsTextureDirty)
			{
				return m_Texture;
			}
			global::UnityEngine.Color[] array = new global::UnityEngine.Color[128];
			if (array.Length >= 1)
			{
				int num = 0;
				long num2 = 0L;
				while (true)
				{
					float r = Evaluate((float)num * (1f / 128f));
					int num3 = array.Length;
					array[(nint)num2].r = r;
					if (num2 + 1L >= num3)
					{
						break;
					}
					num++;
					num2++;
				}
			}
			m_Texture.SetPixels(array);
			m_Texture.Apply(updateMipmaps: false, makeNoLongerReadable: false);
			m_IsTextureDirty = false;
			return m_Texture;
		}

		public float Evaluate(float time)
		{
			int num;
			if (m_IsCurveDirty)
			{
				num = (length = m_Curve.length);
				if (num == 0)
				{
					return m_ZeroValue;
				}
			}
			else
			{
				num = length;
				if (num == 0)
				{
					return m_ZeroValue;
				}
			}
			global::UnityEngine.AnimationCurve animationCurve;
			if (num != 1)
			{
				if (!m_Loop)
				{
					animationCurve = m_Curve;
				}
				else
				{
					if (m_IsCurveDirty)
					{
						if (m_LoopingCurve == null)
						{
							m_LoopingCurve = new global::UnityEngine.AnimationCurve();
						}
						global::UnityEngine.Keyframe key = m_Curve[length + -1];
						key.time -= m_Range;
						global::UnityEngine.Keyframe key2 = m_Curve[0];
						key2.time += m_Range;
						global::UnityEngine.AnimationCurve curve = m_Curve;
						m_LoopingCurve.keys = curve.keys;
						int num2 = m_LoopingCurve.AddKey(key);
						int num3 = m_LoopingCurve.AddKey(key2);
						m_IsCurveDirty = false;
					}
					animationCurve = m_LoopingCurve;
				}
			}
			else
			{
				animationCurve = m_Curve;
			}
			return animationCurve.Evaluate(time);
		}

		[MethodImpl((MethodImplOptions)256)]
		public int AddKey(float time, float value)
		{
			int num = m_Curve.AddKey(time, value);
			if ((uint)num >> 31 << 31 == 0)
			{
				m_IsCurveDirty = true;
				m_IsTextureDirty = true;
			}
			else
			{
				num &= (int)((uint)num >> 31 << 31) >> 31;
			}
			return num;
		}

		[MethodImpl((MethodImplOptions)256)]
		public int MoveKey(int index, in global::UnityEngine.Keyframe key)
		{
			int result = m_Curve.MoveKey(index, key);
			m_IsCurveDirty = true;
			m_IsTextureDirty = true;
			return result;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void RemoveKey(int index)
		{
			m_Curve.RemoveKey(index);
			m_IsCurveDirty = true;
			m_IsTextureDirty = true;
		}

		[MethodImpl((MethodImplOptions)256)]
		public void SmoothTangents(int index, float weight)
		{
			m_Curve.SmoothTangents(index, weight);
			m_IsCurveDirty = true;
			m_IsTextureDirty = true;
		}
	}
}
