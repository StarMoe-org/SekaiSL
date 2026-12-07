using System;

namespace UnityEngine.Rendering
{
	public struct RTHandleStaticHelpers
	{
		public static RTHandle s_RTHandleWrapper;

		public static void SetRTHandleStaticWrapper(RenderTargetIdentifier rtId)
		{
			RTHandle rTHandle = s_RTHandleWrapper;
			if (rTHandle != null)
			{
				rTHandle.m_RT = null;
				rTHandle.m_ExternalTexture = null;
				rTHandle.m_NameID = rtId;
			}
			else
			{
				s_RTHandleWrapper = RTHandles.Alloc(rtId);
			}
		}

		public static void SetRTHandleUserManagedWrapper(ref RTHandle rtWrapper, RenderTargetIdentifier rtId)
		{
			RTHandle rTHandle = rtWrapper;
			if (rTHandle == null)
			{
				return;
			}
			bool flag = rTHandle.m_RT != null;
			RTHandle rTHandle2 = rtWrapper;
			string name;
			string text;
			if (!flag)
			{
				bool flag2 = rTHandle2.m_ExternalTexture != null;
				RTHandle rTHandle3 = rtWrapper;
				if (!flag2)
				{
					rTHandle3.m_RT = null;
					rTHandle3.m_ExternalTexture = null;
					rTHandle3.m_NameID = rtId;
					return;
				}
				name = rTHandle3.m_ExternalTexture.name;
				text = "Input wrapper must be a wrapper around RenderTargetIdentifier. Passed in warpper contains valid Texture ";
			}
			else
			{
				name = rTHandle2.m_RT.name;
				text = "Input wrapper must be a wrapper around RenderTargetIdentifier. Passed in warpper contains valid RenderTexture ";
			}
			throw new global::System.ArgumentException(text + name + " and cannot be used as warpper.");
		}
	}
}
