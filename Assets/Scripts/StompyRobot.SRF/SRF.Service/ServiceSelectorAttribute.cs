using System;
using UnityEngine.Scripting;

namespace SRF.Service
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Method)]
	public sealed class ServiceSelectorAttribute : global::UnityEngine.Scripting.PreserveAttribute
	{
		public global::System.Type ServiceType { get; private set; }

		public ServiceSelectorAttribute(global::System.Type serviceType)
		{
			ServiceType = serviceType;
		}
	}
}
