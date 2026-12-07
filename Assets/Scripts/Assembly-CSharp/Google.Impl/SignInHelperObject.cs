using UnityEngine;

namespace Google.Impl
{
	public class SignInHelperObject : global::UnityEngine.MonoBehaviour
	{
		private static SignInHelperObject instance;

		internal static SignInHelperObject Instance
		{
			get
			{
				SignInHelperObject signInHelperObject;
				if (global::UnityEngine.Application.isPlaying)
				{
					global::UnityEngine.GameObject gameObject = new global::UnityEngine.GameObject("GoogleSignInHelperObject");
					global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
					signInHelperObject = gameObject.AddComponent<SignInHelperObject>();
				}
				else
				{
					signInHelperObject = new SignInHelperObject();
				}
				instance = signInHelperObject;
				return instance;
			}
		}
	}
}
