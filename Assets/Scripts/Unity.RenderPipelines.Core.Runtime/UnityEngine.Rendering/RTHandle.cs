using System;

namespace UnityEngine.Rendering
{
	public class RTHandle
	{
		internal RTHandleSystem m_Owner;

		internal global::UnityEngine.RenderTexture m_RT;

		internal global::UnityEngine.Texture m_ExternalTexture;

		internal RenderTargetIdentifier m_NameID;

		internal bool m_EnableMSAA;

		internal bool m_EnableRandomWrite;

		internal bool m_EnableHWDynamicScale;

		internal string m_Name;

		internal bool m_UseCustomHandleScales;

		internal RTHandleProperties m_CustomHandleProperties;

		internal ScaleFunc scaleFunc;

		public global::UnityEngine.Vector2 scaleFactor { get; internal set; }

		public bool useScaling { get; internal set; }

		public global::UnityEngine.Vector2Int referenceSize { get; internal set; }

		public RTHandleProperties rtHandleProperties
		{
			get
			{
				if (m_UseCustomHandleScales)
				{
					return m_CustomHandleProperties;
				}
				return m_Owner.rtHandleProperties;
			}
		}

		public global::UnityEngine.RenderTexture rt => m_RT;

		public RenderTargetIdentifier nameID => m_NameID;

		public string name => m_Name;

		public bool isMSAAEnabled => m_EnableMSAA;

		public void SetCustomHandleProperties(in RTHandleProperties properties)
		{
			m_UseCustomHandleScales = true;
			m_CustomHandleProperties = properties;
		}

		public void ClearCustomHandleProperties()
		{
			m_UseCustomHandleScales = false;
		}

		internal RTHandle(RTHandleSystem owner)
		{
			m_Owner = owner;
		}

		public static implicit operator RenderTargetIdentifier(RTHandle handle)
		{
			return handle?.m_NameID ?? default(RenderTargetIdentifier);
		}

		public static implicit operator global::UnityEngine.Texture(RTHandle handle)
		{
			if (handle != null)
			{
				if (handle.m_RT != null)
				{
					return handle.m_RT;
				}
				return handle.m_ExternalTexture;
			}
			return null;
		}

		public static implicit operator global::UnityEngine.RenderTexture(RTHandle handle)
		{
			return handle?.m_RT;
		}

		internal void SetRenderTexture(global::UnityEngine.RenderTexture rt)
		{
			m_RT = rt;
			m_ExternalTexture = null;
			RenderTargetIdentifier renderTargetIdentifier = default;
			m_NameID = new RenderTargetIdentifier(rt);
		}

		internal void SetTexture(global::UnityEngine.Texture tex)
		{
			m_RT = null;
			m_ExternalTexture = tex;
			RenderTargetIdentifier renderTargetIdentifier = default;
			m_NameID = new RenderTargetIdentifier(tex);
		}

		internal void SetTexture(RenderTargetIdentifier tex)
		{
			m_RT = null;
			m_ExternalTexture = null;
			m_NameID = tex;
		}

		public int GetInstanceID()
		{
			global::UnityEngine.Texture texture;
			if (m_RT != null)
			{
				texture = m_RT;
			}
			else
			{
				if (!(m_ExternalTexture != null))
				{
					return m_NameID.GetHashCode();
				}
				texture = m_ExternalTexture;
			}
			return texture.GetInstanceID();
		}

		public void Release()
		{
			m_Owner.Remove(this);
			CoreUtils.Destroy(m_RT);
			m_NameID = BuiltinRenderTextureType.None;
			m_RT = null;
			m_ExternalTexture = null;
		}

