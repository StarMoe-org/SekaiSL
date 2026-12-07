using System;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class RenderGraphDebugParams
	{
		private static class Strings
		{
			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip ClearRenderTargetsAtCreation = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Clear Render Targets At Creation",
				tooltip = "Enable to clear all render textures before any rendergraph passes to check if some clears are missing."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip DisablePassCulling = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Disable Pass Culling",
				tooltip = "Enable to temporarily disable culling to asses if a pass is culled."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip ImmediateMode = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Immediate Mode",
				tooltip = "Enable to force render graph to execute all passes in the order you registered them."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip EnableLogging = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Enable Logging",
				tooltip = "Enable to allow HDRP to capture information in the log."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip LogFrameInformation = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Log Frame Information",
				tooltip = "Enable to log information output from each frame."
			};

			public static readonly global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip LogResources = new global::UnityEngine.Rendering.DebugUI.Widget.NameAndTooltip
			{
				name = "Log Resources",
				tooltip = "Enable to log the current render graph's global resource usage."
			};
		}

		private global::UnityEngine.Rendering.DebugUI.Widget[] m_DebugItems;

		private global::UnityEngine.Rendering.DebugUI.Panel m_DebugPanel;

		public bool clearRenderTargetsAtCreation;

		public bool clearRenderTargetsAtRelease;

		public bool disablePassCulling;

		public bool immediateMode;

		public bool enableLogging;

		public bool logFrameInformation;

		public bool logResources;

		public void RegisterDebug(string name, global::UnityEngine.Rendering.DebugUI.Panel debugPanel = null)
		{
			global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget> list = new global::System.Collections.Generic.List<global::UnityEngine.Rendering.DebugUI.Widget>();
			global::UnityEngine.Rendering.DebugUI.Container container = new global::UnityEngine.Rendering.DebugUI.Container();
			container.displayName = name + " Render Graph";
			global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children = container.children;
			global::UnityEngine.Rendering.DebugUI.BoolField boolField = new global::UnityEngine.Rendering.DebugUI.BoolField();
			boolField.nameAndTooltip = Strings.ClearRenderTargetsAtCreation;
			boolField.getter = () => clearRenderTargetsAtCreation;
			boolField.setter = (bool value) =>
			{
				clearRenderTargetsAtCreation = value;
			};
			children.Add(boolField);
			global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children2 = container.children;
			global::UnityEngine.Rendering.DebugUI.BoolField boolField2 = new global::UnityEngine.Rendering.DebugUI.BoolField();
			boolField2.nameAndTooltip = Strings.DisablePassCulling;
			boolField2.getter = () => disablePassCulling;
			boolField2.setter = (bool value) =>
			{
				disablePassCulling = value;
			};
			children2.Add(boolField2);
			global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children3 = container.children;
			global::UnityEngine.Rendering.DebugUI.BoolField boolField3 = new global::UnityEngine.Rendering.DebugUI.BoolField();
			boolField3.nameAndTooltip = Strings.ImmediateMode;
			boolField3.getter = () => immediateMode;
			boolField3.setter = (bool value) =>
			{
				immediateMode = value;
			};
			children3.Add(boolField3);
			global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children4 = container.children;
			global::UnityEngine.Rendering.DebugUI.BoolField boolField4 = new global::UnityEngine.Rendering.DebugUI.BoolField();
			boolField4.nameAndTooltip = Strings.EnableLogging;
			boolField4.getter = () => enableLogging;
			boolField4.setter = (bool value) =>
			{
				enableLogging = value;
			};
			children4.Add(boolField4);
			global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children5 = container.children;
			global::UnityEngine.Rendering.DebugUI.Button button = new global::UnityEngine.Rendering.DebugUI.Button();
			button.nameAndTooltip = Strings.LogFrameInformation;
			button.action = () =>
			{
				if (!enableLogging)
				{
					global::UnityEngine.Debug.Log("You must first enable logging before this logging frame information.");
				}
				logFrameInformation = true;
			};
			children5.Add(button);
			global::UnityEngine.Rendering.ObservableList<global::UnityEngine.Rendering.DebugUI.Widget> children6 = container.children;
			global::UnityEngine.Rendering.DebugUI.Button button2 = new global::UnityEngine.Rendering.DebugUI.Button();
			button2.nameAndTooltip = Strings.LogResources;
			button2.action = () =>
			{
				if (!enableLogging)
				{
					global::UnityEngine.Debug.Log("You must first enable logging before this logging resources.");
				}
				logResources = true;
			};
			children6.Add(button2);
			list.Add(container);
			m_DebugItems = list.ToArray();
			global::UnityEngine.Rendering.DebugUI.Panel debugPanel2;
			if (debugPanel != null)
			{
				debugPanel2 = debugPanel;
			}
			else
			{
				debugPanel2 = global::UnityEngine.Rendering.DebugManager.instance.GetPanel((name.Length != 0) ? name : "Render Graph", createIfNull: true);
				if (debugPanel != null)
				{
					throw new global::System.NullReferenceException();
				}
			}
			m_DebugPanel = debugPanel2;
			m_DebugPanel.children.Add(m_DebugItems);
		}

		public void UnRegisterDebug(string name)
		{
			int num = m_DebugPanel.children.Remove(m_DebugItems);
			m_DebugPanel = null;
			m_DebugItems = null;
		}
	}
}
