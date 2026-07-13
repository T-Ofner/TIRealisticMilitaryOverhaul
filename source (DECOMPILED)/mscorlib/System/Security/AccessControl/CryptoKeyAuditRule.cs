using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005DF RID: 1503
	public sealed class CryptoKeyAuditRule : AuditRule
	{
		// Token: 0x0600420D RID: 16909 RVA: 0x000EA79E File Offset: 0x000E899E
		public CryptoKeyAuditRule(IdentityReference identity, CryptoKeyRights cryptoKeyRights, AuditFlags flags)
			: base(identity, (int)cryptoKeyRights, false, InheritanceFlags.None, PropagationFlags.None, flags)
		{
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x000EA7AC File Offset: 0x000E89AC
		public CryptoKeyAuditRule(string identity, CryptoKeyRights cryptoKeyRights, AuditFlags flags)
			: this(new NTAccount(identity), cryptoKeyRights, flags)
		{
		}

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x0600420F RID: 16911 RVA: 0x000EA796 File Offset: 0x000E8996
		public CryptoKeyRights CryptoKeyRights
		{
			get
			{
				return (CryptoKeyRights)base.AccessMask;
			}
		}
	}
}
