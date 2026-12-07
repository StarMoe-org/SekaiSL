using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Google.Impl
{
	internal class GoogleSignInImpl : BaseObject, global::Google.ISignInImpl
	{
		private const string DllName = "native-googlesignin";

		internal GoogleSignInImpl(global::Google.GoogleSignInConfiguration configuration)
			: base(GoogleSignIn_Create(GetPlayerActivity()))
		{
			if (configuration != null)
			{
				global::System.Collections.Generic.List<string> list = new global::System.Collections.Generic.List<string>();
				global::System.Collections.Generic.IEnumerable<string> additionalScopes = configuration.AdditionalScopes;
				if (additionalScopes != null)
				{
					list.AddRange(additionalScopes);
				}
				bool flag = GoogleSignIn_Configure(SelfPtr(), configuration.UseGameSignIn, configuration.WebClientId, configuration.RequestAuthCode, configuration.ForceTokenRefresh, configuration.RequestEmail, configuration.RequestIdToken, configuration.HidePopups, list.ToArray(), list.Count, configuration.AccountName);
			}
		}

		public void EnableDebugLogging(bool flag)
		{
			GoogleSignIn_EnableDebugLogging(SelfPtr(), flag);
		}

		public global::Google.Future<global::Google.GoogleSignInUser> SignIn()
		{
			return new global::Google.Future<global::Google.GoogleSignInUser>(new NativeFuture(GoogleSignIn_SignIn(SelfPtr())));
		}

		public global::Google.Future<global::Google.GoogleSignInUser> SignInSilently()
		{
			return new global::Google.Future<global::Google.GoogleSignInUser>(new NativeFuture(GoogleSignIn_SignInSilently(SelfPtr())));
		}

		public void SignOut()
		{
			GoogleSignIn_Signout(SelfPtr());
		}

		public void Disconnect()
		{
			GoogleSignIn_Disconnect(SelfPtr());
		}

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		private static extern global::System.IntPtr GoogleSignIn_Create(global::System.IntPtr data);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		private static extern void GoogleSignIn_EnableDebugLogging(global::System.Runtime.InteropServices.HandleRef self, bool flag);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		private static extern bool GoogleSignIn_Configure(global::System.Runtime.InteropServices.HandleRef self, bool useGameSignIn, string webClientId, bool requestAuthCode, bool forceTokenRefresh, bool requestEmail, bool requestIdToken, bool hidePopups, string[] additionalScopes, int scopeCount, string accountName);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		private static extern global::System.IntPtr GoogleSignIn_SignIn(global::System.Runtime.InteropServices.HandleRef self);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		private static extern global::System.IntPtr GoogleSignIn_SignInSilently(global::System.Runtime.InteropServices.HandleRef self);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		private static extern void GoogleSignIn_Signout(global::System.Runtime.InteropServices.HandleRef self);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		private static extern void GoogleSignIn_Disconnect(global::System.Runtime.InteropServices.HandleRef self);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern void GoogleSignIn_DisposeFuture(global::System.Runtime.InteropServices.HandleRef self);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern bool GoogleSignIn_Pending(global::System.Runtime.InteropServices.HandleRef self);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern global::System.IntPtr GoogleSignIn_Result(global::System.Runtime.InteropServices.HandleRef self);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern int GoogleSignIn_Status(global::System.Runtime.InteropServices.HandleRef self);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern global::System.UIntPtr GoogleSignIn_GetServerAuthCode(global::System.Runtime.InteropServices.HandleRef self, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] byte[] bytes, global::System.UIntPtr len);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern global::System.UIntPtr GoogleSignIn_GetDisplayName(global::System.Runtime.InteropServices.HandleRef self, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] byte[] bytes, global::System.UIntPtr len);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern global::System.UIntPtr GoogleSignIn_GetEmail(global::System.Runtime.InteropServices.HandleRef self, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] byte[] bytes, global::System.UIntPtr len);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern global::System.UIntPtr GoogleSignIn_GetFamilyName(global::System.Runtime.InteropServices.HandleRef self, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] byte[] bytes, global::System.UIntPtr len);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern global::System.UIntPtr GoogleSignIn_GetGivenName(global::System.Runtime.InteropServices.HandleRef self, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] byte[] bytes, global::System.UIntPtr len);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern global::System.UIntPtr GoogleSignIn_GetIdToken(global::System.Runtime.InteropServices.HandleRef self, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] byte[] bytes, global::System.UIntPtr len);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern global::System.UIntPtr GoogleSignIn_GetImageUrl(global::System.Runtime.InteropServices.HandleRef self, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] byte[] bytes, global::System.UIntPtr len);

		[global::System.Runtime.InteropServices.DllImportAttribute("native-googlesignin")]
		internal static extern global::System.UIntPtr GoogleSignIn_GetUserId(global::System.Runtime.InteropServices.HandleRef self, [global::System.Runtime.InteropServices.InAttribute][global::System.Runtime.InteropServices.OutAttribute] byte[] bytes, global::System.UIntPtr len);

		private static global::System.IntPtr GetPlayerActivity()
		{
			return new global::UnityEngine.AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<global::UnityEngine.AndroidJavaObject>("currentActivity").GetRawObject();
		}
	}
}
