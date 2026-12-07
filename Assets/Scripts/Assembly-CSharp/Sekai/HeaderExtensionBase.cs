using System;
using CP;
using UnityEngine;

namespace Sekai
{
	public abstract class HeaderExtensionBase : global::UnityEngine.MonoBehaviour
	{
		public global::System.Action<global::Sekai.HeaderExtensionBase> OnInitialize;

		public abstract HeaderCategory HeaderCategory { get; }

		public virtual void Initialize()
		{
			global::CP.SystemUtility.SafeCallback(OnInitialize, this);
		}

		public virtual void UpdateInfo()
		{
		}
	}
}
