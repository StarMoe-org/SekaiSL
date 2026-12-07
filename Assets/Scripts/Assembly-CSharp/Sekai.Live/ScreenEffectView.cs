using System;
using UnityEngine;

namespace Sekai.Live
{
	public class ScreenEffectView : global::UnityEngine.MonoBehaviour
	{
		private global::Sekai.ParticleSystemController damageEffectController;

		private global::Sekai.ParticleSystemController criticalEffectController;

		private global::Sekai.ParticleSystemController criticalFlickEffectController;

		public void Setup()
		{
			damageEffectController = CreateEffect(LivePrefabDefine.FX_SCREEN_DAMAGE);
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			global::UnityEngine.Transform transform = base.transform;
			float y = global::UnityEngine.Vector3.one.y;
			float z = global::UnityEngine.Vector3.one.z;
			float x = global::UnityEngine.Vector3.one.x;
			global::UnityEngine.Vector3 localScale = default;
			float num = 1.7777778f / ((float)width / (float)height);
			float num2 = 1f;
			float num3 = num;
			uint num4 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
			uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num2);
			localScale.x = ((num3 == num2) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 & num5)) : (((num4 & 0x7FFFFFFF) > 2139095040 && (num4 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num4 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num4 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : ((!(num3 > num2)) ? num2 : num3)))))) * x;
			float num6 = 1.7777778f / ((float)width / (float)height);
			float num7 = 1f;
			float num8 = num6;
			uint num9 = (uint)global::System.BitConverter.SingleToInt32Bits(num8);
			uint num10 = (uint)global::System.BitConverter.SingleToInt32Bits(num7);
			localScale.y = ((num8 == num7) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 & num10)) : (((num9 & 0x7FFFFFFF) > 2139095040 && (num9 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040 && (num10 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : (((num9 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num9 | 0x400000)) : (((num10 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num10 | 0x400000)) : ((!(num8 > num7)) ? num7 : num8)))))) * y;
			float num11 = 1.7777778f / ((float)width / (float)height);
			float num12 = 1f;
			float num13 = num11;
			uint num14 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
			uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num12);
			localScale.z = ((num13 == num12) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 & num15)) : (((num14 & 0x7FFFFFFF) > 2139095040 && (num14 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num14 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num14 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : ((!(num13 > num12)) ? num12 : num13)))))) * z;
			transform.localScale = localScale;
		}

		public void Excute(INote note)
		{
			if (note.Result == NoteResult.Pass || note.Category == NoteCategory.Hidden)
			{
				return;
			}
			if (note.Result != NoteResult.Miss)
			{
				if (note.Result == NoteResult.Bad)
				{
					damageEffectController.Play();
				}
			}
			else
			{
				damageEffectController.Play();
			}
		}

		private global::Sekai.ParticleSystemController CreateEffect(string effectName)
		{
			int width = global::UnityEngine.Screen.width;
			int height = global::UnityEngine.Screen.height;
			global::Sekai.ParticleSystemController particleSystemController = UnityEngine.Object.Instantiate(global::Sekai.AssetBundleUtility.LoadGameObject(LiveConfig.EffectBundleName, effectName), transform, worldPositionStays: false).AddComponent<global::Sekai.ParticleSystemController>();
			particleSystemController.transform.localScale = new global::UnityEngine.Vector3
			{
				x = (float)width / (float)height * 10f,
				y = 10f,
				z = 1f
			};
			return particleSystemController;
		}
	}
}
