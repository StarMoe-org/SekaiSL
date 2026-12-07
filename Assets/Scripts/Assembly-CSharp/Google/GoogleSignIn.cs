using System;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Google.Impl;
using UnityEngine;

namespace Google
{
	public class GoogleSignIn
	{
		[global::System.SerializableAttribute]
		public class SignInException : global::System.Exception
		{
			public GoogleSignInStatusCode Status { get; internal set; }

			internal SignInException(GoogleSignInStatusCode status)
			{
				Status = status;
			}

			public SignInException(GoogleSignInStatusCode status, string message)
				: base(message)
			{
				Status = status;
			}

			public SignInException(GoogleSignInStatusCode status, string message, global::System.Exception innerException)
				: base(message, innerException)
			{
				Status = status;
			}

			protected SignInException(GoogleSignInStatusCode status, global::System.Runtime.Serialization.SerializationInfo info, global::System.Runtime.Serialization.StreamingContext context)
				: base(info, context)
			{
				Status = status;
			}
		}

		private static GoogleSignIn theInstance;

		private static GoogleSignInConfiguration theConfiguration;

		private ISignInImpl impl;

		public static GoogleSignInConfiguration Configuration
		{
			get
			{
				return theConfiguration;
			}
			set
			{
				if (theInstance != null)
				{
					GoogleSignInConfiguration googleSignInConfiguration = theConfiguration;
					if (googleSignInConfiguration == value)
					{
						theConfiguration = value;
						return;
					}
					if (googleSignInConfiguration != null)
					{
						throw new SignInException(GoogleSignInStatusCode.DeveloperError, "DefaultInstance already created.  Cannot change configuration after creation.");
					}
					theConfiguration = value;
				}
				else
				{
					theConfiguration = value;
				}
			}
		}

		public static GoogleSignIn DefaultInstance
		{
			get
			{
				GoogleSignIn googleSignIn = theInstance;
				if (googleSignIn == null)
				{
					theInstance = new GoogleSignIn(new global::Google.Impl.GoogleSignInImpl(theConfiguration));
					googleSignIn = theInstance;
				}
				return googleSignIn;
			}
		}

		internal GoogleSignIn(global::Google.Impl.GoogleSignInImpl impl)
		{
			this.impl = impl;
		}

		public void EnableDebugLogging(bool flag)
		{
			impl.EnableDebugLogging(flag);
		}

		public global::System.Threading.Tasks.Task<global::Google.GoogleSignInUser> SignIn()
		{
			global::System.Threading.Tasks.TaskCompletionSource<global::Google.GoogleSignInUser> taskCompletionSource = new global::System.Threading.Tasks.TaskCompletionSource<global::Google.GoogleSignInUser>();
			global::UnityEngine.Coroutine coroutine = global::Google.Impl.SignInHelperObject.Instance.StartCoroutine(impl.SignIn().WaitForResult(taskCompletionSource));
			return taskCompletionSource.Task;
		}

		public global::System.Threading.Tasks.Task<global::Google.GoogleSignInUser> SignInSilently()
		{
			global::System.Threading.Tasks.TaskCompletionSource<global::Google.GoogleSignInUser> taskCompletionSource = new global::System.Threading.Tasks.TaskCompletionSource<global::Google.GoogleSignInUser>();
			global::UnityEngine.Coroutine coroutine = global::Google.Impl.SignInHelperObject.Instance.StartCoroutine(impl.SignInSilently().WaitForResult(taskCompletionSource));
			return taskCompletionSource.Task;
		}

		public void SignOut()
		{
			theConfiguration = null;
			impl.SignOut();
		}

		public void Disconnect()
		{
			impl.Disconnect();
		}
	}
}
