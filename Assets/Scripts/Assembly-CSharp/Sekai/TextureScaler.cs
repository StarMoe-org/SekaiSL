using System;
using CP;
using JetBrains.Annotations;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

namespace Sekai
{
	public sealed class TextureScaler
	{
		public unsafe global::UnityEngine.Texture2D Execute(global::UnityEngine.Texture2D sourceTex, int newWidth, int newHeight, bool destroySource = true)
		{
			global::UnityEngine.Texture2D texture2D;
			if (sourceTex == null)
			{
				global::CP.LogUtility.LogError("テクスチャが適切に指定されませんでした.");
				texture2D = null;
			}
			else
			{
				global::Unity.Collections.NativeArray<global::UnityEngine.Color32> rawTextureData = sourceTex.GetRawTextureData<global::UnityEngine.Color32>();
				global::Unity.Collections.NativeArray<global::UnityEngine.Color32> nativeArray = default;
				nativeArray = new global::Unity.Collections.NativeArray<global::UnityEngine.Color32>(newHeight * newWidth, global::Unity.Collections.Allocator.Temp);
				int width = sourceTex.width;
				int height = sourceTex.height;
				if (newHeight >= 1)
				{
					int num = 0;
					int num2 = 0;
					while (true)
					{
						if (newWidth >= 1)
						{
							int num3 = 0;
							long num4 = 0L;
							while (true)
							{
								int width2 = sourceTex.width;
								void* unsafeBufferPointerWithoutChecks = global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(rawTextureData);
								int num5;
								if ((float)global::System.Math.Floor((float)width / (float)newWidth * (float)num3) == float.PositiveInfinity)
								{
									num5 = int.MinValue;
								}
								else
								{
									float num6 = (float)global::System.Math.Floor((float)width / (float)newWidth * (float)num3);
									num5 = ((num6 == num6) ? ((!(num6 < 2.1474836E+09f)) ? int.MaxValue : ((num6 > -2.1474836E+09f) ? ((int)num6) : int.MinValue)) : 0);
								}
								int num7 = num5;
								int num8 = width2;
								int num9;
								if ((float)global::System.Math.Floor((float)height / (float)newHeight * (float)num) == float.PositiveInfinity)
								{
									num9 = int.MinValue;
								}
								else
								{
									float num10 = (float)global::System.Math.Floor((float)height / (float)newHeight * (float)num);
									num9 = ((num10 == num10) ? ((!(num10 < 2.1474836E+09f)) ? int.MaxValue : ((num10 > -2.1474836E+09f) ? ((int)num10) : int.MinValue)) : 0);
								}
								global::UnityEngine.Color32 color = *(global::UnityEngine.Color32*)((byte*)unsafeBufferPointerWithoutChecks + ((num7 + num8 * num9) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Color32));
								*(global::UnityEngine.Color32*)((byte*)global::Unity.Collections.LowLevel.Unsafe.NativeArrayUnsafeUtility.GetUnsafeBufferPointerWithoutChecks(nativeArray) + ((num2 + num3) & 0x3FFFFFFFFFFFFFFFL) * (uint)sizeof(global::UnityEngine.Color32)) = color;
								if ((uint)newWidth == num4 + 1L)
								{
									break;
								}
								num3++;
								num4++;
							}
						}
						if (num + 1 == newHeight)
						{
							break;
						}
						num++;
						num2 += newWidth;
					}
				}
				texture2D = new global::UnityEngine.Texture2D(newWidth, newHeight, sourceTex.format, mipChain: false);
				texture2D.SetPixelData(nativeArray, 0);
				texture2D.Apply();
				rawTextureData.Dispose();
				nativeArray.Dispose();
				if (destroySource)
				{
					UnityEngine.Object.Destroy(sourceTex);
				}
			}
			return texture2D;
		}

		public global::UnityEngine.Texture2D ExecuteByRenderTexture([global::JetBrains.Annotations.NotNullAttribute] global::UnityEngine.Texture2D source, int width, int height, bool destroySource = true)
		{
			global::UnityEngine.RenderTexture temporary = global::UnityEngine.RenderTexture.GetTemporary(width, height);
			global::UnityEngine.Graphics.Blit(source, temporary);
			global::UnityEngine.RenderTexture active = global::UnityEngine.RenderTexture.active;
			global::UnityEngine.RenderTexture.active = temporary;
			global::UnityEngine.Texture2D texture2D = new global::UnityEngine.Texture2D(width, height);
			texture2D.ReadPixels(new global::UnityEngine.Rect(0f, 0f, width, height), 0, 0);
			texture2D.Apply();
			global::UnityEngine.RenderTexture.active = active;
			global::UnityEngine.RenderTexture.ReleaseTemporary(temporary);
			if (destroySource)
			{
				UnityEngine.Object.Destroy(source);
			}
			return texture2D;
		}
	}
}
