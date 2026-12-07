using System;
using System.Collections;
using System.Collections.Generic;
using Coffee.UIParticleExtensions;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Coffee.UIExtensions
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.RectTransform))]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.CanvasRenderer))]
	[global::UnityEngine.ExecuteInEditMode]
	public class UIParticle : global::UnityEngine.UI.MaskableGraphic
	{
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		internal bool m_IsTrail;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("m_IgnoreParent")]
		[global::UnityEngine.TooltipAttribute("Ignore canvas scaler")]
		private bool m_IgnoreCanvasScaler = true;

		[global::UnityEngine.TooltipAttribute("Particle effect scale")]
		[global::UnityEngine.SerializeField]
		private float m_Scale = 100f;

		[global::UnityEngine.TooltipAttribute("Particle effect scale")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 m_Scale3D;

		[global::UnityEngine.TooltipAttribute("Animatable material properties. If you want to change the material properties of the ParticleSystem in Animation, enable it.")]
		[global::UnityEngine.SerializeField]
		internal AnimatableProperty[] m_AnimatableProperties = new AnimatableProperty[0];

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.TooltipAttribute("Particles")]
		private global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> m_Particles = new global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem>();

		[global::UnityEngine.TooltipAttribute("Shrink rendering by material on refresh.\nNOTE: Performance will be improved, but in some cases the rendering is not correct.")]
		[global::UnityEngine.SerializeField]
		private bool m_ShrinkByMaterial;

		private bool _shouldBeRemoved;

		private global::UnityEngine.DrivenRectTransformTracker _tracker;

		private global::UnityEngine.Mesh _bakedMesh;

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Material> _modifiedMaterials = new global::System.Collections.Generic.List<global::UnityEngine.Material>();

		private readonly global::System.Collections.Generic.List<global::UnityEngine.Material> _maskMaterials = new global::System.Collections.Generic.List<global::UnityEngine.Material>();

		private readonly global::System.Collections.Generic.List<bool> _activeMeshIndices = new global::System.Collections.Generic.List<bool>();

		private global::UnityEngine.Vector3 _cachedPosition;

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.Material> s_TempMaterials = new global::System.Collections.Generic.List<global::UnityEngine.Material>(2);

		private static global::UnityEngine.MaterialPropertyBlock s_Mpb;

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.Material> s_PrevMaskMaterials = new global::System.Collections.Generic.List<global::UnityEngine.Material>();

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.Material> s_PrevModifiedMaterials = new global::System.Collections.Generic.List<global::UnityEngine.Material>();

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.Component> s_Components = new global::System.Collections.Generic.List<global::UnityEngine.Component>();

		private static readonly global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> s_ParticleSystems = new global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem>();

		public override bool raycastTarget
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool ignoreCanvasScaler
		{
			get
			{
				return m_IgnoreCanvasScaler;
			}
			set
			{
				m_IgnoreCanvasScaler = value;
				_tracker.Clear();
				if (isActiveAndEnabled && m_IgnoreCanvasScaler)
				{
					global::UnityEngine.RectTransform rectTransform = base.rectTransform;
					_tracker.Add(this, rectTransform, global::UnityEngine.DrivenTransformProperties.None);
				}
			}
		}

		public bool shrinkByMaterial
		{
			get
			{
				return m_ShrinkByMaterial;
			}
			set
			{
				if (m_ShrinkByMaterial != value)
				{
					m_ShrinkByMaterial = value;
					RefreshParticles(gameObject);
				}
			}
		}

		public float scale
		{
			get
			{
				return m_Scale3D.x;
			}
			set
			{
				float num = 0.001f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				m_Scale = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value > num)) ? num : value))))));
				ref global::UnityEngine.Vector3 reference = ref m_Scale3D;
				float num4 = 0.001f;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				reference.x = ((value == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(value > num4)) ? num4 : value))))));
				ref global::UnityEngine.Vector3 reference2 = ref m_Scale3D;
				float num7 = 0.001f;
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				reference2.y = ((value == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 & num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(value > num7)) ? num7 : value))))));
				ref global::UnityEngine.Vector3 reference3 = ref m_Scale3D;
				float num10 = 0.001f;
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
				reference3.z = ((value == num10) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(value > num10)) ? num10 : value))))));
			}
		}

		public global::UnityEngine.Vector3 scale3D
		{
			get
			{
				return m_Scale3D;
			}
			set
			{
				float x = m_Scale3D.x;
				float y = m_Scale3D.y;
				float z = m_Scale3D.z;
				if (!((z - value.z) * (z - value.z) + ((x - value.x) * (x - value.x) + (y - value.y) * (y - value.y)) < 9.9999994E-11f))
				{
					global::UnityEngine.Vector3 vector = default;
					float x2 = value.x;
					float num = 0.001f;
					float num2 = x2;
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
					uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					vector.x = ((num2 == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 & num4)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : ((!(num2 > num)) ? num : num2))))));
					float y2 = value.y;
					float num5 = 0.001f;
					float num6 = y2;
					uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
					uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
					vector.y = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 & num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 > num5)) ? num5 : num6))))));
					float z2 = value.z;
					float num9 = 0.001f;
					float num10 = z2;
					uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
					uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
					vector.z = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 & num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 > num9)) ? num9 : num10))))));
					m_Scale3D = vector;
				}
			}
		}

		internal global::UnityEngine.Mesh bakedMesh => _bakedMesh;

		public global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> particles => m_Particles;

		public global::System.Collections.Generic.IEnumerable<global::UnityEngine.Material> materials => _modifiedMaterials;

		public override global::UnityEngine.Material materialForRendering => canvasRenderer.GetMaterial(0);

		public global::System.Collections.Generic.List<bool> activeMeshIndices
		{
			get
			{
				return _activeMeshIndices;
			}
			set
			{
				if (!_activeMeshIndices.SequenceEqualFast(value))
				{
					global::System.Collections.Generic.List<bool> list = _activeMeshIndices;
					list.Clear();
					list.AddRange(value);
					UpdateMaterial();
				}
			}
		}

		internal global::UnityEngine.Vector3 cachedPosition
		{
			get
			{
				return _cachedPosition;
			}
			set
			{
				_cachedPosition = value;
			}
		}

		public void Play()
		{
			m_Particles.Exec((global::UnityEngine.ParticleSystem p) =>
			{
				p.Play();
			});
		}

		public void Pause()
		{
			m_Particles.Exec((global::UnityEngine.ParticleSystem p) =>
			{
				p.Pause();
			});
		}

		public void Stop()
		{
			m_Particles.Exec((global::UnityEngine.ParticleSystem p) =>
			{
				p.Stop();
			});
		}

		public void Clear()
		{
			m_Particles.Exec((global::UnityEngine.ParticleSystem p) =>
			{
				p.Clear();
			});
		}

		public void SetParticleSystemInstance(global::UnityEngine.GameObject instance)
		{
			SetParticleSystemInstance(instance, destroyOldParticles: true);
		}

		public void SetParticleSystemInstance(global::UnityEngine.GameObject instance, bool destroyOldParticles)
		{
			if (!instance)
			{
				return;
			}
			foreach (global::UnityEngine.Transform item in base.transform)
			{
				global::UnityEngine.GameObject gameObject = item.gameObject;
				gameObject.SetActive(value: false);
				if (destroyOldParticles)
				{
					UnityEngine.Object.Destroy(gameObject);
				}
			}
			global::UnityEngine.Transform transform = instance.transform;
			transform.SetParent(base.transform, worldPositionStays: false);
			transform.localPosition = global::UnityEngine.Vector3.zero;
			RefreshParticles(instance);
		}

		public void SetParticleSystemPrefab(global::UnityEngine.GameObject prefab)
		{
			if ((bool)prefab)
			{
				SetParticleSystemInstance(UnityEngine.Object.Instantiate(prefab.gameObject), destroyOldParticles: true);
			}
		}

		public void RefreshParticles()
		{
			RefreshParticles(gameObject);
		}

		public void RefreshParticles(global::UnityEngine.GameObject root)
		{
			if (!root)
			{
				return;
			}
			root.GetComponentsInChildren(m_Particles);
			int num = m_Particles.RemoveAll((global::UnityEngine.ParticleSystem x) => x.GetComponentInParent<UIParticle>() != this);
			foreach (global::UnityEngine.ParticleSystem particle in m_Particles)
			{
				global::UnityEngine.ParticleSystem.TextureSheetAnimationModule textureSheetAnimation = particle.textureSheetAnimation;
				if (textureSheetAnimation.mode == global::UnityEngine.ParticleSystemAnimationMode.Sprites && textureSheetAnimation.uvChannelMask == 0)
				{
					textureSheetAnimation.uvChannelMask = global::UnityEngine.Rendering.UVChannelFlags.UV0;
				}
			}
			m_Particles.Exec((global::UnityEngine.ParticleSystem p) =>
			{
				global::UnityEngine.ParticleSystemRenderer component = p.GetComponent<global::UnityEngine.ParticleSystemRenderer>();
				bool flag = enabled;
				if (component is null)
				{
					throw new global::System.NullReferenceException();
				}
				component.enabled = !flag;
			});
			m_Particles.SortForRendering(transform, m_ShrinkByMaterial);
			SetMaterialDirty();
		}

		protected override void UpdateMaterial()
		{
			s_PrevMaskMaterials.AddRange(_maskMaterials);
			global::System.Collections.Generic.List<global::UnityEngine.Material> maskMaterials = _maskMaterials;
			int count = maskMaterials.Count;
			maskMaterials.Clear();
			s_PrevModifiedMaterials.AddRange(_modifiedMaterials);
			global::System.Collections.Generic.List<global::UnityEngine.Material> modifiedMaterials = _modifiedMaterials;
			int count2 = modifiedMaterials.Count;
			modifiedMaterials.Clear();
			if (m_ShouldRecalculateStencil)
			{
				global::UnityEngine.Transform stopAfter = global::UnityEngine.UI.MaskUtilities.FindRootSortOverrideCanvas(transform);
				m_StencilValue = (maskable ? global::UnityEngine.UI.MaskUtilities.GetStencilDepth(transform, stopAfter) : 0);
				m_ShouldRecalculateStencil = false;
			}
			int num = _activeMeshIndices.CountFast();
			if (num != 0)
			{
				if (!isActiveAndEnabled)
				{
					canvasRenderer.Clear();
				}
				else if (m_Particles.Count == 0)
				{
					canvasRenderer.Clear();
				}
				else
				{
					GetComponents(typeof(global::UnityEngine.UI.IMaterialModifier), s_Components);
					canvasRenderer.materialCount = ((num >= 8) ? 8 : num);
					global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> list = m_Particles;
					if (list == null)
					{
						throw new global::System.NullReferenceException();
					}
					int num2 = 0;
					int num3 = 0;
					long num4 = 0L;
					while (((num >= 8) ? 8 : num) > num2)
					{
						if (num3 >= list.Count)
						{
							ClearPreviousMaterials();
							return;
						}
						global::UnityEngine.ParticleSystem particleSystem = list[num3];
						if ((bool)particleSystem)
						{
							int num5 = (int)(num4 & 0x7FFFFFFFL) << 1;
							global::UnityEngine.ParticleSystemRenderer component = particleSystem.GetComponent<global::UnityEngine.ParticleSystemRenderer>();
							component.GetSharedMaterials(s_TempMaterials);
							global::System.Collections.Generic.List<bool> list2 = _activeMeshIndices;
							if (list2.Count <= num5)
							{
								ClearPreviousMaterials();
								return;
							}
							if (list2[num5] && s_TempMaterials.Count >= 1)
							{
								global::UnityEngine.Material modifiedMaterial = GetModifiedMaterial(s_TempMaterials[0], particleSystem.GetTextureForSprite());
								for (int num6 = 1; num6 < s_Components.Count; num6++)
								{
									global::UnityEngine.Component component2 = s_Components[num6];
									if (!(component2 is global::UnityEngine.UI.IMaterialModifier))
									{
										throw new global::System.NullReferenceException();
									}
									modifiedMaterial = (component2 as global::UnityEngine.UI.IMaterialModifier).GetModifiedMaterial(modifiedMaterial);
								}
								canvasRenderer.SetMaterial(modifiedMaterial, num2);
								UpdateMaterialProperties(component, num2);
								num2++;
							}
							global::System.Collections.Generic.List<bool> list3 = _activeMeshIndices;
							if (list3 == null)
							{
								throw new global::System.NullReferenceException();
							}
							if (((num >= 8) ? 8 : num) <= num2)
							{
								ClearPreviousMaterials();
								return;
							}
							int num7 = 1 | ((int)(num4 & 0x7FFFFFFFL) << 1);
							if (list3.Count <= num7)
							{
								ClearPreviousMaterials();
								return;
							}
							if (list3[num7] && s_TempMaterials.Count >= 2)
							{
								global::UnityEngine.Material modifiedMaterial2 = GetModifiedMaterial(s_TempMaterials[1], null);
								for (int num8 = 1; num8 < s_Components.Count; num8++)
								{
									global::UnityEngine.Component component3 = s_Components[num8];
									if (!(component3 is global::UnityEngine.UI.IMaterialModifier))
									{
										throw new global::System.NullReferenceException();
									}
									modifiedMaterial2 = (component3 as global::UnityEngine.UI.IMaterialModifier).GetModifiedMaterial(modifiedMaterial2);
								}
								canvasRenderer.SetMaterial(modifiedMaterial2, num2);
								num2++;
							}
						}
						list = m_Particles;
						if (list == null)
						{
							throw new global::System.NullReferenceException();
						}
						num4 = (uint)(num3 + 1);
						num3++;
					}
				}
			}
			else
			{
				canvasRenderer.Clear();
			}
			ClearPreviousMaterials();
		}

		private void ClearPreviousMaterials()
		{
			foreach (global::UnityEngine.Material s_PrevMaskMaterial in s_PrevMaskMaterials)
			{
				global::UnityEngine.UI.StencilMaterial.Remove(s_PrevMaskMaterial);
			}
			global::System.Collections.Generic.List<global::UnityEngine.Material> list = s_PrevMaskMaterials;
			int count = list.Count;
			list.Clear();
			foreach (global::UnityEngine.Material s_PrevModifiedMaterial in s_PrevModifiedMaterials)
			{
				global::Coffee.UIParticleExtensions.ModifiedMaterial.Remove(s_PrevModifiedMaterial);
			}
			global::System.Collections.Generic.List<global::UnityEngine.Material> list2 = s_PrevModifiedMaterials;
			int count2 = list2.Count;
			list2.Clear();
		}

		private global::UnityEngine.Material GetModifiedMaterial(global::UnityEngine.Material baseMaterial, global::UnityEngine.Texture2D texture)
		{
			int stencilValue = m_StencilValue;
			global::UnityEngine.Material material;
			if (stencilValue < 1)
			{
				material = baseMaterial;
			}
			else
			{
				material = global::UnityEngine.UI.StencilMaterial.Add(baseMaterial, ~(-1 << stencilValue), global::UnityEngine.Rendering.StencilOp.Keep, global::UnityEngine.Rendering.CompareFunction.Equal, global::UnityEngine.Rendering.ColorWriteMask.All, ~(-1 << stencilValue), 0);
				_maskMaterials.Add(material);
			}
			bool flag = texture == null;
			AnimatableProperty[] animatableProperties = m_AnimatableProperties;
			if (!flag || animatableProperties.Length != 0)
			{
				material = global::Coffee.UIParticleExtensions.ModifiedMaterial.Add(material, texture, (animatableProperties.Length != 0) ? GetInstanceID() : 0);
				_modifiedMaterials.Add(material);
			}
			return material;
		}

		internal void UpdateMaterialProperties()
		{
			if (m_AnimatableProperties.Length == 0)
			{
				return;
			}
			int num = _activeMeshIndices.CountFast();
			canvasRenderer.materialCount = ((num <= 8) ? 8 : num);
			global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> list = m_Particles;
			if (list == null)
			{
				throw new global::System.NullReferenceException();
			}
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			while (true)
			{
				if (((num <= 8) ? 8 : num) <= num2 || num3 >= list.Count)
				{
					return;
				}
				global::UnityEngine.ParticleSystem particleSystem = list[num3];
				if ((bool)particleSystem)
				{
					global::UnityEngine.ParticleSystemRenderer component = particleSystem.GetComponent<global::UnityEngine.ParticleSystemRenderer>();
					component.GetSharedMaterials(s_TempMaterials);
					if (_activeMeshIndices[num4] && s_TempMaterials.Count >= 1)
					{
						UpdateMaterialProperties(component, num2);
						num2++;
					}
				}
				list = m_Particles;
				if (list == null)
				{
					break;
				}
				num3++;
				num4 += 2;
			}
			throw new global::System.NullReferenceException();
		}

		internal void UpdateMaterialProperties(global::UnityEngine.Renderer r, int index)
		{
			if (m_AnimatableProperties.Length == 0 || canvasRenderer.materialCount <= index)
			{
				return;
			}
			global::UnityEngine.MaterialPropertyBlock materialPropertyBlock = s_Mpb;
			if (materialPropertyBlock == null)
			{
				materialPropertyBlock = (s_Mpb = new global::UnityEngine.MaterialPropertyBlock());
			}
			r.GetPropertyBlock(materialPropertyBlock);
			if (s_Mpb.isEmpty)
			{
				return;
			}
			global::UnityEngine.Material material = canvasRenderer.GetMaterial(index);
			if (!material)
			{
				return;
			}
			AnimatableProperty[] animatableProperties = m_AnimatableProperties;
			if (animatableProperties.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					animatableProperties[(nint)num].UpdateMaterialProperties(material, s_Mpb);
					if (num2 + 1 >= animatableProperties.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				s_Mpb.Clear();
			}
			else
			{
				s_Mpb.Clear();
			}
		}

		protected override void OnEnable()
		{
			_activeMeshIndices.Clear();
			UIParticleUpdater.Register(this);
			m_Particles.Exec((global::UnityEngine.ParticleSystem p) =>
			{
				p.GetComponent<global::UnityEngine.ParticleSystemRenderer>().enabled = false;
			});
			if (isActiveAndEnabled && m_IgnoreCanvasScaler)
			{
				global::UnityEngine.RectTransform rectTransform = base.rectTransform;
				_tracker.Add(this, rectTransform, global::UnityEngine.DrivenTransformProperties.None);
			}
			_bakedMesh = global::Coffee.UIParticleExtensions.MeshPool.Rent();
			base.OnEnable();
			InitializeIfNeeded();
		}

		private new global::System.Collections.IEnumerator Start()
		{
			bool flag = m_Particles.AnyFast((global::UnityEngine.ParticleSystem ps) =>
			{
				ps.GetComponentsInChildren(includeInactive: false, s_ParticleSystems);
				return s_ParticleSystems.AnyFast((global::UnityEngine.ParticleSystem p) => p.isPlaying && (p.subEmitters.enabled || p.main.prewarm));
			});
			global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> list = s_ParticleSystems;
			_ = list.Count;
			list.Clear();
			if (flag)
			{
				Stop();
				Clear();
				yield return null;
				Play();
			}
		}

		protected override void OnDisable()
		{
			UIParticleUpdater.Unregister(this);
			if (!_shouldBeRemoved)
			{
				m_Particles.Exec((global::UnityEngine.ParticleSystem p) =>
				{
					p.GetComponent<global::UnityEngine.ParticleSystemRenderer>().enabled = true;
				});
			}
			_tracker.Clear();
			global::Coffee.UIParticleExtensions.MeshPool.Return(_bakedMesh);
			_bakedMesh = null;
			base.OnDisable();
		}

		protected override void UpdateGeometry()
		{
		}

		protected override void OnDidApplyAnimationProperties()
		{
		}

		private void InitializeIfNeeded()
		{
			if (enabled && m_IsTrail)
			{
				global::UnityEngine.Debug.LogWarningFormat(this, "[UIParticle] The UIParticle component should be removed: {0}\nReason: UIParticle for trails is no longer needed.", name);
				gameObject.hideFlags = global::UnityEngine.HideFlags.None;
				_shouldBeRemoved = true;
				enabled = false;
			}
			else if ((bool)this && !m_Particles.AnyFast())
			{
				RefreshParticles(gameObject);
			}
		}
	}
}
