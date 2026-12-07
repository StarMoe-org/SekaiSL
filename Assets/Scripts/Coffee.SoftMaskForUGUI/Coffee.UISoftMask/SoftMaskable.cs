using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UISoftMask
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.Graphic))]
	[global::UnityEngine.ExecuteAlways]
	public class SoftMaskable : global::UnityEngine.MonoBehaviour, global::UnityEngine.UI.IMaterialModifier, global::UnityEngine.ICanvasRaycastFilter
	{
		private const int kVisibleInside = 85;

		private const int kVisibleOutside = 170;

		private static readonly global::UnityEngine.Hash128 k_InvalidHash = default;

		private static int s_SoftMaskTexId;

		private static int s_StencilCompId;

		private static int s_MaskInteractionId;

		private static int s_GameVPId;

		private static int s_GameTVPId;

		private static global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMaskable> s_ActiveSoftMaskables;

		private static int[] s_Interactions = new int[4];

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		[global::System.ObsoleteAttribute]
		private bool m_Inverse;

		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.TooltipAttribute("The interaction for each masks.")]
		[global::UnityEngine.SerializeField]
		private int m_MaskInteraction = 85;

		[global::UnityEngine.TooltipAttribute("Use stencil to mask.")]
		[global::UnityEngine.SerializeField]
		private bool m_UseStencil = true;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("Use soft-masked raycast target.\n\nNote: This option is expensive.")]
		private bool m_RaycastFilter;

		private global::UnityEngine.UI.Graphic _graphic;

		private SoftMask _softMask;

		private global::UnityEngine.Hash128 _effectMaterialHash;

		public bool inverse
		{
			get
			{
				return m_MaskInteraction == 170;
			}
			set
			{
				if (m_MaskInteraction != ((!value) ? 85 : 170))
				{
					m_MaskInteraction = ((!value) ? 85 : 170);
					graphic.SetMaterialDirtyEx();
				}
			}
		}

		public bool raycastFilter
		{
			get
			{
				return m_RaycastFilter;
			}
			set
			{
				m_RaycastFilter = value;
			}
		}

		public bool useStencil
		{
			get
			{
				return m_UseStencil;
			}
			set
			{
				if (m_UseStencil != value)
				{
					m_UseStencil = value;
					graphic.SetMaterialDirtyEx();
				}
			}
		}

		public global::UnityEngine.UI.Graphic graphic => _graphic ? _graphic : (_graphic = GetComponent<global::UnityEngine.UI.Graphic>());

		public SoftMask softMask => _softMask ? _softMask : (_softMask = this.GetComponentInParentEx<SoftMask>());

		public global::UnityEngine.Material modifiedMaterial { get; private set; }

		global::UnityEngine.Material global::UnityEngine.UI.IMaterialModifier.GetModifiedMaterial(global::UnityEngine.Material baseMaterial)
		{
			_softMask = null;
			modifiedMaterial = null;
			if (isActiveAndEnabled && (bool)softMask)
			{
				global::UnityEngine.Hash128 effectMaterialHash = _effectMaterialHash;
				int instanceID = baseMaterial.GetInstanceID();
				int instanceID2 = softMask.GetInstanceID();
				int maskInteraction = m_MaskInteraction;
				bool flag = m_UseStencil;
				global::UnityEngine.Hash128 hash = default;
				_effectMaterialHash = new global::UnityEngine.Hash128((uint)instanceID, (uint)instanceID2, (uint)maskInteraction, flag ? 1u : 0u);
				modifiedMaterial = MaterialCache.Register(baseMaterial, _effectMaterialHash, (global::UnityEngine.Material mat) =>
				{
					mat.shader = global::UnityEngine.Shader.Find($"Hidden/{mat.shader.name} (SoftMaskable)");
					mat.SetTexture(s_SoftMaskTexId, softMask.softMaskBuffer);
					mat.SetInt(s_StencilCompId, m_UseStencil ? 3 : 8);
					int num = global::UnityEngine.UI.MaskUtilities.GetStencilDepth(stopAfter: global::UnityEngine.UI.MaskUtilities.FindRootSortOverrideCanvas(transform), transform: transform);
					int nameID = s_MaskInteractionId;
					float x;
					float y;
					float z;
					float w;
					if (num >= 1)
					{
						int maskInteraction2 = m_MaskInteraction;
						if (num == 1)
						{
							x = maskInteraction2 & 3;
							y = 0f;
							z = 0f;
							w = 0f;
						}
						else
						{
							int maskInteraction3 = m_MaskInteraction;
							if (num >= 3)
							{
								int maskInteraction4 = m_MaskInteraction;
								if (num == 3)
								{
									x = maskInteraction2 & 3;
									y = (int)(((uint)maskInteraction3 >> 2) & 3);
									z = (int)(((uint)maskInteraction4 >> 4) & 3);
									w = 0f;
								}
								else
								{
									int maskInteraction5 = m_MaskInteraction;
									x = maskInteraction2 & 3;
									y = (int)(((uint)maskInteraction3 >> 2) & 3);
									z = (int)(((uint)maskInteraction4 >> 4) & 3);
									w = (int)(((uint)maskInteraction5 >> 6) & 3);
								}
							}
							else
							{
								x = maskInteraction2 & 3;
								y = (int)(((uint)maskInteraction3 >> 2) & 3);
								z = 0f;
								w = 0f;
							}
						}
					}
					else
					{
						x = 0f;
						y = 0f;
						z = 0f;
						w = 0f;
					}
					mat.SetVector(nameID, new global::UnityEngine.Vector4
					{
						x = x,
						y = y,
						z = z,
						w = w
					});
				});
				MaterialCache.Unregister(effectMaterialHash);
				return modifiedMaterial;
			}
			MaterialCache.Unregister(_effectMaterialHash);
			_effectMaterialHash = k_InvalidHash;
			return baseMaterial;
		}

		bool global::UnityEngine.ICanvasRaycastFilter.IsRaycastLocationValid(global::UnityEngine.Vector2 sp, global::UnityEngine.Camera eventCamera)
		{
			if (isActiveAndEnabled)
			{
				if (!this.softMask)
				{
					return true;
				}
				global::UnityEngine.Transform transform = base.transform;
				if (global::UnityEngine.RectTransformUtility.RectangleContainsScreenPoint((transform is not null) ? (transform as global::UnityEngine.RectTransform) : null, sp, eventCamera))
				{
					bool flag = m_RaycastFilter;
					SoftMask softMask = _softMask;
					if (flag)
					{
						long num = 0L;
						int num2 = 0;
						while (true)
						{
							s_Interactions[(nint)num] = (softMask ? ((m_MaskInteraction >> num2) & 3) : 0);
							softMask = (softMask ? softMask.parent : null);
							if (num + 1L == 4L)
							{
								break;
							}
							num++;
							num2 += 2;
						}
						return _softMask.IsRaycastLocationValid(sp, null, graphic, s_Interactions);
					}
					long num3 = 0L;
					while (true)
					{
						if (!softMask)
						{
							return true;
						}
						s_Interactions[(nint)num3] = (softMask ? ((m_MaskInteraction >> ((int)(num3 & 0x7FFFFFFFL) << 1)) & 3) : 0);
						int[] array = s_Interactions;
						if ((uint)num3 >= (uint)array.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (softMask is null)
						{
							throw new global::System.NullReferenceException();
						}
						int num4 = array[(nint)num3];
						global::UnityEngine.Transform transform2 = softMask.transform;
						if (num4 == 1 != global::UnityEngine.RectTransformUtility.RectangleContainsScreenPoint((transform2 is null) ? null : (transform2 as global::UnityEngine.RectTransform), sp, eventCamera) && !softMask.ignoreSelfGraphic)
						{
							return false;
						}
						foreach (SoftMask child in softMask._children)
						{
							if ((bool)child)
							{
								global::UnityEngine.Transform transform3 = child.transform;
								if (num4 == 1 != global::UnityEngine.RectTransformUtility.RectangleContainsScreenPoint((transform3 is null) ? null : (transform3 as global::UnityEngine.RectTransform), sp, eventCamera) && !child.ignoreSelfGraphic)
								{
									return false;
								}
							}
						}
						softMask = (softMask ? softMask.parent : null);
						if (num3 + 1L == 4L)
						{
							break;
						}
						num3++;
					}
					return true;
				}
				return false;
			}
			return true;
		}

		public void SetMaskInteraction(global::UnityEngine.SpriteMaskInteraction intr)
		{
			m_MaskInteraction = (int)intr * 85;
			graphic.SetMaterialDirtyEx();
		}

		public void SetMaskInteraction(global::UnityEngine.SpriteMaskInteraction layer0, global::UnityEngine.SpriteMaskInteraction layer1, global::UnityEngine.SpriteMaskInteraction layer2, global::UnityEngine.SpriteMaskInteraction layer3)
		{
			m_MaskInteraction = (int)(layer0 + ((int)(layer1 & (global::UnityEngine.SpriteMaskInteraction)0x3FFFFFFF) << 2) + ((int)(layer2 & (global::UnityEngine.SpriteMaskInteraction)0xFFFFFFF) << 4) + ((int)(layer3 & (global::UnityEngine.SpriteMaskInteraction)0x3FFFFFF) << 6));
			graphic.SetMaterialDirtyEx();
		}

		private void OnEnable()
		{
			if (s_ActiveSoftMaskables == null)
			{
				s_ActiveSoftMaskables = new global::System.Collections.Generic.List<global::Coffee.UISoftMask.SoftMaskable>();
				s_SoftMaskTexId = global::UnityEngine.Shader.PropertyToID("_SoftMaskTex");
				s_StencilCompId = global::UnityEngine.Shader.PropertyToID("_StencilComp");
				s_MaskInteractionId = global::UnityEngine.Shader.PropertyToID("_MaskInteraction");
			}
			s_ActiveSoftMaskables.Add(this);
			graphic.SetMaterialDirtyEx();
			_softMask = null;
		}

		private void OnDisable()
		{
			bool flag = s_ActiveSoftMaskables.Remove(this);
			graphic.SetMaterialDirtyEx();
			_softMask = null;
			MaterialCache.Unregister(_effectMaterialHash);
			_effectMaterialHash = k_InvalidHash;
		}
	}
}
