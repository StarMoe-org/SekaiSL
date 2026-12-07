using System;
using System.Collections.Generic;
using Sekai;
using UnityEngine;

[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.SphereCollider))]
[global::UnityEngine.ExecuteInEditMode]
public class LiveLightFlare : global::UnityEngine.MonoBehaviour
{
	private global::UnityEngine.Renderer renderer;

	private global::UnityEngine.MaterialPropertyBlock materialProperty;

	private global::System.Collections.Generic.Dictionary<global::UnityEngine.Camera, float> cameraScale = new global::System.Collections.Generic.Dictionary<global::UnityEngine.Camera, float>();

	[global::UnityEngine.SerializeField]
	[global::UnityEngine.RangeAttribute(0f, 1f)]
	private float scale;

	[global::UnityEngine.SerializeField]
	[global::UnityEngine.RangeAttribute(0.01f, 1f)]
	private float speed;

	[global::UnityEngine.SerializeField]
	private global::UnityEngine.Color color;

	private void OnWillRenderObject()
	{
		if (renderer == null)
		{
			renderer = GetComponent<global::UnityEngine.Renderer>();
		}
		if (materialProperty == null)
		{
			materialProperty = new global::UnityEngine.MaterialPropertyBlock();
		}
		if (!cameraScale.ContainsKey(global::UnityEngine.Camera.current))
		{
			cameraScale.Add(global::UnityEngine.Camera.current, scale);
		}
		if (!(renderer != null))
		{
			return;
		}
		global::UnityEngine.Vector3 position = global::UnityEngine.Camera.current.transform.position;
		global::UnityEngine.Vector3 position2 = transform.position;
		global::UnityEngine.Vector3 position3 = global::UnityEngine.Camera.current.transform.position;
		global::System.Collections.Generic.Dictionary<global::UnityEngine.Camera, float> dictionary;
		global::UnityEngine.Camera current;
		float value;
		if (global::UnityEngine.Physics.Raycast(position, new global::UnityEngine.Vector3
		{
			x = position2.x - position3.x,
			y = position2.y - position3.y,
			z = position2.z - position3.z
		}, out var hitInfo))
		{
			bool flag = transform == ((global::UnityEngine.RaycastHit)hitInfo).transform;
			dictionary = cameraScale;
			current = global::UnityEngine.Camera.current;
			float num = cameraScale[global::UnityEngine.Camera.current];
			if (flag)
			{
				float num2 = scale;
				float num3 = cameraScale[global::UnityEngine.Camera.current];
				float num4 = scale;
				float num5 = speed;
				value = ((!(num + (num2 - num3) * num5 < num4)) ? num4 : (num + (num2 - num3) * num5));
			}
			else
			{
				float num6 = num + (0f - cameraScale[global::UnityEngine.Camera.current]) * speed;
				float num7 = 0f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				value = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num9)) : ((!(num8 > num7)) ? num7 : num8))))));
			}
		}
		else
		{
			dictionary = cameraScale;
			current = global::UnityEngine.Camera.current;
			float num11 = cameraScale[global::UnityEngine.Camera.current] + (0f - cameraScale[global::UnityEngine.Camera.current]) * speed;
			float num12 = 0f;
			float num13 = num11;
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			value = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num15)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num14)) : ((!(num13 > num12)) ? num12 : num13))))));
		}
		dictionary[current] = value;
		renderer.GetPropertyBlock(materialProperty);
		materialProperty.SetColor(global::Sekai.ShaderPropertyID.COLOR_ID, color);
		materialProperty.SetFloat(global::Sekai.ShaderPropertyID.SCALE_ID, cameraScale[global::UnityEngine.Camera.current]);
		renderer.SetPropertyBlock(materialProperty);
	}

	public LiveLightFlare()
	{
		color.b = 1f;
		color.a = 1f;
		scale = 1f;
		speed = 0.1f;
		color.r = 1f;
		color.g = 1f;
	}
}
