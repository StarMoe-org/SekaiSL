using System;
using UnityEngine.Scripting;

namespace SRF.Service
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class)]
	public sealed class ServiceAttribute : global::UnityEngine.Scripting.PreserveAttribute
	{
		public global::System.Type ServiceType { get; private set; }

		public ServiceAttribute(global::System.Type serviceType)
		{
			ServiceType = serviceType;
		}
	}
}
