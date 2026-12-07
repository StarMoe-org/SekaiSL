using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleExtensions
{
	internal static class ParticleSystemExtensions
	{
		public static void SortForRendering(this global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> self, global::UnityEngine.Transform transform, bool sortByMaterial)
		{
			self.Sort((global::UnityEngine.ParticleSystem a, global::UnityEngine.ParticleSystem b) =>
			{
				global::UnityEngine.Transform transform2 = transform;
				global::UnityEngine.ParticleSystemRenderer component = a.GetComponent<global::UnityEngine.ParticleSystemRenderer>();
				global::UnityEngine.ParticleSystemRenderer component2 = b.GetComponent<global::UnityEngine.ParticleSystemRenderer>();
				global::UnityEngine.Material material = component.sharedMaterial;
				if (material is null)
				{
					material = component.trailMaterial;
				}
				global::UnityEngine.Material material2 = component2.sharedMaterial;
				if (material2 is null)
				{
					material2 = component2.trailMaterial;
				}
				if (!material && !material2)
				{
					return 0;
				}
				if ((bool)material)
				{
					if ((bool)material2)
					{
						if (!sortByMaterial)
						{
							if (material.renderQueue == material2.renderQueue)
							{
								if (component.sortingLayerID == component2.sortingLayerID)
								{
									if (component.sortingOrder == component2.sortingOrder)
									{
										global::UnityEngine.Transform transform3 = a.transform;
										global::UnityEngine.Transform transform4 = b.transform;
										global::UnityEngine.Vector3 vector = transform2.InverseTransformPoint(transform3.position);
										float sortingFudge = component.sortingFudge;
										global::UnityEngine.Vector3 vector2 = transform2.InverseTransformPoint(transform4.position);
										float sortingFudge2 = component2.sortingFudge;
										float epsilon = global::UnityEngine.Mathf.Epsilon;
										if (global::System.Math.Abs(vector2.z + sortingFudge2 - (vector.z + sortingFudge)) < ((!(((!(global::System.Math.Abs(vector.z + sortingFudge) > global::System.Math.Abs(vector2.z + sortingFudge2))) ? global::System.Math.Abs(vector2.z + sortingFudge2) : global::System.Math.Abs(vector.z + sortingFudge)) * 1E-06f > epsilon * 8f)) ? (epsilon * 8f) : (((!(global::System.Math.Abs(vector.z + sortingFudge) > global::System.Math.Abs(vector2.z + sortingFudge2))) ? global::System.Math.Abs(vector2.z + sortingFudge2) : global::System.Math.Abs(vector.z + sortingFudge)) * 1E-06f)))
										{
											return (GetIndex(self, a) - GetIndex(self, b) >= 0) ? 1 : (-1);
										}
										float num = ((!(vector2.z + sortingFudge2 - (vector.z + sortingFudge) >= 0f)) ? (-1f) : 1f);
										return (num == num) ? ((!(num < 2.1474836E+09f)) ? int.MaxValue : ((num > -2.1474836E+09f) ? ((int)num) : int.MinValue)) : 0;
									}
									return component.sortingOrder - component2.sortingOrder;
								}
								return component.sortingLayerID - component2.sortingLayerID;
							}
							return material.renderQueue - material2.renderQueue;
						}
						return material.GetInstanceID() - material2.GetInstanceID();
					}
					return 1;
				}
				return -1;
			});
		}

		private static int GetIndex(global::System.Collections.Generic.IList<global::UnityEngine.ParticleSystem> list, UnityEngine.Object ps)
		{
			int num = 0;
			while (true)
			{
				if (num < list.Count)
				{
					if (list[num].GetInstanceID() == ps.GetInstanceID())
					{
						break;
					}
					num++;
					continue;
				}
				num = 0;
				break;
			}
			return num;
		}

		public static long GetMaterialHash(this global::UnityEngine.ParticleSystem self, bool trail)
		{
			if (!self)
			{
				return 0L;
			}
			global::UnityEngine.ParticleSystemRenderer component = self.GetComponent<global::UnityEngine.ParticleSystemRenderer>();
			global::UnityEngine.Material material = ((!trail) ? component.sharedMaterial : component.trailMaterial);
			if (!material)
			{
				return 0L;
			}
			global::UnityEngine.Texture2D texture2D = ((!trail) ? self.GetTextureForSprite() : null);
			int hashCode = material.GetHashCode();
			return (texture2D ? texture2D.GetHashCode() : 0L) + (long)((ulong)(uint)hashCode << 32);
		}

		public static global::UnityEngine.Texture2D GetTextureForSprite(this global::UnityEngine.ParticleSystem self)
		{
			if (!self)
			{
				return null;
			}
			global::UnityEngine.ParticleSystem.TextureSheetAnimationModule textureSheetAnimation = self.textureSheetAnimation;
			if (!textureSheetAnimation.enabled)
			{
				return null;
			}
			if (textureSheetAnimation.mode != global::UnityEngine.ParticleSystemAnimationMode.Sprites)
			{
				return null;
			}
			if (textureSheetAnimation.spriteCount >= 1)
			{
				int num = 0;
				global::UnityEngine.Sprite sprite;
				while (true)
				{
					sprite = textureSheetAnimation.GetSprite(num);
					if ((bool)sprite)
					{
						break;
					}
					if (num + 1 < textureSheetAnimation.spriteCount)
					{
						num++;
						continue;
					}
					return null;
				}
				return sprite.GetActualTexture();
			}
			return null;
		}

		public static void Exec(this global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> self, global::System.Action<global::UnityEngine.ParticleSystem> action)
		{
			int num = self.RemoveAll((global::UnityEngine.ParticleSystem p) => !p);
			self.ForEach(action);
		}
	}
}