		public global::UnityEngine.Vector2Int GetScaledSize(global::UnityEngine.Vector2Int refSize)
		{
			global::UnityEngine.Vector2Int vector2Int;
			int y2;
			if (!useScaling)
			{
				int y = refSize.y;
				vector2Int = refSize;
				y2 = y;
			}
			else
			{
				ScaleFunc scaleFunc = this.scaleFunc;
				if (scaleFunc != null)
				{
					global::UnityEngine.Vector2Int vector2Int2 = scaleFunc(refSize);
					global::UnityEngine.Vector2Int vector2Int3 = vector2Int2;
					vector2Int3.y = 0;
					int y3 = vector2Int2.y;
					vector2Int = vector2Int3;
					y2 = y3;
				}
				else
				{
					float x = scaleFactor.x;
					double num3;
					if (!(x * (float)refSize.x >= 0f))
					{
						if ((((double)(x * (float)refSize.x) != global::System.Math.Truncate(x * (float)refSize.x)) ? ((double)(x * (float)refSize.x) - global::System.Math.Truncate(x * (float)refSize.x)) : (((double)(x * (float)refSize.x) == 0.0) ? ((double)(x * (float)refSize.x)) : ((!((double)(x * (float)refSize.x) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num = -1.0;
							double num2 = global::System.Math.Truncate(x * (float)refSize.x);
							num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(x * (float)refSize.x) + num) : global::System.Math.Truncate(x * (float)refSize.x));
						}
						else
						{
							num3 = global::System.Math.Ceiling((double)(x * (float)refSize.x) + -0.5);
						}
					}
					else if ((((double)(x * (float)refSize.x) != global::System.Math.Truncate(x * (float)refSize.x)) ? ((double)(x * (float)refSize.x) - global::System.Math.Truncate(x * (float)refSize.x)) : (((double)(x * (float)refSize.x) == 0.0) ? ((double)(x * (float)refSize.x)) : ((!((double)(x * (float)refSize.x) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num = 1.0;
						double num4 = global::System.Math.Truncate(x * (float)refSize.x);
						num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(x * (float)refSize.x) + num) : global::System.Math.Truncate(x * (float)refSize.x));
					}
					else
					{
						num3 = global::System.Math.Floor((double)(x * (float)refSize.x) + 0.5);
					}
					float y4 = scaleFactor.y;
					double num7;
					if (!(y4 * (float)refSize.y >= 0f))
					{
						if ((((double)(y4 * (float)refSize.y) != global::System.Math.Truncate(y4 * (float)refSize.y)) ? ((double)(y4 * (float)refSize.y) - global::System.Math.Truncate(y4 * (float)refSize.y)) : (((double)(y4 * (float)refSize.y) == 0.0) ? ((double)(y4 * (float)refSize.y)) : ((!((double)(y4 * (float)refSize.y) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num5 = -1.0;
							double num6 = global::System.Math.Truncate(y4 * (float)refSize.y);
							num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(y4 * (float)refSize.y) + num5) : global::System.Math.Truncate(y4 * (float)refSize.y));
						}
						else
						{
							num7 = global::System.Math.Ceiling((double)(y4 * (float)refSize.y) + -0.5);
						}
					}
					else if ((((double)(y4 * (float)refSize.y) != global::System.Math.Truncate(y4 * (float)refSize.y)) ? ((double)(y4 * (float)refSize.y) - global::System.Math.Truncate(y4 * (float)refSize.y)) : (((double)(y4 * (float)refSize.y) == 0.0) ? ((double)(y4 * (float)refSize.y)) : ((!((double)(y4 * (float)refSize.y) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num5 = 1.0;
						double num8 = global::System.Math.Truncate(y4 * (float)refSize.y);
						num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(y4 * (float)refSize.y) + num5) : global::System.Math.Truncate(y4 * (float)refSize.y));
					}
					else
					{
						num7 = global::System.Math.Floor((double)(y4 * (float)refSize.y) + 0.5);
					}
					int num9;
					if (num7 == double.PositiveInfinity)
					{
						num9 = int.MinValue;
					}
					else
					{
						double num10 = num7;
						num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
					}
					int x2;
					if (num3 == double.PositiveInfinity)
					{
						x2 = int.MinValue;
					}
					else
					{
						double num11 = num3;
						x2 = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
					}
					vector2Int = new global::UnityEngine.Vector2Int(x2, 0);
					y2 = num9;
				}
			}
			global::UnityEngine.Vector2Int result = vector2Int;
			result.y = y2;
			return result;
		}

		public global::UnityEngine.Vector2Int GetScaledSize()
		{
			global::UnityEngine.Vector2Int vector2Int;
			int y;
			if (useScaling)
			{
				ScaleFunc scaleFunc = this.scaleFunc;
				if (scaleFunc != null)
				{
					vector2Int = scaleFunc(referenceSize);
					y = vector2Int.y;
				}
				else
				{
					int x = ((global::UnityEngine.Vector2Int)referenceSize).x;
					float x2 = scaleFactor.x;
					double num3;
					if (!(x2 * (float)x >= 0f))
					{
						if ((((double)(x2 * (float)x) != global::System.Math.Truncate(x2 * (float)x)) ? ((double)(x2 * (float)x) - global::System.Math.Truncate(x2 * (float)x)) : (((double)(x2 * (float)x) == 0.0) ? ((double)(x2 * (float)x)) : ((!((double)(x2 * (float)x) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num = -1.0;
							double num2 = global::System.Math.Truncate(x2 * (float)x);
							num3 = (((((num2 != num2) ? 0L : ((!(num2 < 9.223372036854776E+18)) ? long.MaxValue : ((num2 > -9.223372036854776E+18) ? ((long)num2) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(x2 * (float)x) + num) : global::System.Math.Truncate(x2 * (float)x));
						}
						else
						{
							num3 = global::System.Math.Ceiling((double)(x2 * (float)x) + -0.5);
						}
					}
					else if ((((double)(x2 * (float)x) != global::System.Math.Truncate(x2 * (float)x)) ? ((double)(x2 * (float)x) - global::System.Math.Truncate(x2 * (float)x)) : (((double)(x2 * (float)x) == 0.0) ? ((double)(x2 * (float)x)) : ((!((double)(x2 * (float)x) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num = 1.0;
						double num4 = global::System.Math.Truncate(x2 * (float)x);
						num3 = (((((num4 != num4) ? 0L : ((!(num4 < 9.223372036854776E+18)) ? long.MaxValue : ((num4 > -9.223372036854776E+18) ? ((long)num4) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(x2 * (float)x) + num) : global::System.Math.Truncate(x2 * (float)x));
					}
					else
					{
						num3 = global::System.Math.Floor((double)(x2 * (float)x) + 0.5);
					}
					int y2 = ((global::UnityEngine.Vector2Int)referenceSize).y;
					float y3 = scaleFactor.y;
					double num7;
					if (!(y3 * (float)y2 >= 0f))
					{
						if ((((double)(y3 * (float)y2) != global::System.Math.Truncate(y3 * (float)y2)) ? ((double)(y3 * (float)y2) - global::System.Math.Truncate(y3 * (float)y2)) : (((double)(y3 * (float)y2) == 0.0) ? ((double)(y3 * (float)y2)) : ((!((double)(y3 * (float)y2) < 0.0)) ? 0.0 : -0.0))) == -0.5)
						{
							double num5 = -1.0;
							double num6 = global::System.Math.Truncate(y3 * (float)y2);
							num7 = (((((num6 != num6) ? 0L : ((!(num6 < 9.223372036854776E+18)) ? long.MaxValue : ((num6 > -9.223372036854776E+18) ? ((long)num6) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(y3 * (float)y2) + num5) : global::System.Math.Truncate(y3 * (float)y2));
						}
						else
						{
							num7 = global::System.Math.Ceiling((double)(y3 * (float)y2) + -0.5);
						}
					}
					else if ((((double)(y3 * (float)y2) != global::System.Math.Truncate(y3 * (float)y2)) ? ((double)(y3 * (float)y2) - global::System.Math.Truncate(y3 * (float)y2)) : (((double)(y3 * (float)y2) == 0.0) ? ((double)(y3 * (float)y2)) : ((!((double)(y3 * (float)y2) < 0.0)) ? 0.0 : -0.0))) == 0.5)
					{
						double num5 = 1.0;
						double num8 = global::System.Math.Truncate(y3 * (float)y2);
						num7 = (((((num8 != num8) ? 0L : ((!(num8 < 9.223372036854776E+18)) ? long.MaxValue : ((num8 > -9.223372036854776E+18) ? ((long)num8) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(y3 * (float)y2) + num5) : global::System.Math.Truncate(y3 * (float)y2));
					}
					else
					{
						num7 = global::System.Math.Floor((double)(y3 * (float)y2) + 0.5);
					}
					int num9;
					if (num7 == double.PositiveInfinity)
					{
						num9 = int.MinValue;
					}
					else
					{
						double num10 = num7;
						num9 = ((num10 == num10) ? ((!(num10 < 2147483648.0)) ? int.MaxValue : ((num10 > -2147483648.0) ? ((int)num10) : int.MinValue)) : 0);
					}
					int x3;
					if (num3 == double.PositiveInfinity)
					{
						x3 = int.MinValue;
					}
					else
					{
						double num11 = num3;
						x3 = ((num11 == num11) ? ((!(num11 < 2147483648.0)) ? int.MaxValue : ((num11 > -2147483648.0) ? ((int)num11) : int.MinValue)) : 0);
					}
					vector2Int = new global::UnityEngine.Vector2Int(x3, 0);
					y = num9;
				}
			}
			else
			{
				global::UnityEngine.Vector2Int vector2Int2 = referenceSize;
				y = ((global::UnityEngine.Vector2Int)referenceSize).y;
				global::UnityEngine.Vector2Int vector2Int3 = vector2Int2;
				vector2Int3.y = 0;
				vector2Int = vector2Int3;
			}
			global::UnityEngine.Vector2Int result = vector2Int;
			result.y = y;
			return result;
		}

		public void SwitchToFastMemory(CommandBuffer cmd, float residencyFraction = 1f, FastMemoryFlags flags = FastMemoryFlags.SpillTop, bool copyContents = false)
		{
			RenderTargetIdentifier rid = m_RT;
			float residency;
			if (!(residencyFraction < 0f))
			{
				float num = 1f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(residencyFraction);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				residency = ((residencyFraction == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(residencyFraction < num)) ? num : residencyFraction))))));
			}
			else
			{
				residency = 0f;
			}
			cmd.SwitchIntoFastMemory(rid, flags, residency, copyContents);
		}

		public void CopyToFastMemory(CommandBuffer cmd, float residencyFraction = 1f, FastMemoryFlags flags = FastMemoryFlags.SpillTop)
		{
			SwitchToFastMemory(cmd, residencyFraction, flags, copyContents: true);
		}

		public void SwitchOutFastMemory(CommandBuffer cmd, bool copyContents = true)
		{
			cmd.SwitchOutOfFastMemory(m_RT, copyContents);
		}
	}
}
