using System;
using UnityEngine.Experimental.Rendering.Universal;

namespace UnityEngine.Rendering.Universal
{
	[global::System.SerializableAttribute]
	internal class PixelPerfectCameraInternal : global::UnityEngine.ISerializationCallbackReceiver
	{
		[global::System.NonSerializedAttribute]
		private IPixelPerfectCamera m_Component;

		private global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera m_SerializableComponent;

		internal float originalOrthoSize;

		internal bool hasPostProcessLayer;

		internal bool cropFrameXAndY;

		internal bool cropFrameXOrY;

		internal bool useStretchFill;

		internal int zoom = 1;

		internal bool useOffscreenRT;

		internal int offscreenRTWidth;

		internal int offscreenRTHeight;

		internal global::UnityEngine.Rect pixelRect = global::UnityEngine.Rect.zero;

		internal float orthoSize = 1f;

		internal float unitsPerPixel;

		internal int cinemachineVCamZoom = 1;

		internal bool requiresUpscaling;

		internal PixelPerfectCameraInternal(IPixelPerfectCamera component)
		{
			m_Component = component;
		}

		public void OnBeforeSerialize()
		{
			IPixelPerfectCamera component = m_Component;
			if (component != null)
			{
				m_SerializableComponent = component as global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera;
				if (component is global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera)
				{
					global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera pixelPerfectCamera = component as global::UnityEngine.Experimental.Rendering.Universal.PixelPerfectCamera;
				}
			}
			else
			{
				m_SerializableComponent = null;
			}
		}

		public void OnAfterDeserialize()
		{
			if (m_SerializableComponent != null)
			{
				m_Component = m_SerializableComponent;
			}
		}

