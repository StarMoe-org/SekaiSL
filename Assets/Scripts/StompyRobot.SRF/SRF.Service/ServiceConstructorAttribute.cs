using System;
using UnityEngine.Scripting;

namespace SRF.Service
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Method)]
	public sealed class ServiceConstructorAttribute : global::UnityEngine.Scripting.PreserveAttribute
	{
		public global::System.Type ServiceType { get; private set; }

		public ServiceConstructorAttribute(global::System.Type serviceType)
		{
			ServiceType = serviceType;
		}
	}
}
