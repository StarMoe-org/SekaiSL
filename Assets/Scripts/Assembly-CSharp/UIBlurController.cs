using Sekai.Rendering;
using UnityEngine;

[global::UnityEngine.ExecuteAlways]
public class UIBlurController : global::UnityEngine.MonoBehaviour
{
	[global::UnityEngine.RangeAttribute(0.1f, 2f)]
	[global::UnityEngine.SerializeField]
	private float m_BlurSamplingDistance = 1f;

	[global::UnityEngine.RangeAttribute(0.2f, 1f)]
	[global::UnityEngine.SerializeField]
	private float m_CaptureResolutionScale = 0.5f;

	public float BlurSamplingDistance
	{
		get
		{
			return m_BlurSamplingDistance;
		}
		set
		{
			m_BlurSamplingDistance = value;
		}
	}

	public float CaptureResolutionScale
	{
		get
		{
			return m_CaptureResolutionScale;
		}
		set
		{
			m_CaptureResolutionScale = value;
		}
	}

	private void Update()
	{
		global::Sekai.Rendering.SekaiUIBlurParameter blur = global::Sekai.Rendering.SekaiUIEffectSettings.Blur;
		if (blur != null)
		{
			float blurSamplingDistance = m_BlurSamplingDistance;
			blur.CaptureResolutionScale = m_CaptureResolutionScale;
			blur.BlurSamplingDistance = blurSamplingDistance;
		}
	}
}
