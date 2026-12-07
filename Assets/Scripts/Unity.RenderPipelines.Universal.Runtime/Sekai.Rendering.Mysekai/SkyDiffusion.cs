using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class SkyDiffusion
	{
		private static class ShaderPropertyIDs
		{
			public static readonly int Scatter = global::UnityEngine.Shader.PropertyToID("_Scatter");

			public static readonly int SourceTexLowMip = global::UnityEngine.Shader.PropertyToID("_SourceTexLowMip");

			public static readonly int SkyDiffusionIntensity = global::UnityEngine.Shader.PropertyToID("_SkyDiffusionIntensity");

			public static readonly int SkyDiffusionHueShift = global::UnityEngine.Shader.PropertyToID("_SkyDiffusionHueShift");

			public static readonly int SkyDiffusionSaturation = global::UnityEngine.Shader.PropertyToID("_SkyDiffusionSaturation");

			public static readonly int SkyDiffusionTex = global::UnityEngine.Shader.PropertyToID("_SkyDiffusionTex");

			public static readonly int DiffusionContrast = global::UnityEngine.Shader.PropertyToID("_DiffusionContrast");

			public static readonly int DiffusionBlendMode = global::UnityEngine.Shader.PropertyToID("_DiffusionBlendMode");
		}

		private class RTHandles
		{
			public global::UnityEngine.Rendering.RTHandle[] BlurMipDown;

			public global::UnityEngine.Rendering.RTHandle[] BlurMipUp;
		}

		private const string ShaderKeyword = "_SKY_DIFFUSION";

		private const string ProfilingSamplerName = "Mysekai.SkyDiffusion";

		private const string ShaderName = "Hidden/Mysekai/Diffusion";

		private const string SkyColorDiffusionMipUpPrefix = "_SKY_COLOR_DIFFUSION_MIP_UP_";

		private const string SkyColorDiffusionMipDownPrefix = "_SKY_COLOR_DIFFUSION_MIP_DOWN_";

		private readonly global::UnityEngine.Material _material;

		private readonly int _maxPyramidSize;

		private readonly global::UnityEngine.Rendering.ProfilingSampler _profilingSampler;

		private readonly RTHandles _rtHandles = new RTHandles();

		private MysekaiDiffusionVolume _skyDiffusionVolume;

		private readonly string[] _mipDownNames;

		private readonly string[] _mipUpNames;

		private bool IsActive
		{
			get
			{
				if (_material != null)
				{
					if (!(_skyDiffusionVolume != null))
					{
						return false;
					}
					return _skyDiffusionVolume.IsActive();
				}
				return false;
			}
		}

		public SkyDiffusion(int maxPyramidSize)
		{
			_maxPyramidSize = maxPyramidSize;
			_material = global::UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(global::UnityEngine.Shader.Find("Hidden/Mysekai/Diffusion"));
			_profilingSampler = new global::UnityEngine.Rendering.ProfilingSampler("Mysekai.SkyDiffusion");
			int maxPyramidSize2 = _maxPyramidSize;
			_rtHandles.BlurMipUp = new global::UnityEngine.Rendering.RTHandle[maxPyramidSize2];
			int maxPyramidSize3 = _maxPyramidSize;
			_rtHandles.BlurMipDown = new global::UnityEngine.Rendering.RTHandle[maxPyramidSize3];
			_mipDownNames = (from i in global::System.Linq.Enumerable.Range(0, 8)
				select "_SKY_COLOR_DIFFUSION_MIP_DOWN_" + (int)i).ToArray();
			_mipUpNames = (from i in global::System.Linq.Enumerable.Range(0, 8)
				select "_SKY_COLOR_DIFFUSION_MIP_UP_" + (int)i).ToArray();
		}

		public void Cleanup()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(_material);
			RTHandles rtHandles = _rtHandles;
			if (rtHandles == null)
			{
				return;
			}
			global::UnityEngine.Rendering.RTHandle[] blurMipDown = rtHandles.BlurMipDown;
			if (blurMipDown.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					blurMipDown[(nint)num]?.Release();
					if (num + 1L >= blurMipDown.Length)
					{
						break;
					}
					num++;
				}
			}
			global::UnityEngine.Rendering.RTHandle[] blurMipUp = _rtHandles.BlurMipUp;
			if (blurMipUp.Length < 1)
			{
				return;
			}
			long num2 = 0L;
			while (true)
			{
				blurMipUp[(nint)num2]?.Release();
				if (num2 + 1L >= blurMipUp.Length)
				{
					break;
				}
				num2++;
			}
		}

		public void Render(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.RenderTextureDescriptor sourceDesc, global::UnityEngine.Material uberMaterial)
		{
			_skyDiffusionVolume = global::UnityEngine.Rendering.VolumeManager.instance.stack.GetComponent<MysekaiDiffusionVolume>();
			if (IsActive)
			{
				RenderSkyColorDiffusion(cmd, source, sourceDesc);
				uberMaterial.EnableKeyword("_SKY_DIFFUSION");
				uberMaterial.SetFloat(ShaderPropertyIDs.SkyDiffusionIntensity, _skyDiffusionVolume.intensity.value);
				uberMaterial.SetFloat(ShaderPropertyIDs.DiffusionContrast, _skyDiffusionVolume.contrast.value);
				uberMaterial.SetInt(ShaderPropertyIDs.DiffusionBlendMode, (int)_skyDiffusionVolume.blendMode.value);
				cmd.SetGlobalTexture(ShaderPropertyIDs.SkyDiffusionTex, _rtHandles.BlurMipUp[0]);
			}
			else
			{
				uberMaterial.DisableKeyword("_SKY_DIFFUSION");
			}
		}

		private void RenderSkyColorDiffusion(global::UnityEngine.Rendering.CommandBuffer cmd, global::UnityEngine.Rendering.RTHandle source, global::UnityEngine.RenderTextureDescriptor sourceDesc)
		{
			int value = _skyDiffusionVolume.bufferHeight.value;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor = sourceDesc;
			int width;
			if ((float)sourceDesc.width / (float)sourceDesc.height * (float)value == float.PositiveInfinity)
			{
				width = int.MinValue;
			}
			else
			{
				float num = (float)sourceDesc.width / (float)sourceDesc.height * (float)value;
				width = ((num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0);
			}
			renderTextureDescriptor.width = width;
			renderTextureDescriptor.height = value;
			renderTextureDescriptor.msaaSamples = 1;
			global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor2 = renderTextureDescriptor;
			renderTextureDescriptor2.depthBufferBits = 0;
			double num2 = global::System.Math.Log((float)renderTextureDescriptor2.height, 2.0);
			int value2 = _skyDiffusionVolume.maxIterations.value;
			float value3 = _skyDiffusionVolume.scatter.value;
			global::UnityEngine.Material material = _material;
			int scatter = ShaderPropertyIDs.Scatter;
			float value4;
			if (!(value3 < 0f))
			{
				float num3 = 1f;
				float num4 = value3;
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
				uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				value4 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4)))))) * 0.9f + 0.05f;
			}
			else
			{
				value4 = 0.05f;
			}
			material.SetFloat(scatter, value4);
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
			MysekaiBlitter.Blit(cmd, source, _rtHandles.BlurMipDown[0], _material);
			int num7;
			if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
			{
				num7 = int.MinValue;
			}
			else
			{
				float num8 = (float)global::System.Math.Floor((float)num2 + -1f);
				num7 = ((num8 == num8) ? ((!(num8 < 2.1474836E+09f)) ? int.MaxValue : ((num8 > -2.1474836E+09f) ? ((int)num8) : int.MinValue)) : 0);
			}
			int num11;
			if (num7 >= 1)
			{
				int num9;
				if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num9 = int.MinValue;
				}
				else
				{
					float num10 = (float)global::System.Math.Floor((float)num2 + -1f);
					num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
				}
				if (num9 > value2)
				{
					num11 = value2;
				}
				else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num11 = int.MinValue;
				}
				else
				{
					float num12 = (float)global::System.Math.Floor((float)num2 + -1f);
					num11 = ((num12 == num12) ? ((!(num12 < 2.1474836E+09f)) ? int.MaxValue : ((num12 > -2.1474836E+09f) ? ((int)num12) : int.MinValue)) : 0);
				}
			}
			else
			{
				num11 = 1;
			}
			if (num11 >= 2)
			{
				int width2 = renderTextureDescriptor2.width;
				int num13 = renderTextureDescriptor2.height;
				int num14 = width2;
				long num15 = 0L;
				long num16 = 4L;
				while (true)
				{
					int num17 = (int)((uint)num13 >> 1 << 1) >> 1;
					int num18 = (int)((uint)num14 >> 1 << 1) >> 1;
					global::UnityEngine.Rendering.RTHandle[] blurMipDown2 = _rtHandles.BlurMipDown;
					if (blurMipDown2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					string[] mipDownNames = _mipDownNames;
					if ((uint)(num16 + -3L) >= (uint)mipDownNames.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string name = mipDownNames[(nint)(num15 + 1L)];
					if ((uint)(num16 + -3L) >= (uint)blurMipDown2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor3 = renderTextureDescriptor2;
					renderTextureDescriptor3.width = ((num18 <= 1) ? 1 : num18);
					renderTextureDescriptor3.height = ((num17 <= 1) ? 1 : num17);
					bool flag3 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref blurMipDown2[(nint)(num15 + 1L)], (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor3, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name);
					global::UnityEngine.Rendering.RTHandle[] blurMipUp2 = _rtHandles.BlurMipUp;
					if (blurMipUp2 == null)
					{
						throw new global::System.NullReferenceException();
					}
					string[] mipUpNames2 = _mipUpNames;
					if ((uint)(num16 + -3L) >= (uint)mipUpNames2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num16 + -3L) >= (uint)blurMipUp2.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					string name2 = mipUpNames2[(nint)(num15 + 1L)];
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor4 = renderTextureDescriptor2;
					renderTextureDescriptor4.width = ((num18 <= 1) ? 1 : num18);
					renderTextureDescriptor4.height = ((num17 <= 1) ? 1 : num17);
					bool flag4 = global::UnityEngine.Rendering.Universal.RenderingUtils.ReAllocateIfNeeded(ref blurMipUp2[(nint)(num15 + 1L)], (global::UnityEngine.RenderTextureDescriptor)renderTextureDescriptor4, global::UnityEngine.FilterMode.Bilinear, global::UnityEngine.TextureWrapMode.Clamp, isShadowMap: false, 1, 0f, name2);
					global::UnityEngine.Rendering.RTHandle[] blurMipDown3 = _rtHandles.BlurMipDown;
					int num19 = blurMipDown3.Length;
					if ((uint)(num16 + -4L) >= (uint)num19)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num16 + -3L) >= (uint)num19)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					MysekaiBlitter.Blit(cmd, blurMipDown3[(nint)(num16 + -4L)], blurMipDown3[(nint)(num15 + 1L)], _material, 1);
					global::UnityEngine.RenderTextureDescriptor renderTextureDescriptor5 = renderTextureDescriptor2;
					renderTextureDescriptor5.width = ((num18 <= 1) ? 1 : num18);
					renderTextureDescriptor5.height = ((num17 <= 1) ? 1 : num17);
					long num20 = num16 + -2L;
					int num21;
					if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
					{
						num21 = int.MinValue;
					}
					else
					{
						float num22 = (float)global::System.Math.Floor((float)num2 + -1f);
						num21 = ((num22 == num22) ? ((!(num22 < 2.1474836E+09f)) ? int.MaxValue : ((num22 > -2.1474836E+09f) ? ((int)num22) : int.MinValue)) : 0);
					}
					long num25;
					if (num21 >= 1)
					{
						int num23;
						if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num23 = int.MinValue;
						}
						else
						{
							float num24 = (float)global::System.Math.Floor((float)num2 + -1f);
							num23 = ((num24 == num24) ? ((!(num24 < 2.1474836E+09f)) ? int.MaxValue : ((num24 > -2.1474836E+09f) ? ((int)num24) : int.MinValue)) : 0);
						}
						if (num23 > value2)
						{
							num25 = (uint)value2;
						}
						else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num25 = 2147483648L;
						}
						else
						{
							float num26 = (float)global::System.Math.Floor((float)num2 + -1f);
							num25 = (uint)((num26 == num26) ? ((!(num26 < 2.1474836E+09f)) ? int.MaxValue : ((num26 > -2.1474836E+09f) ? ((int)num26) : int.MinValue)) : 0);
						}
					}
					else
					{
						num25 = 1L;
					}
					if (num20 == num25)
					{
						break;
					}
					long num27 = num16 + 1L;
					long num28 = num15 + 1L;
					int num29 = ((num18 <= 1) ? 1 : num18);
					int num30 = ((num17 <= 1) ? 1 : num17);
					renderTextureDescriptor2 = renderTextureDescriptor5;
					num13 = num30;
					num14 = num29;
					num15 = num28;
					num16 = num27;
				}
			}
			int num31;
			if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
			{
				num31 = int.MinValue;
			}
			else
			{
				float num32 = (float)global::System.Math.Floor((float)num2 + -1f);
				num31 = ((num32 == num32) ? ((!(num32 < 2.1474836E+09f)) ? int.MaxValue : ((num32 > -2.1474836E+09f) ? ((int)num32) : int.MinValue)) : 0);
			}
			int num35;
			if (num31 >= 1)
			{
				int num33;
				if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num33 = int.MinValue;
				}
				else
				{
					float num34 = (float)global::System.Math.Floor((float)num2 + -1f);
					num33 = ((num34 == num34) ? ((!(num34 < 2.1474836E+09f)) ? int.MaxValue : ((num34 > -2.1474836E+09f) ? ((int)num34) : int.MinValue)) : 0);
				}
				if (num33 > value2)
				{
					num35 = value2;
				}
				else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num35 = int.MinValue;
				}
				else
				{
					float num36 = (float)global::System.Math.Floor((float)num2 + -1f);
					num35 = ((num36 == num36) ? ((!(num36 < 2.1474836E+09f)) ? int.MaxValue : ((num36 > -2.1474836E+09f) ? ((int)num36) : int.MinValue)) : 0);
				}
			}
			else
			{
				num35 = 1;
			}
			if (num35 + -2 < 0)
			{
				return;
			}
			int num37;
			if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
			{
				num37 = int.MinValue;
			}
			else
			{
				float num38 = (float)global::System.Math.Floor((float)num2 + -1f);
				num37 = ((num38 == num38) ? ((!(num38 < 2.1474836E+09f)) ? int.MaxValue : ((num38 > -2.1474836E+09f) ? ((int)num38) : int.MinValue)) : 0);
			}
			int num41;
			if (num37 >= 1)
			{
				int num39;
				if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num39 = int.MinValue;
				}
				else
				{
					float num40 = (float)global::System.Math.Floor((float)num2 + -1f);
					num39 = ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0);
				}
				if (num39 > value2)
				{
					num41 = value2;
				}
				else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num41 = int.MinValue;
				}
				else
				{
					float num42 = (float)global::System.Math.Floor((float)num2 + -1f);
					num41 = ((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0);
				}
			}
			else
			{
				num41 = 1;
			}
			long num43 = (long)(uint)(num41 + -2) + 4L;
			int num44;
			if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
			{
				num44 = int.MinValue;
			}
			else
			{
				float num45 = (float)global::System.Math.Floor((float)num2 + -1f);
				num44 = ((num45 == num45) ? ((!(num45 < 2.1474836E+09f)) ? int.MaxValue : ((num45 > -2.1474836E+09f) ? ((int)num45) : int.MinValue)) : 0);
			}
			int num48;
			if (num44 >= 1)
			{
				int num46;
				if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num46 = int.MinValue;
				}
				else
				{
					float num47 = (float)global::System.Math.Floor((float)num2 + -1f);
					num46 = ((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0);
				}
				if (num46 > value2)
				{
					num48 = value2;
				}
				else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
				{
					num48 = int.MinValue;
				}
				else
				{
					float num49 = (float)global::System.Math.Floor((float)num2 + -1f);
					num48 = ((num49 == num49) ? ((!(num49 < 2.1474836E+09f)) ? int.MaxValue : ((num49 > -2.1474836E+09f) ? ((int)num49) : int.MinValue)) : 0);
				}
			}
			else
			{
				num48 = 1;
			}
			int num50 = num48 + -1;
			long num51 = num43;
			long num52 = 0L;
			while (true)
			{
				RTHandles rtHandles = _rtHandles;
				global::UnityEngine.Rendering.RTHandle rTHandle;
				global::UnityEngine.Rendering.RTHandle source2;
				global::UnityEngine.Rendering.RTHandle destination;
				if (num52 != 0L)
				{
					global::UnityEngine.Rendering.RTHandle[] blurMipUp3 = rtHandles.BlurMipUp;
					if ((uint)(num51 + -3L) >= (uint)blurMipUp3.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Rendering.RTHandle[] blurMipDown4 = rtHandles.BlurMipDown;
					if ((uint)(num51 + -4L) >= (uint)blurMipDown4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Rendering.RTHandle[] blurMipUp4 = rtHandles.BlurMipUp;
					if ((uint)(num51 + -4L) >= (uint)blurMipUp4.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					rTHandle = blurMipUp3[num50];
					source2 = blurMipDown4[(nint)(num51 + -4L)];
					destination = blurMipUp4[(nint)(num51 + -4L)];
				}
				else
				{
					global::UnityEngine.Rendering.RTHandle[] blurMipDown5 = rtHandles.BlurMipDown;
					int num53 = blurMipDown5.Length;
					int num54;
					if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
					{
						num54 = int.MinValue;
					}
					else
					{
						float num55 = (float)global::System.Math.Floor((float)num2 + -1f);
						num54 = ((num55 == num55) ? ((!(num55 < 2.1474836E+09f)) ? int.MaxValue : ((num55 > -2.1474836E+09f) ? ((int)num55) : int.MinValue)) : 0);
					}
					int num58;
					if (num54 >= 1)
					{
						int num56;
						if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num56 = int.MinValue;
						}
						else
						{
							float num57 = (float)global::System.Math.Floor((float)num2 + -1f);
							num56 = ((num57 == num57) ? ((!(num57 < 2.1474836E+09f)) ? int.MaxValue : ((num57 > -2.1474836E+09f) ? ((int)num57) : int.MinValue)) : 0);
						}
						if (num56 > value2)
						{
							num58 = value2;
						}
						else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num58 = int.MinValue;
						}
						else
						{
							float num59 = (float)global::System.Math.Floor((float)num2 + -1f);
							num58 = ((num59 == num59) ? ((!(num59 < 2.1474836E+09f)) ? int.MaxValue : ((num59 > -2.1474836E+09f) ? ((int)num59) : int.MinValue)) : 0);
						}
					}
					else
					{
						num58 = 1;
					}
					if ((uint)((long)(uint)(num58 + -2) + 1L) >= (uint)num53)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if ((uint)(num51 + -4L) >= (uint)blurMipDown5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					global::UnityEngine.Rendering.RTHandle[] blurMipUp5 = rtHandles.BlurMipUp;
					if ((uint)(num51 + -4L) >= (uint)blurMipUp5.Length)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					int num60;
					if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
					{
						num60 = int.MinValue;
					}
					else
					{
						float num61 = (float)global::System.Math.Floor((float)num2 + -1f);
						num60 = ((num61 == num61) ? ((!(num61 < 2.1474836E+09f)) ? int.MaxValue : ((num61 > -2.1474836E+09f) ? ((int)num61) : int.MinValue)) : 0);
					}
					int num64;
					if (num60 >= 1)
					{
						int num62;
						if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num62 = int.MinValue;
						}
						else
						{
							float num63 = (float)global::System.Math.Floor((float)num2 + -1f);
							num62 = ((num63 == num63) ? ((!(num63 < 2.1474836E+09f)) ? int.MaxValue : ((num63 > -2.1474836E+09f) ? ((int)num63) : int.MinValue)) : 0);
						}
						if (num62 > value2)
						{
							num64 = value2;
						}
						else if ((float)global::System.Math.Floor((float)num2 + -1f) == float.PositiveInfinity)
						{
							num64 = int.MinValue;
						}
						else
						{
							float num65 = (float)global::System.Math.Floor((float)num2 + -1f);
							num64 = ((num65 == num65) ? ((!(num65 < 2.1474836E+09f)) ? int.MaxValue : ((num65 > -2.1474836E+09f) ? ((int)num65) : int.MinValue)) : 0);
						}
					}
					else
					{
						num64 = 1;
					}
					rTHandle = blurMipDown5[num64 + -1];
					source2 = blurMipDown5[(nint)(num51 + -4L)];
					destination = blurMipUp5[(nint)(num51 + -4L)];
				}
				cmd.SetGlobalTexture(ShaderPropertyIDs.SourceTexLowMip, rTHandle);
				MysekaiBlitter.Blit(cmd, source2, destination, _material, 2);
				if (num51 + -4L <= 0L)
				{
					break;
				}
				num52++;
				num51 += -1L;
				num50 += -1;
			}
		}
	}
}
