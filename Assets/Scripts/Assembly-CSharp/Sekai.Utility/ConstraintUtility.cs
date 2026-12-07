using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace Sekai.Utility
{
	public static class ConstraintUtility
	{
		public static global::UnityEngine.Animations.ParentConstraint AddParentConstraint(global::UnityEngine.GameObject childObject, global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> constraintSources, float totalWeight = 1f, global::UnityEngine.Vector3 transitionOffset = default(global::UnityEngine.Vector3), global::UnityEngine.Vector3 rotationOffset = default(global::UnityEngine.Vector3), global::UnityEngine.Vector3 translationAtRest = default(global::UnityEngine.Vector3), global::UnityEngine.Vector3 rotationAtRest = default(global::UnityEngine.Vector3))
		{
			global::UnityEngine.Animations.ParentConstraint parentConstraint;
			if (childObject == null)
			{
				global::UnityEngine.Debug.LogError("[ConstraintUtility] childObject == null");
				parentConstraint = null;
			}
			else
			{
				global::UnityEngine.Animations.ParentConstraint parentConstraint2;
				if (childObject.TryGetComponent<global::UnityEngine.Animations.ParentConstraint>(out var component))
				{
					parentConstraint2 = component;
					parentConstraint = component;
				}
				else
				{
					parentConstraint2 = childObject.AddComponent<global::UnityEngine.Animations.ParentConstraint>();
					parentConstraint = parentConstraint2;
				}
				parentConstraint2.constraintActive = true;
				parentConstraint.locked = true;
				parentConstraint.weight = totalWeight;
				parentConstraint.SetSources(constraintSources);
				parentConstraint.SetTranslationOffset(0, transitionOffset);
				parentConstraint.SetRotationOffset(0, rotationOffset);
				parentConstraint.translationAtRest = translationAtRest;
				parentConstraint.rotationAtRest = rotationAtRest;
				parentConstraint.enabled = true;
			}
			return parentConstraint;
		}

		public static global::UnityEngine.Animations.ParentConstraint AddParentConstraint(global::UnityEngine.Transform childTransform, global::System.Collections.Generic.List<global::UnityEngine.Animations.ConstraintSource> constraintSources, float totalWeight = 1f, global::UnityEngine.Vector3 transitionOffset = default(global::UnityEngine.Vector3), global::UnityEngine.Vector3 rotationOffset = default(global::UnityEngine.Vector3), global::UnityEngine.Vector3 translationAtRest = default(global::UnityEngine.Vector3), global::UnityEngine.Vector3 rotationAtRest = default(global::UnityEngine.Vector3))
		{
			return AddParentConstraint(childTransform.gameObject, constraintSources, totalWeight, transitionOffset, rotationOffset, translationAtRest, rotationAtRest);
		}

		public static void RemoveParentConstraint(global::UnityEngine.GameObject childObject)
		{
			if (childObject == null)
			{
				return;
			}
			global::UnityEngine.Animations.ParentConstraint component = childObject.GetComponent<global::UnityEngine.Animations.ParentConstraint>();
			if (component == null)
			{
				return;
			}
			int num = component.sourceCount;
			if (num + -1 >= 0)
			{
				while (true)
				{
					component.RemoveSource(num + -1);
					if (num + -1 <= 0)
					{
						break;
					}
					num += -1;
				}
			}
			component.constraintActive = false;
			component.enabled = false;
			childObject.transform.localPosition = global::UnityEngine.Vector3.zero;
			childObject.transform.localRotation = global::UnityEngine.Quaternion.identity;
			global::UnityEngine.Object.Destroy(component);
		}

		public static void RemoveParentConstraint(global::UnityEngine.Transform childTransform)
		{
			RemoveParentConstraint(childTransform.gameObject);
		}
	}
}
