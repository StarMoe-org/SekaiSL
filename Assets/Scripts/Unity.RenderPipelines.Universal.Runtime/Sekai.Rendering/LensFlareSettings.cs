using System;
using System.Collections.Generic;
using ReSekai.Decompiler;
using Sekai.Rendering.Utility.System;
using UnityEngine;

namespace Sekai.Rendering
{
	[global::UnityEngine.DefaultExecutionOrder(1)]
	[global::UnityEngine.ExecuteInEditMode]
	public sealed class LensFlareSettings : global::UnityEngine.MonoBehaviour
	{
		private const int MaxTotalElementsSize = 128;

		private const int MaxUnitElementsSize = 32;

		[global::UnityEngine.SerializeField]
		private ProFlareAtlas flareAtlas;

		[global::UnityEngine.SerializeField]
		private float globalScale;

		[global::UnityEngine.SerializeField]
		private float globalBrightness;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Color globalTintColor;

		private global::UnityEngine.Color timelineEditGlobalTintColor;

		[global::UnityEngine.SerializeField]
		private bool isMultiplyScaleByTransformScale;

		[global::UnityEngine.SerializeField]
		private bool useMaxDistance;

		[global::UnityEngine.SerializeField]
		private float maxDistance;

		[global::UnityEngine.SerializeField]
		private bool useDistanceScale;

		[global::UnityEngine.SerializeField]
		private bool useDistanceFade;

		[global::UnityEngine.SerializeField]
		private bool useAngleLimit;

		[global::UnityEngine.SerializeField]
		private float maxAngle;

		[global::UnityEngine.SerializeField]
		private bool useAngleScale;

		[global::UnityEngine.SerializeField]
		private bool useAngleBrightness;

		[global::UnityEngine.SerializeField]
		private bool useAngleCurve;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve angleCurve;

		[global::UnityEngine.SerializeField]
		private float occlusionScaleSpeed;

		[global::UnityEngine.SerializeField]
		private float occlusionBrightnessSpeed;

		[global::UnityEngine.SerializeField]
		private float offScreenFadeDistance;

		[global::UnityEngine.SerializeField]
		private bool useDynamicEdgeBoost;

		[global::UnityEngine.SerializeField]
		private float dynamicEdgeScale;

		[global::UnityEngine.SerializeField]
		private float dynamicEdgeBrightness;

		[global::UnityEngine.SerializeField]
		private float dynamicEdgeRange;

		[global::UnityEngine.SerializeField]
		private float dynamicEdgeBias;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve dynamicEdgeCurve;

		[global::UnityEngine.SerializeField]
		private bool useDynamicCenterBoost;

		[global::UnityEngine.SerializeField]
		private float dynamicCenterScale;

		[global::UnityEngine.SerializeField]
		private float dynamicCenterBrightness;

		[global::UnityEngine.SerializeField]
		private float dynamicCenterRange;

		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement> elements;

		private global::UnityEngine.Transform backupTransform;

		private global::UnityEngine.Vector3 backupGlobalPosition;

		private global::UnityEngine.Vector3 backupGlobalForward;

		private static global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData> totalCreateElementsWorkList;

		private static global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData> unitCreateElementsWorkList;

		private bool isInitialized;

		public global::UnityEngine.Color GlobalTintColor
		{
			get
			{
				return globalTintColor;
			}
			set
			{
				globalTintColor = value;
			}
		}

		public float GlobalScale
		{
			get
			{
				return globalScale;
			}
			set
			{
				globalScale = value;
			}
		}

		public float GlobalBrightness
		{
			get
			{
				return globalBrightness;
			}
			set
			{
				globalBrightness = value;
			}
		}

		private void Awake()
		{
			isInitialized = false;
			setSelfTransform(transform);
			if (totalCreateElementsWorkList == null)
			{
				totalCreateElementsWorkList = new global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData>(128);
			}
			if (unitCreateElementsWorkList == null)
			{
				unitCreateElementsWorkList = new global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData>(32);
			}
		}