		internal void CalculateCameraProperties(int screenWidth, int screenHeight)
		{
			int assetsPPU = m_Component.assetsPPU;
			int refResolutionX = m_Component.refResolutionX;
			int refResolutionY = m_Component.refResolutionY;
			bool upscaleRT = m_Component.upscaleRT;
			bool pixelSnapping = m_Component.pixelSnapping;
			bool cropFrameX = m_Component.cropFrameX;
			bool cropFrameY = m_Component.cropFrameY;
			bool stretchFill = m_Component.stretchFill;
			cropFrameXAndY = cropFrameX && cropFrameY;
			cropFrameXOrY = cropFrameX || cropFrameY;
			useStretchFill = cropFrameX && cropFrameY && stretchFill;
			requiresUpscaling = cropFrameX && cropFrameY && stretchFill;
			int num = screenHeight;
			int num2 = refResolutionY;
			int num3 = num;
			int val = num2 switch
			{
				0 => 0, 
				-1 => -num3, 
				_ => num3 / num2, 
			};
			int num4 = screenWidth;
			int num5 = refResolutionX;
			int num6 = num4;
			int num7 = global::System.Math.Max(1, global::System.Math.Min(val, num5 switch
			{
				0 => 0, 
				-1 => -num6, 
				_ => num6 / num5, 
			}));
			bool flag = cropFrameXOrY;
			zoom = num7;
			useOffscreenRT = false;
			offscreenRTWidth = 0;
			offscreenRTHeight = 0;
			global::UnityEngine.Rect rect;
			float num12;
			float num13;
			float num14;
			float num15;
			if (flag)
			{
				bool flag2 = cropFrameXAndY;
				useOffscreenRT = true;
				if (upscaleRT)
				{
					if (flag2)
					{
						offscreenRTWidth = refResolutionX;
						int num8 = refResolutionY;
						int num9 = refResolutionX;
						offscreenRTHeight = num8;
						float num10 = num8;
						float num11 = num9;
						rect = new global::UnityEngine.Rect(0f, 0f, num9, num8);
						num12 = num11;
						num13 = 0f;
						num14 = num10;
						num15 = 0f;
					}
					else if (cropFrameY)
					{
						int num16 = screenWidth;
						int num17 = num7;
						int num18 = num16;
						int num22;
						if (num17 switch
						{
							0 => 0, 
							-1 => -num18, 
							_ => num18 / num17, 
						} >= 0)
						{
							int num19 = screenWidth;
							int num20 = num7;
							int num21 = num19;
							num22 = num20 switch
							{
								0 => 0, 
								-1 => -num21, 
								_ => num21 / num20, 
							};
						}
						else
						{
							int num23 = screenWidth;
							int num24 = num7;
							int num25 = num23;
							num22 = num24 switch
							{
								0 => 0, 
								-1 => -num25, 
								_ => num25 / num24, 
							} + 1;
						}
						offscreenRTWidth = (int)((uint)num22 >> 1 << 1);
						int num26 = screenWidth;
						int num27 = num7;
						int num28 = num26;
						int num32;
						if (num27 switch
						{
							0 => 0, 
							-1 => -num28, 
							_ => num28 / num27, 
						} >= 0)
						{
							int num29 = screenWidth;
							int num30 = num7;
							int num31 = num29;
							num32 = num30 switch
							{
								0 => 0, 
								-1 => -num31, 
								_ => num31 / num30, 
							};
						}
						else
						{
							int num33 = screenWidth;
							int num34 = num7;
							int num35 = num33;
							num32 = num34 switch
							{
								0 => 0, 
								-1 => -num35, 
								_ => num35 / num34, 
							} + 1;
						}
						int num9 = (int)((uint)num32 >> 1 << 1);
						int num8 = (offscreenRTHeight = refResolutionY);
						float num36 = num8;
						float num37 = num9;
						rect = new global::UnityEngine.Rect(0f, 0f, num9, num8);
						num12 = num37;
						num13 = 0f;
						num14 = num36;
						num15 = 0f;
					}
					else
					{
						offscreenRTWidth = refResolutionX;
						int num38 = screenHeight;
						int num39 = num7;
						int num40 = num38;
						int num44;
						if (num39 switch
						{
							0 => 0, 
							-1 => -num40, 
							_ => num40 / num39, 
						} >= 0)
						{
							int num41 = screenHeight;
							int num42 = num7;
							int num43 = num41;
							num44 = num42 switch
							{
								0 => 0, 
								-1 => -num43, 
								_ => num43 / num42, 
							};
						}
						else
						{
							int num45 = screenHeight;
							int num46 = num7;
							int num47 = num45;
							num44 = num46 switch
							{
								0 => 0, 
								-1 => -num47, 
								_ => num47 / num46, 
							} + 1;
						}
						int num8 = (int)((uint)num44 >> 1 << 1);
						int num9 = refResolutionX;
						offscreenRTHeight = num8;
						float num48 = num8;
						float num49 = num9;
						rect = new global::UnityEngine.Rect(0f, 0f, num9, num8);
						num12 = num49;
						num13 = 0f;
						num14 = num48;
						num15 = 0f;
					}
				}
				else if (flag2)
				{
					offscreenRTWidth = num7 * refResolutionX;
					int num8 = num7 * refResolutionY;
					int num9 = num7 * refResolutionX;
					offscreenRTHeight = num8;
					float num50 = num8;
					float num51 = num9;
					rect = new global::UnityEngine.Rect(0f, 0f, num9, num8);
					num12 = num51;
					num13 = 0f;
					num14 = num50;
					num15 = 0f;
				}
				else if (cropFrameY)
				{
					offscreenRTWidth = screenWidth;
					int num8 = num7 * refResolutionY;
					int num9 = screenWidth;
					offscreenRTHeight = num8;
					float num52 = num8;
					float num53 = num9;
					rect = new global::UnityEngine.Rect(0f, 0f, num9, num8);
					num12 = num53;
					num13 = 0f;
					num14 = num52;
					num15 = 0f;
				}
				else
				{
					int num9 = num7 * refResolutionX;
					int num8 = screenHeight;
					offscreenRTWidth = num9;
					offscreenRTHeight = num8;
					float num54 = num8;
					float num55 = num9;
					rect = new global::UnityEngine.Rect(0f, 0f, num9, num8);
					num12 = num55;
					num13 = 0f;
					num14 = num54;
					num15 = 0f;
				}
			}
			else if (num7 >= 2 && upscaleRT)
			{
				useOffscreenRT = true;
				int num56 = screenWidth;
				int num57 = num7;
				int num58 = num56;
				int num62;
				if (num57 switch
				{
					0 => 0, 
					-1 => -num58, 
					_ => num58 / num57, 
				} >= 0)
				{
					int num59 = screenWidth;
					int num60 = num7;
					int num61 = num59;
					num62 = num60 switch
					{
						0 => 0, 
						-1 => -num61, 
						_ => num61 / num60, 
					};
				}
				else
				{
					int num63 = screenWidth;
					int num64 = num7;
					int num65 = num63;
					num62 = num64 switch
					{
						0 => 0, 
						-1 => -num65, 
						_ => num65 / num64, 
					} + 1;
				}
				uint num66 = (uint)num62 >> 1 << 1;
				int num67 = screenHeight;
				int num68 = num7;
				int num69 = num67;
				int num73;
				if (num68 switch
				{
					0 => 0, 
					-1 => -num69, 
					_ => num69 / num68, 
				} >= 0)
				{
					int num70 = screenHeight;
					int num71 = num7;
					int num72 = num70;
					num73 = num71 switch
					{
						0 => 0, 
						-1 => -num72, 
						_ => num72 / num71, 
					};
				}
				else
				{
					int num74 = screenHeight;
					int num75 = num7;
					int num76 = num74;
					num73 = num75 switch
					{
						0 => 0, 
						-1 => -num76, 
						_ => num76 / num75, 
					} + 1;
				}
				int num8 = (int)((uint)num73 >> 1 << 1);
				int num9 = (offscreenRTWidth = (int)num66);
				offscreenRTHeight = num8;
				float num77 = num8;
				float num78 = num9;
				rect = new global::UnityEngine.Rect(0f, 0f, num9, num8);
				num12 = num78;
				num13 = 0f;
				num14 = num77;
				num15 = 0f;
			}
			else
			{
				rect = global::UnityEngine.Rect.zero;
				float x = rect.x;
				float height = rect.height;
				float y = rect.y;
				num12 = rect.width;
				num13 = y;
				num14 = height;
				num15 = x;
			}
			pixelRect = rect;
			float num79;
			int num80;
			float num83;
			if (cropFrameY)
			{
				num79 = refResolutionY;
				num80 = assetsPPU;
			}
			else if (cropFrameX)
			{
				global::UnityEngine.Rect zero = global::UnityEngine.Rect.zero;
				float num81;
				float num82;
				if (num15 == zero.x && num14 == zero.height && num13 == zero.y && num12 == zero.width)
				{
					num81 = screenWidth;
					num82 = screenHeight;
				}
				else
				{
					num81 = ((global::UnityEngine.Rect)pixelRect).width;
					num82 = ((global::UnityEngine.Rect)pixelRect).height;
				}
				num79 = (float)refResolutionX / (num81 / num82);
				num80 = assetsPPU;
			}
			else
			{
				if (upscaleRT && zoom >= 2)
				{
					orthoSize = (float)offscreenRTHeight * 0.5f / (float)assetsPPU;
					num83 = assetsPPU;
					goto IL_0fcb;
				}
				global::UnityEngine.Rect zero2 = global::UnityEngine.Rect.zero;
				num79 = ((num15 != zero2.x || num14 != zero2.height || num13 != zero2.y || num12 != zero2.width) ? ((global::UnityEngine.Rect)pixelRect).height : ((float)screenHeight));
				num80 = zoom * assetsPPU;
			}
			orthoSize = num79 * 0.5f / (float)num80;
			num83 = ((!upscaleRT && !pixelSnapping) ? ((float)(zoom * assetsPPU)) : ((float)assetsPPU));
			IL_0fcb:
			unitsPerPixel = 1f / num83;
		}

