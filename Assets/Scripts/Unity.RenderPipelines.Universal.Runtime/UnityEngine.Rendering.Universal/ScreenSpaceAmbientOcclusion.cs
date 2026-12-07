using System;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	[global::UnityEngine.TooltipAttribute("The Ambient Occlusion effect darkens creases, holes, intersections and surfaces that are close to each other.")]
	[DisallowMultipleRendererFeature("Screen Space Ambient Occlusion")]
	internal class ScreenSpaceAmbientOcclusion : ScriptableRendererFeature
	{
		internal class ScreenSpaceAmbientOcclusionPass : ScriptableRenderPass
		{
			private enum BlurTypes
			{
				Bilateral,
				Gaussian,
				Kawase
			}

			private enum ShaderPasses
			{
				AmbientOcclusion,
				BilateralBlurHorizontal,
				BilateralBlurVertical,
				BilateralBlurFinal,
				BilateralAfterOpaque,
				GaussianBlurHorizontal,
				GaussianBlurVertical,
				GaussianAfterOpaque,
				KawaseBlur,
				KawaseAfterOpaque
			}

			internal string profilerTag;

			private bool m_SupportsR8RenderTextureFormat = global::UnityEngine.SystemInfo.SupportsRenderTextureFormat(global::UnityEngine.RenderTextureFormat.R8);

			private int m_BlueNoiseTextureIndex;

			private float m_BlurRandomOffsetX;

			private float m_BlurRandomOffsetY;

			private global::UnityEngine.Material m_Material;

			private global::UnityEngine.Texture2D[] m_BlueNoiseTextures;

			private global::UnityEngine.Vector4[] m_CameraTopLeftCorner = new global::UnityEngine.Vector4[2];

			private global::UnityEngine.Vector4[] m_CameraXExtent = new global::UnityEngine.Vector4[2];

			private global::UnityEngine.Vector4[] m_CameraYExtent = new global::UnityEngine.Vector4[2];

			private global::UnityEngine.Vector4[] m_CameraZExtent = new global::UnityEngine.Vector4[2];

			private global::UnityEngine.Rendering.RTHandle[] m_SSAOTextures = new global::UnityEngine.Rendering.RTHandle[4];

			private BlurTypes m_BlurType;

			private global::UnityEngine.Matrix4x4[] m_CameraViewProjections = new global::UnityEngine.Matrix4x4[2];

			private global::UnityEngine.Rendering.ProfilingSampler m_ProfilingSampler = global::UnityEngine.Rendering.ProfilingSampler.Get(URPProfileId.SSAO);

			private ScriptableRenderer m_Renderer;

			private global::UnityEngine.RenderTextureDescriptor m_AOPassDescriptor;

			private ScreenSpaceAmbientOcclusionSettings m_CurrentSettings;

			private const int k_FinalTexID = 3;

			private const string k_SSAOTextureName = "_ScreenSpaceOcclusionTexture";

			private const string k_AmbientOcclusionParamName = "_AmbientOcclusionParam";

			internal static readonly int s_AmbientOcclusionParamID = global::UnityEngine.Shader.PropertyToID("_AmbientOcclusionParam");

			private static readonly int s_SSAOParamsID = global::UnityEngine.Shader.PropertyToID("_SSAOParams");

			private static readonly int s_SSAOBlueNoiseParamsID = global::UnityEngine.Shader.PropertyToID("_SSAOBlueNoiseParams");

			private static readonly int s_LastKawasePass = global::UnityEngine.Shader.PropertyToID("_LastKawasePass");

			private static readonly int s_BlueNoiseTextureID = global::UnityEngine.Shader.PropertyToID("_BlueNoiseTexture");

			private static readonly int s_CameraViewXExtentID = global::UnityEngine.Shader.PropertyToID("_CameraViewXExtent");

			private static readonly int s_CameraViewYExtentID = global::UnityEngine.Shader.PropertyToID("_CameraViewYExtent");

			private static readonly int s_CameraViewZExtentID = global::UnityEngine.Shader.PropertyToID("_CameraViewZExtent");

			private static readonly int s_ProjectionParams2ID = global::UnityEngine.Shader.PropertyToID("_ProjectionParams2");

			private static readonly int s_KawaseBlurIterationID = global::UnityEngine.Shader.PropertyToID("_KawaseBlurIteration");

			private static readonly int s_CameraViewProjectionsID = global::UnityEngine.Shader.PropertyToID("_CameraViewProjections");

			private static readonly int s_CameraViewTopLeftCornerID = global::UnityEngine.Shader.PropertyToID("_CameraViewTopLeftCorner");

			private static readonly int[] m_BilateralTexturesIndices = new int[4] { 0, 1, 2, 3 };

			private static readonly ShaderPasses[] m_BilateralPasses = new ShaderPasses[3]
			{
				ShaderPasses.BilateralBlurHorizontal,
				ShaderPasses.BilateralBlurVertical,
				ShaderPasses.BilateralBlurFinal
			};

			private static readonly ShaderPasses[] m_BilateralAfterOpaquePasses = new ShaderPasses[3]
			{
				ShaderPasses.BilateralBlurHorizontal,
				ShaderPasses.BilateralBlurVertical,
				ShaderPasses.BilateralAfterOpaque
			};

			private static readonly int[] m_GaussianTexturesIndices = new int[4] { 0, 1, 3, 3 };

			private static readonly ShaderPasses[] m_GaussianPasses;

			private static readonly ShaderPasses[] m_GaussianAfterOpaquePasses;

			private static readonly int[] m_KawaseTexturesIndices;

			private static readonly ShaderPasses[] m_KawasePasses;

			private static readonly ShaderPasses[] m_KawaseAfterOpaquePasses;

			private bool isRendererDeferred
			{
				get
				{
					ScriptableRenderer renderer = m_Renderer;
					if (renderer != null && renderer is UniversalRenderer)
					{
						return (renderer as UniversalRenderer).renderingModeRequested == RenderingMode.Deferred;
					}
					return false;
				}
			}

			internal ScreenSpaceAmbientOcclusionPass()
			{
				m_CurrentSettings = new ScreenSpaceAmbientOcclusionSettings();
			}

			internal bool Setup(ref ScreenSpaceAmbientOcclusionSettings featureSettings, ref ScriptableRenderer renderer, ref global::UnityEngine.Material material, ref global::UnityEngine.Texture2D[] blueNoiseTextures)
			{
				m_BlueNoiseTextures = blueNoiseTextures;
				m_Material = material;
				m_Renderer = renderer;
				m_CurrentSettings = featureSettings;
				bool flag = isRendererDeferred;
				ScreenSpaceAmbientOcclusionSettings currentSettings = m_CurrentSettings;
				bool afterOpaque = currentSettings.AfterOpaque;
				ScriptableRenderPassInput passInput;
				if (flag)
				{
					renderPassEvent = (afterOpaque ? RenderPassEvent.AfterRenderingOpaques : RenderPassEvent.AfterRenderingGbuffer);
					currentSettings.Source = ScreenSpaceAmbientOcclusionSettings.DepthSource.DepthNormals;
					passInput = ScriptableRenderPassInput.Normal;
				}
				else
				{
					renderPassEvent = (afterOpaque ? RenderPassEvent.AfterRenderingOpaques : ((RenderPassEvent)201));
					ScreenSpaceAmbientOcclusionSettings.DepthSource source = currentSettings.Source;
					if (source != ScreenSpaceAmbientOcclusionSettings.DepthSource.Depth)
					{
						if (source != ScreenSpaceAmbientOcclusionSettings.DepthSource.DepthNormals)
						{
							throw new global::System.ArgumentOutOfRangeException();
						}
						passInput = ScriptableRenderPassInput.Normal;
					}
					else
					{
						passInput = ScriptableRenderPassInput.Depth;
					}
				}
				ConfigureInput(passInput);
				ScreenSpaceAmbientOcclusionSettings.BlurQualityOptions blurQuality = currentSettings.BlurQuality;
				if ((uint)blurQuality >= 3u)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				m_BlurType = (BlurTypes)blurQuality;
				if (m_Material != null)
				{
					ScreenSpaceAmbientOcclusionSettings currentSettings2 = m_CurrentSettings;
					if (!(currentSettings2.Intensity > 0f))
					{
						return false;
					}
					if (!(currentSettings2.Radius > 0f))
					{
						return false;
					}
					return currentSettings2.Falloff > 0f;
				}
				return false;
			}

			public override void OnCameraSetup(global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData)
			{
				global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = renderingData.cameraData.cameraTargetDescriptor;
				bool downsample = m_CurrentSettings.Downsample;
				long num = ((!((CameraData)renderingData.cameraData).xr.enabled) ? 1L : (((CameraData)renderingData.cameraData).xr.singlePassEnabled ? 2L : 1L));
				int num2 = 0;
				long num3 = 0L;
				while (true)
				{
					global::UnityEngine.Matrix4x4 viewMatrix = renderingData.cameraData.GetViewMatrix(num2);
					global::UnityEngine.Matrix4x4 projectionMatrix = renderingData.cameraData.GetProjectionMatrix(num2);
					global::UnityEngine.Matrix4x4[] cameraViewProjections = m_CameraViewProjections;
					global::UnityEngine.Matrix4x4 matrix4x = projectionMatrix * viewMatrix;
					if ((uint)num3 >= (uint)cameraViewProjections.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					cameraViewProjections[(nint)num3] = matrix4x;
					viewMatrix.SetColumn(3, new global::UnityEngine.Vector4
					{
						w = 1f
					});
					global::UnityEngine.Matrix4x4 inverse = (projectionMatrix * viewMatrix).inverse;
					global::UnityEngine.Vector3 vector = inverse.MultiplyPoint(new global::UnityEngine.Vector3
					{
						x = -1f,
						y = 1f,
						z = -1f
					});
					global::UnityEngine.Vector3 vector2 = inverse.MultiplyPoint(new global::UnityEngine.Vector3
					{
						x = 1f,
						y = 1f,
						z = -1f
					});
					global::UnityEngine.Vector3 vector3 = inverse.MultiplyPoint(new global::UnityEngine.Vector3
					{
						x = -1f,
						y = -1f,
						z = -1f
					});
					global::UnityEngine.Vector3 vector4 = inverse.MultiplyPoint(new global::UnityEngine.Vector3
					{
						z = 1f
					});
					m_CameraTopLeftCorner[(nint)num3] = new global::UnityEngine.Vector4
					{
						x = vector.x,
						y = vector.y,
						z = vector.z
					};
					m_CameraXExtent[(nint)num3] = new global::UnityEngine.Vector4
					{
						x = vector2.x - vector.x,
						y = vector2.y - vector.y,
						z = vector2.z - vector.z
					};
					m_CameraYExtent[(nint)num3] = new global::UnityEngine.Vector4
					{
						x = vector3.x - vector.x,
						y = vector3.y - vector.y,
						z = vector3.z - vector.z
					};
					m_CameraZExtent[(nint)num3] = new global::UnityEngine.Vector4
					{
						x = vector4.x,
						y = vector4.y,
						z = vector4.z
					};
					if (num == num3 + 1L)
					{
						break;
					}
					num2++;
					num3++;
				}
				global::UnityEngine.Material material = m_Material;
				global::UnityEngine.Camera camera = renderingData.cameraData.camera;
				int nameID = s_ProjectionParams2ID;
				float nearClipPlane = camera.nearClipPlane;
				material.SetVector(nameID, new global::UnityEngine.Vector4
				{
					x = 1f / nearClipPlane
				});
				m_Material.SetMatrixArray(s_CameraViewProjectionsID, m_CameraViewProjections);
				m_Material.SetVectorArray(s_CameraViewTopLeftCornerID, m_CameraTopLeftCorner);
				m_Material.SetVectorArray(s_CameraViewXExtentID, m_CameraXExtent);
				m_Material.SetVectorArray(s_CameraViewYExtentID, m_CameraYExtent);
				m_Material.SetVectorArray(s_CameraViewZExtentID, m_CameraZExtent);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_ORTHOGRAPHIC", renderingData.cameraData.camera.orthographic);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_BLUE_NOISE", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_INTERLEAVED_GRADIENT", state: false);
				ScreenSpaceAmbientOcclusionSettings.AOMethodOptions aOMethod = m_CurrentSettings.AOMethod;
				global::UnityEngine.Material material3;
				int nameID2;
				float z;
				float w;
				float x;
				float y;
				if (aOMethod != ScreenSpaceAmbientOcclusionSettings.AOMethodOptions.InterleavedGradient)
				{
					if (aOMethod != ScreenSpaceAmbientOcclusionSettings.AOMethodOptions.BlueNoise)
					{
						throw new global::System.ArgumentOutOfRangeException();
					}
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_BLUE_NOISE", state: true);
					global::UnityEngine.Texture2D[] blueNoiseTextures = m_BlueNoiseTextures;
					int blueNoiseTextureIndex = m_BlueNoiseTextureIndex;
					int num4 = blueNoiseTextures.Length;
					int num5 = blueNoiseTextureIndex + 1;
					int num6 = blueNoiseTextureIndex + 1;
					int num7 = num4;
					int num8 = num6;
					m_BlueNoiseTextureIndex = num5 - num7 switch
					{
						0 => 0, 
						-1 => -num8, 
						_ => num8 / num7, 
					} * num4;
					m_BlurRandomOffsetX = global::UnityEngine.Random.value;
					float value = global::UnityEngine.Random.value;
					global::UnityEngine.Texture2D[] blueNoiseTextures2 = m_BlueNoiseTextures;
					m_BlurRandomOffsetY = value;
					global::UnityEngine.Texture2D texture2D = blueNoiseTextures2[m_BlueNoiseTextureIndex];
					m_Material.SetTexture(s_BlueNoiseTextureID, texture2D);
					ScreenSpaceAmbientOcclusionSettings currentSettings = m_CurrentSettings;
					global::UnityEngine.Material material2 = m_Material;
					float radius = currentSettings.Radius;
					float falloff = currentSettings.Falloff;
					float intensity = currentSettings.Intensity;
					material2.SetVector(s_SSAOParamsID, new global::UnityEngine.Vector4
					{
						x = intensity,
						y = radius * 1.5f,
						z = 1f / (float)((!downsample) ? 1 : 2),
						w = falloff
					});
					material3 = m_Material;
					int pixelWidth = renderingData.cameraData.pixelWidth;
					nameID2 = s_SSAOBlueNoiseParamsID;
					int width = texture2D.width;
					int pixelHeight = renderingData.cameraData.pixelHeight;
					int height = texture2D.height;
					z = m_BlurRandomOffsetX;
					w = m_BlurRandomOffsetY;
					x = (float)pixelWidth / (float)width;
					y = (float)pixelHeight / (float)height;
				}
				else
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_INTERLEAVED_GRADIENT", state: true);
					material3 = m_Material;
					ScreenSpaceAmbientOcclusionSettings currentSettings2 = m_CurrentSettings;
					w = currentSettings2.Falloff;
					y = currentSettings2.Radius;
					x = currentSettings2.Intensity;
					nameID2 = s_SSAOParamsID;
					z = 1f / (float)((!downsample) ? 1 : 2);
				}
				material3.SetVector(nameID2, new global::UnityEngine.Vector4
				{
					x = x,
					y = y,
					z = z,
					w = w
				});
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_SAMPLE_COUNT_LOW", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_SAMPLE_COUNT_MEDIUM", state: false);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_SAMPLE_COUNT_HIGH", state: false);
				global::UnityEngine.Material material4;
				string keyword;
				switch (m_CurrentSettings.Samples)
				{
				case ScreenSpaceAmbientOcclusionSettings.AOSampleOption.High:
					material4 = m_Material;
					keyword = "_SAMPLE_COUNT_HIGH";
					break;
				default:
					material4 = m_Material;
					keyword = "_SAMPLE_COUNT_LOW";
					break;
				case ScreenSpaceAmbientOcclusionSettings.AOSampleOption.Medium:
					material4 = m_Material;
					keyword = "_SAMPLE_COUNT_MEDIUM";
					break;
				}
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(material4, keyword, state: true);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_ORTHOGRAPHIC", renderingData.cameraData.camera.orthographic);
				ScreenSpaceAmbientOcclusionSettings.DepthSource source = m_CurrentSettings.Source;
				global::UnityEngine.Material material5 = m_Material;
				bool state;
				bool state2;
				string keyword2;
				string keyword3;
				if (source == ScreenSpaceAmbientOcclusionSettings.DepthSource.Depth)
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(material5, "_SOURCE_DEPTH_NORMALS", state: false);
					switch (m_CurrentSettings.NormalSamples)
					{
					default:
						throw new global::System.ArgumentOutOfRangeException();
					case ScreenSpaceAmbientOcclusionSettings.NormalQuality.Low:
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_SOURCE_DEPTH_LOW", state: true);
						state = false;
						state2 = false;
						break;
					case ScreenSpaceAmbientOcclusionSettings.NormalQuality.Medium:
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_SOURCE_DEPTH_LOW", state: false);
						state2 = true;
						state = false;
						break;
					case ScreenSpaceAmbientOcclusionSettings.NormalQuality.High:
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_SOURCE_DEPTH_LOW", state: false);
						state = true;
						state2 = false;
						break;
					}
					keyword2 = "_SOURCE_DEPTH_HIGH";
					keyword3 = "_SOURCE_DEPTH_MEDIUM";
				}
				else
				{
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(material5, "_SOURCE_DEPTH_LOW", state: false);
					global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, "_SOURCE_DEPTH_MEDIUM", state: false);
					state = true;
					keyword2 = "_SOURCE_DEPTH_NORMALS";
					state2 = false;
					keyword3 = "_SOURCE_DEPTH_HIGH";
				}
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, keyword3, state2);
				global::UnityEngine.Rendering.CoreUtils.SetKeyword(m_Material, keyword2, state);
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = cameraTargetDescriptor;
				renderTextureDescriptor.msaaSamples = 1;
				global::UnityEngine.RenderTextureDescriptor aOPassDescriptor = renderTextureDescriptor;
				aOPassDescriptor.depthBufferBits = 0;
				m_AOPassDescriptor = aOPassDescriptor;
				global::UnityEngine.Experimental.Rendering.GraphicsFormat graphicsFormat = aOPassDescriptor.graphicsFormat;
				int width2 = aOPassDescriptor.width;
				ref global::UnityEngine.RenderTextureDescriptor aOPassDescriptor2 = ref m_AOPassDescriptor;
				int num9 = width2;
				int num10 = ((!downsample) ? 1 : 2);
				int num11 = num9;
				aOPassDescriptor2.width = num10 switch
				{
					0 => 0, 
					-1 => -num11, 
					_ => num11 / num10, 
				};
				int height2 = ((global::UnityEngine.RenderTextureDescriptor)m_AOPassDescriptor).height;
				ref global::UnityEngine.RenderTextureDescriptor aOPassDescriptor3 = ref m_AOPassDescriptor;
				int num12 = height2;
				int num13 = ((!downsample) ? 1 : 2);
				int num14 = num12;
				aOPassDescriptor3.height = num13 switch
				{
					0 => 0, 
					-1 => -num14, 
					_ => num14 / num13, 
				};
				global::UnityEngine.RenderTextureFormat colorFormat = (m_SupportsR8RenderTextureFormat ? ((m_BlurType > BlurTypes.Bilateral) ? global::UnityEngine.RenderTextureFormat.R8 : global::UnityEngine.RenderTextureFormat.ARGB32) : global::UnityEngine.RenderTextureFormat.ARGB32);
				m_AOPassDescriptor.colorFormat = colorFormat;
				bool flag = RenderingUtils.ReAllocateIfNeeded(ref m_SSAOTextures[0], in m_AOPassDescriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_SSAO_OcclusionTexture0");
				global::UnityEngine.Rendering.RTHandle[] sSAOTextures = m_SSAOTextures;
				int num15 = sSAOTextures.Length;
				bool flag2 = RenderingUtils.ReAllocateIfNeeded(ref sSAOTextures[1], in m_AOPassDescriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_SSAO_OcclusionTexture1");
				global::UnityEngine.Rendering.RTHandle[] sSAOTextures2 = m_SSAOTextures;
				int num16 = sSAOTextures2.Length;
				bool flag3 = RenderingUtils.ReAllocateIfNeeded(ref sSAOTextures2[2], in m_AOPassDescriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_SSAO_OcclusionTexture2");
				int width3 = ((global::UnityEngine.RenderTextureDescriptor)m_AOPassDescriptor).width;
				int height3 = ((global::UnityEngine.RenderTextureDescriptor)m_AOPassDescriptor).height;
				bool supportsR8RenderTextureFormat = m_SupportsR8RenderTextureFormat;
				m_AOPassDescriptor.width = width3 * ((!downsample) ? 1 : 2);
				m_AOPassDescriptor.height = height3 * ((!downsample) ? 1 : 2);
				m_AOPassDescriptor.colorFormat = (global::UnityEngine.RenderTextureFormat)((supportsR8RenderTextureFormat ? 1u : 0u) << 4);
				global::UnityEngine.Rendering.RTHandle[] sSAOTextures3 = m_SSAOTextures;
				int num17 = sSAOTextures3.Length;
				bool flag4 = RenderingUtils.ReAllocateIfNeeded(ref sSAOTextures3[3], in m_AOPassDescriptor, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, "_SSAO_OcclusionTexture");
				ConfigureTarget((!m_CurrentSettings.AfterOpaque) ? m_SSAOTextures[3] : m_Renderer.cameraColorTargetHandle);
				ConfigureClear(global::UnityEngine.Rendering.ClearFlag.None, new global::UnityEngine.Color
				{
					r = 1f,
					g = 1f,
					b = 1f,
					a = 1f
				});
			}

			public override void Execute(global::UnityEngine.Rendering.ScriptableRenderContext context, ref RenderingData renderingData)
			{
				if (m_Material == null)
				{
					object[] array = new object[1];
					string name = GetType().Name;
					if (name != null)
					{
						array[0] = name;
						global::UnityEngine.Debug.LogErrorFormat("{0}.Execute(): Missing material. ScreenSpaceAmbientOcclusion pass will not execute. Check for missing reference in the renderer resources.", array);
					}
					else
					{
						array[0] = name;
						global::UnityEngine.Debug.LogErrorFormat("{0}.Execute(): Missing material. ScreenSpaceAmbientOcclusion pass will not execute. Check for missing reference in the renderer resources.", array);
					}
					return;
				}
				global::UnityEngine.Rendering.CommandBuffer commandBuffer = renderingData.commandBuffer;
				global::UnityEngine.Rendering.ProfilingSampler sampler = m_ProfilingSampler;
				global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
				using (new global::UnityEngine.Rendering.ProfilingScope(commandBuffer, sampler))
				{
					if (!m_CurrentSettings.AfterOpaque)
					{
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(commandBuffer, "_SCREEN_SPACE_OCCLUSION", state: true);
					}
					PostProcessUtils.SetSourceSize(commandBuffer, m_AOPassDescriptor);
					commandBuffer.SetGlobalTexture("_ScreenSpaceOcclusionTexture", m_SSAOTextures[3]);
					if (((CameraData)renderingData.cameraData).xr.supportsFoveatedRendering)
					{
						if (!m_CurrentSettings.Downsample)
						{
							if (global::UnityEngine.SystemInfo.foveatedRenderingCaps == global::UnityEngine.Rendering.FoveatedRenderingCaps.NonUniformRaster)
							{
								commandBuffer.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Disabled);
							}
							else if (global::UnityEngine.SystemInfo.foveatedRenderingCaps == global::UnityEngine.Rendering.FoveatedRenderingCaps.FoveationImage && m_CurrentSettings.Source == ScreenSpaceAmbientOcclusionSettings.DepthSource.Depth)
							{
								commandBuffer.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Disabled);
							}
							else if (global::UnityEngine.SystemInfo.foveatedRenderingCaps == global::UnityEngine.Rendering.FoveatedRenderingCaps.FoveationImage)
							{
								commandBuffer.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Enabled);
							}
						}
						else
						{
							commandBuffer.SetFoveatedRenderingMode(global::UnityEngine.Rendering.FoveatedRenderingMode.Disabled);
						}
					}
					BlurTypes blurType = m_BlurType;
					if (blurType == BlurTypes.Kawase)
					{
						commandBuffer.SetGlobalInt(s_LastKawasePass, 1);
						commandBuffer.SetGlobalFloat(s_KawaseBlurIterationID, 0f);
						blurType = m_BlurType;
					}
					GetPassOrder(blurType, m_CurrentSettings.AfterOpaque, out var textureIndices, out var shaderPasses);
					global::UnityEngine.Rendering.RTHandle baseMap = m_Renderer.cameraDepthTargetHandle;
					global::UnityEngine.Rendering.RTHandle[] sSAOTextures = m_SSAOTextures;
					global::UnityEngine.Rendering.CommandBuffer cmd = commandBuffer;
					RenderAndSetBaseMap(ref cmd, ref renderingData, ref m_Renderer, ref m_Material, ref baseMap, ref sSAOTextures[0], ShaderPasses.AmbientOcclusion);
					int num = 1;
					long num2 = 1L;
					while (true)
					{
						int num3 = shaderPasses.Length;
						if (num + -1 >= num3)
						{
							break;
						}
						int num4 = textureIndices.Length;
						if ((uint)(num + -1) >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num >= (uint)num4)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.RTHandle[] sSAOTextures2 = m_SSAOTextures;
						if (sSAOTextures2 == null)
						{
							throw new global::System.NullReferenceException();
						}
						if ((uint)(num + -1) >= (uint)num3)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num5 = textureIndices[num + -1];
						int num6 = textureIndices[(nint)num2];
						ShaderPasses pass = shaderPasses[num + -1];
						int num7 = sSAOTextures2.Length;
						if ((uint)num5 >= (uint)num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)num6 >= (uint)num7)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						RenderAndSetBaseMap(ref cmd, ref renderingData, ref m_Renderer, ref m_Material, ref sSAOTextures2[num5], ref sSAOTextures2[num6], pass);
						num2 = (uint)(num + 1);
						num++;
					}
					float directLightingStrength = m_CurrentSettings.DirectLightingStrength;
					commandBuffer.SetGlobalVector(s_AmbientOcclusionParamID, new global::UnityEngine.Vector4
					{
						x = 1f,
						w = directLightingStrength
					});
				}
			}

			private static void RenderAndSetBaseMap(ref global::UnityEngine.Rendering.CommandBuffer cmd, ref RenderingData renderingData, ref ScriptableRenderer renderer, ref global::UnityEngine.Material mat, ref global::UnityEngine.Rendering.RTHandle baseMap, ref global::UnityEngine.Rendering.RTHandle target, ShaderPasses pass)
			{
				if ((uint)pass <= 9u && (((((uint)(1 << (int)pass) >> 4) & 1) << 4) | ((((uint)(1 << (int)pass) >> 7) & 1) << 7) | ((((uint)(1 << (int)pass) >> 9) & 1) << 9)) != 0)
				{
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, baseMap, renderer.cameraColorTargetHandle, global::UnityEngine.Rendering.RenderBufferLoadAction.Load, global::UnityEngine.Rendering.RenderBufferStoreAction.Store, mat, (int)pass);
				}
				else if (baseMap.rt == null)
				{
					global::UnityEngine.Rendering.RTHandle rTHandle = baseMap;
					float y;
					float x2;
					if (rTHandle.useScaling)
					{
						global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties = rTHandle.rtHandleProperties;
						global::UnityEngine.Rendering.RTHandleProperties rtHandleProperties2 = baseMap.rtHandleProperties;
						float x = rtHandleProperties.rtHandleScale.x;
						y = rtHandleProperties2.rtHandleScale.y;
						x2 = x;
					}
					else
					{
						x2 = global::UnityEngine.Vector2.one.x;
						y = global::UnityEngine.Vector2.one.y;
					}
					global::UnityEngine.Rendering.CoreUtils.SetRenderTarget(cmd, target);
					global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, baseMap.nameID, new global::UnityEngine.Vector4
					{
						x = x2,
						y = y
					}, mat, (int)pass);
				}
				else
				{
					global::UnityEngine.Rendering.Blitter.BlitCameraTexture(cmd, baseMap, target, mat, (int)pass);
				}
			}

			private static void GetPassOrder(BlurTypes blurType, bool isAfterOpaque, out int[] textureIndices, out ShaderPasses[] shaderPasses)
			{
				ShaderPasses[] array;
				ShaderPasses[] array2;
				switch (blurType)
				{
				case BlurTypes.Bilateral:
					textureIndices = m_BilateralTexturesIndices;
					array = m_BilateralPasses;
					array2 = m_BilateralAfterOpaquePasses;
					break;
				default:
					throw new global::System.ArgumentOutOfRangeException();
				case BlurTypes.Gaussian:
					textureIndices = m_GaussianTexturesIndices;
					array = m_GaussianPasses;
					array2 = m_GaussianAfterOpaquePasses;
					break;
				case BlurTypes.Kawase:
					textureIndices = m_KawaseTexturesIndices;
					array = m_KawasePasses;
					array2 = m_KawaseAfterOpaquePasses;
					break;
				}
				shaderPasses = ((!isAfterOpaque) ? array : array2);
			}

			private static bool IsAfterOpaquePass(ref ShaderPasses pass)
			{
				ShaderPasses shaderPasses = pass;
				if ((uint)(shaderPasses + -4) <= 5u)
				{
					return ((41u >> (int)(shaderPasses + -4)) & 1) != 0;
				}
				return false;
			}

			public override void OnCameraCleanup(global::UnityEngine.Rendering.CommandBuffer cmd)
			{
				if (cmd != null)
				{
					if (!m_CurrentSettings.AfterOpaque)
					{
						global::UnityEngine.Rendering.CoreUtils.SetKeyword(cmd, "_SCREEN_SPACE_OCCLUSION", state: false);
					}
					return;
				}
				throw new global::System.ArgumentNullException("cmd");
			}

			public void Dispose()
			{
				global::UnityEngine.Rendering.RTHandle[] sSAOTextures = m_SSAOTextures;
				global::UnityEngine.Rendering.RTHandle rTHandle = sSAOTextures[0];
				if (rTHandle != null)
				{
					rTHandle.Release();
					sSAOTextures = m_SSAOTextures;
				}
				global::UnityEngine.Rendering.RTHandle rTHandle2 = sSAOTextures[1];
				if (rTHandle2 != null)
				{
					rTHandle2.Release();
					sSAOTextures = m_SSAOTextures;
				}
				global::UnityEngine.Rendering.RTHandle rTHandle3 = sSAOTextures[2];
				if (rTHandle3 != null)
				{
					rTHandle3.Release();
					sSAOTextures = m_SSAOTextures;
				}
				sSAOTextures[3]?.Release();
			}

			static ScreenSpaceAmbientOcclusionPass()
			{
				ShaderPasses[] array = new ShaderPasses[2];
				int num = array.Length;
				array[0] = ShaderPasses.GaussianBlurHorizontal;
				array[1] = ShaderPasses.GaussianBlurVertical;
				m_GaussianPasses = array;
				ShaderPasses[] array2 = new ShaderPasses[2];
				int num2 = array2.Length;
				array2[0] = ShaderPasses.GaussianBlurHorizontal;
				array2[1] = ShaderPasses.GaussianAfterOpaque;
				m_GaussianAfterOpaquePasses = array2;
				m_KawaseTexturesIndices = new int[2] { 0, 3 };
				m_KawasePasses = new ShaderPasses[1] { ShaderPasses.KawaseBlur };
				m_KawaseAfterOpaquePasses = new ShaderPasses[1] { ShaderPasses.KawaseAfterOpaque };
			}
		}

		[global::UnityEngine.SerializeField]
		private ScreenSpaceAmbientOcclusionSettings m_Settings = new ScreenSpaceAmbientOcclusionSettings();

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.Rendering.ReloadAttribute("Textures/BlueNoise256/LDR_LLL1_{0}.png", 0, 7, global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		internal global::UnityEngine.Texture2D[] m_BlueNoise256Textures;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.Rendering.ReloadAttribute("Shaders/Utils/ScreenSpaceAmbientOcclusion.shader", global::UnityEngine.Rendering.ReloadAttribute.Package.Root)]
		[global::UnityEngine.HideInInspector]
		private global::UnityEngine.Shader m_Shader;

		private global::UnityEngine.Material m_Material;

		private ScreenSpaceAmbientOcclusionPass m_SSAOPass;

		internal const string k_AOInterleavedGradientKeyword = "_INTERLEAVED_GRADIENT";

		internal const string k_AOBlueNoiseKeyword = "_BLUE_NOISE";

		internal const string k_OrthographicCameraKeyword = "_ORTHOGRAPHIC";

		internal const string k_SourceDepthLowKeyword = "_SOURCE_DEPTH_LOW";

		internal const string k_SourceDepthMediumKeyword = "_SOURCE_DEPTH_MEDIUM";

		internal const string k_SourceDepthHighKeyword = "_SOURCE_DEPTH_HIGH";

		internal const string k_SourceDepthNormalsKeyword = "_SOURCE_DEPTH_NORMALS";

		internal const string k_SampleCountLowKeyword = "_SAMPLE_COUNT_LOW";

		internal const string k_SampleCountMediumKeyword = "_SAMPLE_COUNT_MEDIUM";

		internal const string k_SampleCountHighKeyword = "_SAMPLE_COUNT_HIGH";

		internal ref ScreenSpaceAmbientOcclusionSettings settings => ref m_Settings;

		public override void Create()
		{
			if (m_SSAOPass == null)
			{
				m_SSAOPass = new ScreenSpaceAmbientOcclusionPass();
			}
			ScreenSpaceAmbientOcclusionSettings screenSpaceAmbientOcclusionSettings = m_Settings;
			int sampleCount = screenSpaceAmbientOcclusionSettings.SampleCount;
			if (sampleCount >= 1)
			{
				screenSpaceAmbientOcclusionSettings.AOMethod = ScreenSpaceAmbientOcclusionSettings.AOMethodOptions.InterleavedGradient;
				if (sampleCount < 12)
				{
					screenSpaceAmbientOcclusionSettings.Samples = ((sampleCount >= 9) ? ScreenSpaceAmbientOcclusionSettings.AOSampleOption.Medium : ScreenSpaceAmbientOcclusionSettings.AOSampleOption.Low);
				}
				else
				{
					screenSpaceAmbientOcclusionSettings.Samples = ScreenSpaceAmbientOcclusionSettings.AOSampleOption.High;
				}
				screenSpaceAmbientOcclusionSettings.SampleCount = -1;
			}
		}

		public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
		{
			if (GetMaterials())
			{
				ScreenSpaceAmbientOcclusionPass sSAOPass = m_SSAOPass;
				ScriptableRenderer renderer2 = renderer;
				if (sSAOPass.Setup(ref m_Settings, ref renderer2, ref m_Material, ref m_BlueNoise256Textures))
				{
					renderer.EnqueuePass(m_SSAOPass);
				}
				return;
			}
			object[] array = new object[2]
			{
				GetType().Name,
				null
			};
			string text = name;
			if (text != null)
			{
				array[1] = text;
				global::UnityEngine.Debug.LogErrorFormat("{0}.AddRenderPasses(): Missing material. {1} render pass will not be added.", array);
			}
			else
			{
				array[1] = text;
				global::UnityEngine.Debug.LogErrorFormat("{0}.AddRenderPasses(): Missing material. {1} render pass will not be added.", array);
			}
		}

		protected override void Dispose(bool disposing)
		{
			m_SSAOPass?.Dispose();
			m_SSAOPass = null;
			global::UnityEngine.Rendering.CoreUtils.Destroy(m_Material);
		}

		private bool GetMaterials()
		{
			if (m_Material == null)
			{
				if (!(m_Shader != null))
				{
					return m_Material != null;
				}
				m_Material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(m_Shader);
			}
			return m_Material != null;
		}
	}
}