		private void Start()
		{
			if (!isInitialized)
			{
				initialize();
			}
		}

		private void OnEnable()
		{
			initialize();
			int layer = gameObject.layer;
			if (global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Rendering.LensFlareManager>.IsExistInstance)
			{
				global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Rendering.LensFlareManager>.Instance.AddFlare(this, layer);
			}
		}

		private void OnDisable()
		{
			int layer = gameObject.layer;
			if (global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Rendering.LensFlareManager>.IsExistInstance)
			{
				global::Sekai.Rendering.Utility.System.SingletonMonoBehaviour<global::Sekai.Rendering.LensFlareManager>.Instance.RemoveFlare(this, layer);
			}
		}

		private void LateUpdate()
		{
			setSelfTransform(transform);
		}

		private void OnDrawGizmos()
		{
			global::UnityEngine.Gizmos.color = globalTintColor;
			global::UnityEngine.Gizmos.DrawSphere(transform.position, 0.1f);
		}

		public void CreateRenderingData(global::System.Collections.Generic.List<global::Sekai.Rendering.FlareInputData> inputDataList, global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData> elementDataList, global::UnityEngine.Camera targetCamera, global::UnityEngine.Vector3 cameraPosition, global::UnityEngine.Vector3 cameraForward, int elementMaxNum)
		{
			if (inputDataList == null || elementDataList == null || targetCamera == null)
			{
				return;
			}
			global::UnityEngine.Vector3 lensPosition = targetCamera.WorldToViewportPoint(backupGlobalPosition);
			if (!(lensPosition.z > 0f))
			{
				return;
			}
			float num = offScreenFadeDistance;
			if (!(lensPosition.y - num < 1f) || !(lensPosition.y + num > 0f) || !(lensPosition.x + num > 0f) || !(lensPosition.x - num < 1f))
			{
				return;
			}
			(float, float) totalFallOffRate = getTotalFallOffRate(lensPosition, cameraPosition, cameraForward);
			if (!(totalFallOffRate.Item1 < 0.001f) && !(totalFallOffRate.Item2 < 0.001f))
			{
				global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData> list = createTotalElements(boostCenter: calcDynamicBoostCenter(lensPosition), boostEdge: calcDynamicBoostEdge(lensPosition), flareIndex: (uint)inputDataList.Count, viewFlarePosition: targetCamera.transform.InverseTransformPoint(backupGlobalPosition), fadeBrightness: totalFallOffRate.Item1, fadeScale: totalFallOffRate.Item2);
				int count = elementDataList.Count;
				if (list.Count + count < elementMaxNum)
				{
					float num2 = occlusionScaleSpeed;
					float num3 = occlusionBrightnessSpeed;
					inputDataList.Add(new FlareInputData
					{
						lensPosition = 
						{
							x = lensPosition.x,
							y = lensPosition.y,
							z = lensPosition.z
						},
						occlusionScaleSpeed = num2,
						occlusionBrightnessSpeed = num3
					});
					elementDataList.AddRange(list);
				}
			}
		}

		public void SetControlGroupParams(global::UnityEngine.Color color, float intensity)
		{
			timelineEditGlobalTintColor = new global::UnityEngine.Color
			{
				r = color.r,
				g = color.g,
				b = color.b,
				a = intensity
			};
		}

		private void initialize()
		{
			if (!isInitialized && !(flareAtlas == null))
			{
				if (backupTransform == null)
				{
					setSelfTransform(transform);
				}
				isInitialized = true;
			}
		}

		private FlareInputData createInputData(global::UnityEngine.Vector3 lensPosition)
		{
			float num = occlusionScaleSpeed;
			float num2 = occlusionBrightnessSpeed;
			return new FlareInputData
			{
				lensPosition = lensPosition,
				occlusionScaleSpeed = num,
				occlusionBrightnessSpeed = num2
			};
		}

