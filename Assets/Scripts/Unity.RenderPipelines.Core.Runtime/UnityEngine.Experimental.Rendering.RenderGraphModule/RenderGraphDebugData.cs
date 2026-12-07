using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class RenderGraphDebugData
	{
		[global::System.Diagnostics.DebuggerDisplayAttribute("PassDebug: {name}")]
		public struct PassDebugData
		{
			public string name;

			public global::System.Collections.Generic.List<int>[] resourceReadLists;

			public global::System.Collections.Generic.List<int>[] resourceWriteLists;

			public bool culled;

			public bool async;

			public int syncToPassIndex;

			public int syncFromPassIndex;

			public bool generateDebugData;
		}

		[global::System.Diagnostics.DebuggerDisplayAttribute("ResourceDebug: {name} [{creationPassIndex}:{releasePassIndex}]")]
		public struct ResourceDebugData
		{
			public string name;

			public bool imported;

			public int creationPassIndex;

			public int releasePassIndex;

			public global::System.Collections.Generic.List<int> consumerList;

			public global::System.Collections.Generic.List<int> producerList;
		}

		public global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.PassDebugData> passList = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.PassDebugData>();

		public global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData>[] resourceLists = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData>[2];

		public void Clear()
		{
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.PassDebugData> list = passList;
			int count = list.Count;
			list.Clear();
			global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData>[] array = resourceLists;
			long num2;
			bool flag2;
			if (array[0] == null)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData> list2 = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData>();
				long num = 0L;
				bool flag = true;
				while (true)
				{
					if (list2 != null)
					{
						object obj = list2;
						if (((!array.GetType().GetElementType().IsInstanceOfType(obj)) ? null : obj) == null)
						{
							throw new global::System.ArrayTypeMismatchException();
						}
					}
					array[(nint)num] = list2;
					if (!flag)
					{
						break;
					}
					array = resourceLists;
					list2 = new global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData>();
					if (array == null)
					{
						throw new global::System.NullReferenceException();
					}
					num = 1L;
					flag = false;
				}
				num2 = 0L;
				flag2 = true;
			}
			else
			{
				num2 = 0L;
				flag2 = true;
			}
			while (true)
			{
				global::System.Collections.Generic.List<global::UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphDebugData.ResourceDebugData> list3 = resourceLists[(nint)num2];
				int count2 = list3.Count;
				list3.Clear();
				if (!flag2)
				{
					break;
				}
				num2 = 1L;
				flag2 = false;
			}
		}
	}
}