		internal global::UnityEngine.Rect CalculateFinalBlitPixelRect(int screenWidth, int screenHeight)
		{
			global::UnityEngine.Rect result;
			if (useStretchFill)
			{
				int refResolutionX = m_Component.refResolutionX;
				int refResolutionY = m_Component.refResolutionY;
				if ((float)screenWidth / (float)screenHeight > (float)refResolutionX / (float)refResolutionY)
				{
					int num = screenWidth;
					int num2;
					if ((float)refResolutionX / (float)refResolutionY * (float)screenHeight == float.PositiveInfinity)
					{
						num2 = int.MinValue;
					}
					else
					{
						float num3 = (float)refResolutionX / (float)refResolutionY * (float)screenHeight;
						num2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
					}
					int num7;
					if (num - num2 >= 0)
					{
						int num4 = screenWidth;
						int num5;
						if ((float)refResolutionX / (float)refResolutionY * (float)screenHeight == float.PositiveInfinity)
						{
							num5 = int.MinValue;
						}
						else
						{
							float num6 = (float)refResolutionX / (float)refResolutionY * (float)screenHeight;
							num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
						}
						num7 = num4 - num5;
					}
					else
					{
						int num8 = screenWidth;
						int num9;
						if ((float)refResolutionX / (float)refResolutionY * (float)screenHeight == float.PositiveInfinity)
						{
							num9 = int.MinValue;
						}
						else
						{
							float num10 = (float)refResolutionX / (float)refResolutionY * (float)screenHeight;
							num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
						}
						num7 = num8 - num9 + 1;
					}
					result = new global::UnityEngine.Rect((int)((uint)num7 >> 1 << 1) >> 1, 0f, (float)refResolutionX / (float)refResolutionY * (float)screenHeight, screenHeight);
				}
				else
				{
					int num11 = screenHeight;
					int num12;
					if ((float)screenWidth / ((float)refResolutionX / (float)refResolutionY) == float.PositiveInfinity)
					{
						num12 = int.MinValue;
					}
					else
					{
						float num13 = (float)screenWidth / ((float)refResolutionX / (float)refResolutionY);
						num12 = ((num13 == num13) ? ((!(num13 < 2.1474836E+09f)) ? int.MaxValue : ((num13 > -2.1474836E+09f) ? ((int)num13) : int.MinValue)) : 0);
					}
					int num17;
					if (num11 - num12 >= 0)
					{
						int num14 = screenHeight;
						int num15;
						if ((float)screenWidth / ((float)refResolutionX / (float)refResolutionY) == float.PositiveInfinity)
						{
							num15 = int.MinValue;
						}
						else
						{
							float num16 = (float)screenWidth / ((float)refResolutionX / (float)refResolutionY);
							num15 = ((num16 == num16) ? ((!(num16 < 2.1474836E+09f)) ? int.MaxValue : ((num16 > -2.1474836E+09f) ? ((int)num16) : int.MinValue)) : 0);
						}
						num17 = num14 - num15;
					}
					else
					{
						int num18 = screenHeight;
						int num19;
						if ((float)screenWidth / ((float)refResolutionX / (float)refResolutionY) == float.PositiveInfinity)
						{
							num19 = int.MinValue;
						}
						else
						{
							float num20 = (float)screenWidth / ((float)refResolutionX / (float)refResolutionY);
							num19 = ((num20 == num20) ? ((!(num20 < 2.1474836E+09f)) ? int.MaxValue : ((num20 > -2.1474836E+09f) ? ((int)num20) : int.MinValue)) : 0);
						}
						num17 = num18 - num19 + 1;
					}
					result = new global::UnityEngine.Rect(0f, (int)((uint)num17 >> 1 << 1) >> 1, screenWidth, (float)screenWidth / ((float)refResolutionX / (float)refResolutionY));
				}
				int refResolutionX2 = m_Component.refResolutionX;
				int num21 = screenWidth;
				int num22 = screenWidth;
				int num23 = refResolutionX2;
				int num24 = num22;
				if (num21 - num23 switch
				{
					0 => 0, 
					-1 => -num24, 
					_ => num24 / num23, 
				} * refResolutionX2 != 0)
				{
					int refResolutionY2 = m_Component.refResolutionY;
					int num25 = screenHeight;
					int num26 = screenHeight;
					int num27 = refResolutionY2;
					int num28 = num26;
					if (num25 - num27 switch
					{
						0 => 0, 
						-1 => -num28, 
						_ => num28 / num27, 
					} * refResolutionY2 == 0)
					{
						requiresUpscaling = (float)refResolutionX / (float)refResolutionY > (float)screenWidth / (float)screenHeight;
					}
				}
				else
				{
					requiresUpscaling = (float)screenWidth / (float)screenHeight > (float)refResolutionX / (float)refResolutionY;
				}
			}
			else
			{
				int num32;
				int num33;
				if (m_Component.upscaleRT)
				{
					int num29 = zoom;
					int num30 = offscreenRTWidth;
					int num31 = offscreenRTHeight;
					num32 = num30 * num29;
					num33 = num31 * num29;
				}
				else
				{
					num32 = offscreenRTWidth;
					num33 = offscreenRTHeight;
				}
				int num34 = screenWidth;
				float num35 = num32;
				int num38;
				if (num34 - ((num35 == num35) ? ((!(num35 < 2.1474836E+09f)) ? int.MaxValue : ((num35 > -2.1474836E+09f) ? ((int)num35) : int.MinValue)) : 0) >= 0)
				{
					int num36 = screenWidth;
					float num37 = num32;
					num38 = num36 - ((num37 == num37) ? ((!(num37 < 2.1474836E+09f)) ? int.MaxValue : ((num37 > -2.1474836E+09f) ? ((int)num37) : int.MinValue)) : 0);
				}
				else
				{
					int num39 = screenWidth;
					float num40 = num32;
					num38 = num39 - ((num40 == num40) ? ((!(num40 < 2.1474836E+09f)) ? int.MaxValue : ((num40 > -2.1474836E+09f) ? ((int)num40) : int.MinValue)) : 0) + 1;
				}
				float x = (int)((uint)num38 >> 1 << 1) >> 1;
				int num41 = screenHeight;
				float num42 = num33;
				int num45;
				if (num41 - ((num42 == num42) ? ((!(num42 < 2.1474836E+09f)) ? int.MaxValue : ((num42 > -2.1474836E+09f) ? ((int)num42) : int.MinValue)) : 0) >= 0)
				{
					int num43 = screenHeight;
					float num44 = num33;
					num45 = num43 - ((num44 == num44) ? ((!(num44 < 2.1474836E+09f)) ? int.MaxValue : ((num44 > -2.1474836E+09f) ? ((int)num44) : int.MinValue)) : 0);
				}
				else
				{
					int num46 = screenHeight;
					float num47 = num33;
					num45 = num46 - ((num47 == num47) ? ((!(num47 < 2.1474836E+09f)) ? int.MaxValue : ((num47 > -2.1474836E+09f) ? ((int)num47) : int.MinValue)) : 0) + 1;
				}
				result = new global::UnityEngine.Rect(x, (int)((uint)num45 >> 1 << 1) >> 1, num32, num33);
			}
			return result;
		}

