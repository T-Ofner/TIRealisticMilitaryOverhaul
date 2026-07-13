using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Claims;
using System.Security.Permissions;
using Microsoft.Win32.SafeHandles;
using Unity;

namespace System.Security.Principal
{
	// Token: 0x0200062E RID: 1582
	[ComVisible(true)]
	[Serializable]
	public class WindowsIdentity : ClaimsIdentity, IIdentity, IDeserializationCallback, ISerializable, IDisposable
	{
		// Token: 0x06004499 RID: 17561 RVA: 0x000F1B31 File Offset: 0x000EFD31
		[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
		public WindowsIdentity(IntPtr userToken)
			: this(userToken, null, WindowsAccountType.Normal, false)
		{
		}

		// Token: 0x0600449A RID: 17562 RVA: 0x000F1B3D File Offset: 0x000EFD3D
		[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
		public WindowsIdentity(IntPtr userToken, string type)
			: this(userToken, type, WindowsAccountType.Normal, false)
		{
		}

		// Token: 0x0600449B RID: 17563 RVA: 0x000F1B49 File Offset: 0x000EFD49
		[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
		public WindowsIdentity(IntPtr userToken, string type, WindowsAccountType acctType)
			: this(userToken, type, acctType, false)
		{
		}

		// Token: 0x0600449C RID: 17564 RVA: 0x000F1B55 File Offset: 0x000EFD55
		[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
		public WindowsIdentity(IntPtr userToken, string type, WindowsAccountType acctType, bool isAuthenticated)
		{
			this._type = type;
			this._account = acctType;
			this._authenticated = isAuthenticated;
			this._name = null;
			this.SetToken(userToken);
		}

		// Token: 0x0600449D RID: 17565 RVA: 0x000F1B81 File Offset: 0x000EFD81
		[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
		public WindowsIdentity(string sUserPrincipalName)
			: this(sUserPrincipalName, null)
		{
		}

		// Token: 0x0600449E RID: 17566 RVA: 0x000F1B8C File Offset: 0x000EFD8C
		[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
		public WindowsIdentity(string sUserPrincipalName, string type)
		{
			if (sUserPrincipalName == null)
			{
				throw new NullReferenceException("sUserPrincipalName");
			}
			IntPtr userToken = WindowsIdentity.GetUserToken(sUserPrincipalName);
			if (!Environment.IsUnix && userToken == IntPtr.Zero)
			{
				throw new ArgumentException("only for Windows Server 2003 +");
			}
			this._authenticated = true;
			this._account = WindowsAccountType.Normal;
			this._type = type;
			this.SetToken(userToken);
		}

		// Token: 0x0600449F RID: 17567 RVA: 0x000F1BEF File Offset: 0x000EFDEF
		[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
		public WindowsIdentity(SerializationInfo info, StreamingContext context)
		{
			this._info = info;
		}

		// Token: 0x060044A0 RID: 17568 RVA: 0x000F1BFE File Offset: 0x000EFDFE
		internal WindowsIdentity(ClaimsIdentity claimsIdentity, IntPtr userToken)
			: base(claimsIdentity)
		{
			if (userToken != IntPtr.Zero && userToken.ToInt64() > 0L)
			{
				this.SetToken(userToken);
			}
		}

		// Token: 0x060044A1 RID: 17569 RVA: 0x000F1C26 File Offset: 0x000EFE26
		[ComVisible(false)]
		public void Dispose()
		{
			this._token = IntPtr.Zero;
		}

		// Token: 0x060044A2 RID: 17570 RVA: 0x000F1C26 File Offset: 0x000EFE26
		[ComVisible(false)]
		protected virtual void Dispose(bool disposing)
		{
			this._token = IntPtr.Zero;
		}

		// Token: 0x060044A3 RID: 17571 RVA: 0x000F1C34 File Offset: 0x000EFE34
		public static WindowsIdentity GetAnonymous()
		{
			WindowsIdentity windowsIdentity;
			if (Environment.IsUnix)
			{
				windowsIdentity = new WindowsIdentity("nobody");
				windowsIdentity._account = WindowsAccountType.Anonymous;
				windowsIdentity._authenticated = false;
				windowsIdentity._type = string.Empty;
			}
			else
			{
				windowsIdentity = new WindowsIdentity(IntPtr.Zero, string.Empty, WindowsAccountType.Anonymous, false);
				windowsIdentity._name = string.Empty;
			}
			return windowsIdentity;
		}

		// Token: 0x060044A4 RID: 17572 RVA: 0x000F1C8E File Offset: 0x000EFE8E
		public static WindowsIdentity GetCurrent()
		{
			return new WindowsIdentity(WindowsIdentity.GetCurrentToken(), null, WindowsAccountType.Normal, true);
		}

		// Token: 0x060044A5 RID: 17573 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("need icall changes")]
		public static WindowsIdentity GetCurrent(bool ifImpersonating)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044A6 RID: 17574 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("need icall changes")]
		public static WindowsIdentity GetCurrent(TokenAccessLevels desiredAccess)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044A7 RID: 17575 RVA: 0x000F1C9D File Offset: 0x000EFE9D
		public virtual WindowsImpersonationContext Impersonate()
		{
			return new WindowsImpersonationContext(this._token);
		}

		// Token: 0x060044A8 RID: 17576 RVA: 0x000F1CAA File Offset: 0x000EFEAA
		[SecurityPermission(SecurityAction.Demand, ControlPrincipal = true)]
		public static WindowsImpersonationContext Impersonate(IntPtr userToken)
		{
			return new WindowsImpersonationContext(userToken);
		}

		// Token: 0x060044A9 RID: 17577 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecuritySafeCritical]
		public static void RunImpersonated(SafeAccessTokenHandle safeAccessTokenHandle, Action action)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060044AA RID: 17578 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecuritySafeCritical]
		public static T RunImpersonated<T>(SafeAccessTokenHandle safeAccessTokenHandle, Func<T> func)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x060044AB RID: 17579 RVA: 0x000F1CB2 File Offset: 0x000EFEB2
		public sealed override string AuthenticationType
		{
			[SecuritySafeCritical]
			get
			{
				return this._type;
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x060044AC RID: 17580 RVA: 0x000F1CBA File Offset: 0x000EFEBA
		public virtual bool IsAnonymous
		{
			get
			{
				return this._account == WindowsAccountType.Anonymous;
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x060044AD RID: 17581 RVA: 0x000F1CC5 File Offset: 0x000EFEC5
		public override bool IsAuthenticated
		{
			get
			{
				return this._authenticated;
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x060044AE RID: 17582 RVA: 0x000F1CCD File Offset: 0x000EFECD
		public virtual bool IsGuest
		{
			get
			{
				return this._account == WindowsAccountType.Guest;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x060044AF RID: 17583 RVA: 0x000F1CD8 File Offset: 0x000EFED8
		public virtual bool IsSystem
		{
			get
			{
				return this._account == WindowsAccountType.System;
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x060044B0 RID: 17584 RVA: 0x000F1CE3 File Offset: 0x000EFEE3
		public override string Name
		{
			[SecuritySafeCritical]
			get
			{
				if (this._name == null)
				{
					this._name = WindowsIdentity.GetTokenName(this._token);
				}
				return this._name;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x060044B1 RID: 17585 RVA: 0x000F1D04 File Offset: 0x000EFF04
		public virtual IntPtr Token
		{
			get
			{
				return this._token;
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x060044B2 RID: 17586 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("not implemented")]
		public IdentityReferenceCollection Groups
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x060044B3 RID: 17587 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("not implemented")]
		[ComVisible(false)]
		public TokenImpersonationLevel ImpersonationLevel
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x060044B4 RID: 17588 RVA: 0x0002126B File Offset: 0x0001F46B
		[ComVisible(false)]
		[MonoTODO("not implemented")]
		public SecurityIdentifier Owner
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x060044B5 RID: 17589 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("not implemented")]
		[ComVisible(false)]
		public SecurityIdentifier User
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060044B6 RID: 17590 RVA: 0x000F1D0C File Offset: 0x000EFF0C
		void IDeserializationCallback.OnDeserialization(object sender)
		{
			this._token = (IntPtr)this._info.GetValue("m_userToken", typeof(IntPtr));
			this._name = this._info.GetString("m_name");
			if (this._name != null)
			{
				if (WindowsIdentity.GetTokenName(this._token) != this._name)
				{
					throw new SerializationException("Token-Name mismatch.");
				}
			}
			else
			{
				this._name = WindowsIdentity.GetTokenName(this._token);
				if (this._name == null)
				{
					throw new SerializationException("Token doesn't match a user.");
				}
			}
			this._type = this._info.GetString("m_type");
			this._account = (WindowsAccountType)this._info.GetValue("m_acctType", typeof(WindowsAccountType));
			this._authenticated = this._info.GetBoolean("m_isAuthenticated");
		}

		// Token: 0x060044B7 RID: 17591 RVA: 0x000F1DF4 File Offset: 0x000EFFF4
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("m_userToken", this._token);
			info.AddValue("m_name", this._name);
			info.AddValue("m_type", this._type);
			info.AddValue("m_acctType", this._account);
			info.AddValue("m_isAuthenticated", this._authenticated);
		}

		// Token: 0x060044B8 RID: 17592 RVA: 0x000F1E60 File Offset: 0x000F0060
		internal ClaimsIdentity CloneAsBase()
		{
			return base.Clone();
		}

		// Token: 0x060044B9 RID: 17593 RVA: 0x000F1D04 File Offset: 0x000EFF04
		internal IntPtr GetTokenInternal()
		{
			return this._token;
		}

		// Token: 0x060044BA RID: 17594 RVA: 0x000F1E68 File Offset: 0x000F0068
		private void SetToken(IntPtr token)
		{
			if (Environment.IsUnix)
			{
				this._token = token;
				if (this._type == null)
				{
					this._type = "POSIX";
				}
				if (this._token == IntPtr.Zero)
				{
					this._account = WindowsAccountType.System;
					return;
				}
			}
			else
			{
				if (token == WindowsIdentity.invalidWindows && this._account != WindowsAccountType.Anonymous)
				{
					throw new ArgumentException("Invalid token");
				}
				this._token = token;
				if (this._type == null)
				{
					this._type = "NTLM";
				}
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x060044BB RID: 17595 RVA: 0x0002126B File Offset: 0x0001F46B
		public SafeAccessTokenHandle AccessToken
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060044BC RID: 17596
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern string[] _GetRoles(IntPtr token);

		// Token: 0x060044BD RID: 17597
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern IntPtr GetCurrentToken();

		// Token: 0x060044BE RID: 17598
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern string GetTokenName(IntPtr token);

		// Token: 0x060044BF RID: 17599
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern IntPtr GetUserToken(string username);

		// Token: 0x060044C1 RID: 17601 RVA: 0x0001FB35 File Offset: 0x0001DD35
		[SecuritySafeCritical]
		protected WindowsIdentity(WindowsIdentity identity)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x060044C2 RID: 17602 RVA: 0x000F1EF7 File Offset: 0x000F00F7
		public virtual IEnumerable<Claim> DeviceClaims
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x060044C3 RID: 17603 RVA: 0x000F1EF7 File Offset: 0x000F00F7
		public virtual IEnumerable<Claim> UserClaims
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return 0;
			}
		}

		// Token: 0x04002301 RID: 8961
		private IntPtr _token;

		// Token: 0x04002302 RID: 8962
		private string _type;

		// Token: 0x04002303 RID: 8963
		private WindowsAccountType _account;

		// Token: 0x04002304 RID: 8964
		private bool _authenticated;

		// Token: 0x04002305 RID: 8965
		private string _name;

		// Token: 0x04002306 RID: 8966
		private SerializationInfo _info;

		// Token: 0x04002307 RID: 8967
		private static IntPtr invalidWindows = IntPtr.Zero;

		// Token: 0x04002308 RID: 8968
		[NonSerialized]
		public new const string DefaultIssuer = "AD AUTHORITY";
	}
}
