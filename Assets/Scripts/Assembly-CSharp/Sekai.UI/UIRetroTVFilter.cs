using System;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.UI
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.CanvasRenderer))]
	[global::UnityEngine.ExecuteInEditMode]
	public class UIRetroTVFilter : global::UnityEngine.UI.MaskableGraphic
	{
		private readonly string SHADER_PATH = "Custom/UI/Background/RetroTV";

		private readonly string STENCIL_SHADER_PATH = "Custom/UI/Background/Stencil/RetroTV";

		private readonly int SIMULATE_FRAME_RATE = global::UnityEngine.Shader.PropertyToID("_SimulateFrameRate");

		private readonly int ENABLE_VERTICAL_LINE = global::UnityEngine.Shader.PropertyToID("_EnableVerticalLine");

		private readonly int ENABLE_SCAN_LINE = global::UnityEngine.Shader.PropertyToID("_EnableScanLine");

		private readonly int ENABLE_SCAN_LINE_TAIL = global::UnityEngine.Shader.PropertyToID("_EnableScanLineTail");

		private readonly int SCAN_LINE_SCALE = global::UnityEngine.Shader.PropertyToID("_ScanLineScale");

		private readonly int SCAN_LINE_TAIL = global::UnityEngine.Shader.PropertyToID("_ScanLineTail");

		private readonly int SCAN_LINE_TAIL_SPEED = global::UnityEngine.Shader.PropertyToID("_ScanLineTailSpeed");

		private readonly int ENABLE_BARREL = global::UnityEngine.Shader.PropertyToID("_EnableBarrel");

		private readonly int BARREL_STRENGTH = global::UnityEngine.Shader.PropertyToID("_BarrelStrength");

		private readonly int BARREL_PINTCH = global::UnityEngine.Shader.PropertyToID("_BarrelPintch");

		private readonly int COLOR_NOISE_RATIO = global::UnityEngine.Shader.PropertyToID("_ColorNoiseRatio");

		private readonly int NOISE_FACTOR = global::UnityEngine.Shader.PropertyToID("_NoiseFactor");

		private readonly int NOISE_OFFSET = global::UnityEngine.Shader.PropertyToID("_NoiseOffset");

		private readonly int SIN_NOISE_WIDTH = global::UnityEngine.Shader.PropertyToID("_SinNoiseWidth");

		private readonly int SIN_NOISE_SCALE = global::UnityEngine.Shader.PropertyToID("_SinNoiseScale");

		private readonly int SIN_NOISE_OFFSET = global::UnityEngine.Shader.PropertyToID("_SinNoiseOffset");

		private readonly int ENABLE_VIGNET = global::UnityEngine.Shader.PropertyToID("_EnableVignet");

		private readonly int VIGNET_FACTOR;

		[global::UnityEngine.RangeAttribute(0.1f, 60f)]
		[global::UnityEngine.SerializeField]
		private float simulateFrameRate;

		[global::UnityEngine.SerializeField]
		private bool enableVerticalLine;

		[global::UnityEngine.SerializeField]
		private bool enableScanLine;

		[global::UnityEngine.SerializeField]
		private bool enableScanLineTail;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(0f)]
		private float scanLineScale;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(0f)]
		private float scanLineTail;

		[global::UnityEngine.SerializeField]
		private float scanLineTailSpeed;

		[global::UnityEngine.SerializeField]
		private bool enableBarrel;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		private float barrelStrength;

		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float barrelPintch;

		[global::UnityEngine.SerializeField]
		private float sinNoiseWidth;

		[global::UnityEngine.SerializeField]
		private float sinNoiseScale;

		[global::UnityEngine.SerializeField]
		private float sinNoiseOffset;

		[global::UnityEngine.SerializeField]
		private bool enableVignet;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.MinAttribute(0f)]
		private float vignetFactor;

		public float SimulateFrameRate
		{
			get
			{
				return simulateFrameRate;
			}
			set
			{
				float num4;
				if (!(value < 0.1f))
				{
					float num = 60f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0.1f;
				}
				simulateFrameRate = num4;
			}
		}

		public bool EnableVerticalLine
		{
			get
			{
				return enableVerticalLine;
			}
			set
			{
				enableVerticalLine = value;
			}
		}

		public bool EnableScanLine
		{
			get
			{
				return enableScanLine;
			}
			set
			{
				enableScanLine = value;
			}
		}

		public bool EnableScanLineTail
		{
			get
			{
				return enableScanLineTail;
			}
			set
			{
				enableScanLineTail = value;
			}
		}

		public float ScanLineScale
		{
			get
			{
				return scanLineScale;
			}
			set
			{
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				scanLineScale = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(value > num)) ? num : value))))));
			}
		}

		public float ScanLineTail
		{
			get
			{
				return scanLineTail;
			}
			set
			{
				float num = 0f;
				uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
				uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
				scanLineTail = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 & num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num3)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num2)) : ((!(value > num)) ? num : value))))));
			}
		}

		public float ScanLineTailSpeed
		{
			get
			{
				return scanLineTailSpeed;
			}
			set
			{
				scanLineTailSpeed = value;
			}
		}

		public bool EnableBarrel
		{
			get
			{
				return enableBarrel;
			}
			set
			{
				enableBarrel = value;
			}
		}

		public float BarrelStrength
		{
			get
			{
				return barrelStrength;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				barrelStrength = num4;
			}
		}

		public float BarrelPintch
		{
			get
			{
				return barrelPintch;
			}
			set
			{
				float num4;
				if (!(value < 0f))
				{
					float num = 1f;
					uint num2 = (uint)global::System.BitConverter.SingleToInt32Bits(value);
					uint num3 = (uint)global::System.BitConverter.SingleToInt32Bits(num);
					num4 = ((value == num) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | num3)) : (((num2 & 0x7FFFFFFF) > 2139095040 && (num2 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040 && (num3 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : (((num2 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num2 | 0x400000)) : (((num3 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num3 | 0x400000)) : ((!(value < num)) ? num : value))))));
				}
				else
				{
					num4 = 0f;
				}
				barrelPintch = num4;
			}
		}

		public float SinNoiseWidth
		{
			get
			{
				return sinNoiseWidth;
			}
			set
			{
				sinNoiseWidth = value;
			}
		}

		public float SinNoiseScale
		{
			get
			{
				return sinNoiseScale;
			}
			set
			{
				sinNoiseScale = value;
			}
		}

		public float SinNoiseOffset
		{
			get
			{
				return sinNoiseOffset;
			}
			set
			{
				sinNoiseOffset = value;
			}
		}

		public bool EnableVignet
		{
			get
			{
				return enableVignet;
			}
			set
			{
				enableVignet = value;
			}
		}

		public float VignetFactor
		{
			get
			{
				return vignetFactor;
			}
			set
			{
				float num = vignetFactor;
				float num2 = 0f;
				float num3 = num;
				uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
				uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
				vignetFactor = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num5)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : global::System.BitConverter.Int32BitsToSingle((int)num4)) : ((!(num3 > num2)) ? num2 : num3))))));
			}
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			LoadMaterial();
			SendParameterToMaterial();
		}

		protected override void OnTransformParentChanged()
		{
			base.OnTransformParentChanged();
			LoadMaterial();
		}

		private void LateUpdate()
		{
			SendParameterToMaterial();
		}

		private void SendParameterToMaterial()
		{
			m_Material.SetFloat(SIMULATE_FRAME_RATE, simulateFrameRate);
			m_Material.SetFloat(ENABLE_VERTICAL_LINE, enableVerticalLine ? 1f : 0f);
			m_Material.SetFloat(ENABLE_SCAN_LINE, enableScanLine ? 1f : 0f);
			m_Material.SetFloat(ENABLE_SCAN_LINE_TAIL, enableScanLineTail ? 1f : 0f);
			m_Material.SetFloat(SCAN_LINE_TAIL, scanLineTail);
			m_Material.SetFloat(SCAN_LINE_SCALE, scanLineScale);
			m_Material.SetFloat(nameID: SCAN_LINE_TAIL_SPEED, value: -scanLineTailSpeed);
			m_Material.SetFloat(ENABLE_BARREL, enableBarrel ? 1f : 0f);
			m_Material.SetFloat(BARREL_STRENGTH, barrelStrength);
			m_Material.SetFloat(BARREL_PINTCH, 1f - barrelPintch);
			m_Material.SetFloat(SIN_NOISE_WIDTH, sinNoiseWidth);
			m_Material.SetFloat(SIN_NOISE_SCALE, sinNoiseScale);
			m_Material.SetFloat(SIN_NOISE_OFFSET, sinNoiseOffset);
			m_Material.SetFloat(ENABLE_VIGNET, enableVignet ? 1f : 0f);
			m_Material.SetFloat(VIGNET_FACTOR, vignetFactor);
		}

		private void LoadMaterial()
		{
			m_Material = new global::UnityEngine.Material(global::UnityEngine.Shader.Find((!(gameObject.GetComponentInParent<global::UnityEngine.UI.Mask>() != null)) ? SHADER_PATH : STENCIL_SHADER_PATH));
			m_Material.hideFlags = global::UnityEngine.HideFlags.DontSave;
		}

		public UIRetroTVFilter()
		{
			int vIGNET_FACTOR = global::UnityEngine.Shader.PropertyToID("_VignetFactor");
			enableVerticalLine = true;
			enableScanLine = true;
			simulateFrameRate = 30f;
			scanLineTailSpeed = 1f;
			VIGNET_FACTOR = vIGNET_FACTOR;
			enableScanLineTail = true;
			enableBarrel = true;
			enableVignet = true;
			scanLineScale = 500f;
			scanLineTail = 1.9f;
			vignetFactor = 15f;
		}
	}
}