		private global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData> createTotalElements(uint flareIndex, global::UnityEngine.Vector3 viewFlarePosition, float fadeBrightness, float fadeScale, float boostCenter, float boostEdge)
		{
			totalCreateElementsWorkList.Clear();
			foreach (ProFlareElement element in elements)
			{
				global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData> list = createElements(flareIndex, element, viewFlarePosition, fadeBrightness, fadeScale, boostCenter, boostEdge);
				if (list != null && list.Count >= 1)
				{
					totalCreateElementsWorkList.AddRange(list);
				}
			}
			return totalCreateElementsWorkList;
		}

		private bool isInnerScreen(global::UnityEngine.Vector3 lensPosition)
		{
			if (lensPosition.z > 0f)
			{
				float num = offScreenFadeDistance;
				if (!(lensPosition.y + num > 0f))
				{
					return false;
				}
				if (!(lensPosition.x + num > 0f))
				{
					return false;
				}
				if (!(lensPosition.x - num < 1f))
				{
					return false;
				}
				return lensPosition.y - num < 1f;
			}
			return false;
		}

		private (float brightnessRate, float scaleRate) getTotalFallOffRate(global::UnityEngine.Vector3 lensPosition, global::UnityEngine.Vector3 cameraPosition, global::UnityEngine.Vector3 cameraForward)
		{
			float num = calcOffScreenFade(lensPosition);
			float num2 = calcAngleFallOff(cameraPosition);
			float num3 = calcDistanceFallOff(cameraPosition, cameraForward);
			bool flag = useAngleBrightness;
			bool flag2 = useDistanceFade;
			bool flag3 = useAngleScale;
			bool flag4 = useDistanceScale;
			(float, float) result = default;
			result = (num * (flag ? num2 : 1f) * (flag2 ? num3 : 1f), (flag3 ? num2 : 1f) * (flag4 ? num3 : 1f));
			return result;
		}

