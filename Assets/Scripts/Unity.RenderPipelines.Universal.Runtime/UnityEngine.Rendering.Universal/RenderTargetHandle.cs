using System;

namespace UnityEngine.Rendering.Universal
{
	[global::System.ObsoleteAttribute("Deprecated in favor of RTHandle")]
	public struct RenderTargetHandle
	{
		public static readonly RenderTargetHandle CameraTarget = new RenderTargetHandle
		{
			id = -1
		};

		public int id { get; set; }

		private global::UnityEngine.Rendering.RenderTargetIdentifier rtid { get; set; }

		public RenderTargetHandle(global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier)
		{
			id = -2;
			rtid = renderTargetIdentifier;
		}

		public RenderTargetHandle(global::UnityEngine.Rendering.RTHandle rtHandle)
		{
			int num;
			if (rtHandle.nameID == global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget)
			{
				num = -1;
			}
			else
			{
				string name = rtHandle.name;
				num = ((name.Length == 0) ? (-2) : global::UnityEngine.Shader.PropertyToID(name));
			}
			id = num;
			rtid = rtHandle.nameID;
			if (rtHandle.rt != null && id != rtid)
			{
				id = -2;
			}
		}

		internal static RenderTargetHandle GetCameraTarget(ref CameraData cameraData)
		{
			RenderTargetHandle renderTargetHandle;
			if (cameraData.xr.enabled)
			{
				global::UnityEngine.Rendering.RenderTargetIdentifier renderTarget = cameraData.xr.renderTarget;
				renderTargetHandle = default;
				renderTargetHandle = new RenderTargetHandle(renderTarget);
			}
			else
			{
				renderTargetHandle = CameraTarget;
			}
			return renderTargetHandle;
		}

		public void Init(string shaderProperty)
		{
			id = global::UnityEngine.Shader.PropertyToID(shaderProperty);
		}

		public void Init(global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier)
		{
			id = -2;
			rtid = renderTargetIdentifier;
		}

		public global::UnityEngine.Rendering.RenderTargetIdentifier Identifier()
		{
			if (id != -1)
			{
				if (id != -2)
				{
					int nameID = id;
					global::UnityEngine.Rendering.RenderTargetIdentifier renderTargetIdentifier = default;
					return new global::UnityEngine.Rendering.RenderTargetIdentifier(nameID, 0, global::UnityEngine.CubemapFace.Unknown, -1);
				}
				return rtid;
			}
			return global::UnityEngine.Rendering.BuiltinRenderTextureType.CameraTarget;
		}

		public bool HasInternalRenderTargetId()
		{
			return id == -2;
		}

		public bool Equals(RenderTargetHandle other)
		{
			if (id != -2 && other.id != -2)
			{
				return id == other.id;
			}
			return Identifier() == ((RenderTargetHandle)other).Identifier();
		}

		public override bool Equals(object obj)
		{
			if (obj != null && obj is RenderTargetHandle)
			{
				return Equals((RenderTargetHandle)obj);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return id;
		}

		public static bool operator ==(RenderTargetHandle c1, RenderTargetHandle c2)
		{
			return ((RenderTargetHandle)c1).Equals(c2);
		}

		public static bool operator !=(RenderTargetHandle c1, RenderTargetHandle c2)
		{
			return !((RenderTargetHandle)c1).Equals(c2);
		}
	}
}
