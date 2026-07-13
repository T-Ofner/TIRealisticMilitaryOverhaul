using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005DE RID: 1502
	public sealed class CryptoKeyAccessRule : AccessRule
	{
		// Token: 0x0600420A RID: 16906 RVA: 0x000EA778 File Offset: 0x000E8978
		public CryptoKeyAccessRule(IdentityReference identity, CryptoKeyRights cryptoKeyRights, AccessControlType type)
			: base(identity, (int)cryptoKeyRights, false, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow)
		{
		}

		// Token: 0x0600420B RID: 16907 RVA: 0x000EA786 File Offset: 0x000E8986
		public CryptoKeyAccessRule(string identity, CryptoKeyRights cryptoKeyRights, AccessControlType type)
			: this(new NTAccount(identity), cryptoKeyRights, type)
		{
		}

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x0600420C RID: 16908 RVA: 0x000EA796 File Offset: 0x000E8996
		public CryptoKeyRights CryptoKeyRights
		{
			get
			{
				return (CryptoKeyRights)base.AccessMask;
			}
		}
	}
}
