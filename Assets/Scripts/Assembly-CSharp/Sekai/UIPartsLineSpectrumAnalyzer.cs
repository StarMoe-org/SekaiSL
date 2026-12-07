using System;
using CP;
using ReSekai.Decompiler;
using UnityEngine;

namespace Sekai
{
	public class UIPartsLineSpectrumAnalyzer : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.LineRenderer line;

		[global::UnityEngine.SerializeField]
		private float lineWidth = 0.01f;

		[global::UnityEngine.SerializeField]
		private int startBuffer;

		[global::UnityEngine.SerializeField]
		private int endBuffer = 16;

		private float[] buffers;

		private global::UnityEngine.Vector3 zeroScale = new global::UnityEngine.Vector3
		{
			x = 1f,
			z = 1f
		};

		private global::UnityEngine.RectTransform rect;

		private void Awake()
		{
			if (!(line == null))
			{
				Reset();
				rect = GetComponent<global::UnityEngine.RectTransform>();
				global::UnityEngine.LineRenderer lineRenderer = line;
				int num = startBuffer;
				lineRenderer.positionCount = ((((endBuffer & 0x7FFFFFFF) - (num & 0x7FFFFFFF)) & 0x7FFFFFFF) << 1) + 2;
				buffers = new float[128];
			}
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
			Reset();
		}

		private void Update()
		{
			if (line == null)
			{
				return;
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.IsPlayingBGM)
			{
				try
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer.GetSpectrumLevels(ref buffers);
					line.widthMultiplier = lineWidth;
					global::UnityEngine.LineRenderer lineRenderer = line;
					int num = 0;
					bool flag = false;
					while (num < lineRenderer.positionCount)
					{
						global::UnityEngine.Vector3 position = line.GetPosition(num);
						float y;
						if (num == 0)
						{
							y = position.y;
						}
						else if (num >= line.positionCount + -1)
						{
							y = position.y;
						}
						else
						{
							float num2 = global::ReSekai.Decompiler.NativeImports.log10f(buffers[startBuffer + ((int)((uint)((num + -1 < 0) ? num : (num + -1)) >> 1 << 1) >> 1)]);
							global::UnityEngine.Vector2 sizeDelta = rect.sizeDelta;
							float num14;
							if (flag)
							{
								float num3 = global::System.Math.Abs(num2 * 20f) / 36f;
								float num4 = 1f;
								float num5 = num3;
								uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
								uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
								float num13;
								if (((num5 == num4) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | num7)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : ((!(num5 < num4)) ? num4 : num5)))))) > 0.35f)
								{
									float num8 = global::System.Math.Abs(num2 * 20f) / 36f;
									float num9 = 1f;
									float num10 = num8;
									uint num11 = (uint)global::System.BitConverter.SingleToInt32Bits(num10);
									uint num12 = (uint)global::System.BitConverter.SingleToInt32Bits(num9);
									num13 = ((num10 == num9) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | num12)) : (((num11 & 0x7FFFFFFF) > 2139095040 && (num11 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040 && (num12 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : (((num11 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num11 | 0x400000)) : (((num12 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num12 | 0x400000)) : ((!(num10 < num9)) ? num9 : num10)))))) + -0.35f;
								}
								else
								{
									num13 = 0f;
								}
								num14 = num13 * (sizeDelta.y * 0.5f);
							}
							else
							{
								float num15 = global::System.Math.Abs(num2 * 20f) / 36f;
								float num16 = 1f;
								float num17 = num15;
								uint num18 = (uint)global::System.BitConverter.SingleToInt32Bits(num17);
								uint num19 = (uint)global::System.BitConverter.SingleToInt32Bits(num16);
								float num25;
								if (((num17 == num16) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | num19)) : (((num18 & 0x7FFFFFFF) > 2139095040 && (num18 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040 && (num19 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : (((num18 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num18 | 0x400000)) : (((num19 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num19 | 0x400000)) : ((!(num17 < num16)) ? num16 : num17)))))) > 0.35f)
								{
									float num20 = global::System.Math.Abs(num2 * 20f) / 36f;
									float num21 = 1f;
									float num22 = num20;
									uint num23 = (uint)global::System.BitConverter.SingleToInt32Bits(num22);
									uint num24 = (uint)global::System.BitConverter.SingleToInt32Bits(num21);
									num25 = ((num22 == num21) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | num24)) : (((num23 & 0x7FFFFFFF) > 2139095040 && (num23 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040 && (num24 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : (((num23 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num23 | 0x400000)) : (((num24 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num24 | 0x400000)) : ((!(num22 < num21)) ? num21 : num22)))))) + -0.35f;
								}
								else
								{
									num25 = 0f;
								}
								num14 = -(num25 * (sizeDelta.y * 0.5f));
							}
							y = num14;
						}
						int positionCount = line.positionCount;
						global::UnityEngine.RectTransform rectTransform = rect;
						float x;
						if (num == positionCount)
						{
							x = rectTransform.sizeDelta.x;
						}
						else
						{
							global::UnityEngine.Vector2 sizeDelta2 = rectTransform.sizeDelta;
							int positionCount2 = line.positionCount;
							x = sizeDelta2.x * ((float)num / (float)positionCount2);
						}
						line.SetPosition(num, new global::UnityEngine.Vector3
						{
							x = x,
							y = y,
							z = position.z
						});
						lineRenderer = line;
						int num26 = num + 1;
						flag = !flag;
						num = num26;
					}
					return;
				}
				catch (global::System.Exception exception)
				{
					global::CP.LogUtility.LogException(exception);
					enabled = false;
					return;
				}
			}
			Reset();
		}

		private void Reset()
		{
			global::UnityEngine.LineRenderer lineRenderer = line;
			for (int num = 0; num < lineRenderer.positionCount; num++)
			{
				line.SetPosition(num, global::UnityEngine.Vector3.zero);
				lineRenderer = line;
			}
		}
	}
}
