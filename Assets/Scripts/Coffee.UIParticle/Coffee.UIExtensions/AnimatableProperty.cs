using System;
using UnityEngine;

namespace Coffee.UIExtensions
{
	[global::System.SerializableAttribute]
	public class AnimatableProperty : global::UnityEngine.ISerializationCallbackReceiver
	{
		public enum ShaderPropertyType
		{
			Color,
			Vector,
			Float,
			Range,
			Texture
		}

		[global::UnityEngine.SerializeField]
		private string m_Name = "";

		[global::UnityEngine.SerializeField]
		private ShaderPropertyType m_Type = ShaderPropertyType.Vector;

		public int id { get; private set; }

		public ShaderPropertyType type => m_Type;

		public void UpdateMaterialProperties(global::UnityEngine.Material material, global::UnityEngine.MaterialPropertyBlock mpb)
		{
			if (!material.HasProperty(id))
			{
				return;
			}
			ShaderPropertyType shaderPropertyType = m_Type;
			if ((uint)shaderPropertyType > 4u)
			{
				return;
			}
			switch (shaderPropertyType)
			{
			case ShaderPropertyType.Texture:
			{
				global::UnityEngine.Texture texture = mpb.GetTexture(id);
				if (texture != null)
				{
					material.SetTexture(id, texture);
				}
				break;
			}
			case ShaderPropertyType.Float:
			case ShaderPropertyType.Range:
			{
				float num = mpb.GetFloat(id);
				if (num != 0f)
				{
					material.SetFloat(id, num);
				}
				break;
			}
			case ShaderPropertyType.Vector:
			{
				global::UnityEngine.Vector4 vector = mpb.GetVector(id);
				if (!(vector.w * vector.w + (vector.z * vector.z + (vector.x * vector.x + vector.y * vector.y)) < 9.9999994E-11f))
				{
					material.SetVector(id, vector);
				}
				break;
			}
			default:
			{
				global::UnityEngine.Color color = mpb.GetColor(id);
				if (!(color.a * color.a + (color.b * color.b + (color.r * color.r + color.g * color.g)) < 9.9999994E-11f))
				{
					material.SetColor(id, color);
				}
				break;
			}
			}
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
			id = global::UnityEngine.Shader.PropertyToID(m_Name);
		}
	}
}
