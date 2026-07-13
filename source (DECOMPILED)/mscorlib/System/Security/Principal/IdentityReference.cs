using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x02000623 RID: 1571
	[ComVisible(false)]
	public abstract class IdentityReference
	{
		// Token: 0x06004447 RID: 17479 RVA: 0x00002111 File Offset: 0x00000311
		internal IdentityReference()
		{
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06004448 RID: 17480
		public abstract string Value { get; }

		// Token: 0x06004449 RID: 17481
		public abstract override bool Equals(object o);

		// Token: 0x0600444A RID: 17482
		public abstract override int GetHashCode();

		// Token: 0x0600444B RID: 17483
		public abstract bool IsValidTargetType(Type targetType);

		// Token: 0x0600444C RID: 17484
		public abstract override string ToString();

		// Token: 0x0600444D RID: 17485
		public abstract IdentityReference Translate(Type targetType);

		// Token: 0x0600444E RID: 17486 RVA: 0x000F01C0 File Offset: 0x000EE3C0
		public static bool operator ==(IdentityReference left, IdentityReference right)
		{
			if (left == null)
			{
				return right == null;
			}
			return right != null && left.Value == right.Value;
		}

		// Token: 0x0600444F RID: 17487 RVA: 0x000F01E0 File Offset: 0x000EE3E0
		public static bool operator !=(IdentityReference left, IdentityReference right)
		{
			if (left == null)
			{
				return right != null;
			}
			return right == null || left.Value != right.Value;
		}
	}
}
