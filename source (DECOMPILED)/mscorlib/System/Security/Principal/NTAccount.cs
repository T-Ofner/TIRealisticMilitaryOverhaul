using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x02000625 RID: 1573
	[ComVisible(false)]
	public sealed class NTAccount : IdentityReference
	{
		// Token: 0x0600445F RID: 17503 RVA: 0x000F0354 File Offset: 0x000EE554
		public NTAccount(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(Locale.GetText("Empty"), "name");
			}
			this._value = name;
		}

		// Token: 0x06004460 RID: 17504 RVA: 0x000F0390 File Offset: 0x000EE590
		public NTAccount(string domainName, string accountName)
		{
			if (accountName == null)
			{
				throw new ArgumentNullException("accountName");
			}
			if (accountName.Length == 0)
			{
				throw new ArgumentException(Locale.GetText("Empty"), "accountName");
			}
			if (domainName == null)
			{
				this._value = accountName;
				return;
			}
			this._value = domainName + "\\" + accountName;
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06004461 RID: 17505 RVA: 0x000F03EB File Offset: 0x000EE5EB
		public override string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06004462 RID: 17506 RVA: 0x000F03F4 File Offset: 0x000EE5F4
		public override bool Equals(object o)
		{
			NTAccount ntaccount = o as NTAccount;
			return !(ntaccount == null) && ntaccount.Value == this.Value;
		}

		// Token: 0x06004463 RID: 17507 RVA: 0x000F0424 File Offset: 0x000EE624
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x06004464 RID: 17508 RVA: 0x000F0431 File Offset: 0x000EE631
		public override bool IsValidTargetType(Type targetType)
		{
			return targetType == typeof(NTAccount) || targetType == typeof(SecurityIdentifier);
		}

		// Token: 0x06004465 RID: 17509 RVA: 0x000F045C File Offset: 0x000EE65C
		public override string ToString()
		{
			return this.Value;
		}

		// Token: 0x06004466 RID: 17510 RVA: 0x000F0464 File Offset: 0x000EE664
		public override IdentityReference Translate(Type targetType)
		{
			if (targetType == typeof(NTAccount))
			{
				return this;
			}
			if (!(targetType == typeof(SecurityIdentifier)))
			{
				throw new ArgumentException("Unknown type", "targetType");
			}
			WellKnownAccount wellKnownAccount = WellKnownAccount.LookupByName(this.Value);
			if (wellKnownAccount == null || wellKnownAccount.Sid == null)
			{
				throw new IdentityNotMappedException("Cannot map account name: " + this.Value);
			}
			return new SecurityIdentifier(wellKnownAccount.Sid);
		}

		// Token: 0x06004467 RID: 17511 RVA: 0x000F01C0 File Offset: 0x000EE3C0
		public static bool operator ==(NTAccount left, NTAccount right)
		{
			if (left == null)
			{
				return right == null;
			}
			return right != null && left.Value == right.Value;
		}

		// Token: 0x06004468 RID: 17512 RVA: 0x000F01E0 File Offset: 0x000EE3E0
		public static bool operator !=(NTAccount left, NTAccount right)
		{
			if (left == null)
			{
				return right != null;
			}
			return right == null || left.Value != right.Value;
		}

		// Token: 0x0400226E RID: 8814
		private string _value;
	}
}
