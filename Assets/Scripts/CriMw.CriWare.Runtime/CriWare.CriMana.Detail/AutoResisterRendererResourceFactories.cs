#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;
using System.Reflection;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace CriWare.CriMana.Detail
{
	public static class AutoResisterRendererResourceFactories
	{
		[global::UnityEngine.Scripting.PreserveAttribute]
		[RendererResourceFactoryPriority(7000)]
		public class RendererResourceFactoryAndroidH264Rgb : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
			{
				bool flag = movieInfo.codecType == global::CriWare.CriMana.CodecType.H264 && !global::CriWare.CriManaPlugin.criManaUnity_IsBufferOutputForH264Enabled_ANDROID();
				global::UnityEngine.Rendering.GraphicsDeviceType graphicsDeviceType = global::UnityEngine.SystemInfo.graphicsDeviceType;
				if (flag && graphicsDeviceType != global::UnityEngine.Rendering.GraphicsDeviceType.Vulkan)
				{
					return new RendererResourceAndroidH264Rgb(playerId, movieInfo, additive, userShader);
				}
				return null;
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[global::UnityEngine.Scripting.PreserveAttribute]
		[RendererResourceFactoryPriority(5050)]
		public class RendererResourceFactoryAndroidSofdecPrimeYuv : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
			{
				if ((movieInfo.codecType | (global::CriWare.CriMana.CodecType)8) != global::CriWare.CriMana.CodecType.VP9)
				{
					bool flag = global::CriWare.CriManaPlugin.criManaUnity_IsBufferOutputForH264Enabled_ANDROID();
				}
				return null;
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[RendererResourceFactoryPriority(5060)]
		[global::UnityEngine.Scripting.PreserveAttribute]
		public class RendererResourceFactoryAndroidSofdecPrimeYuvLegacyGles2 : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
			{
				if ((movieInfo.codecType | (global::CriWare.CriMana.CodecType)8) != global::CriWare.CriMana.CodecType.VP9)
				{
					if (!global::CriWare.CriManaPlugin.criManaUnity_IsBufferOutputForH264Enabled_ANDROID())
					{
						return null;
					}
					if (movieInfo.codecType == global::CriWare.CriMana.CodecType.H264)
					{
						return new RendererResourceAndroidSofdecPrimeYuvLegacyGles2(playerId, movieInfo, additive, userShader);
					}
					return null;
				}
				return new RendererResourceAndroidSofdecPrimeYuvLegacyGles2(playerId, movieInfo, additive, userShader);
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		[RendererResourceFactoryPriority(10000)]
		[global::UnityEngine.Scripting.PreserveAttribute]
		public class RendererResourceFactorySofdecPrimeYuvRawData : RendererResourceFactory
		{
			public override RendererResource CreateRendererResource(int playerId, global::CriWare.CriMana.MovieInfo movieInfo, bool additive, global::UnityEngine.Shader userShader)
			{
				if ((movieInfo.codecType | (global::CriWare.CriMana.CodecType)8) == global::CriWare.CriMana.CodecType.VP9)
				{
					return new RendererResourceSofdecPrimeYuvRawData(playerId, movieInfo, additive, userShader);
				}
				return null;
			}

			protected override void OnDisposeManaged()
			{
			}

			protected override void OnDisposeUnmanaged()
			{
			}
		}

		public static void InvokeAutoRegister()
		{
			global::System.Type[] nestedTypes = typeof(AutoResisterRendererResourceFactories).GetNestedTypes(global::System.Reflection.BindingFlags.Public);
			if (nestedTypes.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::System.Type type = nestedTypes[(nint)num];
				string name;
				string text;
				string text2;
				if (type.IsSubclassOf(typeof(RendererResourceFactory)))
				{
					global::System.Attribute customAttribute = global::System.Attribute.GetCustomAttribute(type, typeof(RendererResourceFactoryPriorityAttribute));
					if (customAttribute != null)
					{
						if (!(customAttribute is RendererResourceFactoryPriorityAttribute))
						{
							throw new global::System.InvalidCastException();
						}
						RendererResourceFactoryPriorityAttribute rendererResourceFactoryPriorityAttribute = customAttribute as RendererResourceFactoryPriorityAttribute;
						object obj = global::System.Activator.CreateInstance(type);
						int priority = rendererResourceFactoryPriorityAttribute.priority;
						if (obj != null)
						{
							bool flag = obj is RendererResourceFactory;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
							RendererResourceFactory rendererResourceFactory = obj as RendererResourceFactory;
							if (!flag)
							{
								throw new global::System.InvalidCastException();
							}
						}
						RendererResourceFactory.RegisterFactory(obj as RendererResourceFactory, priority);
						goto IL_0233;
					}
					name = type.Name;
					text = ")";
					text2 = "[CRIWARE] internal logic error. need priority attribute. (";
				}
				else
				{
					name = type.Name;
					text = " is required to be a subclass of RendererResourceFactory.";
					text2 = "[CRIWARE] internal logic error. ";
				}
				global::UnityEngine.Debug.LogError(text2 + name + text);
				IL_0233:
				if (num2 + 1 >= nestedTypes.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
			}
		}
	}
}

#endif
