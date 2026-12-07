#if !(UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN))
using System;

namespace CriWare.CriMana.Detail
{
	[global::System.AttributeUsageAttribute(global::System.AttributeTargets.Class)]
	public class RendererResourceFactoryPriorityAttribute : global::System.Attribute
	{
		public readonly int priority;

		public RendererResourceFactoryPriorityAttribute(int priority)
		{
			this.priority = priority;
		}
	}
}

#endif
