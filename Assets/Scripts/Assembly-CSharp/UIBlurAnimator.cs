using System;
using ReSekai.Decompiler;
using UnityEngine;

public class UIBlurAnimator : global::UnityEngine.MonoBehaviour
{
	private const float AnimationInterval = 2f;

	private UIBlurController controller;

	private void Start()
	{
		controller = GetComponent<UIBlurController>();
	}

	private void Update()
	{
		if (!(controller == null))
		{
			UIBlurController uIBlurController = controller;
			float time = global::UnityEngine.Time.time;
			if (uIBlurController is null)
			{
				throw new global::System.NullReferenceException();
			}
			uIBlurController.BlurSamplingDistance = global::ReSekai.Decompiler.NativeImports.fmodf(time, 2f);
		}
	}
}
