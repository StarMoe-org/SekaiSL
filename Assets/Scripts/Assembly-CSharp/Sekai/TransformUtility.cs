using System;
using System.Linq;
using UnityEngine;

namespace Sekai
{
	public class TransformUtility
	{
		public static int CompareOrder(global::UnityEngine.Transform compareTransform, global::UnityEngine.Transform[] compareParents, global::UnityEngine.Transform comparedTransform)
		{
			string message;
			if (!(compareTransform == null))
			{
				if (comparedTransform == null)
				{
					message = "TransformUtility.CompareOrder] compareTransform or comparedTransform is null.";
				}
				else
				{
					if (compareParents != null)
					{
						if (compareTransform == comparedTransform)
						{
							return 0;
						}
						return CompareOrder(compareTransform, compareParents, comparedTransform, comparedTransform.GetComponentsInParent<global::UnityEngine.Transform>(includeInactive: true));
					}
					message = "TransformUtility.CompareOrder] compareParents is null.";
				}
			}
			else
			{
				message = "TransformUtility.CompareOrder] compareTransform or comparedTransform is null.";
			}
			throw new global::System.NullReferenceException(message);
		}

		public static int CompareOrder(global::UnityEngine.Transform compareTransform, global::UnityEngine.Transform[] compareParents, global::UnityEngine.Transform comparedTransform, global::UnityEngine.Transform[] comparedParents)
		{
			string message;
			if (!(compareTransform == null))
			{
				if (comparedTransform == null)
				{
					message = "TransformUtility.CompareOrder] compareTransform or comparedTransform is null.";
				}
				else
				{
					if (compareParents != null && comparedParents != null)
					{
						if (compareTransform.Equals(comparedTransform))
						{
							return 0;
						}
						int num = compareParents.Length;
						int num2;
						global::UnityEngine.Transform transform;
						if (num + -1 >= 0)
						{
							if ((uint)(num + -1) >= (uint)num)
							{
								throw new global::System.IndexOutOfRangeException();
							}
							num2 = 0;
							while (true)
							{
								transform = compareParents[num + num2 + -1];
								if (!comparedParents.Contains(transform))
								{
									break;
								}
								if (num + num2 + -2 >= 0)
								{
									if ((uint)(num + (num2 + -1) + -1) >= (uint)compareParents.Length)
									{
										throw new global::System.IndexOutOfRangeException();
									}
									num2 += -1;
									continue;
								}
								transform = null;
								num2 = 0 - num;
								break;
							}
						}
						else
						{
							transform = null;
							num2 = 0;
						}
						if (transform == null)
						{
							return compareTransform.IsChildOf(comparedTransform) ? 1 : (-1);
						}
						int num3 = comparedParents.Length;
						if ((uint)(num2 + -1 + num3) >= (uint)(num2 + -1))
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (transform is null)
						{
							throw new global::System.NullReferenceException();
						}
						global::UnityEngine.Transform transform2 = comparedParents[num2 + -1 + num3];
						return (transform.GetSiblingIndex() > transform2.GetSiblingIndex()) ? 1 : (-1);
					}
					message = "TransformUtility.CompareOrder] compareParents or comparedParents is null.";
				}
			}
			else
			{
				message = "TransformUtility.CompareOrder] compareTransform or comparedTransform is null.";
			}
			throw new global::System.NullReferenceException(message);
		}
	}
}
