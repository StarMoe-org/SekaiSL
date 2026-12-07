using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Sekai.Core
{
	[global::UnityEngine.ExecuteAlways]
	public class ShaderPropertyGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Core.ShaderProperty> properties;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color color;

		[global::UnityEngine.SerializeField]
		private bool overrideColor;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float intensity;

		[global::UnityEngine.SerializeField]
		private bool overrideIntensity;

		private void LateUpdate()
		{
			global::System.Collections.Generic.List<global::Sekai.Core.ShaderProperty>.Enumerator enumerator;
			if (!overrideColor)
			{
				if (!overrideIntensity)
				{
					return;
				}
				enumerator = properties.GetEnumerator();
			}
			else
			{
				enumerator = properties.GetEnumerator();
			}
			try
			{
				while (enumerator.MoveNext())
				{
					ShaderProperty current = enumerator.Current;
					if (overrideColor)
					{
						current.Color = color;
					}
					if (overrideIntensity)
					{
						current.Intensity = intensity;
					}
				}
			}
			finally
			{
				enumerator.Dispose();
			}
		}

		[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
		public void AddProperty(ShaderProperty property)
		{
			global::System.Collections.Generic.List<global::Sekai.Core.ShaderProperty> list = properties;
			if (list == null)
			{
				properties = new global::System.Collections.Generic.List<global::Sekai.Core.ShaderProperty>();
				list = properties;
			}
			list.Add(property);
		}
	}
}
