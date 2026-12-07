using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Coffee.UISoftMask
{
	public class SoftMask : global::UnityEngine.UI.Mask, global::UnityEngine.UI.IMeshModifier
	{
		public enum DownSamplingRate
		{
			None = 0,
			x1 = 1,
			x2 = 2,
			x4 = 4,
			x8 = 8
		}

		private static readonly global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask>[] s_TmpSoftMasks = new global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask>[4]
		{
			new global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask>(),
			new global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask>(),
			new global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask>(),
			new global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask>()
		};

		private static readonly global::UnityEngine.Color[] s_ClearColors;

		private static bool s_UVStartsAtTop;

		private static bool s_IsMetal;

		private static global::UnityEngine.Shader s_SoftMaskShader;

		private static global::UnityEngine.Texture2D s_ReadTexture;

		private static readonly global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask> s_ActiveSoftMasks;

		private static readonly global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask> s_TempRelatables;

		private static readonly global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Matrix4x4> s_PreviousViewProjectionMatrices;

		private static readonly global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Matrix4x4> s_NowViewProjectionMatrices;

		private static int s_StencilCompId;

		private static int s_ColorMaskId;

		private static int s_MainTexId;

		private static int s_SoftnessId;

		private static int s_Alpha;

		private static int s_PreviousWidth;

		private static int s_PreviousHeight;

		private global::UnityEngine.MaterialPropertyBlock _mpb;

		private global::UnityEngine.Rendering.CommandBuffer _cb;

		private global::UnityEngine.Material _material;

		private global::UnityEngine.RenderTexture _softMaskBuffer;

		private int _stencilDepth;

		private global::UnityEngine.Mesh _mesh;

		private SoftMask _parent;

		internal readonly global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask> _children = new global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask>();

		private bool _hasChanged;

		private bool _hasStencilStateChanged;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_DesamplingRate")]
		[global::UnityEngine.TooltipAttribute("The down sampling rate for soft mask buffer.")]
		private DownSamplingRate m_DownSamplingRate = DownSamplingRate.x1;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("The value used by the soft mask to select the area of influence defined over the soft mask's graphic.")]
		private float m_Softness = 1f;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("The transparency of the whole masked graphic.")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float m_Alpha = 1f;

		[global::UnityEngine.HeaderAttribute("Advanced Options")]
		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("Should the soft mask ignore parent soft masks?")]
		private bool m_IgnoreParent;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("Is the soft mask a part of parent soft mask?")]
		private bool m_PartOfParent;

		[global::UnityEngine.TooltipAttribute("Self graphic will not be drawn to soft mask buffer.")]
		[global::UnityEngine.SerializeField]
		private bool m_IgnoreSelfGraphic;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("Self graphic will not be written to stencil buffer.")]
		private bool m_IgnoreSelfStencil;

		public DownSamplingRate downSamplingRate
		{
			get
			{
				return m_DownSamplingRate;
			}
			set
			{
				if (m_DownSamplingRate != value)
				{
					m_DownSamplingRate = value;
					hasChanged = true;
				}
			}
		}

		public float softness
		{
			get
			{
				return m_Softness;
			}
			set
			{
				float num = m_Softness;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				float num5;
				if (!(value < 0f))
				{
					float num2 = 1f;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num5 = ((value == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(value < num2)) ? num2 : value))))));
				}
				else
				{
					num5 = 0f;
				}
				float num6 = global::System.Math.Abs(num5 - num);
				float num7 = global::System.Math.Abs(num);
				float value2;
				if (!(value < 0f))
				{
					float num8 = 1f;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					value2 = ((value == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(value < num8)) ? num8 : value))))));
				}
				else
				{
					value2 = 0f;
				}
				float num11;
				if (num7 > global::System.Math.Abs(value2))
				{
					num11 = global::System.Math.Abs(num);
				}
				else
				{
					float value3;
					if (!(value < 0f))
					{
						float num12 = 1f;
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
						value3 = ((value == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(value < num12)) ? num12 : value))))));
					}
					else
					{
						value3 = 0f;
					}
					num11 = global::System.Math.Abs(value3);
				}
				float num23;
				if (num11 * 1E-06f > epsilon * 8f)
				{
					float num15 = global::System.Math.Abs(num);
					float value4;
					if (!(value < 0f))
					{
						float num16 = 1f;
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						value4 = ((value == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(value < num16)) ? num16 : value))))));
					}
					else
					{
						value4 = 0f;
					}
					float num19;
					if (num15 > global::System.Math.Abs(value4))
					{
						num19 = global::System.Math.Abs(num);
					}
					else
					{
						float value5;
						if (!(value < 0f))
						{
							float num20 = 1f;
							uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
							uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
							value5 = ((value == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(value < num20)) ? num20 : value))))));
						}
						else
						{
							value5 = 0f;
						}
						num19 = global::System.Math.Abs(value5);
					}
					num23 = num19 * 1E-06f;
				}
				else
				{
					num23 = epsilon * 8f;
				}
				if (!(num6 < num23))
				{
					float num27;
					if (!(value < 0f))
					{
						float num24 = 1f;
						uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
						num27 = ((value == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(value < num24)) ? num24 : value))))));
					}
					else
					{
						num27 = 0f;
					}
					m_Softness = num27;
					hasChanged = true;
				}
			}
		}

		public float alpha
		{
			get
			{
				return m_Alpha;
			}
			set
			{
				float num = m_Alpha;
				float epsilon = global::UnityEngine.Mathf.Epsilon;
				float num5;
				if (!(value < 0f))
				{
					float num2 = 1f;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					num5 = ((value == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(value < num2)) ? num2 : value))))));
				}
				else
				{
					num5 = 0f;
				}
				float num6 = global::System.Math.Abs(num5 - num);
				float num7 = global::System.Math.Abs(num);
				float value2;
				if (!(value < 0f))
				{
					float num8 = 1f;
					uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
					value2 = ((value == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(value < num8)) ? num8 : value))))));
				}
				else
				{
					value2 = 0f;
				}
				float num11;
				if (num7 > global::System.Math.Abs(value2))
				{
					num11 = global::System.Math.Abs(num);
				}
				else
				{
					float value3;
					if (!(value < 0f))
					{
						float num12 = 1f;
						uint num13 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
						value3 = ((value == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | num14)) : (((num13 & 0x7FFFFFFF) > 2139095040 && (num13 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num13 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num13 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : ((!(value < num12)) ? num12 : value))))));
					}
					else
					{
						value3 = 0f;
					}
					num11 = global::System.Math.Abs(value3);
				}
				float num23;
				if (num11 * 1E-06f > epsilon * 8f)
				{
					float num15 = global::System.Math.Abs(num);
					float value4;
					if (!(value < 0f))
					{
						float num16 = 1f;
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						value4 = ((value == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(value < num16)) ? num16 : value))))));
					}
					else
					{
						value4 = 0f;
					}
					float num19;
					if (num15 > global::System.Math.Abs(value4))
					{
						num19 = global::System.Math.Abs(num);
					}
					else
					{
						float value5;
						if (!(value < 0f))
						{
							float num20 = 1f;
							uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
							uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
							value5 = ((value == num20) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(value < num20)) ? num20 : value))))));
						}
						else
						{
							value5 = 0f;
						}
						num19 = global::System.Math.Abs(value5);
					}
					num23 = num19 * 1E-06f;
				}
				else
				{
					num23 = epsilon * 8f;
				}
				if (!(num6 < num23))
				{
					float num27;
					if (!(value < 0f))
					{
						float num24 = 1f;
						uint num25 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
						uint num26 = (uint)global::System.BitConverter.SingleToInt32Bits(num24);
						num27 = ((value == num24) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | num26)) : (((num25 & 0x7FFFFFFF) > 2139095040 && (num25 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040 && (num26 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : (((num25 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num25 | 0x400000)) : (((num26 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num26 | 0x400000)) : ((!(value < num24)) ? num24 : value))))));
					}
					else
					{
						num27 = 0f;
					}
					m_Alpha = num27;
					hasChanged = true;
				}
			}
		}

		public bool ignoreParent
		{
			get
			{
				return m_IgnoreParent;
			}
			set
			{
				if (m_IgnoreParent != value)
				{
					m_IgnoreParent = value;
					hasChanged = true;
					OnTransformParentChanged();
				}
			}
		}

		public bool partOfParent
		{
			get
			{
				return m_PartOfParent;
			}
			set
			{
				if (m_PartOfParent != value)
				{
					m_PartOfParent = value;
					hasChanged = true;
					OnTransformParentChanged();
				}
			}
		}

		public global::UnityEngine.RenderTexture softMaskBuffer
		{
			get
			{
				if ((bool)_parent)
				{
					ReleaseRt(ref _softMaskBuffer);
					return _parent.softMaskBuffer;
				}
				GetDownSamplingSize(m_DownSamplingRate, out var w, out var h);
				if ((bool)_softMaskBuffer)
				{
					if (_softMaskBuffer.width == w)
					{
						if (_softMaskBuffer.height != h)
						{
							ReleaseRt(ref _softMaskBuffer);
						}
					}
					else
					{
						ReleaseRt(ref _softMaskBuffer);
					}
				}
				if (!_softMaskBuffer)
				{
					_softMaskBuffer = global::UnityEngine.RenderTexture.GetTemporary(w, h, 0, global::UnityEngine.RenderTextureFormat.ARGB32, global::UnityEngine.RenderTextureReadWrite.Default, 1, global::UnityEngine.RenderTextureMemoryless.Depth);
					hasChanged = true;
					_hasStencilStateChanged = true;
				}
				return _softMaskBuffer;
			}
		}

		public bool hasChanged
		{
			get
			{
				SoftMask softMask = this;
				while ((bool)softMask._parent)
				{
					softMask = softMask._parent;
				}
				return softMask._hasChanged;
			}
			private set
			{
				if ((bool)_parent)
				{
					_parent.hasChanged = value;
				}
				_hasChanged = value;
			}
		}

		public SoftMask parent => _parent;

		public bool ignoreSelfGraphic
		{
			get
			{
				return m_IgnoreSelfGraphic;
			}
			set
			{
				if (m_IgnoreSelfGraphic != value)
				{
					m_IgnoreSelfGraphic = value;
					hasChanged = true;
					graphic.SetVerticesDirtyEx();
				}
			}
		}

		public bool ignoreSelfStencil
		{
			get
			{
				return m_IgnoreSelfStencil;
			}
			set
			{
				if (m_IgnoreSelfStencil != value)
				{
					m_IgnoreSelfStencil = value;
					hasChanged = true;
					graphic.SetVerticesDirtyEx();
					graphic.SetMaterialDirtyEx();
				}
			}
		}

		private global::UnityEngine.Material material
		{
			get
			{
				global::UnityEngine.Material material;
				if ((bool)_material)
				{
					material = _material;
				}
				else
				{
					material = new global::UnityEngine.Material(s_SoftMaskShader ? s_SoftMaskShader : (s_SoftMaskShader = global::UnityEngine.Resources.Load<global::UnityEngine.Shader>("SoftMask")));
					material.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
					_material = material;
				}
				return material;
			}
		}

		private global::UnityEngine.Mesh mesh
		{
			get
			{
				global::UnityEngine.Mesh mesh;
				if ((bool)_mesh)
				{
					mesh = _mesh;
				}
				else
				{
					mesh = new global::UnityEngine.Mesh();
					mesh.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
					_mesh = mesh;
				}
				return mesh;
			}
		}

		public override global::UnityEngine.Material GetModifiedMaterial(global::UnityEngine.Material baseMaterial)
		{
			hasChanged = true;
			global::UnityEngine.Material material;
			if (m_IgnoreSelfStencil)
			{
				material = baseMaterial;
			}
			else
			{
				material = base.GetModifiedMaterial(baseMaterial);
				if (m_IgnoreParent)
				{
					if (!(material != baseMaterial))
					{
						return material;
					}
					material.SetInt(s_StencilCompId, 8);
				}
			}
			return material;
		}

		void global::UnityEngine.UI.IMeshModifier.ModifyMesh(global::UnityEngine.Mesh mesh)
		{
			hasChanged = true;
			_mesh = mesh;
		}

		void global::UnityEngine.UI.IMeshModifier.ModifyMesh(global::UnityEngine.UI.VertexHelper verts)
		{
			if (isActiveAndEnabled)
			{
				if (m_IgnoreSelfGraphic)
				{
					verts.Clear();
					verts.FillMesh(mesh);
				}
				else
				{
					bool flag = m_IgnoreSelfStencil;
					verts.FillMesh(mesh);
					if (!flag)
					{
						hasChanged = true;
						return;
					}
					verts.Clear();
				}
			}
			hasChanged = true;
		}

		public bool IsRaycastLocationValid(global::UnityEngine.Vector2 sp, global::UnityEngine.Camera eventCamera, global::UnityEngine.UI.Graphic g, int[] interactions)
		{
			if (isActiveAndEnabled)
			{
				if (g == graphic && !g.raycastTarget)
				{
					return true;
				}
				int width = softMaskBuffer.width;
				int width2 = global::UnityEngine.Screen.width;
				float num7;
				if (s_UVStartsAtTop)
				{
					if (s_IsMetal)
					{
						int height = softMaskBuffer.height;
						int height2 = global::UnityEngine.Screen.height;
						float num6;
						if (!(sp.y / (float)height2 < 0f))
						{
							float num = sp.y / (float)height2;
							float num2 = 1f;
							float num3 = num;
							uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
							uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
							num6 = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 < num2)) ? num2 : num3))))));
						}
						else
						{
							num6 = 0f;
						}
						num7 = num6 * (float)(height + -1);
					}
					else
					{
						int height3 = softMaskBuffer.height;
						int height4 = global::UnityEngine.Screen.height;
						float num13;
						if (!(sp.y / (float)height4 < 0f))
						{
							float num8 = sp.y / (float)height4;
							float num9 = 1f;
							float num10 = num8;
							uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
							uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
							num13 = 1f - ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10))))));
						}
						else
						{
							num13 = 1f;
						}
						num7 = num13 * (float)(height3 + -1);
					}
				}
				else
				{
					int height = softMaskBuffer.height;
					int height2 = global::UnityEngine.Screen.height;
					float num19;
					if (!(sp.y / (float)height2 < 0f))
					{
						float num14 = sp.y / (float)height2;
						float num15 = 1f;
						float num16 = num14;
						uint num17 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
						uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num15);
						num19 = ((num16 == num15) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | num18)) : (((num17 & 0x7FFFFFFF) > 2139095040 && (num17 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num17 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num17 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : ((!(num16 < num15)) ? num15 : num16))))));
					}
					else
					{
						num19 = 0f;
					}
					num7 = num19 * (float)(height + -1);
				}
				float num25;
				if (!(sp.x / (float)width2 < 0f))
				{
					float num20 = sp.x / (float)width2;
					float num21 = 1f;
					float num22 = num20;
					uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
					uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
					num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22))))));
				}
				else
				{
					num25 = 0f;
				}
				int x;
				if (num25 * (float)(width + -1) == float.PositiveInfinity)
				{
					x = int.MinValue;
				}
				else
				{
					float num31;
					if (!(sp.x / (float)width2 < 0f))
					{
						float num26 = sp.x / (float)width2;
						float num27 = 1f;
						float num28 = num26;
						uint num29 = (uint)global::System.BitConverter.SingleToInt32Bits(num28);
						uint num30 = (uint)global::System.BitConverter.SingleToInt32Bits(num27);
						num31 = ((num28 == num27) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | num30)) : (((num29 & 0x7FFFFFFF) > 2139095040 && (num29 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040 && (num30 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : (((num29 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num29 | 0x400000)) : (((num30 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num30 | 0x400000)) : ((!(num28 < num27)) ? num27 : num28))))));
					}
					else
					{
						num31 = 0f;
					}
					float num32 = num31 * (float)(width + -1);
					x = ((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0);
				}
				int y;
				if (num7 == float.PositiveInfinity)
				{
					y = int.MinValue;
				}
				else
				{
					float num33 = num7;
					y = ((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0);
				}
				return GetPixelValue(x, y, interactions) > 0.5f;
			}
			return true;
		}

		public override bool IsRaycastLocationValid(global::UnityEngine.Vector2 sp, global::UnityEngine.Camera eventCamera)
		{
			return true;
		}

		protected override void OnEnable()
		{
			hasChanged = true;
			if (s_ActiveSoftMasks.Count == 0)
			{
				global::UnityEngine.Canvas.willRenderCanvases += UpdateMaskTextures;
				if (s_StencilCompId == 0)
				{
					s_UVStartsAtTop = global::UnityEngine.SystemInfo.graphicsUVStartsAtTop;
					s_IsMetal = global::UnityEngine.SystemInfo.graphicsDeviceType == global::UnityEngine.Rendering.GraphicsDeviceType.Metal;
					s_StencilCompId = global::UnityEngine.Shader.PropertyToID("_StencilComp");
					s_ColorMaskId = global::UnityEngine.Shader.PropertyToID("_ColorMask");
					s_MainTexId = global::UnityEngine.Shader.PropertyToID("_MainTex");
					s_SoftnessId = global::UnityEngine.Shader.PropertyToID("_Softness");
					s_Alpha = global::UnityEngine.Shader.PropertyToID("_Alpha");
				}
			}
			s_ActiveSoftMasks.Add(this);
			GetComponentsInChildren(includeInactive: false, s_TempRelatables);
			int count = s_TempRelatables.Count;
			bool flag = (uint)(count + -1) >> 31 != 0;
			int num = count + -1;
			bool flag2 = flag;
			global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask> list;
			while (true)
			{
				list = s_TempRelatables;
				if (flag2)
				{
					break;
				}
				list[num].OnTransformParentChanged();
				bool flag3 = (uint)(num + -1) >> 31 != 0;
				num += -1;
				flag2 = flag3;
			}
			int count2 = list.Count;
			list.Clear();
			_mpb = new global::UnityEngine.MaterialPropertyBlock();
			_cb = new global::UnityEngine.Rendering.CommandBuffer();
			graphic.SetVerticesDirtyEx();
			base.OnEnable();
			_hasStencilStateChanged = false;
		}

		protected override void OnDisable()
		{
			bool flag = s_ActiveSoftMasks.Remove(this);
			if (s_ActiveSoftMasks.Count == 0)
			{
				global::UnityEngine.Canvas.willRenderCanvases -= UpdateMaskTextures;
			}
			global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask> children = _children;
			int count = children.Count;
			bool flag2 = (uint)(count + -1) >> 31 != 0;
			int num = count + -1;
			bool flag3 = flag2;
			while (!flag3)
			{
				children[num].SetParent(_parent);
				children = _children;
				if (children == null)
				{
					throw new global::System.NullReferenceException();
				}
				bool flag4 = (uint)(num + -1) >> 31 != 0;
				num += -1;
				flag3 = flag4;
			}
			int count2 = children.Count;
			children.Clear();
			SetParent(null);
			_mpb.Clear();
			_mpb = null;
			_cb.Release();
			_cb = null;
			ReleaseObject(_mesh);
			_mesh = null;
			ReleaseObject(_material);
			_material = null;
			ReleaseRt(ref _softMaskBuffer);
			base.OnDisable();
			_hasStencilStateChanged = false;
		}

		protected override void OnTransformParentChanged()
		{
			hasChanged = true;
			SoftMask softMask;
			if (!isActiveAndEnabled)
			{
				softMask = null;
			}
			else
			{
				if (!m_IgnoreParent)
				{
					global::UnityEngine.Transform transform = base.transform;
					softMask = null;
					while (true)
					{
						transform = transform.parent;
						if (!transform)
						{
							SetParent(softMask);
							hasChanged = true;
							return;
						}
						if ((bool)softMask && softMask.enabled)
						{
							break;
						}
						softMask = transform.GetComponent<SoftMask>();
					}
					SetParent(softMask);
					hasChanged = true;
					return;
				}
				softMask = null;
			}
			SetParent(softMask);
			hasChanged = true;
		}

		protected override void OnRectTransformDimensionsChange()
		{
			hasChanged = true;
		}

		private static void UpdateMaskTextures()
		{
			foreach (SoftMask s_ActiveSoftMask in s_ActiveSoftMasks)
			{
				if (!s_ActiveSoftMask || s_ActiveSoftMask._hasChanged)
				{
					continue;
				}
				global::UnityEngine.Canvas canvas = s_ActiveSoftMask.graphic.canvas;
				if (!canvas)
				{
					continue;
				}
				if (canvas.renderMode == global::UnityEngine.RenderMode.WorldSpace)
				{
					global::UnityEngine.Camera worldCamera = canvas.worldCamera;
					if (!worldCamera)
					{
						continue;
					}
					global::UnityEngine.Matrix4x4 matrix4x = worldCamera.projectionMatrix * worldCamera.worldToCameraMatrix;
					int instanceID = worldCamera.GetInstanceID();
					bool flag = s_PreviousViewProjectionMatrices.TryGetValue(instanceID, out var value);
					s_NowViewProjectionMatrices[instanceID] = matrix4x;
					if (!(value == matrix4x))
					{
						s_ActiveSoftMask.hasChanged = true;
					}
				}
				global::UnityEngine.RectTransform rectTransform = s_ActiveSoftMask.rectTransform;
				if (rectTransform.hasChanged)
				{
					rectTransform.hasChanged = false;
					s_ActiveSoftMask.hasChanged = true;
				}
			}
			foreach (SoftMask s_ActiveSoftMask2 in s_ActiveSoftMasks)
			{
				if (!s_ActiveSoftMask2 || !s_ActiveSoftMask2._hasChanged)
				{
					continue;
				}
				s_ActiveSoftMask2._hasChanged = false;
				if (!s_ActiveSoftMask2._parent)
				{
					s_ActiveSoftMask2.UpdateMaskTexture();
					if (s_ActiveSoftMask2._hasStencilStateChanged)
					{
						s_ActiveSoftMask2._hasStencilStateChanged = false;
						global::UnityEngine.UI.MaskUtilities.NotifyStencilStateChanged(s_ActiveSoftMask2);
					}
				}
			}
			s_PreviousViewProjectionMatrices.Clear();
			foreach (global::System.Collections.Generic.KeyValuePair<int, global::UnityEngine.Matrix4x4> s_NowViewProjectionMatrix in s_NowViewProjectionMatrices)
			{
				s_PreviousViewProjectionMatrices.Add(s_NowViewProjectionMatrix.Key, s_NowViewProjectionMatrix.Value);
			}
			s_NowViewProjectionMatrices.Clear();
		}

		private void UpdateMaskTexture()
		{
			if (!graphic || !graphic.canvas)
			{
				return;
			}
			_stencilDepth = global::UnityEngine.UI.MaskUtilities.GetStencilDepth(transform, global::UnityEngine.UI.MaskUtilities.FindRootSortOverrideCanvas(transform));
			s_TmpSoftMasks[0].Add(this);
			if (_stencilDepth <= 2)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					int count = s_TmpSoftMasks[(nint)num].Count;
					if (count >= 1)
					{
						int num3 = 0;
						while (true)
						{
							global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask> children = s_TmpSoftMasks[(nint)num][num3]._children;
							int count2 = children.Count;
							if (count2 >= 1)
							{
								int num4 = 0;
								while (true)
								{
									SoftMask softMask = children[num4];
									bool flag = softMask.m_PartOfParent;
									s_TmpSoftMasks[num2 + ((flag ? 1 : 0) ^ 1)].Add(softMask);
									if (count2 == num4 + 1)
									{
										break;
									}
									num4++;
								}
							}
							if (num3 + 1 == count)
							{
								break;
							}
							num3++;
						}
					}
					if (_stencilDepth + (num2 + 1) >= 3)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			_cb.Clear();
			_cb.SetRenderTarget(softMaskBuffer);
			global::UnityEngine.Rendering.CommandBuffer cb = _cb;
			global::UnityEngine.Color[] array = s_ClearColors;
			int stencilDepth = _stencilDepth;
			int num5 = array.Length;
			cb.ClearRenderTarget(clearDepth: false, clearColor: true, array[stencilDepth]);
			global::UnityEngine.Canvas rootCanvas = graphic.canvas.rootCanvas;
			global::UnityEngine.Camera camera = rootCanvas.worldCamera;
			if (camera is null)
			{
				camera = global::UnityEngine.Camera.main;
			}
			int num6;
			long num7;
			if ((bool)rootCanvas && rootCanvas.renderMode != global::UnityEngine.RenderMode.ScreenSpaceOverlay && (bool)camera)
			{
				global::UnityEngine.Matrix4x4 gPUProjectionMatrix = global::UnityEngine.GL.GetGPUProjectionMatrix(camera.projectionMatrix, renderIntoTexture: false);
				_cb.SetViewProjectionMatrices(camera.worldToCameraMatrix, gPUProjectionMatrix);
				num6 = 0;
				num7 = 0L;
			}
			else
			{
				global::UnityEngine.Vector3 position = rootCanvas.transform.position;
				global::UnityEngine.Matrix4x4 view = global::UnityEngine.Matrix4x4.TRS(q: global::UnityEngine.Quaternion.identity, pos: new global::UnityEngine.Vector3
				{
					x = -position.x,
					y = -position.y,
					z = -1000f
				}, s: new global::UnityEngine.Vector3
				{
					x = 1f,
					y = 1f,
					z = -1f
				});
				global::UnityEngine.Matrix4x4 proj = global::UnityEngine.Matrix4x4.TRS(q: global::UnityEngine.Quaternion.identity, pos: new global::UnityEngine.Vector3
				{
					z = -1f
				}, s: new global::UnityEngine.Vector3
				{
					x = 1f / position.x,
					y = 1f / position.y,
					z = -0.0002f
				});
				_cb.SetViewProjectionMatrices(view, proj);
				num6 = 0;
				num7 = 0L;
			}
			while (num6 < s_TmpSoftMasks.Length)
			{
				int count3 = s_TmpSoftMasks[(nint)num7].Count;
				int num8 = 0;
				global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask> list;
				while (true)
				{
					list = s_TmpSoftMasks[(nint)num7];
					if ((count3 & ~((int)((uint)count3 >> 31 << 31) >> 31)) == num8)
					{
						break;
					}
					SoftMask softMask2 = list[num8];
					if (num6 != 0)
					{
						softMask2._stencilDepth = global::UnityEngine.UI.MaskUtilities.GetStencilDepth(softMask2.transform, global::UnityEngine.UI.MaskUtilities.FindRootSortOverrideCanvas(softMask2.transform));
					}
					softMask2.material.SetInt(s_ColorMaskId, 1 << 3 - num6 - _stencilDepth);
					softMask2._mpb.SetTexture(s_MainTexId, softMask2.graphic.mainTexture);
					softMask2._mpb.SetFloat(s_SoftnessId, softMask2.m_Softness);
					softMask2._mpb.SetFloat(s_Alpha, softMask2.m_Alpha);
					_cb.DrawMesh(softMask2.mesh, softMask2.transform.localToWorldMatrix, softMask2.material, 0, 0, softMask2._mpb);
					num8++;
				}
				int count4 = list.Count;
				list.Clear();
				num7 = (uint)(num6 + 1);
				num6++;
			}
			global::UnityEngine.Graphics.ExecuteCommandBuffer(_cb);
		}

		private static void GetDownSamplingSize(DownSamplingRate rate, out int w, out int h)
		{
			int height;
			if (global::UnityEngine.Screen.fullScreenMode == global::UnityEngine.FullScreenMode.Windowed)
			{
				w = global::UnityEngine.Screen.width;
				height = global::UnityEngine.Screen.height;
			}
			else
			{
				w = global::UnityEngine.Screen.currentResolution.width;
				height = global::UnityEngine.Screen.currentResolution.height;
			}
			h = height;
			if (rate != DownSamplingRate.None)
			{
				int num = w;
				int referenceHolder = default;
				ref int reference = ref referenceHolder;
				float num6;
				if (num < height)
				{
					int num2 = height;
					int num3 = (int)rate;
					int num4 = num2;
					int num5 = (h = global::UnityEngine.Mathf.ClosestPowerOfTwo(num3 switch
					{
						0 => 0, 
						-1 => -num4, 
						_ => num4 / num3, 
					}));
					reference = ref w;
					num6 = (float)num / (float)height * (float)num5;
				}
				else
				{
					int num7 = num;
					int num8 = (int)rate;
					int num9 = num7;
					int num10 = (w = global::UnityEngine.Mathf.ClosestPowerOfTwo(num8 switch
					{
						0 => 0, 
						-1 => -num9, 
						_ => num9 / num8, 
					}));
					reference = ref h;
					num6 = (float)num10 / ((float)num / (float)height);
				}
				ref int reference2 = ref reference;
				int num11;
				if ((float)global::System.Math.Ceiling(num6) == float.PositiveInfinity)
				{
					num11 = int.MinValue;
				}
				else
				{
					float num12 = (float)global::System.Math.Ceiling(num6);
					num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
				}
				reference2 = num11;
			}
		}

		private static void ReleaseRt(ref global::UnityEngine.RenderTexture tmpRT)
		{
			if ((bool)tmpRT)
			{
				tmpRT.Release();
				global::UnityEngine.RenderTexture.ReleaseTemporary(tmpRT);
				tmpRT = null;
			}
		}

		private static void ReleaseObject(UnityEngine.Object obj)
		{
			if ((bool)obj)
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		private void SetParent(SoftMask newParent)
		{
			if (_parent != newParent && this != newParent)
			{
				if ((bool)_parent)
				{
					if (!_parent._children.Contains(this))
					{
						_parent = newParent;
					}
					else
					{
						bool flag = _parent._children.Remove(this);
						int num = _parent._children.RemoveAll((SoftMask x) => x == null);
						_parent = newParent;
					}
				}
				else
				{
					_parent = newParent;
				}
			}
			if ((bool)_parent && !_parent._children.Contains(this))
			{
				_parent._children.Add(this);
			}
		}

		private float GetPixelValue(int x, int y, int[] interactions)
		{
			if (!s_ReadTexture)
			{
				s_ReadTexture = new global::UnityEngine.Texture2D(1, 1, global::UnityEngine.TextureFormat.ARGB32, mipChain: false);
			}
			global::UnityEngine.RenderTexture active = global::UnityEngine.RenderTexture.active;
			global::UnityEngine.RenderTexture.active = softMaskBuffer;
			s_ReadTexture.ReadPixels(new global::UnityEngine.Rect(x, y, 1f, 1f), 0, 0);
			s_ReadTexture.Apply(updateMipmaps: false, makeNoLongerReadable: false);
			global::UnityEngine.RenderTexture.active = active;
			byte[] rawTextureData = s_ReadTexture.GetRawTextureData();
			long num = 0L;
			int num2 = -32;
			while (true)
			{
				int num3 = ((int)(num & 3L) + 3) & 3;
				if ((uint)num3 >= (uint)interactions.Length)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				switch (interactions[(uint)num3])
				{
				case 0:
					if ((uint)num >= (uint)rawTextureData.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					rawTextureData[(nint)(num2 + 32L)] = byte.MaxValue;
					break;
				case 2:
					if ((uint)num >= (uint)rawTextureData.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					rawTextureData[(nint)(num2 + 32L)] = (byte)(~rawTextureData[(nint)(num2 + 32L)]);
					break;
				}
				if (num + 1L == 4L)
				{
					break;
				}
				num++;
				num2++;
			}
			int stencilDepth = _stencilDepth;
			if ((uint)stencilDepth <= 3u)
			{
				switch (stencilDepth)
				{
				case 3:
				{
					int num6 = rawTextureData.Length;
					if (1u >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (num6 == 2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (3u >= (uint)num6)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b6 = rawTextureData[1];
					byte b7 = rawTextureData[2];
					byte b8 = rawTextureData[3];
					byte b9 = rawTextureData[0];
					return (float)b6 / 255f * ((float)b7 / 255f) * ((float)b8 / 255f) * ((float)b9 / 255f);
				}
				case 2:
				{
					int num5 = rawTextureData.Length;
					if (1u >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (num5 == 2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (3u >= (uint)num5)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b3 = rawTextureData[1];
					byte b4 = rawTextureData[2];
					byte b5 = rawTextureData[3];
					return (float)b3 / 255f * ((float)b4 / 255f) * ((float)b5 / 255f);
				}
				case 1:
				{
					int num4 = rawTextureData.Length;
					if (1u >= (uint)num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (num4 == 2)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					byte b = rawTextureData[1];
					byte b2 = rawTextureData[2];
					return (float)b / 255f * ((float)b2 / 255f);
				}
				default:
					return (float)rawTextureData[1] / 255f;
				}
			}
			return 0f;
		}

		static SoftMask()
		{
			global::UnityEngine.Color[] array = new global::UnityEngine.Color[4];
			int num = array.Length;
			if (num == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[0] = default;
			if (num == 1)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[1] = new global::UnityEngine.Color
			{
				r = 1f
			};
			array[2] = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f
			};
			if (num == 3)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			array[3] = new global::UnityEngine.Color
			{
				r = 1f,
				g = 1f,
				b = 1f
			};
			s_ClearColors = array;
			s_ActiveSoftMasks = new global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask>();
			s_TempRelatables = new global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMask>();
			s_PreviousViewProjectionMatrices = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Matrix4x4>();
			s_NowViewProjectionMatrices = new global::System.Collections.Generic.Dictionary<int, global::UnityEngine.Matrix4x4>();
		}
	}
}
