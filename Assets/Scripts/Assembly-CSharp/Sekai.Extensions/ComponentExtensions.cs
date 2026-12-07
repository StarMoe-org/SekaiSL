using System;
using System.Reflection;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

namespace Sekai.Extensions
{
	public static class ComponentExtensions
	{
		public static T CopyTo<T>(this T self, global::UnityEngine.GameObject target) where T : global::UnityEngine.Component
		{
			global::System.Type type = self.GetType();
			T componentOrAdd = target.GetComponentOrAdd<T>(type);
			global::System.Reflection.FieldInfo[] fields = type.GetFields();
			if (fields.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					global::System.Reflection.FieldInfo fieldInfo = fields[(nint)num];
					if (!fieldInfo.IsStatic)
					{
						fieldInfo.SetValue(componentOrAdd, fieldInfo.GetValue(self));
					}
					if (num2 + 1 >= fields.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			global::UnityEngine.UI.Image image;
			if (type == typeof(global::Sekai.UI.CustomImage) || type == typeof(global::UnityEngine.UI.Image))
			{
				if (type == typeof(global::Sekai.UI.CustomImage))
				{
					if (!(self is global::Sekai.UI.CustomImage))
					{
						image = null;
						goto IL_0274;
					}
					image = self as global::Sekai.UI.CustomImage;
				}
				else
				{
					if (!(self is global::UnityEngine.UI.Image))
					{
						image = null;
						goto IL_0274;
					}
					image = self as global::UnityEngine.UI.Image;
				}
				goto IL_0274;
			}
			bool flag = true;
			IL_0370:
			global::System.Reflection.PropertyInfo[] properties = type.GetProperties();
			if (properties.Length >= 1)
			{
				long num3 = 0L;
				int num4 = 0;
				while (true)
				{
					global::System.Reflection.PropertyInfo propertyInfo = properties[(nint)num3];
					if (propertyInfo.CanWrite && propertyInfo.CanRead && !(propertyInfo.Name == "name") && (flag || !(propertyInfo.Name == "alphaHitTestMinimumThreshold")) && !(propertyInfo.Name == "eventAlphaThreshold"))
					{
						try
						{
							propertyInfo.SetValue(componentOrAdd, propertyInfo.GetValue(self, null), null);
						}
						catch (global::System.Exception ex)
						{
							if (!(ex is object))
							{
								throw ex;
							}
						}
					}
					if (num4 + 1 >= properties.Length)
					{
						break;
					}
					num3 = (uint)(num4 + 1);
					num4++;
				}
			}
			return componentOrAdd;
			IL_0274:
			flag = !(image != null) || (global::UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsCrunchFormat(image.sprite.texture.format) && (image.sprite.texture.isReadable ? true : false));
			goto IL_0370;
		}

		public static T CopyFrom<T>(this T self, T other) where T : global::UnityEngine.Component
		{
			if (!(other == null))
			{
				if (self == null)
				{
					global::UnityEngine.Debug.LogError("self or other is null.");
					return null;
				}
				return other.CopyTo(self.gameObject);
			}
			global::UnityEngine.Debug.LogError("self or other is null.");
			return null;
		}

		public static T AddComponent<T>(this global::UnityEngine.GameObject self, T other) where T : global::UnityEngine.Component
		{
			T val = self.AddComponent<T>();
			if (val == null)
			{
				global::UnityEngine.Debug.LogError("failed add component.");
				return null;
			}
			return val.CopyFrom(other);
		}
	}
}
