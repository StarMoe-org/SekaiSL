using System.Collections.Generic;
using UnityEngine;

namespace Sekai.Core.Live
{
	[global::UnityEngine.ExecuteInEditMode]
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.ParticleSystem))]
	public class ParticleShaderSettings : global::UnityEngine.MonoBehaviour
	{
		public enum Mode
		{
			Additive,
			AlphaBlend
		}

		[global::UnityEngine.SerializeField]
		private Mode mode;

		private global::System.Collections.Generic.List<global::UnityEngine.ParticleSystemVertexStream> streams = new global::System.Collections.Generic.List<global::UnityEngine.ParticleSystemVertexStream>();

		private void Awake()
		{
			UpdateMode();
		}

		private void UpdateMode()
		{
			global::UnityEngine.ParticleSystemRenderer component = GetComponent<global::UnityEngine.ParticleSystemRenderer>();
			if (component != null)
			{
				component.GetActiveVertexStreams(streams);
				if (!streams.Contains(global::UnityEngine.ParticleSystemVertexStream.Custom1X))
				{
					streams.Add(global::UnityEngine.ParticleSystemVertexStream.Custom1X);
				}
				component.SetActiveVertexStreams(streams);
			}
			global::UnityEngine.ParticleSystem component2 = GetComponent<global::UnityEngine.ParticleSystem>();
			if (component2 != null)
			{
				global::UnityEngine.ParticleSystem.CustomDataModule customData = component2.customData;
				customData.enabled = true;
				customData.SetMode(global::UnityEngine.ParticleSystemCustomData.Custom1, global::UnityEngine.ParticleSystemCustomDataMode.Vector);
				customData.SetVectorComponentCount(global::UnityEngine.ParticleSystemCustomData.Custom1, 1);
				switch (mode)
				{
				case Mode.AlphaBlend:
				{
					global::UnityEngine.ParticleSystem.MinMaxCurve minMaxCurve2 = default;
					customData.SetVector(global::UnityEngine.ParticleSystemCustomData.Custom1, 0, new global::UnityEngine.ParticleSystem.MinMaxCurve(0f));
					break;
				}
				case Mode.Additive:
				{
					global::UnityEngine.ParticleSystem.MinMaxCurve minMaxCurve = default;
					customData.SetVector(global::UnityEngine.ParticleSystemCustomData.Custom1, 0, new global::UnityEngine.ParticleSystem.MinMaxCurve(1f));
					break;
				}
				}
			}
		}
	}
}
