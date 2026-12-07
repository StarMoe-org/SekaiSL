using System;
using UnityEngine;

namespace Sekai.UI
{
	public abstract class CostumeShopViewBase : global::UnityEngine.MonoBehaviour, ICostumeShopView
	{
		protected global::Sekai.MasterGameCharacter masterCharacter;

		protected global::Sekai.UnitType selectUnitType;

		protected global::Sekai.TweenRotation newIconTween;

		

		protected float changeStepXRange = 1400f;

		protected float changeStepYRange;

		

		public abstract void OnStart();

		public abstract void OnExit();
	}
}
