using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Coffee.UIParticleExtensions;
using UnityEngine;

namespace Coffee.UIExtensions
{
	internal static class UIParticleUpdater
	{
		private static readonly global::System.Collections.Generic.List<global::Coffee.UIExtensions.UIParticle> s_ActiveParticles = new global::System.Collections.Generic.List<global::Coffee.UIExtensions.UIParticle>();

		private static global::UnityEngine.MaterialPropertyBlock s_Mpb;

		private static global::UnityEngine.ParticleSystem.Particle[] s_Particles = new global::UnityEngine.ParticleSystem.Particle[2048];

		private static int frameCount = 0;

		public static void Register(UIParticle particle)
		{
			if ((bool)particle)
			{
				s_ActiveParticles.Add(particle);
			}
		}

		public static void Unregister(UIParticle particle)
		{
			if ((bool)particle)
			{
				s_ActiveParticles.Remove(particle);
			}
		}

		[global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute]
		private static void InitializeOnLoad()
		{
			global::Coffee.UIParticleExtensions.MeshHelper.Init();
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Coffee.UIParticleExtensions.MeshPool).TypeHandle);
			global::Coffee.UIParticleExtensions.CombineInstanceArrayPool.Init();
			global::UnityEngine.Canvas.willRenderCanvases -= Refresh;
			global::UnityEngine.Canvas.willRenderCanvases += Refresh;
		}

		private static void Refresh()
		{
			if (frameCount == global::UnityEngine.Time.frameCount)
			{
				return;
			}
			frameCount = global::UnityEngine.Time.frameCount;
			for (int num = 0; num < s_ActiveParticles.Count; num++)
			{
				try
				{
					Refresh(s_ActiveParticles[num]);
				}
				catch (global::System.Exception exception)
				{
					global::UnityEngine.Debug.LogException(exception);
				}
			}
		}

		private static void Refresh(UIParticle particle)
		{
			if ((bool)particle && (bool)particle.bakedMesh && (bool)particle.canvas && (bool)particle.canvasRenderer)
			{
				ModifyScale(particle);
				BakeMesh(particle);
				particle.canvasRenderer.SetMesh(particle.bakedMesh);
				particle.UpdateMaterialProperties();
			}
		}

		private static void ModifyScale(UIParticle particle)
		{
			if (!particle.ignoreCanvasScaler || !particle.canvas)
			{
				return;
			}
			global::UnityEngine.Vector3 localScale = particle.canvas.rootCanvas.transform.localScale;
			float epsilon = global::UnityEngine.Mathf.Epsilon;
			global::UnityEngine.Transform transform = particle.transform;
			global::UnityEngine.Vector3 localScale2 = transform.localScale;
			float epsilon2 = global::UnityEngine.Mathf.Epsilon;
			float x = localScale2.x;
			float num = global::System.Math.Abs(0f - localScale.x);
			float num2 = global::System.Math.Abs(localScale.x);
			float num3 = 0f;
			float num4 = num2;
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
			uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			float num12;
			if (((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 & num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num6)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : ((!(num4 > num3)) ? num3 : num4)))))) * 1E-06f > epsilon * 8f)
			{
				float num7 = global::System.Math.Abs(localScale.x);
				float num8 = 0f;
				float num9 = num7;
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
				uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				num12 = ((num9 == num8) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 & num11)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num11)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num10)) : ((!(num9 > num8)) ? num8 : num9)))))) * 1E-06f;
			}
			else
			{
				num12 = epsilon * 8f;
			}
			float num13 = x - ((!(num < num12)) ? (1f / localScale.x) : 1f);
			float x2 = localScale2.x;
			float num14 = global::System.Math.Abs(0f - localScale.x);
			float num15 = global::System.Math.Abs(localScale.x);
			float num16 = 0f;
			float num17 = num15;
			uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
			uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
			float num25;
			if (((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 & num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num19)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num18)) : ((!(num17 > num16)) ? num16 : num17)))))) * 1E-06f > epsilon * 8f)
			{
				float num20 = global::System.Math.Abs(localScale.x);
				float num21 = 0f;
				float num22 = num20;
				uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
				uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
				num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 & num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num24)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num23)) : ((!(num22 > num21)) ? num21 : num22)))))) * 1E-06f;
			}
			else
			{
				num25 = epsilon * 8f;
			}
			float num26 = num13 * (x2 - ((!(num14 < num25)) ? (1f / localScale.x) : 1f));
			float y = localScale2.y;
			float num27 = global::System.Math.Abs(0f - localScale.y);
			float num28 = global::System.Math.Abs(localScale.y);
			float num29 = 0f;
			float num30 = num28;
			uint num31 = (uint)global::System.BitConverter.SingleToInt32Bits(num30);
			uint num32 = (uint)global::System.BitConverter.SingleToInt32Bits(num29);
			float num38;
			if (((num30 == num29) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 & num32)) : (((num31 & 0x7FFFFFFF) > 2139095040 && (num31 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : (((num32 & 0x7FFFFFFF) > 2139095040 && (num32 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : (((num31 & 0x7FFFFFFF) > 2139095040) ? (((num32 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num31 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num32)) : (((num32 & 0x7FFFFFFF) > 2139095040) ? (((num31 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num32 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num31)) : ((!(num30 > num29)) ? num29 : num30)))))) * 1E-06f > epsilon * 8f)
			{
				float num33 = global::System.Math.Abs(localScale.y);
				float num34 = 0f;
				float num35 = num33;
				uint num36 = (uint)global::System.BitConverter.SingleToInt32Bits(num35);
				uint num37 = (uint)global::System.BitConverter.SingleToInt32Bits(num34);
				num38 = ((num35 == num34) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 & num37)) : (((num36 & 0x7FFFFFFF) > 2139095040 && (num36 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : (((num37 & 0x7FFFFFFF) > 2139095040 && (num37 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : (((num36 & 0x7FFFFFFF) > 2139095040) ? (((num37 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num36 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num37)) : (((num37 & 0x7FFFFFFF) > 2139095040) ? (((num36 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num37 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num36)) : ((!(num35 > num34)) ? num34 : num35)))))) * 1E-06f;
			}
			else
			{
				num38 = epsilon * 8f;
			}
			float num39 = y - ((!(num27 < num38)) ? (1f / localScale.y) : 1f);
			float y2 = localScale2.y;
			float num40 = global::System.Math.Abs(0f - localScale.y);
			float num41 = global::System.Math.Abs(localScale.y);
			float num42 = 0f;
			float num43 = num41;
			uint num44 = (uint)global::System.BitConverter.SingleToInt32Bits(num43);
			uint num45 = (uint)global::System.BitConverter.SingleToInt32Bits(num42);
			float num51;
			if (((num43 == num42) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 & num45)) : (((num44 & 0x7FFFFFFF) > 2139095040 && (num44 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : (((num45 & 0x7FFFFFFF) > 2139095040 && (num45 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : (((num44 & 0x7FFFFFFF) > 2139095040) ? (((num45 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num44 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num45)) : (((num45 & 0x7FFFFFFF) > 2139095040) ? (((num44 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num45 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num44)) : ((!(num43 > num42)) ? num42 : num43)))))) * 1E-06f > epsilon * 8f)
			{
				float num46 = global::System.Math.Abs(localScale.y);
				float num47 = 0f;
				float num48 = num46;
				uint num49 = (uint)global::System.BitConverter.SingleToInt32Bits(num48);
				uint num50 = (uint)global::System.BitConverter.SingleToInt32Bits(num47);
				num51 = ((num48 == num47) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 & num50)) : (((num49 & 0x7FFFFFFF) > 2139095040 && (num49 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : (((num50 & 0x7FFFFFFF) > 2139095040 && (num50 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : (((num49 & 0x7FFFFFFF) > 2139095040) ? (((num50 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num49 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num50)) : (((num50 & 0x7FFFFFFF) > 2139095040) ? (((num49 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num50 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num49)) : ((!(num48 > num47)) ? num47 : num48)))))) * 1E-06f;
			}
			else
			{
				num51 = epsilon * 8f;
			}
			float num52 = num26 + num39 * (y2 - ((!(num40 < num51)) ? (1f / localScale.y) : 1f));
			float z = localScale2.z;
			float num53 = global::System.Math.Abs(0f - localScale.z);
			float num54 = global::System.Math.Abs(localScale.z);
			float num55 = 0f;
			float num56 = num54;
			uint num57 = (uint)global::System.BitConverter.SingleToInt32Bits(num56);
			uint num58 = (uint)global::System.BitConverter.SingleToInt32Bits(num55);
			float num64;
			if (((num56 == num55) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 & num58)) : (((num57 & 0x7FFFFFFF) > 2139095040 && (num57 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : (((num58 & 0x7FFFFFFF) > 2139095040 && (num58 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : (((num57 & 0x7FFFFFFF) > 2139095040) ? (((num58 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num57 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num58)) : (((num58 & 0x7FFFFFFF) > 2139095040) ? (((num57 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num58 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num57)) : ((!(num56 > num55)) ? num55 : num56)))))) * 1E-06f > epsilon * 8f)
			{
				float num59 = global::System.Math.Abs(localScale.z);
				float num60 = 0f;
				float num61 = num59;
				uint num62 = (uint)global::System.BitConverter.SingleToInt32Bits(num61);
				uint num63 = (uint)global::System.BitConverter.SingleToInt32Bits(num60);
				num64 = ((num61 == num60) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 & num63)) : (((num62 & 0x7FFFFFFF) > 2139095040 && (num62 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : (((num63 & 0x7FFFFFFF) > 2139095040 && (num63 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : (((num62 & 0x7FFFFFFF) > 2139095040) ? (((num63 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num62 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num63)) : (((num63 & 0x7FFFFFFF) > 2139095040) ? (((num62 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num63 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num62)) : ((!(num61 > num60)) ? num60 : num61)))))) * 1E-06f;
			}
			else
			{
				num64 = epsilon * 8f;
			}
			float num65 = z - ((!(num53 < num64)) ? (1f / localScale.z) : 1f);
			float z2 = localScale2.z;
			float num66 = global::System.Math.Abs(0f - localScale.z);
			float num67 = global::System.Math.Abs(localScale.z);
			float num68 = 0f;
			float num69 = num67;
			uint num70 = (uint)global::System.BitConverter.SingleToInt32Bits(num69);
			uint num71 = (uint)global::System.BitConverter.SingleToInt32Bits(num68);
			float num77;
			if (((num69 == num68) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 & num71)) : (((num70 & 0x7FFFFFFF) > 2139095040 && (num70 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : (((num71 & 0x7FFFFFFF) > 2139095040 && (num71 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : (((num70 & 0x7FFFFFFF) > 2139095040) ? (((num71 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num70 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num71)) : (((num71 & 0x7FFFFFFF) > 2139095040) ? (((num70 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num71 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num70)) : ((!(num69 > num68)) ? num68 : num69)))))) * 1E-06f > epsilon * 8f)
			{
				float num72 = global::System.Math.Abs(localScale.z);
				float num73 = 0f;
				float num74 = num72;
				uint num75 = (uint)global::System.BitConverter.SingleToInt32Bits(num74);
				uint num76 = (uint)global::System.BitConverter.SingleToInt32Bits(num73);
				num77 = ((num74 == num73) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 & num76)) : (((num75 & 0x7FFFFFFF) > 2139095040 && (num75 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : (((num76 & 0x7FFFFFFF) > 2139095040 && (num76 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : (((num75 & 0x7FFFFFFF) > 2139095040) ? (((num76 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num75 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num76)) : (((num76 & 0x7FFFFFFF) > 2139095040) ? (((num75 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num76 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num75)) : ((!(num74 > num73)) ? num73 : num74)))))) * 1E-06f;
			}
			else
			{
				num77 = epsilon * 8f;
			}
			float num78 = global::System.Math.Abs(-(num52 + num65 * (z2 - ((!(num66 < num77)) ? (1f / localScale.z) : 1f))));
			float x3 = localScale2.x;
			float num79 = global::System.Math.Abs(0f - localScale.x);
			float num80 = global::System.Math.Abs(localScale.x);
			float num81 = 0f;
			float num82 = num80;
			uint num83 = (uint)global::System.BitConverter.SingleToInt32Bits(num82);
			uint num84 = (uint)global::System.BitConverter.SingleToInt32Bits(num81);
			float num90;
			if (((num82 == num81) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 & num84)) : (((num83 & 0x7FFFFFFF) > 2139095040 && (num83 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : (((num84 & 0x7FFFFFFF) > 2139095040 && (num84 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : (((num83 & 0x7FFFFFFF) > 2139095040) ? (((num84 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num83 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num84)) : (((num84 & 0x7FFFFFFF) > 2139095040) ? (((num83 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num84 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num83)) : ((!(num82 > num81)) ? num81 : num82)))))) * 1E-06f > epsilon * 8f)
			{
				float num85 = global::System.Math.Abs(localScale.x);
				float num86 = 0f;
				float num87 = num85;
				uint num88 = (uint)global::System.BitConverter.SingleToInt32Bits(num87);
				uint num89 = (uint)global::System.BitConverter.SingleToInt32Bits(num86);
				num90 = ((num87 == num86) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 & num89)) : (((num88 & 0x7FFFFFFF) > 2139095040 && (num88 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : (((num89 & 0x7FFFFFFF) > 2139095040 && (num89 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : (((num88 & 0x7FFFFFFF) > 2139095040) ? (((num89 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num88 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num89)) : (((num89 & 0x7FFFFFFF) > 2139095040) ? (((num88 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num89 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num88)) : ((!(num87 > num86)) ? num86 : num87)))))) * 1E-06f;
			}
			else
			{
				num90 = epsilon * 8f;
			}
			float num91 = x3 - ((!(num79 < num90)) ? (1f / localScale.x) : 1f);
			float x4 = localScale2.x;
			float num92 = global::System.Math.Abs(0f - localScale.x);
			float num93 = global::System.Math.Abs(localScale.x);
			float num94 = 0f;
			float num95 = num93;
			uint num96 = (uint)global::System.BitConverter.SingleToInt32Bits(num95);
			uint num97 = (uint)global::System.BitConverter.SingleToInt32Bits(num94);
			float num103;
			if (((num95 == num94) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 & num97)) : (((num96 & 0x7FFFFFFF) > 2139095040 && (num96 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : (((num97 & 0x7FFFFFFF) > 2139095040 && (num97 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : (((num96 & 0x7FFFFFFF) > 2139095040) ? (((num97 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num96 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num97)) : (((num97 & 0x7FFFFFFF) > 2139095040) ? (((num96 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num97 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num96)) : ((!(num95 > num94)) ? num94 : num95)))))) * 1E-06f > epsilon * 8f)
			{
				float num98 = global::System.Math.Abs(localScale.x);
				float num99 = 0f;
				float num100 = num98;
				uint num101 = (uint)global::System.BitConverter.SingleToInt32Bits(num100);
				uint num102 = (uint)global::System.BitConverter.SingleToInt32Bits(num99);
				num103 = ((num100 == num99) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 & num102)) : (((num101 & 0x7FFFFFFF) > 2139095040 && (num101 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : (((num102 & 0x7FFFFFFF) > 2139095040 && (num102 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : (((num101 & 0x7FFFFFFF) > 2139095040) ? (((num102 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num101 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num102)) : (((num102 & 0x7FFFFFFF) > 2139095040) ? (((num101 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num102 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num101)) : ((!(num100 > num99)) ? num99 : num100)))))) * 1E-06f;
			}
			else
			{
				num103 = epsilon * 8f;
			}
			float num104 = num91 * (x4 - ((!(num92 < num103)) ? (1f / localScale.x) : 1f));
			float y3 = localScale2.y;
			float num105 = global::System.Math.Abs(0f - localScale.y);
			float num106 = global::System.Math.Abs(localScale.y);
			float num107 = 0f;
			float num108 = num106;
			uint num109 = (uint)global::System.BitConverter.SingleToInt32Bits(num108);
			uint num110 = (uint)global::System.BitConverter.SingleToInt32Bits(num107);
			float num116;
			if (((num108 == num107) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 & num110)) : (((num109 & 0x7FFFFFFF) > 2139095040 && (num109 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : (((num110 & 0x7FFFFFFF) > 2139095040 && (num110 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : (((num109 & 0x7FFFFFFF) > 2139095040) ? (((num110 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num109 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num110)) : (((num110 & 0x7FFFFFFF) > 2139095040) ? (((num109 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num110 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num109)) : ((!(num108 > num107)) ? num107 : num108)))))) * 1E-06f > epsilon * 8f)
			{
				float num111 = global::System.Math.Abs(localScale.y);
				float num112 = 0f;
				float num113 = num111;
				uint num114 = (uint)global::System.BitConverter.SingleToInt32Bits(num113);
				uint num115 = (uint)global::System.BitConverter.SingleToInt32Bits(num112);
				num116 = ((num113 == num112) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 & num115)) : (((num114 & 0x7FFFFFFF) > 2139095040 && (num114 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : (((num115 & 0x7FFFFFFF) > 2139095040 && (num115 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : (((num114 & 0x7FFFFFFF) > 2139095040) ? (((num115 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num114 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num115)) : (((num115 & 0x7FFFFFFF) > 2139095040) ? (((num114 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num115 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num114)) : ((!(num113 > num112)) ? num112 : num113)))))) * 1E-06f;
			}
			else
			{
				num116 = epsilon * 8f;
			}
			float num117 = y3 - ((!(num105 < num116)) ? (1f / localScale.y) : 1f);
			float y4 = localScale2.y;
			float num118 = global::System.Math.Abs(0f - localScale.y);
			float num119 = global::System.Math.Abs(localScale.y);
			float num120 = 0f;
			float num121 = num119;
			uint num122 = (uint)global::System.BitConverter.SingleToInt32Bits(num121);
			uint num123 = (uint)global::System.BitConverter.SingleToInt32Bits(num120);
			float num129;
			if (((num121 == num120) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 & num123)) : (((num122 & 0x7FFFFFFF) > 2139095040 && (num122 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : (((num123 & 0x7FFFFFFF) > 2139095040 && (num123 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : (((num122 & 0x7FFFFFFF) > 2139095040) ? (((num123 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num122 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num123)) : (((num123 & 0x7FFFFFFF) > 2139095040) ? (((num122 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num123 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num122)) : ((!(num121 > num120)) ? num120 : num121)))))) * 1E-06f > epsilon * 8f)
			{
				float num124 = global::System.Math.Abs(localScale.y);
				float num125 = 0f;
				float num126 = num124;
				uint num127 = (uint)global::System.BitConverter.SingleToInt32Bits(num126);
				uint num128 = (uint)global::System.BitConverter.SingleToInt32Bits(num125);
				num129 = ((num126 == num125) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 & num128)) : (((num127 & 0x7FFFFFFF) > 2139095040 && (num127 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : (((num128 & 0x7FFFFFFF) > 2139095040 && (num128 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num128 | 0x400000)) : (((num127 & 0x7FFFFFFF) > 2139095040) ? (((num128 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num127 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num128)) : (((num128 & 0x7FFFFFFF) > 2139095040) ? (((num127 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num128 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num127)) : ((!(num126 > num125)) ? num125 : num126)))))) * 1E-06f;
			}
			else
			{
				num129 = epsilon * 8f;
			}
			float num130 = num104 + num117 * (y4 - ((!(num118 < num129)) ? (1f / localScale.y) : 1f));
			float z3 = localScale2.z;
			float num131 = global::System.Math.Abs(0f - localScale.z);
			float num132 = global::System.Math.Abs(localScale.z);
			float num133 = 0f;
			float num134 = num132;
			uint num135 = (uint)global::System.BitConverter.SingleToInt32Bits(num134);
			uint num136 = (uint)global::System.BitConverter.SingleToInt32Bits(num133);
			float num142;
			if (((num134 == num133) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 & num136)) : (((num135 & 0x7FFFFFFF) > 2139095040 && (num135 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : (((num136 & 0x7FFFFFFF) > 2139095040 && (num136 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : (((num135 & 0x7FFFFFFF) > 2139095040) ? (((num136 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num135 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num136)) : (((num136 & 0x7FFFFFFF) > 2139095040) ? (((num135 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num136 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num135)) : ((!(num134 > num133)) ? num133 : num134)))))) * 1E-06f > epsilon * 8f)
			{
				float num137 = global::System.Math.Abs(localScale.z);
				float num138 = 0f;
				float num139 = num137;
				uint num140 = (uint)global::System.BitConverter.SingleToInt32Bits(num139);
				uint num141 = (uint)global::System.BitConverter.SingleToInt32Bits(num138);
				num142 = ((num139 == num138) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 & num141)) : (((num140 & 0x7FFFFFFF) > 2139095040 && (num140 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : (((num141 & 0x7FFFFFFF) > 2139095040 && (num141 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : (((num140 & 0x7FFFFFFF) > 2139095040) ? (((num141 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num140 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num141)) : (((num141 & 0x7FFFFFFF) > 2139095040) ? (((num140 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num141 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num140)) : ((!(num139 > num138)) ? num138 : num139)))))) * 1E-06f;
			}
			else
			{
				num142 = epsilon * 8f;
			}
			float num143 = z3 - ((!(num131 < num142)) ? (1f / localScale.z) : 1f);
			float z4 = localScale2.z;
			float num144 = global::System.Math.Abs(0f - localScale.z);
			float num145 = global::System.Math.Abs(localScale.z);
			float num146 = 0f;
			float num147 = num145;
			uint num148 = (uint)global::System.BitConverter.SingleToInt32Bits(num147);
			uint num149 = (uint)global::System.BitConverter.SingleToInt32Bits(num146);
			float num155;
			if (((num147 == num146) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 & num149)) : (((num148 & 0x7FFFFFFF) > 2139095040 && (num148 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : (((num149 & 0x7FFFFFFF) > 2139095040 && (num149 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : (((num148 & 0x7FFFFFFF) > 2139095040) ? (((num149 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num148 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num149)) : (((num149 & 0x7FFFFFFF) > 2139095040) ? (((num148 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num149 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num148)) : ((!(num147 > num146)) ? num146 : num147)))))) * 1E-06f > epsilon * 8f)
			{
				float num150 = global::System.Math.Abs(localScale.z);
				float num151 = 0f;
				float num152 = num150;
				uint num153 = (uint)global::System.BitConverter.SingleToInt32Bits(num152);
				uint num154 = (uint)global::System.BitConverter.SingleToInt32Bits(num151);
				num155 = ((num152 == num151) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 & num154)) : (((num153 & 0x7FFFFFFF) > 2139095040 && (num153 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 | 0x400000)) : (((num154 & 0x7FFFFFFF) > 2139095040 && (num154 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : (((num153 & 0x7FFFFFFF) > 2139095040) ? (((num154 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num153 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num154)) : (((num154 & 0x7FFFFFFF) > 2139095040) ? (((num153 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num154 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num153)) : ((!(num152 > num151)) ? num151 : num152)))))) * 1E-06f;
			}
			else
			{
				num155 = epsilon * 8f;
			}
			float num156 = global::System.Math.Abs(num130 + num143 * (z4 - ((!(num144 < num155)) ? (1f / localScale.z) : 1f)));
			float num157 = 0f;
			float num158 = num156;
			uint num159 = (uint)global::System.BitConverter.SingleToInt32Bits(num158);
			uint num160 = (uint)global::System.BitConverter.SingleToInt32Bits(num157);
			float num243;
			if (((num158 == num157) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 & num160)) : (((num159 & 0x7FFFFFFF) > 2139095040 && (num159 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 | 0x400000)) : (((num160 & 0x7FFFFFFF) > 2139095040 && (num160 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 | 0x400000)) : (((num159 & 0x7FFFFFFF) > 2139095040) ? (((num160 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num159 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num160)) : (((num160 & 0x7FFFFFFF) > 2139095040) ? (((num159 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num160 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num159)) : ((!(num158 > num157)) ? num157 : num158)))))) * 1E-06f > epsilon2 * 8f)
			{
				float x5 = localScale2.x;
				float num161 = global::System.Math.Abs(0f - localScale.x);
				float num162 = global::System.Math.Abs(localScale.x);
				float num163 = 0f;
				float num164 = num162;
				uint num165 = (uint)global::System.BitConverter.SingleToInt32Bits(num164);
				uint num166 = (uint)global::System.BitConverter.SingleToInt32Bits(num163);
				float num172;
				if (((num164 == num163) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 & num166)) : (((num165 & 0x7FFFFFFF) > 2139095040 && (num165 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : (((num166 & 0x7FFFFFFF) > 2139095040 && (num166 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 | 0x400000)) : (((num165 & 0x7FFFFFFF) > 2139095040) ? (((num166 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num165 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num166)) : (((num166 & 0x7FFFFFFF) > 2139095040) ? (((num165 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num166 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num165)) : ((!(num164 > num163)) ? num163 : num164)))))) * 1E-06f > epsilon * 8f)
				{
					float num167 = global::System.Math.Abs(localScale.x);
					float num168 = 0f;
					float num169 = num167;
					uint num170 = (uint)global::System.BitConverter.SingleToInt32Bits(num169);
					uint num171 = (uint)global::System.BitConverter.SingleToInt32Bits(num168);
					num172 = ((num169 == num168) ? global::System.BitConverter.Int32BitsToSingle((int)(num170 & num171)) : (((num170 & 0x7FFFFFFF) > 2139095040 && (num170 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num170 | 0x400000)) : (((num171 & 0x7FFFFFFF) > 2139095040 && (num171 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : (((num170 & 0x7FFFFFFF) > 2139095040) ? (((num171 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num170 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num171)) : (((num171 & 0x7FFFFFFF) > 2139095040) ? (((num170 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num171 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num170)) : ((!(num169 > num168)) ? num168 : num169)))))) * 1E-06f;
				}
				else
				{
					num172 = epsilon * 8f;
				}
				float num173 = x5 - ((!(num161 < num172)) ? (1f / localScale.x) : 1f);
				float x6 = localScale2.x;
				float num174 = global::System.Math.Abs(0f - localScale.x);
				float num175 = global::System.Math.Abs(localScale.x);
				float num176 = 0f;
				float num177 = num175;
				uint num178 = (uint)global::System.BitConverter.SingleToInt32Bits(num177);
				uint num179 = (uint)global::System.BitConverter.SingleToInt32Bits(num176);
				float num185;
				if (((num177 == num176) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 & num179)) : (((num178 & 0x7FFFFFFF) > 2139095040 && (num178 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : (((num179 & 0x7FFFFFFF) > 2139095040 && (num179 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : (((num178 & 0x7FFFFFFF) > 2139095040) ? (((num179 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num178 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num179)) : (((num179 & 0x7FFFFFFF) > 2139095040) ? (((num178 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num179 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num178)) : ((!(num177 > num176)) ? num176 : num177)))))) * 1E-06f > epsilon * 8f)
				{
					float num180 = global::System.Math.Abs(localScale.x);
					float num181 = 0f;
					float num182 = num180;
					uint num183 = (uint)global::System.BitConverter.SingleToInt32Bits(num182);
					uint num184 = (uint)global::System.BitConverter.SingleToInt32Bits(num181);
					num185 = ((num182 == num181) ? global::System.BitConverter.Int32BitsToSingle((int)(num183 & num184)) : (((num183 & 0x7FFFFFFF) > 2139095040 && (num183 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num183 | 0x400000)) : (((num184 & 0x7FFFFFFF) > 2139095040 && (num184 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 | 0x400000)) : (((num183 & 0x7FFFFFFF) > 2139095040) ? (((num184 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num183 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num184)) : (((num184 & 0x7FFFFFFF) > 2139095040) ? (((num183 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num184 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num183)) : ((!(num182 > num181)) ? num181 : num182)))))) * 1E-06f;
				}
				else
				{
					num185 = epsilon * 8f;
				}
				float num186 = num173 * (x6 - ((!(num174 < num185)) ? (1f / localScale.x) : 1f));
				float y5 = localScale2.y;
				float num187 = global::System.Math.Abs(0f - localScale.y);
				float num188 = global::System.Math.Abs(localScale.y);
				float num189 = 0f;
				float num190 = num188;
				uint num191 = (uint)global::System.BitConverter.SingleToInt32Bits(num190);
				uint num192 = (uint)global::System.BitConverter.SingleToInt32Bits(num189);
				float num198;
				if (((num190 == num189) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 & num192)) : (((num191 & 0x7FFFFFFF) > 2139095040 && (num191 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : (((num192 & 0x7FFFFFFF) > 2139095040 && (num192 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : (((num191 & 0x7FFFFFFF) > 2139095040) ? (((num192 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num191 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num192)) : (((num192 & 0x7FFFFFFF) > 2139095040) ? (((num191 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num192 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num191)) : ((!(num190 > num189)) ? num189 : num190)))))) * 1E-06f > epsilon * 8f)
				{
					float num193 = global::System.Math.Abs(localScale.y);
					float num194 = 0f;
					float num195 = num193;
					uint num196 = (uint)global::System.BitConverter.SingleToInt32Bits(num195);
					uint num197 = (uint)global::System.BitConverter.SingleToInt32Bits(num194);
					num198 = ((num195 == num194) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 & num197)) : (((num196 & 0x7FFFFFFF) > 2139095040 && (num196 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : (((num197 & 0x7FFFFFFF) > 2139095040 && (num197 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num197 | 0x400000)) : (((num196 & 0x7FFFFFFF) > 2139095040) ? (((num197 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num196 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num197)) : (((num197 & 0x7FFFFFFF) > 2139095040) ? (((num196 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num197 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num196)) : ((!(num195 > num194)) ? num194 : num195)))))) * 1E-06f;
				}
				else
				{
					num198 = epsilon * 8f;
				}
				float num199 = y5 - ((!(num187 < num198)) ? (1f / localScale.y) : 1f);
				float y6 = localScale2.y;
				float num200 = global::System.Math.Abs(0f - localScale.y);
				float num201 = global::System.Math.Abs(localScale.y);
				float num202 = 0f;
				float num203 = num201;
				uint num204 = (uint)global::System.BitConverter.SingleToInt32Bits(num203);
				uint num205 = (uint)global::System.BitConverter.SingleToInt32Bits(num202);
				float num211;
				if (((num203 == num202) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 & num205)) : (((num204 & 0x7FFFFFFF) > 2139095040 && (num204 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : (((num205 & 0x7FFFFFFF) > 2139095040 && (num205 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : (((num204 & 0x7FFFFFFF) > 2139095040) ? (((num205 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num204 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num205)) : (((num205 & 0x7FFFFFFF) > 2139095040) ? (((num204 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num205 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num204)) : ((!(num203 > num202)) ? num202 : num203)))))) * 1E-06f > epsilon * 8f)
				{
					float num206 = global::System.Math.Abs(localScale.y);
					float num207 = 0f;
					float num208 = num206;
					uint num209 = (uint)global::System.BitConverter.SingleToInt32Bits(num208);
					uint num210 = (uint)global::System.BitConverter.SingleToInt32Bits(num207);
					num211 = ((num208 == num207) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 & num210)) : (((num209 & 0x7FFFFFFF) > 2139095040 && (num209 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 | 0x400000)) : (((num210 & 0x7FFFFFFF) > 2139095040 && (num210 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : (((num209 & 0x7FFFFFFF) > 2139095040) ? (((num210 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num209 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num210)) : (((num210 & 0x7FFFFFFF) > 2139095040) ? (((num209 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num210 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num209)) : ((!(num208 > num207)) ? num207 : num208)))))) * 1E-06f;
				}
				else
				{
					num211 = epsilon * 8f;
				}
				float num212 = num186 + num199 * (y6 - ((!(num200 < num211)) ? (1f / localScale.y) : 1f));
				float z5 = localScale2.z;
				float num213 = global::System.Math.Abs(0f - localScale.z);
				float num214 = global::System.Math.Abs(localScale.z);
				float num215 = 0f;
				float num216 = num214;
				uint num217 = (uint)global::System.BitConverter.SingleToInt32Bits(num216);
				uint num218 = (uint)global::System.BitConverter.SingleToInt32Bits(num215);
				float num224;
				if (((num216 == num215) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 & num218)) : (((num217 & 0x7FFFFFFF) > 2139095040 && (num217 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | 0x400000)) : (((num218 & 0x7FFFFFFF) > 2139095040 && (num218 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : (((num217 & 0x7FFFFFFF) > 2139095040) ? (((num218 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num217 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num218)) : (((num218 & 0x7FFFFFFF) > 2139095040) ? (((num217 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num218 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num217)) : ((!(num216 > num215)) ? num215 : num216)))))) * 1E-06f > epsilon * 8f)
				{
					float num219 = global::System.Math.Abs(localScale.z);
					float num220 = 0f;
					float num221 = num219;
					uint num222 = (uint)global::System.BitConverter.SingleToInt32Bits(num221);
					uint num223 = (uint)global::System.BitConverter.SingleToInt32Bits(num220);
					num224 = ((num221 == num220) ? global::System.BitConverter.Int32BitsToSingle((int)(num222 & num223)) : (((num222 & 0x7FFFFFFF) > 2139095040 && (num222 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num222 | 0x400000)) : (((num223 & 0x7FFFFFFF) > 2139095040 && (num223 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | 0x400000)) : (((num222 & 0x7FFFFFFF) > 2139095040) ? (((num223 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num222 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num223)) : (((num223 & 0x7FFFFFFF) > 2139095040) ? (((num222 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num223 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num222)) : ((!(num221 > num220)) ? num220 : num221)))))) * 1E-06f;
				}
				else
				{
					num224 = epsilon * 8f;
				}
				float num225 = z5 - ((!(num213 < num224)) ? (1f / localScale.z) : 1f);
				float z6 = localScale2.z;
				float num226 = global::System.Math.Abs(0f - localScale.z);
				float num227 = global::System.Math.Abs(localScale.z);
				float num228 = 0f;
				float num229 = num227;
				uint num230 = (uint)global::System.BitConverter.SingleToInt32Bits(num229);
				uint num231 = (uint)global::System.BitConverter.SingleToInt32Bits(num228);
				float num237;
				if (((num229 == num228) ? global::System.BitConverter.Int32BitsToSingle((int)(num230 & num231)) : (((num230 & 0x7FFFFFFF) > 2139095040 && (num230 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num230 | 0x400000)) : (((num231 & 0x7FFFFFFF) > 2139095040 && (num231 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num231 | 0x400000)) : (((num230 & 0x7FFFFFFF) > 2139095040) ? (((num231 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num230 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num231)) : (((num231 & 0x7FFFFFFF) > 2139095040) ? (((num230 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num231 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num230)) : ((!(num229 > num228)) ? num228 : num229)))))) * 1E-06f > epsilon * 8f)
				{
					float num232 = global::System.Math.Abs(localScale.z);
					float num233 = 0f;
					float num234 = num232;
					uint num235 = (uint)global::System.BitConverter.SingleToInt32Bits(num234);
					uint num236 = (uint)global::System.BitConverter.SingleToInt32Bits(num233);
					num237 = ((num234 == num233) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 & num236)) : (((num235 & 0x7FFFFFFF) > 2139095040 && (num235 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 | 0x400000)) : (((num236 & 0x7FFFFFFF) > 2139095040 && (num236 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num236 | 0x400000)) : (((num235 & 0x7FFFFFFF) > 2139095040) ? (((num236 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num235 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num236)) : (((num236 & 0x7FFFFFFF) > 2139095040) ? (((num235 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num236 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num235)) : ((!(num234 > num233)) ? num233 : num234)))))) * 1E-06f;
				}
				else
				{
					num237 = epsilon * 8f;
				}
				float num238 = global::System.Math.Abs(num212 + num225 * (z6 - ((!(num226 < num237)) ? (1f / localScale.z) : 1f)));
				float num239 = 0f;
				float num240 = num238;
				uint num241 = (uint)global::System.BitConverter.SingleToInt32Bits(num240);
				uint num242 = (uint)global::System.BitConverter.SingleToInt32Bits(num239);
				num243 = ((num240 == num239) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 & num242)) : (((num241 & 0x7FFFFFFF) > 2139095040 && (num241 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 | 0x400000)) : (((num242 & 0x7FFFFFFF) > 2139095040 && (num242 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num242 | 0x400000)) : (((num241 & 0x7FFFFFFF) > 2139095040) ? (((num242 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num241 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num242)) : (((num242 & 0x7FFFFFFF) > 2139095040) ? (((num241 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num242 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num241)) : ((!(num240 > num239)) ? num239 : num240)))))) * 1E-06f;
			}
			else
			{
				num243 = epsilon2 * 8f;
			}
			if (!(num78 < num243))
			{
				global::UnityEngine.Vector3 localScale3 = default;
				float num244 = global::System.Math.Abs(0f - localScale.x);
				float num245 = global::System.Math.Abs(localScale.x);
				float num246 = 0f;
				float num247 = num245;
				uint num248 = (uint)global::System.BitConverter.SingleToInt32Bits(num247);
				uint num249 = (uint)global::System.BitConverter.SingleToInt32Bits(num246);
				float num255;
				if (((num247 == num246) ? global::System.BitConverter.Int32BitsToSingle((int)(num248 & num249)) : (((num248 & 0x7FFFFFFF) > 2139095040 && (num248 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num248 | 0x400000)) : (((num249 & 0x7FFFFFFF) > 2139095040 && (num249 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num249 | 0x400000)) : (((num248 & 0x7FFFFFFF) > 2139095040) ? (((num249 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num248 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num249)) : (((num249 & 0x7FFFFFFF) > 2139095040) ? (((num248 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num249 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num248)) : ((!(num247 > num246)) ? num246 : num247)))))) * 1E-06f > epsilon * 8f)
				{
					float num250 = global::System.Math.Abs(localScale.x);
					float num251 = 0f;
					float num252 = num250;
					uint num253 = (uint)global::System.BitConverter.SingleToInt32Bits(num252);
					uint num254 = (uint)global::System.BitConverter.SingleToInt32Bits(num251);
					num255 = ((num252 == num251) ? global::System.BitConverter.Int32BitsToSingle((int)(num253 & num254)) : (((num253 & 0x7FFFFFFF) > 2139095040 && (num253 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num253 | 0x400000)) : (((num254 & 0x7FFFFFFF) > 2139095040 && (num254 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num254 | 0x400000)) : (((num253 & 0x7FFFFFFF) > 2139095040) ? (((num254 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num253 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num254)) : (((num254 & 0x7FFFFFFF) > 2139095040) ? (((num253 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num254 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num253)) : ((!(num252 > num251)) ? num251 : num252)))))) * 1E-06f;
				}
				else
				{
					num255 = epsilon * 8f;
				}
				localScale3.x = ((!(num244 < num255)) ? (1f / localScale.x) : 1f);
				float num256 = global::System.Math.Abs(0f - localScale.y);
				float num257 = global::System.Math.Abs(localScale.y);
				float num258 = 0f;
				float num259 = num257;
				uint num260 = (uint)global::System.BitConverter.SingleToInt32Bits(num259);
				uint num261 = (uint)global::System.BitConverter.SingleToInt32Bits(num258);
				float num267;
				if (((num259 == num258) ? global::System.BitConverter.Int32BitsToSingle((int)(num260 & num261)) : (((num260 & 0x7FFFFFFF) > 2139095040 && (num260 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num260 | 0x400000)) : (((num261 & 0x7FFFFFFF) > 2139095040 && (num261 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num261 | 0x400000)) : (((num260 & 0x7FFFFFFF) > 2139095040) ? (((num261 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num260 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num261)) : (((num261 & 0x7FFFFFFF) > 2139095040) ? (((num260 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num261 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num260)) : ((!(num259 > num258)) ? num258 : num259)))))) * 1E-06f > epsilon * 8f)
				{
					float num262 = global::System.Math.Abs(localScale.y);
					float num263 = 0f;
					float num264 = num262;
					uint num265 = (uint)global::System.BitConverter.SingleToInt32Bits(num264);
					uint num266 = (uint)global::System.BitConverter.SingleToInt32Bits(num263);
					num267 = ((num264 == num263) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 & num266)) : (((num265 & 0x7FFFFFFF) > 2139095040 && (num265 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : (((num266 & 0x7FFFFFFF) > 2139095040 && (num266 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num266 | 0x400000)) : (((num265 & 0x7FFFFFFF) > 2139095040) ? (((num266 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num265 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num266)) : (((num266 & 0x7FFFFFFF) > 2139095040) ? (((num265 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num266 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num265)) : ((!(num264 > num263)) ? num263 : num264)))))) * 1E-06f;
				}
				else
				{
					num267 = epsilon * 8f;
				}
				localScale3.y = ((!(num256 < num267)) ? (1f / localScale.y) : 1f);
				float num268 = global::System.Math.Abs(0f - localScale.z);
				float num269 = global::System.Math.Abs(localScale.z);
				float num270 = 0f;
				float num271 = num269;
				uint num272 = (uint)global::System.BitConverter.SingleToInt32Bits(num271);
				uint num273 = (uint)global::System.BitConverter.SingleToInt32Bits(num270);
				float num279;
				if (((num271 == num270) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 & num273)) : (((num272 & 0x7FFFFFFF) > 2139095040 && (num272 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | 0x400000)) : (((num273 & 0x7FFFFFFF) > 2139095040 && (num273 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num273 | 0x400000)) : (((num272 & 0x7FFFFFFF) > 2139095040) ? (((num273 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num272 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num273)) : (((num273 & 0x7FFFFFFF) > 2139095040) ? (((num272 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num273 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num272)) : ((!(num271 > num270)) ? num270 : num271)))))) * 1E-06f > epsilon * 8f)
				{
					float num274 = global::System.Math.Abs(localScale.z);
					float num275 = 0f;
					float num276 = num274;
					uint num277 = (uint)global::System.BitConverter.SingleToInt32Bits(num276);
					uint num278 = (uint)global::System.BitConverter.SingleToInt32Bits(num275);
					num279 = ((num276 == num275) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 & num278)) : (((num277 & 0x7FFFFFFF) > 2139095040 && (num277 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : (((num278 & 0x7FFFFFFF) > 2139095040 && (num278 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num278 | 0x400000)) : (((num277 & 0x7FFFFFFF) > 2139095040) ? (((num278 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num277 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num278)) : (((num278 & 0x7FFFFFFF) > 2139095040) ? (((num277 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num278 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num277)) : ((!(num276 > num275)) ? num275 : num276)))))) * 1E-06f;
				}
				else
				{
					num279 = epsilon * 8f;
				}
				localScale3.z = ((!(num268 < num279)) ? (1f / localScale.z) : 1f);
				transform.localScale = localScale3;
			}
		}

		private static global::UnityEngine.Matrix4x4 GetScaledMatrix(global::UnityEngine.ParticleSystem particle)
		{
			global::UnityEngine.Transform transform = particle.transform;
			global::UnityEngine.ParticleSystem.MainModule main = particle.main;
			global::UnityEngine.ParticleSystemSimulationSpace simulationSpace = main.simulationSpace;
			if (simulationSpace == global::UnityEngine.ParticleSystemSimulationSpace.Local)
			{
				goto IL_0394;
			}
			float m16;
			float m17;
			float m18;
			float m19;
			float m20;
			float m21;
			float m22;
			float m23;
			float m24;
			float m25;
			float m26;
			float m27;
			float m28;
			float m29;
			float m30;
			float m31;
			if (simulationSpace != global::UnityEngine.ParticleSystemSimulationSpace.World)
			{
				if (simulationSpace == global::UnityEngine.ParticleSystemSimulationSpace.Custom)
				{
					if (!main.customSimulationSpace)
					{
						goto IL_0394;
					}
					global::UnityEngine.Matrix4x4 matrix4x = transform.worldToLocalMatrix * global::UnityEngine.Matrix4x4.Translate(main.customSimulationSpace.position);
					float m = matrix4x.m00;
					float m2 = matrix4x.m10;
					float m3 = matrix4x.m20;
					float m4 = matrix4x.m30;
					float m5 = matrix4x.m01;
					float m6 = matrix4x.m11;
					float m7 = matrix4x.m21;
					float m8 = matrix4x.m31;
					float m9 = matrix4x.m02;
					float m10 = matrix4x.m12;
					float m11 = matrix4x.m22;
					float m12 = matrix4x.m32;
					float m13 = matrix4x.m03;
					float m14 = matrix4x.m13;
					float m15 = matrix4x.m23;
					m16 = matrix4x.m33;
					m17 = m15;
					m18 = m14;
					m19 = m13;
					m20 = m12;
					m21 = m11;
					m22 = m10;
					m23 = m9;
					m24 = m8;
					m25 = m7;
					m26 = m6;
					m27 = m5;
					m28 = m4;
					m29 = m3;
					m30 = m2;
					m31 = m;
				}
				else
				{
					m23 = global::UnityEngine.Matrix4x4.identity.m02;
					m22 = global::UnityEngine.Matrix4x4.identity.m12;
					m21 = global::UnityEngine.Matrix4x4.identity.m22;
					m20 = global::UnityEngine.Matrix4x4.identity.m32;
					m19 = global::UnityEngine.Matrix4x4.identity.m03;
					m18 = global::UnityEngine.Matrix4x4.identity.m13;
					m17 = global::UnityEngine.Matrix4x4.identity.m23;
					m16 = global::UnityEngine.Matrix4x4.identity.m33;
					m31 = global::UnityEngine.Matrix4x4.identity.m00;
					m30 = global::UnityEngine.Matrix4x4.identity.m10;
					m29 = global::UnityEngine.Matrix4x4.identity.m20;
					m28 = global::UnityEngine.Matrix4x4.identity.m30;
					m27 = global::UnityEngine.Matrix4x4.identity.m01;
					m26 = global::UnityEngine.Matrix4x4.identity.m11;
					m25 = global::UnityEngine.Matrix4x4.identity.m21;
					m24 = global::UnityEngine.Matrix4x4.identity.m31;
				}
			}
			else
			{
				global::UnityEngine.Matrix4x4 worldToLocalMatrix = transform.worldToLocalMatrix;
				float m32 = worldToLocalMatrix.m00;
				float m33 = worldToLocalMatrix.m10;
				float m34 = worldToLocalMatrix.m20;
				float m35 = worldToLocalMatrix.m30;
				float m36 = worldToLocalMatrix.m01;
				float m37 = worldToLocalMatrix.m11;
				float m38 = worldToLocalMatrix.m21;
				float m39 = worldToLocalMatrix.m31;
				float m40 = worldToLocalMatrix.m02;
				float m41 = worldToLocalMatrix.m12;
				float m42 = worldToLocalMatrix.m22;
				float m43 = worldToLocalMatrix.m32;
				float m44 = worldToLocalMatrix.m03;
				float m45 = worldToLocalMatrix.m13;
				float m46 = worldToLocalMatrix.m23;
				m16 = worldToLocalMatrix.m33;
				m17 = m46;
				m18 = m45;
				m19 = m44;
				m20 = m43;
				m21 = m42;
				m22 = m41;
				m23 = m40;
				m24 = m39;
				m25 = m38;
				m26 = m37;
				m27 = m36;
				m28 = m35;
				m29 = m34;
				m30 = m33;
				m31 = m32;
			}
			IL_04c9:
			return new global::UnityEngine.Matrix4x4
			{
				m00 = m31,
				m10 = m30,
				m20 = m29,
				m30 = m28,
				m01 = m27,
				m11 = m26,
				m21 = m25,
				m31 = m24,
				m02 = m23,
				m12 = m22,
				m22 = m21,
				m32 = m20,
				m03 = m19,
				m13 = m18,
				m23 = m17,
				m33 = m16
			};
			IL_0394:
			global::UnityEngine.Matrix4x4 matrix4x2 = global::UnityEngine.Matrix4x4.Rotate(transform.rotation).inverse * global::UnityEngine.Matrix4x4.Scale(transform.lossyScale).inverse;
			float m47 = matrix4x2.m00;
			float m48 = matrix4x2.m10;
			float m49 = matrix4x2.m20;
			float m50 = matrix4x2.m30;
			float m51 = matrix4x2.m01;
			float m52 = matrix4x2.m11;
			float m53 = matrix4x2.m21;
			float m54 = matrix4x2.m31;
			float m55 = matrix4x2.m02;
			float m56 = matrix4x2.m12;
			float m57 = matrix4x2.m22;
			float m58 = matrix4x2.m32;
			float m59 = matrix4x2.m03;
			float m60 = matrix4x2.m13;
			float m61 = matrix4x2.m23;
			m16 = matrix4x2.m33;
			m17 = m61;
			m18 = m60;
			m19 = m59;
			m20 = m58;
			m21 = m57;
			m22 = m56;
			m23 = m55;
			m24 = m54;
			m25 = m53;
			m26 = m52;
			m27 = m51;
			m28 = m50;
			m29 = m49;
			m30 = m48;
			m31 = m47;
			goto IL_04c9;
		}

		private static void BakeMesh(UIParticle particle)
		{
			global::Coffee.UIParticleExtensions.MeshHelper.Clear();
			particle.bakedMesh.Clear(keepVertexLayout: false);
			global::UnityEngine.Camera camera = global::Coffee.UIParticleExtensions.BakingCamera.GetCamera(particle.canvas);
			global::UnityEngine.Transform transform = particle.transform;
			global::UnityEngine.Matrix4x4 matrix4x = global::UnityEngine.Matrix4x4.Rotate(transform.rotation).inverse * global::UnityEngine.Matrix4x4.Scale(transform.lossyScale).inverse;
			float num3;
			float num4;
			float num5;
			if (particle.ignoreCanvasScaler)
			{
				global::UnityEngine.Vector3 localScale = particle.canvas.rootCanvas.transform.localScale;
				float x = particle.scale3D.x;
				float y = particle.scale3D.y;
				float z = particle.scale3D.z;
				float num = localScale.x * x;
				float num2 = localScale.y * y;
				num3 = localScale.z * z;
				num4 = num2;
				num5 = num;
			}
			else
			{
				num5 = particle.scale3D.x;
				num4 = particle.scale3D.y;
				num3 = particle.scale3D.z;
			}
			global::UnityEngine.Matrix4x4 matrix4x2 = global::UnityEngine.Matrix4x4.Scale(new global::UnityEngine.Vector3
			{
				x = num5,
				y = num4,
				z = num3
			});
			global::UnityEngine.Vector3 position = particle.transform.position;
			global::System.Collections.Generic.List<bool> activeMeshIndices = particle.activeMeshIndices;
			float x2 = particle.cachedPosition.x;
			float y2 = particle.cachedPosition.y;
			float z2 = particle.cachedPosition.z;
			particle.cachedPosition = position;
			float num23;
			float num24;
			float num25;
			if (activeMeshIndices.CountFast() != 0)
			{
				float num6 = num5;
				float num7 = 0.001f;
				float num8 = num6;
				uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
				uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
				float num11 = (1f - 1f / ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8))))))) * (position.x - x2);
				float num12 = num4;
				float num13 = 0.001f;
				float num14 = num12;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				float num17 = (1f - 1f / ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 & num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 > num13)) ? num13 : num14))))))) * (position.y - y2);
				float num18 = num3;
				float num19 = 0.001f;
				float num20 = num18;
				uint num21 = (uint)global::System.BitConverter.SingleToInt32Bits(num20);
				uint num22 = (uint)global::System.BitConverter.SingleToInt32Bits(num19);
				num23 = (1f - 1f / ((num20 == num19) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 & num22)) : (((num21 & 0x7FFFFFFF) > 2139095040 && (num21 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040 && (num22 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : (((num21 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num21 | 0x400000)) : (((num22 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num22 | 0x400000)) : ((!(num20 > num19)) ? num19 : num20))))))) * (position.z - z2);
				num24 = num17;
				num25 = num11;
			}
			else
			{
				num25 = global::UnityEngine.Vector3.zero.x;
				num24 = global::UnityEngine.Vector3.zero.y;
				num23 = global::UnityEngine.Vector3.zero.z;
			}
			global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> particles = particle.particles;
			int num26 = 0;
			long num27 = 0L;
			global::System.Collections.Generic.List<bool> activeMeshIndices2;
			while (true)
			{
				int count = particles.Count;
				global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Coffee.UIParticleExtensions.MeshHelper).TypeHandle);
				activeMeshIndices2 = global::Coffee.UIParticleExtensions.MeshHelper.activeMeshIndices;
				if (num26 >= count)
				{
					break;
				}
				activeMeshIndices2.Add(item: false);
				global::Coffee.UIParticleExtensions.MeshHelper.activeMeshIndices.Add(item: false);
				global::UnityEngine.ParticleSystem particleSystem = particle.particles[num26];
				if ((bool)particleSystem && particleSystem.IsAlive() && particleSystem.particleCount != 0)
				{
					global::UnityEngine.ParticleSystemRenderer component = particleSystem.GetComponent<global::UnityEngine.ParticleSystemRenderer>();
					if ((bool)component.sharedMaterial || (bool)component.trailMaterial)
					{
						global::UnityEngine.Matrix4x4 matrix4x3;
						if (particleSystem.transform != transform)
						{
							if (particleSystem.main.simulationSpace != global::UnityEngine.ParticleSystemSimulationSpace.Local)
							{
								global::UnityEngine.Vector3 position2 = transform.position;
								matrix4x3 = matrix4x * global::UnityEngine.Matrix4x4.Translate(new global::UnityEngine.Vector3
								{
									x = -position2.x,
									y = -position2.y,
									z = -position2.z
								});
							}
							else
							{
								matrix4x3 = global::UnityEngine.Matrix4x4.Translate(transform.InverseTransformPoint(particleSystem.transform.position)) * matrix4x;
							}
						}
						else
						{
							matrix4x3 = GetScaledMatrix(particleSystem);
						}
						global::UnityEngine.Matrix4x4 transform2 = matrix4x2 * matrix4x3;
						if (particleSystem.main.simulationSpace == global::UnityEngine.ParticleSystemSimulationSpace.World && num25 * num25 + num24 * num24 + num23 * num23 > 0f)
						{
							int particleCount = particleSystem.particleCount;
							if (particleCount > s_Particles.Length)
							{
								s_Particles = new global::UnityEngine.ParticleSystem.Particle[global::UnityEngine.Mathf.NextPowerOfTwo(particleCount)];
							}
							int particles2 = particleSystem.GetParticles(s_Particles);
							long num28 = 0L;
							global::UnityEngine.ParticleSystem.Particle[] array;
							while (true)
							{
								array = s_Particles;
								if ((uint)(particleCount & ~((int)((uint)particleCount >> 31 << 31) >> 31)) == num28)
								{
									break;
								}
								if ((uint)num28 >= (uint)array.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								global::UnityEngine.ParticleSystem.Particle particle2 = array[(nint)num28];
								global::UnityEngine.Vector3 position3 = particle2.position;
								particle2.position = new global::UnityEngine.Vector3
								{
									x = num25 + position3.x,
									y = num24 + position3.y,
									z = num23 + position3.z
								};
								global::UnityEngine.ParticleSystem.Particle[] array2 = s_Particles;
								if ((uint)num28 >= (uint)array2.Length)
								{
									throw new global::System.IndexOutOfRangeException();
								}
								array2[(nint)num28] = particle2;
								num28++;
							}
							particleSystem.SetParticles(array, particleCount);
						}
						float inheritedAlpha = particle.canvasRenderer.GetInheritedAlpha();
						float epsilon = global::UnityEngine.Mathf.Epsilon;
						float num29 = global::System.Math.Abs(0f - inheritedAlpha);
						float num30 = global::System.Math.Abs(inheritedAlpha);
						float num31 = 0f;
						float num32 = num30;
						uint num33 = (uint)global::System.BitConverter.SingleToInt32Bits(num32);
						uint num34 = (uint)global::System.BitConverter.SingleToInt32Bits(num31);
						float num40;
						if (((num32 == num31) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 & num34)) : (((num33 & 0x7FFFFFFF) > 2139095040 && (num33 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : (((num34 & 0x7FFFFFFF) > 2139095040 && (num34 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : (((num33 & 0x7FFFFFFF) > 2139095040) ? (((num34 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num33 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num34)) : (((num34 & 0x7FFFFFFF) > 2139095040) ? (((num33 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num34 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num33)) : ((!(num32 > num31)) ? num31 : num32)))))) * 1E-06f > epsilon * 8f)
						{
							float num35 = global::System.Math.Abs(inheritedAlpha);
							float num36 = 0f;
							float num37 = num35;
							uint num38 = (uint)global::System.BitConverter.SingleToInt32Bits(num37);
							uint num39 = (uint)global::System.BitConverter.SingleToInt32Bits(num36);
							num40 = ((num37 == num36) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 & num39)) : (((num38 & 0x7FFFFFFF) > 2139095040 && (num38 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : (((num39 & 0x7FFFFFFF) > 2139095040 && (num39 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : (((num38 & 0x7FFFFFFF) > 2139095040) ? (((num39 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num38 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num39)) : (((num39 & 0x7FFFFFFF) > 2139095040) ? (((num38 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num39 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num38)) : ((!(num37 > num36)) ? num36 : num37)))))) * 1E-06f;
						}
						else
						{
							num40 = epsilon * 8f;
						}
						if (!(num29 < num40))
						{
							if (CanBakeMesh(component))
							{
								long materialHash = particleSystem.GetMaterialHash(trail: false);
								if (materialHash != 0L)
								{
									global::UnityEngine.Mesh temporaryMesh = global::Coffee.UIParticleExtensions.MeshHelper.GetTemporaryMesh();
									component.BakeMesh(temporaryMesh, camera, useTransform: true);
									global::Coffee.UIParticleExtensions.MeshHelper.Push((int)(num27 & 0x7FFFFFFFL) << 1, materialHash, temporaryMesh, transform2);
								}
							}
							if (particleSystem.trails.enabled)
							{
								long materialHash2 = particleSystem.GetMaterialHash(trail: true);
								if (materialHash2 != 0L)
								{
									if (particleSystem.main.simulationSpace == global::UnityEngine.ParticleSystemSimulationSpace.Local && particleSystem.trails.worldSpace)
									{
										global::UnityEngine.Vector3 position4 = particleSystem.transform.position;
										transform2 *= global::UnityEngine.Matrix4x4.Translate(new global::UnityEngine.Vector3
										{
											x = -position4.x,
											y = -position4.y,
											z = -position4.z
										});
									}
									global::UnityEngine.Mesh temporaryMesh2 = global::Coffee.UIParticleExtensions.MeshHelper.GetTemporaryMesh();
									try
									{
										component.BakeTrailsMesh(temporaryMesh2, camera, useTransform: true);
										global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::Coffee.UIParticleExtensions.MeshHelper).TypeHandle);
										global::Coffee.UIParticleExtensions.MeshHelper.Push(1 | ((int)(num27 & 0x7FFFFFFFL) << 1), materialHash2, temporaryMesh2, transform2);
									}
									catch (global::System.Exception ex)
									{
										if (!(ex is object))
										{
											throw ex;
										}
										global::Coffee.UIParticleExtensions.MeshHelper.DiscardTemporaryMesh(temporaryMesh2);
									}
								}
							}
						}
					}
				}
				particles = particle.particles;
				num27 = (uint)(num26 + 1);
				num26++;
			}
			particle.activeMeshIndices = activeMeshIndices2;
			global::Coffee.UIParticleExtensions.MeshHelper.CombineMesh(particle.bakedMesh);
			global::Coffee.UIParticleExtensions.MeshHelper.Clear();
		}

		private static bool CanBakeMesh(global::UnityEngine.ParticleSystemRenderer renderer)
		{
			if (renderer.renderMode == global::UnityEngine.ParticleSystemRenderMode.Mesh)
			{
				if (!(renderer.mesh == null))
				{
					return renderer.renderMode != global::UnityEngine.ParticleSystemRenderMode.None;
				}
				return false;
			}
			return renderer.renderMode != global::UnityEngine.ParticleSystemRenderMode.None;
		}
	}
}
