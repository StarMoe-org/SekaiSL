using System;
using System.Diagnostics;

namespace UnityEngine.Rendering
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class | global::System.AttributeTargets.Enum, AllowMultiple = false)]
	[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
	public class CoreRPHelpURLAttribute : global::UnityEngine.HelpURLAttribute
	{
		public CoreRPHelpURLAttribute(string pageName, string packageName = "com.unity.render-pipelines.core")
			: base(DocumentationInfo.GetPageLink(packageName, pageName, ""))
		{
		}

		public CoreRPHelpURLAttribute(string pageName, string pageHash, string packageName = "com.unity.render-pipelines.core")
			: base(DocumentationInfo.GetPageLink(packageName, pageName, pageHash))
		{
		}
	}
}
