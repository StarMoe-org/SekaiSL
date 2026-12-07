using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class ParticleBloom
	{
		private class RTHandles
		{
			public readonly global::UnityEngine.Rendering.RTHandle[] BlurMipDown;

			public readonly global::UnityEngine.Rendering.RTHandle[] BlurMipUp;

			public RTHandles(int maxPyramidSize)
			{
				BlurMipUp = new global::UnityEngine.Rendering.RTHandle[maxPyramidSize];
				BlurMipDown = new global::UnityEngine.Rendering.RTHandle[maxPyramidSize];
			}
		}

		private static class ShaderPropertyIDs
		{
			public static readonly int SourceTex = global::UnityEngine.Shader.PropertyToID("_SourceTex");

			public static readonly int BloomParams = global::UnityEngine.Shader.PropertyToID("_Params");

			public static readonly int BloomDarkParams = global::UnityEngine.Shader.PropertyToID("_DarkParams");

			public static readonly int BloomSourceTexLowMip = global::UnityEngine.Shader.PropertyToID("_SourceTexLowMip");

			public static readonly int UberBloomEnableStates = global::UnityEngine.Shader.PropertyToID("_Bloom_Enable_States");

			public static readonly int UberBloomParams = global::UnityEngine.Shader.PropertyToID("_Bloom_Params");

			public static readonly int UberBloomDarkIntensity = global::UnityEngine.Shader.PropertyToID("_Bloom_Dark_Intensity");

			public static readonly int UberBloomRGBM = global::UnityEngine.Shader.PropertyToID("_Bloom_RGBM");

			public static readonly int UberBloomTexture = global::UnityEngine.Shader.PropertyToID("_Bloom_Texture");

			public static readonly int UberBloomDarkTexture = global::UnityEngine.Shader.PropertyToID("_Bloom_Dark_Texture");

			public static readonly int UberBloomOverlayStrength = global::UnityEngine.Shader.PropertyToID("_BloomOverlayStrength");

			public static readonly int UberLensDirtTexture = global::UnityEngine.Shader.PropertyToID("_LensDirt_Texture");

			public static readonly int UberLensDirtParams = global::UnityEngine.Shader.PropertyToID("_LensDirt_Params");

			public static readonly int UberLensDirtIntensity = global::UnityEngine.Shader.PropertyToID("_LensDirt_Intensity");
		}

		private const string ShaderPath = "Hidden/Mysekai/Bloom";

		private const string ProfilingSamplerName = "Mysekai.Bloom";

		private const string MiddleQualityKeyword = "_BLOOM_MQ";

		private const string MipUpPrefix = "_BloomMipUp";

		private const string MipDownPrefix = "_BloomMipDown";

		private readonly global::UnityEngine.Material _material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial("Hidden/Mysekai/Bloom");

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Mysekai.Bloom");

		private readonly int _maxPyramidSize;

		private readonly RTHandles _rtHandles;

		private MysekaiParticleBloomVolume _bloomVolume;

		private readonly string[] _skyColorDiffusionMipDownNames;

		private readonly string[] _skyColorDiffusionMipUpNames;

		private readonly string[] _mipDownNames;

		private readonly string[] _mipUpNames;

		private global::UnityEngine.Rendering.RenderTargetBinding _prefilterTargetBinding;

		private readonly global::UnityEngine.Rendering.RenderTargetIdentifier[] _colorRenderTargets;

		private bool IsActive
		{
			get
			{
				if (_material != null)
				{
					if (!(_bloomVolume != null))
					{
						return false;
					}
					return _bloomVolume.IsActive();
				}
				return false;
			}
		}

		public ParticleBloom(int maxPyramidSize)
		{
			global::UnityEngine.Rendering.RenderBufferLoadAction[] colorLoadActions = new global::UnityEngine.Rendering.RenderBufferLoadAction[1] { global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare };
			_prefilterTargetBinding = new global::UnityEngine.Rendering.RenderTargetBinding
			{
				colorLoadActions = colorLoadActions,
				colorStoreActions = new global::UnityEngine.Rendering.RenderBufferStoreAction[1],
				depthLoadAction = global::UnityEngine.Rendering.RenderBufferLoadAction.DontCare,
				depthStoreAction = global::UnityEngine.Rendering.RenderBufferStoreAction.DontCare
			};
			_colorRenderTargets = new global::UnityEngine.Rendering.RenderTargetIdentifier[1];
			_maxPyramidSize = maxPyramidSize;
			_rtHandles = new RTHandles(maxPyramidSize);
			_mipDownNames = (from i in global::System.Linq.Enumerable.Range(0, 8)
				select "_BloomMipDown" + (int)i).ToArray();
			_mipUpNames = (from i in global::System.Linq.Enumerable.Range(0, 8)
				select "_BloomMipUp" + (int)i).ToArray();
		}

		public void Cleanup()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(_material);
			RTHandles rtHandles = _rtHandles;
			if (rtHandles == null)
			{
				return;
			}
			global::UnityEngine.Rendering.RTHandle[] blurMipUp = rtHandles.BlurMipUp;
			if (blurMipUp.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					blurMipUp[(nint)num]?.Release();
					if (num + 1L >= blurMipUp.Length)
					{
						break;
					}
					num++;
				}
			}
			global::UnityEngine.Rendering.RTHandle[] blurMipDown = _rtHandles.BlurMipDown;
			if (blurMipDown.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				blurMipDown[(nint)num2]?.Release();
				if (num2 + 1L >= blurMipDown.Length)
				{
					break;
				}
				num2++;
			}
		}

		public void Render(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.RenderTextureDescriptor sourceDesc, global::UnityEngine.Experimental.Rendering.GraphicsFormat defaultHDRFormat, bool useRGBM, global::UnityEngine.Material uberMaterial)
		{
			_bloomVolume = global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<MysekaiParticleBloomVolume>();
			if (!IsActive)
			{
				return;
			}
			global::UnityEngine.Rendering.ProfilingSampler profilingSampler = _profilingSampler;
			global::UnityEngine.Rendering.ProfilingScope profilingScope = default;
			using (new global::UnityEngine.Rendering.ProfilingScope(cmd, profilingSampler))
			{
				RenderBloom(cmd, source, sourceDesc, defaultHDRFormat, useRGBM, uberMaterial);
			}
		}

		private void RenderBloom(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.RenderTextureDescriptor sourceDesc, global::UnityEngine.Experimental.Rendering.GraphicsFormat defaultHDRFormat, bool useRGBM, global::UnityEngine.Material uberMaterial)
		{
			int value = _bloomVolume.fixedBufferHeight.value;
			double num = global::System.Math.Log((float)value, 2.0);
			global::UnityEngine.Material material = _material;
			material.shaderKeywords = null;
			if (_bloomVolume is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::UnityEngine.Rendering.CoreUtils.SetKeyword(material, "_USE_RGBM", useRGBM);
			float value2 = _bloomVolume.clamp.value;
			float num2 = global::UnityEngine.Mathf.GammaToLinearSpace(_bloomVolume.threshold.value);
			float value3 = _bloomVolume.scatter.value;
			global::UnityEngine.Material material2 = _material;
			int bloomParams = ShaderPropertyIDs.BloomParams;
			global::UnityEngine.Vector4 value4 = default;
			float x;
			if (!(value3 < 0f))
			{
				float num3 = 1f;
				float num4 = value3;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				x = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) * 0.9f + 0.05f;
			}
			else
			{
				x = 0.05f;
			}
			value4.x = x;
			value4.y = value2;
			value4.z = num2;
			value4.w = num2 * 0.5f;
			material2.SetVector(bloomParams, value4);
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = sourceDesc;
			int width;
			if ((float)sourceDesc.width / (float)sourceDesc.height * (float)value == float.PositiveInfinity)
			{
				width = int.MinValue;
			}
			else
			{
				float num7 = (float)sourceDesc.width / (float)sourceDesc.height * (float)value;
				width = ((num7 == num7) ? ((!(num7 < 2.1474836E+09f)) ? int.MaxValue : ((num7 > -2.1474836E+09f) ? ((int)num7) : int.MinValue)) : 0);
			}
			renderTextureDescriptor.width = width;
			renderTextureDescriptor.height = value;
			renderTextureDescriptor.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.depthBufferBits = 0;
			renderTextureDescriptor2.graphicsFormat = defaultHDRFormat;
			global::UnityEngine.Rendering.RTHandle[] blurMipDown = _rtHandles.BlurMipDown;
			if (blurMipDown == null)
			{
				throw new global::System.NullReferenceException();
			}
			bool flag = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: _mipDownNames[0], descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor2, handle: ref blurMipDown[0], filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			global::UnityEngine.Rendering.RTHandle[] blurMipUp = _rtHandles.BlurMipUp;
			if (blurMipUp == null)
			{
				throw new global::System.NullReferenceException();
			}
			string[] mipUpNames = _mipUpNames;
			if (mipUpNames.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			if (blurMipUp.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			bool flag2 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: mipUpNames[0], descriptor: (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor2, handle: ref blurMipUp[0], filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
			global::UnityEngine.Rendering.RTHandle rTHandle = _rtHandles.BlurMipDown[0];
			_colorRenderTargets[0] = rTHandle.nameID;
			global::UnityEngine.Rendering.RenderTargetIdentifier[] colorRenderTargets = _colorRenderTargets;
			_prefilterTargetBinding.colorRenderTargets = colorRenderTargets;
			global::UnityEngine.Rendering.RenderTargetIdentifier nameID = _rtHandles.BlurMipDown[0].nameID;
			_prefilterTargetBinding.depthRenderTarget = nameID;
			cmd.SetRenderTarget(_prefilterTargetBinding);
			cmd.SetGlobalTexture(value: source.nameID, nameID: ShaderPropertyIDs.SourceTex);
			global::UnityEngine.Material material3 = _material;
			float x2 = global::UnityEngine.Vector2.one.x;
			float y = global::UnityEngine.Vector2.one.y;
			global::UnityEngine.Rendering.Blitter.BlitTexture(cmd, source, new global::UnityEngine.Vector4
			{
				x = x2,
				y = y
			}, material3, 0);
			cmd.SetGlobalInt("_BloomDark", 0);
			if (_bloomVolume is null)
			{
				throw new global::System.NullReferenceException();
			}
			int maxPyramidSize = _maxPyramidSize;
			RTHandles rtHandles = _rtHandles;
			global::UnityEngine.Rendering.RTHandle[] blurMipDown2 = rtHandles.BlurMipDown;
			if (blurMipDown2.Length == 0)
			{
				throw new global::System.IndexOutOfRangeException();
			}
			int num8;
			if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
			{
				num8 = int.MinValue;
			}
			else
			{
				float num9 = (float)global::System.Math.Floor((float)num + -1f);
				num8 = ((num9 == num9) ? ((!(num9 < 2.1474836E+09f)) ? int.MaxValue : ((num9 > -2.1474836E+09f) ? ((int)num9) : int.MinValue)) : 0);
			}
			int num12;
			if (num8 >= 1)
			{
				int num10;
				if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
				{
					num10 = int.MinValue;
				}
				else
				{
					float num11 = (float)global::System.Math.Floor((float)num + -1f);
					num10 = ((num11 == num11) ? ((!(num11 < 2.1474836E+09f)) ? int.MaxValue : ((num11 > -2.1474836E+09f) ? ((int)num11) : int.MinValue)) : 0);
				}
				if (num10 > ((maxPyramidSize >= 6) ? 6 : maxPyramidSize))
				{
					num12 = ((maxPyramidSize >= 6) ? 6 : maxPyramidSize);
				}
				else if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
				{
					num12 = int.MinValue;
				}
				else
				{
					float num13 = (float)global::System.Math.Floor((float)num + -1f);
					num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
				}
			}
			else
			{
				num12 = 1;
			}
			if (num12 >= 2)
			{
				global::UnityEngine.Rendering.RTHandle source2 = blurMipDown2[0];
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
				renderTextureDescriptor3.width = (((int)((uint)renderTextureDescriptor2.width >> 1 << 1) >> 1 <= 1) ? 1 : ((int)((uint)renderTextureDescriptor2.width >> 1 << 1) >> 1));
				renderTextureDescriptor3.height = (((int)((uint)renderTextureDescriptor2.height >> 1 << 1) >> 1 <= 1) ? 1 : ((int)((uint)renderTextureDescriptor2.height >> 1 << 1) >> 1));
				global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = renderTextureDescriptor3;
				int num14 = (((int)((uint)renderTextureDescriptor2.width >> 1 << 1) >> 1 <= 1) ? 1 : ((int)((uint)renderTextureDescriptor2.width >> 1 << 1) >> 1));
				int num15 = (((int)((uint)renderTextureDescriptor2.height >> 1 << 1) >> 1 <= 1) ? 1 : ((int)((uint)renderTextureDescriptor2.height >> 1 << 1) >> 1));
				int num16 = num14;
				global::UnityEngine.RenderTextureDescriptor descriptor = renderTextureDescriptor4;
				long num17 = 0L;
				long num18 = 2L;
				while (true)
				{
					global::UnityEngine.Rendering.RTHandle[] blurMipDown3 = rtHandles.BlurMipDown;
					if ((uint)(num18 + -1L) >= (uint)blurMipDown3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Rendering.RTHandle[] blurMipUp2 = rtHandles.BlurMipUp;
					if (blurMipUp2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					string[] mipDownNames = _mipDownNames;
					if ((uint)(num18 + -1L) >= (uint)mipDownNames.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool flag3 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: mipDownNames[(nint)(num17 + 1L)], descriptor: (global::UnityEngine.RenderTextureDescriptor)descriptor, handle: ref blurMipDown3[(nint)(num17 + 1L)], filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
					string[] mipUpNames2 = _mipUpNames;
					if ((uint)(num18 + -1L) >= (uint)mipUpNames2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num18 + -1L) >= (uint)blurMipUp2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					bool flag4 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(name: mipUpNames2[(nint)(num17 + 1L)], handle: ref blurMipUp2[(nint)(num17 + 1L)], descriptor: in descriptor, filterMode: global::UnityEngine.FilterMode.Bilinear, wrapMode: global::UnityEngine.TextureWrapMode.Clamp);
					MysekaiBlitter.Blit(cmd, source2, blurMipDown3[(nint)(num17 + 1L)], material, 1);
					int num19;
					if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
					{
						num19 = int.MinValue;
					}
					else
					{
						float num20 = (float)global::System.Math.Floor((float)num + -1f);
						num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
					}
					long num23;
					if (num19 >= 1)
					{
						int num21;
						if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
						{
							num21 = int.MinValue;
						}
						else
						{
							float num22 = (float)global::System.Math.Floor((float)num + -1f);
							num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
						}
						if (num21 > ((maxPyramidSize >= 6) ? 6 : maxPyramidSize))
						{
							num23 = ((maxPyramidSize >= 6) ? 6L : ((uint)maxPyramidSize));
						}
						else if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
						{
							num23 = 2147483648L;
						}
						else
						{
							float num24 = (float)global::System.Math.Floor((float)num + -1f);
							num23 = (uint)((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
						}
					}
					else
					{
						num23 = 1L;
					}
					if (num23 == num18)
					{
						break;
					}
					int num25 = (int)((uint)num15 >> 1 << 1) >> 1;
					int num26 = (int)((uint)num16 >> 1 << 1) >> 1;
					source2 = blurMipDown3[(nint)(num17 + 1L)];
					rtHandles = _rtHandles;
					if (rtHandles == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor5 = renderTextureDescriptor2;
					renderTextureDescriptor5.width = ((num26 <= 1) ? 1 : num26);
					renderTextureDescriptor5.height = ((num25 <= 1) ? 1 : num25);
					long num27 = num18 + 1L;
					long num28 = num17 + 1L;
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor6 = renderTextureDescriptor5;
					int num29 = ((num26 <= 1) ? 1 : num26);
					num15 = ((num25 <= 1) ? 1 : num25);
					num16 = num29;
					descriptor = renderTextureDescriptor6;
					num17 = num28;
					num18 = num27;
				}
			}
			int num30;
			if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
			{
				num30 = int.MinValue;
			}
			else
			{
				float num31 = (float)global::System.Math.Floor((float)num + -1f);
				num30 = ((num31 == num31) ? ((!(num31 < 2.1474836E+09f)) ? int.MaxValue : ((num31 > -2.1474836E+09f) ? ((int)num31) : int.MinValue)) : 0);
			}
			int num34;
			if (num30 >= 1)
			{
				int num32;
				if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
				{
					num32 = int.MinValue;
				}
				else
				{
					float num33 = (float)global::System.Math.Floor((float)num + -1f);
					num32 = ((num33 == num33) ? ((!(num33 < 2.1474836E+09f)) ? int.MaxValue : ((num33 > -2.1474836E+09f) ? ((int)num33) : int.MinValue)) : 0);
				}
				if (num32 > ((maxPyramidSize >= 6) ? 6 : maxPyramidSize))
				{
					num34 = ((maxPyramidSize >= 6) ? 6 : maxPyramidSize);
				}
				else if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
				{
					num34 = int.MinValue;
				}
				else
				{
					float num35 = (float)global::System.Math.Floor((float)num + -1f);
					num34 = ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0);
				}
			}
			else
			{
				num34 = 1;
			}
			if (num34 + -2 >= 0)
			{
				int num36;
				if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
				{
					num36 = int.MinValue;
				}
				else
				{
					float num37 = (float)global::System.Math.Floor((float)num + -1f);
					num36 = ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0);
				}
				int num40;
				if (num36 >= 1)
				{
					int num38;
					if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
					{
						num38 = int.MinValue;
					}
					else
					{
						float num39 = (float)global::System.Math.Floor((float)num + -1f);
						num38 = ((num39 == num39) ? ((!(num39 < 2.1474836E+09f)) ? int.MaxValue : ((num39 > -2.1474836E+09f) ? ((int)num39) : int.MinValue)) : 0);
					}
					if (num38 > ((maxPyramidSize >= 6) ? 6 : maxPyramidSize))
					{
						num40 = ((maxPyramidSize >= 6) ? 6 : maxPyramidSize);
					}
					else if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
					{
						num40 = int.MinValue;
					}
					else
					{
						float num41 = (float)global::System.Math.Floor((float)num + -1f);
						num40 = ((num41 == num41) ? ((!(num41 < 2.1474836E+09f)) ? int.MaxValue : ((num41 > -2.1474836E+09f) ? ((int)num41) : int.MinValue)) : 0);
					}
				}
				else
				{
					num40 = 1;
				}
				long num42 = (long)(uint)(num40 + -2) + 4L;
				int num43;
				if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
				{
					num43 = int.MinValue;
				}
				else
				{
					float num44 = (float)global::System.Math.Floor((float)num + -1f);
					num43 = ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0);
				}
				int num47;
				if (num43 >= 1)
				{
					int num45;
					if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
					{
						num45 = int.MinValue;
					}
					else
					{
						float num46 = (float)global::System.Math.Floor((float)num + -1f);
						num45 = ((num46 == num46) ? ((!(num46 < 2.1474836E+09f)) ? int.MaxValue : ((num46 > -2.1474836E+09f) ? ((int)num46) : int.MinValue)) : 0);
					}
					if (num45 > ((maxPyramidSize >= 6) ? 6 : maxPyramidSize))
					{
						num47 = ((maxPyramidSize >= 6) ? 6 : maxPyramidSize);
					}
					else if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
					{
						num47 = int.MinValue;
					}
					else
					{
						float num48 = (float)global::System.Math.Floor((float)num + -1f);
						num47 = ((num48 == num48) ? ((!(num48 < 2.1474836E+09f)) ? int.MaxValue : ((num48 > -2.1474836E+09f) ? ((int)num48) : int.MinValue)) : 0);
					}
				}
				else
				{
					num47 = 1;
				}
				int num49 = num47 + -1;
				long num50 = num42;
				long num51 = 0L;
				while (true)
				{
					RTHandles rtHandles2 = _rtHandles;
					global::UnityEngine.Rendering.RTHandle rTHandle2;
					global::UnityEngine.Rendering.RTHandle source3;
					global::UnityEngine.Rendering.RTHandle destination;
					if (num51 != 0L)
					{
						global::UnityEngine.Rendering.RTHandle[] blurMipUp3 = rtHandles2.BlurMipUp;
						if ((uint)(num50 + -3L) >= (uint)blurMipUp3.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.RTHandle[] blurMipDown4 = rtHandles2.BlurMipDown;
						if ((uint)(num50 + -4L) >= (uint)blurMipDown4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.RTHandle[] blurMipUp4 = rtHandles2.BlurMipUp;
						if ((uint)(num50 + -4L) >= (uint)blurMipUp4.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						rTHandle2 = blurMipUp3[num49];
						source3 = blurMipDown4[(nint)(num50 + -4L)];
						destination = blurMipUp4[(nint)(num50 + -4L)];
					}
					else
					{
						global::UnityEngine.Rendering.RTHandle[] blurMipDown5 = rtHandles2.BlurMipDown;
						int num52 = blurMipDown5.Length;
						int num53;
						if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
						{
							num53 = int.MinValue;
						}
						else
						{
							float num54 = (float)global::System.Math.Floor((float)num + -1f);
							num53 = ((num54 == num54) ? ((!(num54 < 2.1474836E+09f)) ? int.MaxValue : ((num54 > -2.1474836E+09f) ? ((int)num54) : int.MinValue)) : 0);
						}
						int num57;
						if (num53 >= 1)
						{
							int num55;
							if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
							{
								num55 = int.MinValue;
							}
							else
							{
								float num56 = (float)global::System.Math.Floor((float)num + -1f);
								num55 = ((num56 == num56) ? ((!(num56 < 2.1474836E+09f)) ? int.MaxValue : ((num56 > -2.1474836E+09f) ? ((int)num56) : int.MinValue)) : 0);
							}
							if (num55 > ((maxPyramidSize >= 6) ? 6 : maxPyramidSize))
							{
								num57 = ((maxPyramidSize >= 6) ? 6 : maxPyramidSize);
							}
							else if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
							{
								num57 = int.MinValue;
							}
							else
							{
								float num58 = (float)global::System.Math.Floor((float)num + -1f);
								num57 = ((num58 == num58) ? ((!(num58 < 2.1474836E+09f)) ? int.MaxValue : ((num58 > -2.1474836E+09f) ? ((int)num58) : int.MinValue)) : 0);
							}
						}
						else
						{
							num57 = 1;
						}
						if ((uint)((long)(uint)(num57 + -2) + 1L) >= (uint)num52)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if ((uint)(num50 + -4L) >= (uint)blurMipDown5.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						global::UnityEngine.Rendering.RTHandle[] blurMipUp5 = rtHandles2.BlurMipUp;
						if ((uint)(num50 + -4L) >= (uint)blurMipUp5.Length)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						int num59;
						if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
						{
							num59 = int.MinValue;
						}
						else
						{
							float num60 = (float)global::System.Math.Floor((float)num + -1f);
							num59 = ((num60 == num60) ? ((!(num60 < 2.1474836E+09f)) ? int.MaxValue : ((num60 > -2.1474836E+09f) ? ((int)num60) : int.MinValue)) : 0);
						}
						int num63;
						if (num59 >= 1)
						{
							int num61;
							if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
							{
								num61 = int.MinValue;
							}
							else
							{
								float num62 = (float)global::System.Math.Floor((float)num + -1f);
								num61 = ((num62 == num62) ? ((!(num62 < 2.1474836E+09f)) ? int.MaxValue : ((num62 > -2.1474836E+09f) ? ((int)num62) : int.MinValue)) : 0);
							}
							if (num61 > ((maxPyramidSize >= 6) ? 6 : maxPyramidSize))
							{
								num63 = ((maxPyramidSize >= 6) ? 6 : maxPyramidSize);
							}
							else if ((float)global::System.Math.Floor((float)num + -1f) == float.PositiveInfinity)
							{
								num63 = int.MinValue;
							}
							else
							{
								float num64 = (float)global::System.Math.Floor((float)num + -1f);
								num63 = ((num64 == num64) ? ((!(num64 < 2.1474836E+09f)) ? int.MaxValue : ((num64 > -2.1474836E+09f) ? ((int)num64) : int.MinValue)) : 0);
							}
						}
						else
						{
							num63 = 1;
						}
						rTHandle2 = blurMipDown5[num63 + -1];
						source3 = blurMipDown5[(nint)(num50 + -4L)];
						destination = blurMipUp5[(nint)(num50 + -4L)];
					}
					cmd.SetGlobalTexture(ShaderPropertyIDs.BloomSourceTexLowMip, rTHandle2);
					MysekaiBlitter.Blit(cmd, source3, destination, material, 2);
					if (num50 + -4L <= 0L)
					{
						break;
					}
					num51++;
					num50 += -1L;
					num49 += -1;
				}
			}
			bool value5 = _bloomVolume.brightEnable.value;
			uberMaterial.SetVector(ShaderPropertyIDs.UberBloomEnableStates, new global::UnityEngine.Vector4
			{
				x = ((!value5) ? 0f : 1f)
			});
			global::UnityEngine.Color value6 = _bloomVolume.tint.value;
			float num65 = global::UnityEngine.Mathf.GammaToLinearSpace(value6.r);
			float num66 = global::UnityEngine.Mathf.GammaToLinearSpace(value6.g);
			float num67 = global::UnityEngine.Mathf.GammaToLinearSpace(value6.b);
			float num68 = global::UnityEngine.Rendering.ColorUtils.Luminance(new global::UnityEngine.Color
			{
				r = num65,
				g = num66,
				b = num67,
				a = value6.a
			});
			float y2;
			float z;
			float w;
			if (num68 > 0f)
			{
				y2 = 1f / num68 * num65;
				z = 1f / num68 * num66;
				w = 1f / num68 * num67;
			}
			else
			{
				y2 = 1f;
				z = 1f;
				w = 1f;
			}
			float value7 = _bloomVolume.intensity.value;
			uberMaterial.SetVector(ShaderPropertyIDs.UberBloomParams, new global::UnityEngine.Vector4
			{
				x = value7,
				y = y2,
				z = z,
				w = w
			});
			cmd.SetGlobalTexture(value: _rtHandles.BlurMipUp[0].nameID, nameID: ShaderPropertyIDs.UberBloomTexture);
			uberMaterial.SetFloat(ShaderPropertyIDs.UberBloomRGBM, (!useRGBM) ? 0f : 1f);
			uberMaterial.SetFloat(value: _bloomVolume.overlayStrength.value, nameID: ShaderPropertyIDs.UberBloomOverlayStrength);
			int width2;
			int height;
			MysekaiParticleBloomVolume bloomVolume;
			global::UnityEngine.Texture texture;
			if (_bloomVolume.dirtTexture.value == null)
			{
				global::UnityEngine.Texture2D blackTexture = global::UnityEngine.Texture2D.blackTexture;
				width2 = blackTexture.width;
				height = blackTexture.height;
				bloomVolume = _bloomVolume;
				texture = blackTexture;
			}
			else
			{
				texture = _bloomVolume.dirtTexture.value;
				width2 = texture.width;
				height = texture.height;
				bloomVolume = _bloomVolume;
			}
			float value8 = bloomVolume.dirtIntensity.value;
			float w2;
			float z2;
			float y3;
			float x3;
			if ((float)width2 / (float)height > (float)sourceDesc.width / (float)sourceDesc.height)
			{
				float num69 = (float)sourceDesc.width / (float)sourceDesc.height / ((float)width2 / (float)height);
				float num70 = (1f - (float)sourceDesc.width / (float)sourceDesc.height / ((float)width2 / (float)height)) * 0.5f;
				w2 = 0f;
				z2 = num70;
				y3 = 1f;
				x3 = num69;
			}
			else if ((float)sourceDesc.width / (float)sourceDesc.height > (float)width2 / (float)height)
			{
				float num71 = (float)width2 / (float)height / ((float)sourceDesc.width / (float)sourceDesc.height);
				w2 = (1f - (float)width2 / (float)height / ((float)sourceDesc.width / (float)sourceDesc.height)) * 0.5f;
				z2 = 0f;
				y3 = num71;
				x3 = 1f;
			}
			else
			{
				x3 = 1f;
				y3 = 1f;
				z2 = 0f;
				w2 = 0f;
			}
			uberMaterial.SetVector(ShaderPropertyIDs.UberLensDirtParams, new global::UnityEngine.Vector4
			{
				x = x3,
				y = y3,
				z = z2,
				w = w2
			});
			uberMaterial.SetFloat(ShaderPropertyIDs.UberLensDirtIntensity, value8);
			uberMaterial.SetTexture(ShaderPropertyIDs.UberLensDirtTexture, texture);
			if (_bloomVolume is null)
			{
				throw new global::System.NullReferenceException();
			}
			uberMaterial.EnableKeyword((!(value8 > 0f)) ? "_BLOOM_LQ" : "_BLOOM_LQ_DIRT");
		}
	}
}
