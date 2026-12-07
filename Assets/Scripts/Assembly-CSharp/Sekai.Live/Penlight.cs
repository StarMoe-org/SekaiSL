using Beebyte.Obfuscator;
using UnityEngine;

namespace Sekai.Live
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.MeshRenderer))]
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class Penlight : global::UnityEngine.MonoBehaviour
	{
		public enum MotionType
		{
			Swing,
			Wave,
			Sasage,
			Idle
		}

		public MotionType motionType;

		private MotionType currentMotionType;

		[global::UnityEngine.SerializeField]
		private float bpm = 120f;

		[global::UnityEngine.SerializeField]
		private float beat = 4f;

		[global::UnityEngine.SerializeField]
		private PenlightAnimation swingMotion;

		[global::UnityEngine.SerializeField]
		private PenlightAnimation waveMotion;

		[global::UnityEngine.SerializeField]
		private PenlightAnimation sasageMotion;

		[global::UnityEngine.SerializeField]
		private PenlightAnimation idleMotion;

		private PenlightAnimation currentMotion;

		private global::UnityEngine.Texture2D currentAnimationTex;

		private global::UnityEngine.Material custom;

		private global::UnityEngine.Material original;

		private global::UnityEngine.MeshRenderer meshRenderer;

		private float currentTime;

		private void OnEnable()
		{
			if (original == null || meshRenderer == null)
			{
				meshRenderer = GetComponent<global::UnityEngine.MeshRenderer>();
				original = meshRenderer.sharedMaterial;
			}
			custom = new global::UnityEngine.Material(original);
			meshRenderer.material = custom;
			if (currentAnimationTex == null)
			{
				SetMotion(swingMotion);
			}
		}

		private void OnDisable()
		{
			global::UnityEngine.Object.Destroy(custom);
			custom = null;
			currentAnimationTex = null;
		}

		public void SetMotion(PenlightAnimation motion)
		{
			if (!(motion == null))
			{
				currentMotion = motion;
				currentAnimationTex = currentMotion.CreateTexture();
				if (custom != null)
				{
					custom.SetTexture(global::Sekai.ShaderPropertyID.ANIM_TEX_ID, currentAnimationTex);
					PenlightAnimation penlightAnimation = currentMotion;
					custom.SetFloat(value: penlightAnimation.OffsetTime, nameID: global::Sekai.ShaderPropertyID.SWING_OFFEST_ID);
				}
			}
		}

		public void SetColor(float offsetX)
		{
			if (!(custom == null))
			{
				custom.mainTextureOffset = new global::UnityEngine.Vector2
				{
					x = offsetX
				};
				currentAnimationTex = currentMotion.CreateTexture();
			}
		}

		private void LateUpdate()
		{
			MotionType motionType = this.motionType;
			if (currentMotionType != motionType)
			{
				currentMotionType = motionType;
				if ((uint)motionType <= 3u)
				{
					SetMotion(motionType switch
					{
						MotionType.Idle => idleMotion, 
						MotionType.Sasage => sasageMotion, 
						MotionType.Wave => waveMotion, 
						_ => swingMotion, 
					});
				}
			}
			float num = currentTime;
			float deltaTime = global::UnityEngine.Time.deltaTime;
			PenlightAnimation penlightAnimation = currentMotion;
			currentTime = num + deltaTime;
			float num2 = bpm;
			float num3 = beat;
			float speed = penlightAnimation.Speed;
			custom.SetFloat(global::Sekai.ShaderPropertyID.ELAPSED_TIME_ID, speed * ((num + deltaTime) * (1f / (num3 * (60f / num2)))));
		}
	}
}