		private float calcOffScreenFade(global::UnityEngine.Vector3 lensPosition)
		{
			if (lensPosition.y < 1f && lensPosition.y > 0f && lensPosition.x > 0f && lensPosition.x < 1f)
			{
				return 1f;
			}
			float num = offScreenFadeDistance;
			float num2 = ((lensPosition.x > 0f && lensPosition.x < 1f) ? 0f : ((!(lensPosition.x > 0.5f)) ? global::System.Math.Abs(lensPosition.x) : (lensPosition.x + -1f)));
			float num3 = ((lensPosition.y > 0f && lensPosition.y < 1f) ? 0f : ((!(lensPosition.y > 0.5f)) ? global::System.Math.Abs(lensPosition.y) : (lensPosition.y + -1f)));
			if (1f - 1f / num * ((!(num2 > num3)) ? num3 : num2) < 0f)
			{
				return 0f;
			}
			float num4 = 1f - 1f / num * ((!(num2 > num3)) ? num3 : num2);
			float num5 = 1f;
			float num6 = num4;
			uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
			uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
			return (num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6)))));
		}

		private float calcAngleFallOff(global::UnityEngine.Vector3 cameraPosition)
		{
			if (useAngleLimit)
			{
				float x = backupGlobalPosition.x;
				float y = backupGlobalPosition.y;
				float z = backupGlobalPosition.z;
				float x2 = backupGlobalForward.x;
				float y2 = backupGlobalForward.y;
				float z2 = backupGlobalForward.z;
				float num;
				if ((float)global::System.Math.Sqrt(((cameraPosition.z - z) * (cameraPosition.z - z) + ((cameraPosition.x - x) * (cameraPosition.x - x) + (cameraPosition.y - y) * (cameraPosition.y - y))) * (z2 * z2 + (x2 * x2 + y2 * y2))) < 1E-15f)
				{
					num = 0f;
				}
				else
				{
					float num7;
					if (!(((cameraPosition.z - z) * z2 + ((cameraPosition.x - x) * x2 + (cameraPosition.y - y) * y2)) / (float)global::System.Math.Sqrt(((cameraPosition.z - z) * (cameraPosition.z - z) + ((cameraPosition.x - x) * (cameraPosition.x - x) + (cameraPosition.y - y) * (cameraPosition.y - y))) * (z2 * z2 + (x2 * x2 + y2 * y2))) < -1f))
					{
						float num2 = ((cameraPosition.z - z) * z2 + ((cameraPosition.x - x) * x2 + (cameraPosition.y - y) * y2)) / (float)global::System.Math.Sqrt(((cameraPosition.z - z) * (cameraPosition.z - z) + ((cameraPosition.x - x) * (cameraPosition.x - x) + (cameraPosition.y - y) * (cameraPosition.y - y))) * (z2 * z2 + (x2 * x2 + y2 * y2)));
						float num3 = 1f;
						float num4 = num2;
						uint num5 = (uint)global::System.BitConverter.SingleToInt32Bits(num4);
						uint num6 = (uint)global::System.BitConverter.SingleToInt32Bits(num3);
						num7 = ((num4 == num3) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | num6)) : (((num5 & 0x7FFFFFFF) > 2139095040 && (num5 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040 && (num6 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : (((num5 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num5 | 0x400000)) : (((num6 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num6 | 0x400000)) : ((!(num4 < num3)) ? num3 : num4))))));
					}
					else
					{
						num7 = -1f;
					}
					num = (float)global::ReSekai.Decompiler.NativeImports.acos(num7) * 57.29578f;
				}
				float num8 = maxAngle;
				if (!(global::System.Math.Abs((num < -num8) ? (-num8) : ((!(num > num8)) ? num : num8)) <= num8))
				{
					return 0f;
				}
				if (!useAngleCurve)
				{
					return 1f / (num8 * -0.5f) * global::System.Math.Abs((num < -num8) ? (-num8) : ((!(num > num8)) ? num : num8)) + 1f;
				}
				return angleCurve?.Evaluate(1f / (num8 * -0.5f) * global::System.Math.Abs((num < -num8) ? (-num8) : ((!(num > num8)) ? num : num8)) + 1f) ?? (1f / (num8 * -0.5f) * global::System.Math.Abs((num < -num8) ? (-num8) : ((!(num > num8)) ? num : num8)) + 1f);
			}
			return 1f;
		}

		private float calcDistanceFallOff(global::UnityEngine.Vector3 cameraPosition, global::UnityEngine.Vector3 cameraForward)
		{
			if (useMaxDistance)
			{
				float x = backupGlobalPosition.x;
				float y = backupGlobalPosition.y;
				float z = backupGlobalPosition.z;
				float num = maxDistance;
				return 1f - (cameraForward.z * (z - cameraPosition.z) + (cameraForward.x * (x - cameraPosition.x) + cameraForward.y * (y - cameraPosition.y))) / num;
			}
			return 1f;
		}

		private float calcDynamicBoostCenter(global::UnityEngine.Vector3 lensPosition)
		{
			float num = dynamicCenterRange;
			if (!(lensPosition.x > 0.5f - num))
			{
				return 0f;
			}
			if (!(num > 0f))
			{
				return 0f;
			}
			if (!(lensPosition.y < num + 0.5f))
			{
				return 0f;
			}
			if (!(lensPosition.x < num + 0.5f))
			{
				return 0f;
			}
			if (!(lensPosition.y > 0.5f - num))
			{
				return 0f;
			}
			return 1f - ((!(global::System.Math.Abs(lensPosition.x + -0.5f) > global::System.Math.Abs(lensPosition.y + -0.5f))) ? global::System.Math.Abs(lensPosition.y + -0.5f) : global::System.Math.Abs(lensPosition.x + -0.5f)) * (1f / num);
		}

		private float calcDynamicBoostEdge(global::UnityEngine.Vector3 lensPosition)
		{
			float num = dynamicEdgeRange;
			float num2 = dynamicEdgeBias;
			int num3 = ((lensPosition.x > num + (num2 + 0f)) ? ((lensPosition.x < 1f - num2 - num) ? ((lensPosition.y > num + (num2 + 0f)) ? (((lensPosition.y < 1f - num2 - num) ? 1 : 0) & 1) : 0) : 0) : 0);
			bool flag;
			if (lensPosition.x + num > num2 + 0f && lensPosition.x - num < 1f - num2)
			{
				flag = lensPosition.y + num > num2 + 0f && lensPosition.y - num < 1f - num2;
				num3 = ((lensPosition.x + num > num2 + 0f) ? num3 : 0);
			}
			else
			{
				flag = false;
			}
			float num8;
			if (flag && num3 == 0)
			{
				float num4;
				if (lensPosition.x > num + (num2 + 0f) && lensPosition.x < 1f - num2 - num)
				{
					num4 = 0f;
				}
				else if (!(lensPosition.x + num > num2 + 0f))
				{
					num4 = 0f;
				}
				else if (!(lensPosition.x - num < 1f - num2))
				{
					num4 = 0f;
				}
				else
				{
					float num5 = ((!(lensPosition.x > 0.5f)) ? global::System.Math.Abs(lensPosition.x - num2 - num) : (num + (lensPosition.x + -1f + num2)));
					num4 = 1f / num * num5 * 0.5f;
				}
				float num6;
				if (!(lensPosition.y + num > num2 + 0f) || !(lensPosition.y - num < 1f - num2) || (lensPosition.y > num + (num2 + 0f) && lensPosition.y < 1f - num2 - num))
				{
					num6 = 0f;
				}
				else
				{
					float num7 = ((!(lensPosition.y > 0.5f)) ? global::System.Math.Abs(lensPosition.y - num2 - num) : (num + (lensPosition.y + -1f + num2)));
					num6 = 1f / num * num7 * 0.5f;
				}
				num8 = ((!(num4 > num6)) ? num6 : num4);
			}
			else
			{
				num8 = 0f;
			}
			return dynamicEdgeCurve?.Evaluate(num8) ?? num8;
		}

		private void setSelfTransform(global::UnityEngine.Transform target)
		{
			backupTransform = target;
			global::UnityEngine.Vector3 position = backupTransform.position;
			global::UnityEngine.Transform transform = backupTransform;
			backupGlobalPosition = position;
			backupGlobalForward = transform.forward;
		}

		private global::UnityEngine.Color calcElementColor(ProFlareElement element, SubElement subElement, float boostBrightness, float fadeRate)
		{
			float r;
			float g;
			float b;
			float a;
			if (subElement != null)
			{
				r = subElement.color.r;
				g = subElement.color.g;
				b = subElement.color.b;
				a = subElement.color.a;
			}
			else
			{
				r = element.ElementTint.r;
				g = element.ElementTint.g;
				b = element.ElementTint.b;
				a = element.ElementTint.a;
			}
			float r2 = globalTintColor.r;
			float g2 = globalTintColor.g;
			float b2 = globalTintColor.b;
			float a2 = globalTintColor.a;
			float b3 = timelineEditGlobalTintColor.b;
			float a3 = timelineEditGlobalTintColor.a;
			float r3 = timelineEditGlobalTintColor.r;
			float g3 = timelineEditGlobalTintColor.g;
			return new global::UnityEngine.Color
			{
				r = r * r2 * r3,
				g = g * g2 * g3,
				b = b * b2 * b3,
				a = (a * a2 * a3 + boostBrightness) * fadeRate
			};
		}

		private global::UnityEngine.Vector2 calcElementScale(ProFlareElement element, SubElement subElement, float baseScale)
		{
			float num = subElement?.scale ?? 1f;
			float num2 = globalScale;
			float x = element.size.x;
			float scale = element.Scale;
			float x2;
			float y2;
			if (!(x * scale * (num * (num2 * baseScale) * 0.01f) <= 0f))
			{
				float y = element.size.y;
				if (!(y * scale * (num * (num2 * baseScale) * 0.01f) <= 0f))
				{
					x2 = x * scale * (num * (num2 * baseScale) * 0.01f);
					y2 = y * scale * (num * (num2 * baseScale) * 0.01f);
				}
				else
				{
					x2 = global::UnityEngine.Vector2.zero.x;
					y2 = global::UnityEngine.Vector2.zero.y;
				}
			}
			else
			{
				x2 = global::UnityEngine.Vector2.zero.x;
				y2 = global::UnityEngine.Vector2.zero.y;
			}
			return new global::UnityEngine.Vector2
			{
				x = x2,
				y = y2
			};
		}

		private global::UnityEngine.Vector3 calcElementOffest(ProFlareElement element, SubElement subElement, global::UnityEngine.Vector3 viewFlarePosition)
		{
			float z;
			float y;
			float x;
			float position2;
			if (subElement != null)
			{
				if (!element.useRangeOffset)
				{
					float position = element.position;
					float num = viewFlarePosition.x * -position;
					float num2 = viewFlarePosition.y * -position;
					z = viewFlarePosition.z * -position;
					y = num2;
					x = num;
					return new global::UnityEngine.Vector3
					{
						x = x,
						y = y,
						z = z
					};
				}
				position2 = subElement.position;
			}
			else
			{
				position2 = element.position;
			}
			float x2 = element.Anamorphic.x;
			float y2 = element.Anamorphic.y;
			float x3 = element.OffsetPostion.x;
			float y3 = element.OffsetPostion.y;
			float z2 = element.OffsetPostion.z;
			float num3 = viewFlarePosition.x * -position2;
			float num4 = viewFlarePosition.x - viewFlarePosition.x * -position2;
			float num9;
			if (!(x2 < 0f))
			{
				float num5 = 1f;
				float num6 = x2;
				uint num7 = (uint)global::System.BitConverter.SingleToInt32Bits(num6);
				uint num8 = (uint)global::System.BitConverter.SingleToInt32Bits(num5);
				num9 = ((num6 == num5) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | num8)) : (((num7 & 0x7FFFFFFF) > 2139095040 && (num7 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040 && (num8 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : (((num7 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num7 | 0x400000)) : (((num8 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num8 | 0x400000)) : ((!(num6 < num5)) ? num5 : num6))))));
			}
			else
			{
				num9 = 0f;
			}
			float num10 = x3 + (num3 + num4 * num9);
			float num11 = viewFlarePosition.y * -position2;
			float num12 = viewFlarePosition.y - viewFlarePosition.y * -position2;
			float num17;
			if (!(y2 < 0f))
			{
				float num13 = 1f;
				float num14 = y2;
				uint num15 = (uint)global::System.BitConverter.SingleToInt32Bits(num14);
				uint num16 = (uint)global::System.BitConverter.SingleToInt32Bits(num13);
				num17 = ((num14 == num13) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | num16)) : (((num15 & 0x7FFFFFFF) > 2139095040 && (num15 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040 && (num16 & 0x400000) == 0) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : (((num15 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num15 | 0x400000)) : (((num16 & 0x7FFFFFFF) > 2139095040) ? global::System.BitConverter.Int32BitsToSingle((int)(num16 | 0x400000)) : ((!(num14 < num13)) ? num13 : num14))))));
			}
			else
			{
				num17 = 0f;
			}
			float num18 = y3 + (num11 + num12 * num17);
			z = viewFlarePosition.z + z2;
			y = num18;
			x = num10;
			return new global::UnityEngine.Vector3
			{
				x = x,
				y = y,
				z = z
			};
		}

		private float calcElementAngle(ProFlareElement element, SubElement subElement, global::UnityEngine.Vector3 offset, global::UnityEngine.Vector3 viewFlarePosition)
		{
			float num = subElement?.angle ?? 0f;
			float num2 = ((!element.rotateToFlare) ? 0f : (global::ReSekai.Decompiler.NativeImports.atan2f(viewFlarePosition.y - offset.y, viewFlarePosition.x - offset.x) * 57.29578f));
			float rotationSpeed = element.rotationSpeed;
			return num + element.angle + (viewFlarePosition.y * rotationSpeed + (num2 + viewFlarePosition.x * rotationSpeed));
		}

		private global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData> createElements(uint flareIndex, ProFlareElement element, global::UnityEngine.Vector3 viewFlarePosition, float fadeBrightness, float fadeScale, float boostCenter, float boostEdge)
		{
			if (element != null)
			{
				if (!element.Visible)
				{
					return null;
				}
				if ((uint)element.type > 1u)
				{
					return null;
				}
				float num4;
				float num5;
				if (useDynamicEdgeBoost)
				{
					bool overrideDynamicEdgeBrightness = element.OverrideDynamicEdgeBrightness;
					bool overrideDynamicEdgeBoost = element.OverrideDynamicEdgeBoost;
					float num = dynamicEdgeBrightness;
					float dynamicEdgeBrightnessOverride = element.DynamicEdgeBrightnessOverride;
					float num2 = dynamicEdgeScale;
					float dynamicEdgeBoostOverride = element.DynamicEdgeBoostOverride;
					float num3 = (overrideDynamicEdgeBrightness ? dynamicEdgeBrightnessOverride : num) * boostEdge + 0f;
					num4 = (overrideDynamicEdgeBoost ? dynamicEdgeBoostOverride : num2) * boostEdge + 1f;
					num5 = num3;
				}
				else
				{
					num5 = 0f;
					num4 = 1f;
				}
				if (useDynamicCenterBoost)
				{
					bool overrideDynamicCenterBrightness = element.OverrideDynamicCenterBrightness;
					bool overrideDynamicCenterBoost = element.OverrideDynamicCenterBoost;
					float num6 = dynamicCenterBrightness;
					float dynamicCenterBrightnessOverride = element.DynamicCenterBrightnessOverride;
					float num7 = dynamicCenterScale;
					float dynamicCenterBoostOverride = element.DynamicCenterBoostOverride;
					float num8 = num5 + (overrideDynamicCenterBrightness ? dynamicCenterBrightnessOverride : num6) * boostCenter;
					num4 += (overrideDynamicCenterBoost ? dynamicCenterBoostOverride : num7) * boostCenter;
					num5 = num8;
				}
				float num9 = ((!isMultiplyScaleByTransformScale) ? 1f : backupTransform.localScale.x);
				ProFlareAtlas.Element element2 = flareAtlas.elementsList[element.elementTextureID];
				global::System.Collections.Generic.List<global::Sekai.Rendering.FlareElementData> list = unitCreateElementsWorkList;
				if (list == null)
				{
					throw new global::System.NullReferenceException();
				}
				float x = ((global::UnityEngine.Rect)element2.UV).x;
				float y = ((global::UnityEngine.Rect)element2.UV).y;
				float width = ((global::UnityEngine.Rect)element2.UV).width;
				float height = ((global::UnityEngine.Rect)element2.UV).height;
				list.Clear();
				if (element.type == ProFlareElement.Type.Multi)
				{
					SubElement[] subElements = element.subElements;
					if (subElements.Length >= 1)
					{
						long num10 = 0L;
						while (true)
						{
							SubElement subElement = subElements[(nint)num10];
							unitCreateElementsWorkList.Add(createElementData(flareIndex, new global::UnityEngine.Vector4
							{
								x = x,
								y = y,
								z = x + width,
								w = y + height
							}, viewFlarePosition, num5, fadeBrightness, num4 * num9 * fadeScale, element, subElement));
							if (num10 + 1L >= subElements.Length)
							{
								break;
							}
							num10++;
						}
					}
				}
				else
				{
					list.Add(createElementData(flareIndex, new global::UnityEngine.Vector4
					{
						x = x,
						y = y,
						z = x + width,
						w = y + height
					}, viewFlarePosition, num5, fadeBrightness, num4 * num9 * fadeScale, element, null));
				}
				return unitCreateElementsWorkList;
			}
			return null;
		}

		private FlareElementData createElementData(uint flareIndex, global::UnityEngine.Vector4 uvRect, global::UnityEngine.Vector3 viewFlarePosition, float boostBrightness, float fadeRate, float baseScale, ProFlareElement element, SubElement subElement)
		{
			global::UnityEngine.Color32 color = calcElementColor(element, subElement, boostBrightness, fadeRate);
			global::UnityEngine.Vector2 scale = calcElementScale(element, subElement, baseScale);
			global::UnityEngine.Vector3 offset = calcElementOffest(element, subElement, viewFlarePosition);
			float angle = calcElementAngle(element, subElement, offset, viewFlarePosition);
			return new FlareElementData
			{
				flareIndex = flareIndex,
				color = color,
				scale = scale,
				offset = offset,
				angle = angle,
				uv = uvRect
			};
		}

		public LensFlareSettings()
		{
			globalTintColor.b = 1f;
			globalTintColor.a = 1f;
			timelineEditGlobalTintColor.r = 1f;
			timelineEditGlobalTintColor.g = 1f;
			timelineEditGlobalTintColor.b = 1f;
			timelineEditGlobalTintColor.a = 1f;
			maxDistance = 150f;
			useDistanceScale = true;
			useDistanceFade = true;
			useMaxDistance = true;
			maxAngle = 90f;
			globalScale = 100f;
			globalBrightness = 1f;
			globalTintColor.r = 1f;
			globalTintColor.g = 1f;
			useAngleBrightness = true;
			global::UnityEngine.Keyframe[] array = new global::UnityEngine.Keyframe[2];
			global::UnityEngine.Keyframe keyframe = default;
			array[0] = new global::UnityEngine.Keyframe(0f, 0f);
			global::UnityEngine.Keyframe keyframe2 = default;
			keyframe2 = new global::UnityEngine.Keyframe(1f, 1f);
			int num = array.Length;
			array[1] = keyframe2;
			angleCurve = new global::UnityEngine.AnimationCurve(array);
			offScreenFadeDistance = 0.2f;
			occlusionScaleSpeed = 4f;
			occlusionBrightnessSpeed = 32f;
			dynamicEdgeScale = 1f;
			dynamicEdgeBrightness = 0.1f;
			dynamicEdgeRange = 0.3f;
			dynamicEdgeBias = -0.1f;
			global::UnityEngine.Keyframe[] array2 = new global::UnityEngine.Keyframe[3];
			global::UnityEngine.Keyframe keyframe3 = default;
			array2[0] = new global::UnityEngine.Keyframe(0f, 0f);
			global::UnityEngine.Keyframe keyframe4 = default;
			keyframe4 = new global::UnityEngine.Keyframe(0.5f, 1f);
			int num2 = array2.Length;
			array2[1] = keyframe4;
			global::UnityEngine.Keyframe keyframe5 = default;
			keyframe5 = new global::UnityEngine.Keyframe(1f, 0f);
			int num3 = array2.Length;
			array2[2] = keyframe5;
			dynamicEdgeCurve = new global::UnityEngine.AnimationCurve(array2);
			dynamicCenterRange = 0.3f;
			dynamicCenterScale = 1f;
			dynamicCenterBrightness = 0.2f;
			elements = new global::System.Collections.Generic.List<global::Sekai.Rendering.ProFlareElement>();
		}
	}
}
