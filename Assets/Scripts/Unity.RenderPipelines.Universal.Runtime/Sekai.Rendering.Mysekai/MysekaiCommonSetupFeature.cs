using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Sekai.Rendering.Mysekai
{
	public class MysekaiCommonSetupFeature : global::UnityEngine.Rendering.Universal.ScriptableRendererFeature
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Rendering.Universal.RenderPassEvent renderPassEvent;

		private MysekaiCommonSetupPass _mysekaiCommonSetupPass;

		public override void Create()
		{
			_mysekaiCommonSetupPass = new MysekaiCommonSetupPass();
		}

		public override void AddRenderPasses(global::UnityEngine.Rendering.Universal.ScriptableRenderer renderer, ref global::UnityEngine.Rendering.Universal.RenderingData renderingData)
		{
			if (renderingData.cameraData.cameraType == global::UnityEngine.CameraType.Game)
			{
				float num = renderingData.cameraData.renderType switch
				{
					global::UnityEngine.Rendering.Universal.CameraRenderType.Base => MysekaiRenderSettings.RenderScale, 
					global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay => MysekaiRenderSettings.ScreenRenderScale, 
					_ => throw new global::System.ArgumentOutOfRangeException(), 
				};
				int width = global::UnityEngine.Screen.width;
				int height = global::UnityEngine.Screen.height;
				ref global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor = ref renderingData.cameraData.cameraTargetDescriptor;
				int width2;
				if ((float)global::System.Math.Floor(num * (float)width) == float.PositiveInfinity)
				{
					width2 = int.MinValue;
				}
				else
				{
					float num2 = (float)global::System.Math.Floor(num * (float)width);
					width2 = ((num2 == num2) ? ((!(num2 < 2.1474836E+09f)) ? int.MaxValue : ((num2 > -2.1474836E+09f) ? ((int)num2) : int.MinValue)) : 0);
				}
				cameraTargetDescriptor.width = width2;
				ref global::UnityEngine.RenderTextureDescriptor cameraTargetDescriptor2 = ref renderingData.cameraData.cameraTargetDescriptor;
				int height2;
				if ((float)global::System.Math.Floor(num * (float)height) == float.PositiveInfinity)
				{
					height2 = int.MinValue;
				}
				else
				{
					float num3 = (float)global::System.Math.Floor(num * (float)height);
					height2 = ((num3 == num3) ? ((!(num3 < 2.1474836E+09f)) ? int.MaxValue : ((num3 > -2.1474836E+09f) ? ((int)num3) : int.MinValue)) : 0);
				}
				cameraTargetDescriptor2.height = height2;
				int width3;
				if ((float)global::System.Math.Floor(num * (float)width) == float.PositiveInfinity)
				{
					width3 = int.MinValue;
				}
				else
				{
					float num4 = (float)global::System.Math.Floor(num * (float)width);
					width3 = ((num4 == num4) ? ((!(num4 < 2.1474836E+09f)) ? int.MaxValue : ((num4 > -2.1474836E+09f) ? ((int)num4) : int.MinValue)) : 0);
				}
				int height3;
				if ((float)global::System.Math.Floor(num * (float)height) == float.PositiveInfinity)
				{
					height3 = int.MinValue;
				}
				else
				{
					float num5 = (float)global::System.Math.Floor(num * (float)height);
					height3 = ((num5 == num5) ? ((!(num5 < 2.1474836E+09f)) ? int.MaxValue : ((num5 > -2.1474836E+09f) ? ((int)num5) : int.MinValue)) : 0);
				}
				global::UnityEngine.Rendering.RTHandles.SetReferenceSize(width3, height3);
				if (renderingData.cameraData.renderType != global::UnityEngine.Rendering.Universal.CameraRenderType.Overlay)
				{
					MysekaiCommonSetupPass mysekaiCommonSetupPass = _mysekaiCommonSetupPass;
					mysekaiCommonSetupPass.renderPassEvent = renderPassEvent;
					renderer.EnqueuePass(mysekaiCommonSetupPass);
				}
			}
		}
	}
}
