using System;
using System.Runtime.InteropServices;

namespace Google.Impl
{
	internal class NativeFuture : BaseObject, global::Google.FutureAPIImpl<global::Google.GoogleSignInUser>
	{
		public bool Pending => GoogleSignInImpl.GoogleSignIn_Pending(SelfPtr());

		public global::Google.GoogleSignInUser Result
		{
			get
			{
				global::System.IntPtr intPtr = GoogleSignInImpl.GoogleSignIn_Result(SelfPtr());
				global::Google.GoogleSignInUser googleSignInUser;
				if (!(intPtr != (nint)0))
				{
					googleSignInUser = null;
				}
				else
				{
					googleSignInUser = new global::Google.GoogleSignInUser();
					global::System.Runtime.InteropServices.HandleRef handleRef = default;
					global::System.Runtime.InteropServices.HandleRef userPtr = new global::System.Runtime.InteropServices.HandleRef(googleSignInUser, intPtr);
					googleSignInUser.DisplayName = BaseObject.OutParamsToString((byte[] out_string, global::System.UIntPtr out_size) => GoogleSignInImpl.GoogleSignIn_GetDisplayName(userPtr, out_string, out_size));
					googleSignInUser.Email = BaseObject.OutParamsToString((byte[] out_string, global::System.UIntPtr out_size) => GoogleSignInImpl.GoogleSignIn_GetEmail(userPtr, out_string, out_size));
					googleSignInUser.FamilyName = BaseObject.OutParamsToString((byte[] out_string, global::System.UIntPtr out_size) => GoogleSignInImpl.GoogleSignIn_GetFamilyName(userPtr, out_string, out_size));
					googleSignInUser.GivenName = BaseObject.OutParamsToString((byte[] out_string, global::System.UIntPtr out_size) => GoogleSignInImpl.GoogleSignIn_GetGivenName(userPtr, out_string, out_size));
					googleSignInUser.IdToken = BaseObject.OutParamsToString((byte[] out_string, global::System.UIntPtr out_size) => GoogleSignInImpl.GoogleSignIn_GetIdToken(userPtr, out_string, out_size));
					googleSignInUser.AuthCode = BaseObject.OutParamsToString((byte[] out_string, global::System.UIntPtr out_size) => GoogleSignInImpl.GoogleSignIn_GetServerAuthCode(userPtr, out_string, out_size));
					string text = BaseObject.OutParamsToString((byte[] out_string, global::System.UIntPtr out_size) => GoogleSignInImpl.GoogleSignIn_GetImageUrl(userPtr, out_string, out_size));
					if (text.Length >= 1)
					{
						googleSignInUser.ImageUrl = new global::System.Uri(text);
					}
					googleSignInUser.UserId = BaseObject.OutParamsToString((byte[] out_string, global::System.UIntPtr out_size) => GoogleSignInImpl.GoogleSignIn_GetUserId(userPtr, out_string, out_size));
				}
				return googleSignInUser;
			}
		}

		public global::Google.GoogleSignInStatusCode Status => (global::Google.GoogleSignInStatusCode)GoogleSignInImpl.GoogleSignIn_Status(SelfPtr());

		internal NativeFuture(global::System.IntPtr ptr)
			: base(ptr)
		{
		}

		public override void Dispose()
		{
			GoogleSignInImpl.GoogleSignIn_DisposeFuture(SelfPtr());
			base.Dispose();
		}
	}
}
