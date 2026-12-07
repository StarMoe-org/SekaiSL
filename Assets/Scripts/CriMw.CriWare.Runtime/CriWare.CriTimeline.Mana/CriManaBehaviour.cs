#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2019 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

#if UNITY_2018_1_OR_NEWER && CRIWARE_TIMELINE_1_OR_NEWER

using System;
using UnityEngine.Playables;

namespace CriWare {

namespace CriTimeline.Mana
{
	[Serializable]
	public class CriManaBehaviour : PlayableBehaviour { }
}

} //namespace CriWare

#endif
#else
using System;
using UnityEngine.Playables;

namespace CriWare.CriTimeline.Mana
{
	[global::System.SerializableAttribute]
	public class CriManaBehaviour : global::UnityEngine.Playables.PlayableBehaviour
	{
	}
}

#endif
