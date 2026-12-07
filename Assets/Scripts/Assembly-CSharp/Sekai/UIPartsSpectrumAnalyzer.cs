using System;
using System.Collections.Generic;
using CP;
using ReSekai.Decompiler;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class UIPartsSpectrumAnalyzer : global::UnityEngine.MonoBehaviour
	{
		[global::System.SerializableAttribute]
		public class SpectrumView
		{
			[global::UnityEngine.SerializeField]
			private global::Sekai.UI.CustomImage barImage;

			[global::UnityEngine.SerializeField]
			private int bufferIndex;

			public global::Sekai.UI.CustomImage BarImage
			{
				get
				{
					return barImage;
				}
				set
				{
					barImage = value;
				}
			}

			public int BufferIndex
			{
				get
				{
					return bufferIndex;
				}
				set
				{
					bufferIndex = value;
				}
			}
		}

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.UIPartsSpectrumAnalyzer.SpectrumView> views;

		private bool _useInGameBGM;

		private const float BASE_LEVEL_THRESHOLD = 0.02f;

		private float[] buffers;

		private global::UnityEngine.Vector3 zeroScale = new global::UnityEngine.Vector3
		{
			x = 1f,
			z = 1f
		};

		private global::UnityEngine.Vector3 tempScale;

		private global::UnityEngine.Vector3 pausedScale;

		private void Awake()
		{
			buffers = new float[16];
			if (views != null)
			{
				SetupSpectrumView(zeroScale);
			}
		}

		private void OnDisable()
		{
			SetupSpectrumView(zeroScale);
		}

		private void Update()
		{
			if (views == null)
			{
				return;
			}
			bool useInGameBGM = _useInGameBGM;
			SoundManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			bool flag = ((!useInGameBGM) ? instance.IsPausedBGM : instance.IsPausedIngameBGM);
			bool useInGameBGM2 = _useInGameBGM;
			SoundManager instance2 = global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance;
			bool flag2;
			if (useInGameBGM2)
			{
				flag2 = instance2.IsPlayingIngameBGM;
				if (!flag || !useInGameBGM2)
				{
					goto IL_0130;
				}
			}
			else
			{
				flag2 = instance2.IsPlayingBGM;
				if (!flag || useInGameBGM2)
				{
					goto IL_0130;
				}
			}
			float x = pausedScale.x;
			float y = pausedScale.y;
			float z = pausedScale.z;
			goto IL_0530;
			IL_0130:
			if (flag2)
			{
				try
				{
					if (_useInGameBGM)
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer.GetIngameSpectrumLevels(ref buffers);
					}
					else
					{
						global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.BGMPlayer.GetSpectrumLevels(ref buffers);
					}
					global::System.Collections.Generic.List<global::Sekai.UIPartsSpectrumAnalyzer.SpectrumView> list = views;
					for (int num = 0; num < list.Count; num++)
					{
						float[] array = buffers;
						int bufferIndex = list[num].BufferIndex;
						int num2 = array.Length;
						global::System.Collections.Generic.List<global::Sekai.UIPartsSpectrumAnalyzer.SpectrumView> list2 = views;
						float num3 = array[bufferIndex];
						global::Sekai.UI.CustomImage barImage = list2[num].BarImage;
						if (num3 < 0.02f)
						{
							barImage.transform.localScale = zeroScale;
						}
						else
						{
							float num4 = global::ReSekai.Decompiler.NativeImports.log10f(num3);
							ref global::UnityEngine.Vector3 reference = ref tempScale;
							float num5 = global::System.Math.Abs(num4 * 20f) / 34f;
							float num6 = 1f;
							float num7 = num5;
							uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
							uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
							reference.y = ((num7 == num6) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | num9)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : ((!(num7 < num6)) ? num6 : num7))))));
							barImage.transform.localScale = tempScale;
						}
						list = views;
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
			x = zeroScale.x;
			y = zeroScale.y;
			z = zeroScale.z;
			IL_0530:
			SetupSpectrumView(new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			});
		}

		private void Reset()
		{
			SetupSpectrumView(zeroScale);
		}

		private void Pause()
		{
			SetupSpectrumView(pausedScale);
		}

		private void SetupSpectrumView(global::UnityEngine.Vector3 scale)
		{
			foreach (SpectrumView view in views)
			{
				view.BarImage.transform.localScale = scale;
			}
		}

		public void SetUseInGameBGM(bool useInGameBGM)
		{
			_useInGameBGM = useInGameBGM;
		}

		public void Show()
		{
			gameObject.SetActive(value: true);
		}

		public void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public UIPartsSpectrumAnalyzer()
		{
			global::UnityEngine.Vector3 one = global::UnityEngine.Vector3.one;
			pausedScale = new global::UnityEngine.Vector3
			{
				x = 1f,
				y = 0.05f,
				z = 1f
			};
			tempScale = one;
		}
	}
}
