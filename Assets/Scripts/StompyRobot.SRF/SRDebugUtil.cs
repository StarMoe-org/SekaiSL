using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public static class SRDebugUtil
{
	public const int LineBufferCount = 512;

	public static bool IsFixedUpdate { get; set; }

	[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
	[global::System.Diagnostics.DebuggerStepThroughAttribute]
	public static void AssertNotNull(object value, string message = null, global::UnityEngine.MonoBehaviour instance = null)
	{
		if (!global::System.Collections.Generic.EqualityComparer<object>.Default.Equals(value, null))
		{
			return;
		}
		string message2 = ((message != null) ? $"NotNullAssert Failed: {message}" : "Assert Failed");
		global::UnityEngine.Debug.LogError(message2, instance);
		if (instance != null)
		{
			instance.enabled = false;
		}
		throw new global::System.NullReferenceException(message2);
	}

	[global::System.Diagnostics.DebuggerStepThroughAttribute]
	[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
	public static void Assert(bool condition, string message = null, global::UnityEngine.MonoBehaviour instance = null)
	{
		if (condition)
		{
			return;
		}
		string message2 = ((message != null) ? $"Assert Failed: {message}" : "Assert Failed");
		global::UnityEngine.Debug.LogError(message2, instance);
		throw new global::System.Exception(message2);
	}

	[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
	[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
	[global::System.Diagnostics.DebuggerStepThroughAttribute]
	public static void EditorAssertNotNull(object value, string message = null, global::UnityEngine.MonoBehaviour instance = null)
	{
		AssertNotNull(value, message, instance);
	}

	[global::System.Diagnostics.DebuggerStepThroughAttribute]
	[global::System.Diagnostics.DebuggerNonUserCodeAttribute]
	[global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
	public static void EditorAssert(bool condition, string message = null, global::UnityEngine.MonoBehaviour instance = null)
	{
		Assert(condition, message, instance);
	}
}
