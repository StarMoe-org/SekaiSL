using System;
using Sekai.Rendering.Components;
using Sekai.Rendering.Components.PostProcessV2;
using UnityEngine;
using UnityEngine.Rendering;
using sekai_rendering.Runtime.Components;

namespace Sekai.Rendering
{
	public class SekaiVolume : global::System.IDisposable
	{
		private global::UnityEngine.Rendering.Volume volume;

		private global::UnityEngine.Rendering.VolumeProfile volumeProfile;

		public global::Sekai.Rendering.Components.PostProcessV2.Vignette Vignette;

		public global::Sekai.Rendering.Components.LightOverlay LightOverlay;

		public global::Sekai.Rendering.Components.IncidentLight IncidentLight;

		public global::Sekai.Rendering.Components.Saturation Saturation;

		public global::Sekai.Rendering.Components.Solarisation Solarisation;

		public global::Sekai.Rendering.Components.FadeOutBeforeProp FadeOutBeforeProp;

		public global::Sekai.Rendering.Components.FadeOut FadeOut;

		public global::Sekai.Rendering.Components.SaturationBlur SaturationBlur;

		public global::Sekai.Rendering.Components.LegacyLut Lut;

		public global::Sekai.Rendering.Components.LegacyBloom Bloom;

		public global::Sekai.Rendering.Components.LegacyDof LegacyDof;

		public global::Sekai.Rendering.Components.DirectionalBlur DirectionalBlur;

		public global::Sekai.Rendering.Components.SekaiDof SekaiDof;

		public global::Sekai.Rendering.Components.Antialiasing Antialiasing;

		public global::Sekai.Rendering.Components.ScreenDistortion ScreenDistortion;

		public global::sekai_rendering.Runtime.Components.ChromaticAberration ChromaticAberration;

		public bool Enabled
		{
			get
			{
				return volume.enabled;
			}
			set
			{
				volume.enabled = value;
			}
		}

		public void SetupVolume(global::UnityEngine.GameObject gameObject, string profileName)
		{
			if (!gameObject.TryGetComponent<global::UnityEngine.Rendering.Volume>(out this.volume))
			{
				this.volume = gameObject.AddComponent<global::UnityEngine.Rendering.Volume>();
			}
			global::UnityEngine.Rendering.Volume volume = this.volume;
			volume.weight = 1f;
			volume.isGlobal = true;
			if (volumeProfile == null)
			{
				global::UnityEngine.Rendering.VolumeProfile template = global::UnityEngine.Resources.Load<global::UnityEngine.Rendering.VolumeProfile>("Profiles/" + profileName);
				volumeProfile = global::UnityEngine.ScriptableObject.CreateInstance<global::UnityEngine.Rendering.VolumeProfile>();
				volumeProfile.hideFlags = global::UnityEngine.HideFlags.HideAndDontSave;
				SetupProfile(volumeProfile, template);
			}
			this.volume.profile = volumeProfile;
			bool flag = volumeProfile.TryGet<global::Sekai.Rendering.Components.LightOverlay>(out LightOverlay);
			bool flag2 = volumeProfile.TryGet<global::Sekai.Rendering.Components.IncidentLight>(out IncidentLight);
			bool flag3 = volumeProfile.TryGet<global::Sekai.Rendering.Components.Saturation>(out Saturation);
			bool flag4 = volumeProfile.TryGet<global::Sekai.Rendering.Components.Solarisation>(out Solarisation);
			bool flag5 = volumeProfile.TryGet<global::Sekai.Rendering.Components.FadeOutBeforeProp>(out FadeOutBeforeProp);
			bool flag6 = volumeProfile.TryGet<global::Sekai.Rendering.Components.FadeOut>(out FadeOut);
			bool flag7 = volumeProfile.TryGet<global::Sekai.Rendering.Components.SaturationBlur>(out SaturationBlur);
			bool flag8 = volumeProfile.TryGet<global::Sekai.Rendering.Components.LegacyLut>(out Lut);
			bool flag9 = volumeProfile.TryGet<global::Sekai.Rendering.Components.LegacyBloom>(out Bloom);
			bool flag10 = volumeProfile.TryGet<global::Sekai.Rendering.Components.LegacyDof>(out LegacyDof);
			bool flag11 = volumeProfile.TryGet<global::Sekai.Rendering.Components.DirectionalBlur>(out DirectionalBlur);
			bool flag12 = volumeProfile.TryGet<global::Sekai.Rendering.Components.SekaiDof>(out SekaiDof);
			bool flag13 = volumeProfile.TryGet<global::Sekai.Rendering.Components.Antialiasing>(out Antialiasing);
			bool flag14 = volumeProfile.TryGet<global::Sekai.Rendering.Components.PostProcessV2.Vignette>(out Vignette);
			bool flag15 = volumeProfile.TryGet<global::Sekai.Rendering.Components.ScreenDistortion>(out ScreenDistortion);
			volumeProfile.TryGet<global::sekai_rendering.Runtime.Components.ChromaticAberration>(out ChromaticAberration);
		}

		private void SetupProfile(global::UnityEngine.Rendering.VolumeProfile target, global::UnityEngine.Rendering.VolumeProfile template)
		{
			foreach (global::UnityEngine.Rendering.VolumeComponent component in template.components)
			{
				global::UnityEngine.Rendering.VolumeComponent volumeComponent = target.Add(component.GetType(), overrides: true);
			}
		}

		public void Dispose()
		{
			global::UnityEngine.Rendering.CoreUtils.Destroy(volumeProfile);
			volumeProfile = null;
		}
	}
}
