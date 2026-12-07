#if UNITY_EDITOR_WIN || (!UNITY_EDITOR && UNITY_STANDALONE_WIN)
/****************************************************************************
 *
 * Copyright (c) 2019 CRI Middleware Co., Ltd.
 *
 ****************************************************************************/

using UnityEngine;

namespace CriWare {

public class CriManaMoviePlayerHolder : CriMonoBehaviour
{
    private CriMana.Player _player;
    public CriMana.Player player { set { _player = value; } }

    void Awake()
    {
        DontDestroyOnLoad(this);
    }

    public override void CriInternalUpdate() { }

	public override void CriInternalLateUpdate() { }

    void Start()
    {
        if (_player == null)
        {
            Debug.LogAssertion("Error: No CriMana.Player held by CriManaMoviePlayerHolder.");
        }
    }
}

} //namespace CriWare

#else
using CriWare.CriMana;
using UnityEngine;

namespace CriWare
{
	public class CriManaMoviePlayerHolder : CriMonoBehaviour
	{
		private global::CriWare.CriMana.Player _player;

		public global::CriWare.CriMana.Player player
		{
			set
			{
				_player = value;
			}
		}

		private void Awake()
		{
			global::UnityEngine.Object.DontDestroyOnLoad(this);
		}

		public override void CriInternalUpdate()
		{
		}

		public override void CriInternalLateUpdate()
		{
		}

		private void Start()
		{
		}
	}
}

#endif
