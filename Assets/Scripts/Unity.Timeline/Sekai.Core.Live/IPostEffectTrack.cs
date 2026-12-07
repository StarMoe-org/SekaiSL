using System;

namespace Sekai.Core.Live
{
	public interface IPostEffectTrack<out TParamType> where TParamType : global::System.Enum
	{
		TParamType ParamType { get; }
	}
}
