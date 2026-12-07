using System;

namespace UnityEngine.Rendering
{
	public class VolumeComponentMenuForRenderPipeline : VolumeComponentMenu
	{
		public global::System.Type[] pipelineTypes { get; }

		public VolumeComponentMenuForRenderPipeline(string menu, params global::System.Type[] pipelineTypes)
			: base(menu)
		{
			if (pipelineTypes != null)
			{
				if (pipelineTypes.Length >= 1)
				{
					long num = 0L;
					global::System.Type type;
					while (true)
					{
						type = pipelineTypes[(nint)num];
						if (!typeof(RenderPipeline).IsAssignableFrom(type))
						{
							break;
						}
						if (num + 1L < pipelineTypes.Length)
						{
							num++;
							continue;
						}
						this.pipelineTypes = pipelineTypes;
						return;
					}
					throw new global::System.Exception($"You can only specify types that inherit from {typeof(RenderPipeline)}, please check {type}");
				}
				this.pipelineTypes = pipelineTypes;
				return;
			}
			throw new global::System.Exception("Specify a list of supported pipeline");
		}
	}
}
