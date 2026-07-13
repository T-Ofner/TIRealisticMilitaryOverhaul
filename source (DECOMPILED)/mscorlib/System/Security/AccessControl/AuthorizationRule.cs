using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005CF RID: 1487
	public abstract class AuthorizationRule
	{
		// Token: 0x06004187 RID: 16775 RVA: 0x00002111 File Offset: 0x00000311
		internal AuthorizationRule()
		{
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x000E9090 File Offset: 0x000E7290
		protected internal AuthorizationRule(IdentityReference identity, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags)
		{
			if (null == identity)
			{
				throw new ArgumentNullException("identity");
			}
			if (!(identity is SecurityIdentifier) && !(identity is NTAccount))
			{
				throw new ArgumentException("identity");
			}
			if (accessMask == 0)
			{
				throw new ArgumentException("accessMask");
			}
			if ((inheritanceFlags & ~(InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit)) != InheritanceFlags.None)
			{
				throw new ArgumentOutOfRangeException();
			}
			if ((propagationFlags & ~(PropagationFlags.NoPropagateInherit | PropagationFlags.InheritOnly)) != PropagationFlags.None)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.identity = identity;
			this.accessMask = accessMask;
			this.isInherited = isInherited;
			this.inheritanceFlags = inheritanceFlags;
			this.propagationFlags = propagationFlags;
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06004189 RID: 16777 RVA: 0x000E911F File Offset: 0x000E731F
		public IdentityReference IdentityReference
		{
			get
			{
				return this.identity;
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x0600418A RID: 16778 RVA: 0x000E9127 File Offset: 0x000E7327
		public InheritanceFlags InheritanceFlags
		{
			get
			{
				return this.inheritanceFlags;
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x0600418B RID: 16779 RVA: 0x000E912F File Offset: 0x000E732F
		public bool IsInherited
		{
			get
			{
				return this.isInherited;
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x0600418C RID: 16780 RVA: 0x000E9137 File Offset: 0x000E7337
		public PropagationFlags PropagationFlags
		{
			get
			{
				return this.propagationFlags;
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x0600418D RID: 16781 RVA: 0x000E913F File Offset: 0x000E733F
		protected internal int AccessMask
		{
			get
			{
				return this.accessMask;
			}
		}

		// Token: 0x04002150 RID: 8528
		private IdentityReference identity;

		// Token: 0x04002151 RID: 8529
		private int accessMask;

		// Token: 0x04002152 RID: 8530
		private bool isInherited;

		// Token: 0x04002153 RID: 8531
		private InheritanceFlags inheritanceFlags;

		// Token: 0x04002154 RID: 8532
		private PropagationFlags propagationFlags;
	}
}
