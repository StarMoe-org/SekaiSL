using System;

namespace Sekai.Core.Live
{
	public interface IPostEffectClip<in TParamType> where TParamType : global::System.Enum
	{
		void SetParamType(TParamType paramType);
	}
}
