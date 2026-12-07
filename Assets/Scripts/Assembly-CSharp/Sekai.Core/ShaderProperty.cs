using System;
using CP.Updatable;
using Sekai.Rendering;
using Sekai.Timeline.Common.ShaderProperty;
using UnityEngine;
using UnityEngine.Events;

namespace Sekai.Core
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.Renderer))]
	[global::UnityEngine.ExecuteInEditMode]
	public class ShaderProperty : global::UnityEngine.MonoBehaviour, global::CP.Updatable.IUpdatable, global::Sekai.Timeline.Common.ShaderProperty.IShaderProperty
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color color = new global::UnityEngine.Color
		{
			r = 1f,
			g = 1f,
			b = 1f,
			a = 1f
		};

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float intensity = 1f;

		private global::UnityEngine.Events.UnityAction lensFlareAction = () =>
		{
		};

		private bool isLensFlareActionRegistered;

		[global::UnityEngine.SerializeField]
		private bool autoDisableRenderer;

		private global::UnityEngine.Renderer renderer;

		private global::UnityEngine.Color prevColor;

		private float prevIntensity;

		private global::UnityEngine.Vector3 prevYAxis;

		private readonly global::UnityEngine.Color DefaultColor = new global::UnityEngine.Color
		{
			a = 1f
		};

		private readonly float DefaultIntensity;

		private readonly global::UnityEngine.Vector3 DefaultYAxis = global::UnityEngine.Vector3.up;

		public global::CP.Updatable.UpdateType UpdateType => global::CP.Updatable.UpdateType.Update;

		public global::UnityEngine.Color Color
		{
			get
			{
				return color;
			}
			set
			{
				color = value;
			}
		}

		public float Intensity
		{
			get
			{
				return intensity;
			}
			set
			{
				intensity = value;
			}
		}

		private void Awake()
		{
			renderer = GetComponent<global::UnityEngine.Renderer>();
			global::UnityEngine.Color defaultColor = DefaultColor;
			float defaultIntensity = DefaultIntensity;
			global::UnityEngine.Vector3 defaultYAxis = DefaultYAxis;
			prevColor = defaultColor;
			prevIntensity = defaultIntensity;
			prevYAxis = defaultYAxis;
			OnUpdate();
			if (!gameObject.TryGetComponent<global::Sekai.Rendering.LensFlareSettings>(out var lensFlareSettings) || isLensFlareActionRegistered)
			{
				return;
			}
			global::System.Delegate obj = global::System.Delegate.Combine(lensFlareAction, (global::UnityEngine.Events.UnityAction)(() =>
			{
				ShaderProperty shaderProperty = this;
				lensFlareSettings.SetControlGroupParams(shaderProperty.color, shaderProperty.intensity);
			}));
			if (obj is not null)
			{
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
				lensFlareAction = obj as global::UnityEngine.Events.UnityAction;
				if (!(obj is global::UnityEngine.Events.UnityAction))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				lensFlareAction = null;
			}
			isLensFlareActionRegistered = true;
		}

		private void OnEnable()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				global::CP.Updatable.UpdatableManager.Register(this);
			}
			if (IsUpdate())
			{
				OnUpdate();
			}
		}

		private void RegisterUpdatableManager()
		{
			global::CP.Updatable.UpdatableManager.Register(this);
		}

		private void OnDisable()
		{
			if (global::UnityEngine.Application.isPlaying)
			{
				global::CP.Updatable.UpdatableManager.Unregister(this);
			}
		}

		private void UnregisterUpdatableManager()
		{
			global::CP.Updatable.UpdatableManager.Unregister(this);
		}

		public bool IsUpdate()
		{
			global::UnityEngine.Vector3 up = transform.up;
			float r = prevColor.r;
			float g = prevColor.g;
			float b = prevColor.b;
			float a = prevColor.a;
			if (this.color.r.Equals(r) && this.color.g.Equals(g) && this.color.b.Equals(b) && this.color.a.Equals(a))
			{
				float obj = prevIntensity;
				if (intensity.Equals(obj))
				{
					float x = prevYAxis.x;
					if (up.x == x)
					{
						float y = prevYAxis.y;
						if (up.y == y)
						{
							float z = prevYAxis.z;
							if (up.z == z)
							{
								return false;
							}
						}
					}
				}
			}
			global::UnityEngine.Color color = this.color;
			float num = intensity;
			prevYAxis.y = up.y;
			prevYAxis.z = up.z;
			prevColor = color;
			prevIntensity = num;
			prevYAxis.x = up.x;
			return true;
		}

		public void OnUpdate()
		{
			global::UnityEngine.Renderer renderer = this.renderer;
			float r = color.r;
			float g = color.g;
			float b = color.b;
			float a = color.a;
			float num = intensity;
			global::UnityEngine.Material[] materials = renderer.materials;
			if (materials.Length >= 1)
			{
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::UnityEngine.Material material = materials[(nint)num2];
					material.SetColor(global::Sekai.ShaderPropertyID.COLOR_ID, new global::UnityEngine.Color
					{
						r = r * num,
						g = g * num,
						b = b * num,
						a = a * num
					});
					int y_AXIS_ID = global::Sekai.ShaderPropertyID.Y_AXIS_ID;
					global::UnityEngine.Vector3 up = transform.up;
					material.SetVector(y_AXIS_ID, new global::UnityEngine.Vector4
					{
						x = up.x,
						y = up.y,
						z = up.z
					});
					if (num3 + 1 >= materials.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			this.renderer.enabled = (a * num > 0.01f) | !autoDisableRenderer;
			lensFlareAction?.Invoke();
		}
	}
}