		internal float CorrectCinemachineOrthoSize(float targetOrthoSize)
		{
			int num7;
			float num8;
			if (m_Component.upscaleRT)
			{
				float num = orthoSize;
				double num4;
				if (!(num / targetOrthoSize >= 0f))
				{
					if ((((double)(num / targetOrthoSize) != global::System.Math.Truncate(num / targetOrthoSize)) ? ((double)(num / targetOrthoSize) - global::System.Math.Truncate(num / targetOrthoSize)) : (((double)(num / targetOrthoSize) == 0.0) ? ((double)(num / targetOrthoSize)) : ((!((double)(num / targetOrthoSize) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num2 = -1.0;
						double num3 = global::System.Math.Truncate(num / targetOrthoSize);
						num4 = (((((num3 != num3) ? 0L : ((!(num3 < 9.223372036854776E+18)) ? long.MaxValue : ((num3 > -9.223372036854776E+18) ? ((long)num3) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num / targetOrthoSize) + num2) : global::System.Math.Truncate(num / targetOrthoSize));
					}
					else
					{
						num4 = global::System.Math.Ceiling((double)(num / targetOrthoSize) + -0.5);
					}
				}
				else if ((((double)(num / targetOrthoSize) != global::System.Math.Truncate(num / targetOrthoSize)) ? ((double)(num / targetOrthoSize) - global::System.Math.Truncate(num / targetOrthoSize)) : (((double)(num / targetOrthoSize) == 0.0) ? ((double)(num / targetOrthoSize)) : ((!((double)(num / targetOrthoSize) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num2 = 1.0;
					double num5 = global::System.Math.Truncate(num / targetOrthoSize);
					num4 = (((((num5 != num5) ? 0L : ((!(num5 < 9.223372036854776E+18)) ? long.MaxValue : ((num5 > -9.223372036854776E+18) ? ((long)num5) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num / targetOrthoSize) + num2) : global::System.Math.Truncate(num / targetOrthoSize));
				}
				else
				{
					num4 = global::System.Math.Floor((double)(num / targetOrthoSize) + 0.5);
				}
				int val;
				if (num4 == double.PositiveInfinity)
				{
					val = int.MinValue;
				}
				else
				{
					double num6 = num4;
					val = ((num6 == num6) ? ((!(num6 < 2147483648.0)) ? int.MaxValue : ((num6 > -2147483648.0) ? ((int)num6) : int.MinValue)) : 0);
				}
				num7 = global::System.Math.Max(1, val);
				num8 = orthoSize;
				cinemachineVCamZoom = num7;
			}
			else
			{
				int num9 = zoom;
				float num10 = orthoSize;
				double num13;
				if (!(num10 * (float)num9 / targetOrthoSize >= 0f))
				{
					if ((((double)(num10 * (float)num9 / targetOrthoSize) != global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize)) ? ((double)(num10 * (float)num9 / targetOrthoSize) - global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize)) : (((double)(num10 * (float)num9 / targetOrthoSize) == 0.0) ? ((double)(num10 * (float)num9 / targetOrthoSize)) : ((!((double)(num10 * (float)num9 / targetOrthoSize) < 0.0)) ? 0.0 : -0.0))) == -0.5)
					{
						double num11 = -1.0;
						double num12 = global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize);
						num13 = (((((num12 != num12) ? 0L : ((!(num12 < 9.223372036854776E+18)) ? long.MaxValue : ((num12 > -9.223372036854776E+18) ? ((long)num12) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize) + num11) : global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize));
					}
					else
					{
						num13 = global::System.Math.Ceiling((double)(num10 * (float)num9 / targetOrthoSize) + -0.5);
					}
				}
				else if ((((double)(num10 * (float)num9 / targetOrthoSize) != global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize)) ? ((double)(num10 * (float)num9 / targetOrthoSize) - global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize)) : (((double)(num10 * (float)num9 / targetOrthoSize) == 0.0) ? ((double)(num10 * (float)num9 / targetOrthoSize)) : ((!((double)(num10 * (float)num9 / targetOrthoSize) < 0.0)) ? 0.0 : -0.0))) == 0.5)
				{
					double num11 = 1.0;
					double num14 = global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize);
					num13 = (((((num14 != num14) ? 0L : ((!(num14 < 9.223372036854776E+18)) ? long.MaxValue : ((num14 > -9.223372036854776E+18) ? ((long)num14) : long.MinValue))) & 1L) != 0L) ? (global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize) + num11) : global::System.Math.Truncate(num10 * (float)num9 / targetOrthoSize));
				}
				else
				{
					num13 = global::System.Math.Floor((double)(num10 * (float)num9 / targetOrthoSize) + 0.5);
				}
				int val2;
				if (num13 == double.PositiveInfinity)
				{
					val2 = int.MinValue;
				}
				else
				{
					double num15 = num13;
					val2 = ((num15 == num15) ? ((!(num15 < 2147483648.0)) ? int.MaxValue : ((num15 > -2147483648.0) ? ((int)num15) : int.MinValue)) : 0);
				}
				num7 = global::System.Math.Max(1, val2);
				int num16 = zoom;
				float num17 = orthoSize;
				cinemachineVCamZoom = num7;
				num8 = num17 * (float)num16;
			}
			if (!m_Component.upscaleRT)
			{
				if (m_Component.pixelSnapping)
				{
					return num8 / (float)num7;
				}
				IPixelPerfectCamera component = m_Component;
				int num18 = cinemachineVCamZoom;
				unitsPerPixel = 1f / (float)(component.assetsPPU * num18);
			}
			return num8 / (float)num7;
		}
	}
}
