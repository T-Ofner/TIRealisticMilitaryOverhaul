using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005DA RID: 1498
	public sealed class CommonSecurityDescriptor : GenericSecurityDescriptor
	{
		// Token: 0x060041E7 RID: 16871 RVA: 0x000EA3F0 File Offset: 0x000E85F0
		public CommonSecurityDescriptor(bool isContainer, bool isDS, RawSecurityDescriptor rawSecurityDescriptor)
		{
			this.Init(isContainer, isDS, rawSecurityDescriptor);
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x000EA401 File Offset: 0x000E8601
		public CommonSecurityDescriptor(bool isContainer, bool isDS, string sddlForm)
		{
			this.Init(isContainer, isDS, new RawSecurityDescriptor(sddlForm));
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x000EA417 File Offset: 0x000E8617
		public CommonSecurityDescriptor(bool isContainer, bool isDS, byte[] binaryForm, int offset)
		{
			this.Init(isContainer, isDS, new RawSecurityDescriptor(binaryForm, offset));
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x000EA42F File Offset: 0x000E862F
		public CommonSecurityDescriptor(bool isContainer, bool isDS, ControlFlags flags, SecurityIdentifier owner, SecurityIdentifier group, SystemAcl systemAcl, DiscretionaryAcl discretionaryAcl)
		{
			this.Init(isContainer, isDS, flags, owner, group, systemAcl, discretionaryAcl);
		}

		// Token: 0x060041EB RID: 16875 RVA: 0x000EA448 File Offset: 0x000E8648
		private void Init(bool isContainer, bool isDS, RawSecurityDescriptor rawSecurityDescriptor)
		{
			if (rawSecurityDescriptor == null)
			{
				throw new ArgumentNullException("rawSecurityDescriptor");
			}
			SystemAcl systemAcl = null;
			if (rawSecurityDescriptor.SystemAcl != null)
			{
				systemAcl = new SystemAcl(isContainer, isDS, rawSecurityDescriptor.SystemAcl);
			}
			DiscretionaryAcl discretionaryAcl = null;
			if (rawSecurityDescriptor.DiscretionaryAcl != null)
			{
				discretionaryAcl = new DiscretionaryAcl(isContainer, isDS, rawSecurityDescriptor.DiscretionaryAcl);
			}
			this.Init(isContainer, isDS, rawSecurityDescriptor.ControlFlags, rawSecurityDescriptor.Owner, rawSecurityDescriptor.Group, systemAcl, discretionaryAcl);
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x000EA4AF File Offset: 0x000E86AF
		private void Init(bool isContainer, bool isDS, ControlFlags flags, SecurityIdentifier owner, SecurityIdentifier group, SystemAcl systemAcl, DiscretionaryAcl discretionaryAcl)
		{
			this.flags = flags & ~ControlFlags.SystemAclPresent;
			this.is_container = isContainer;
			this.is_ds = isDS;
			this.Owner = owner;
			this.Group = group;
			this.SystemAcl = systemAcl;
			this.DiscretionaryAcl = discretionaryAcl;
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x060041ED RID: 16877 RVA: 0x000EA4EC File Offset: 0x000E86EC
		public override ControlFlags ControlFlags
		{
			get
			{
				ControlFlags controlFlags = this.flags;
				controlFlags |= ControlFlags.DiscretionaryAclPresent;
				controlFlags |= ControlFlags.SelfRelative;
				if (this.SystemAcl != null)
				{
					controlFlags |= ControlFlags.SystemAclPresent;
				}
				return controlFlags;
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x060041EE RID: 16878 RVA: 0x000EA51A File Offset: 0x000E871A
		// (set) Token: 0x060041EF RID: 16879 RVA: 0x000EA524 File Offset: 0x000E8724
		public DiscretionaryAcl DiscretionaryAcl
		{
			get
			{
				return this.discretionary_acl;
			}
			set
			{
				if (value == null)
				{
					value = new DiscretionaryAcl(this.IsContainer, this.IsDS, 1);
					value.AddAccess(AccessControlType.Allow, new SecurityIdentifier("WD"), -1, this.IsContainer ? (InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit) : InheritanceFlags.None, PropagationFlags.None);
					value.IsAefa = true;
				}
				this.CheckAclConsistency(value);
				this.discretionary_acl = value;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x060041F0 RID: 16880 RVA: 0x000EA57C File Offset: 0x000E877C
		internal override GenericAcl InternalDacl
		{
			get
			{
				return this.DiscretionaryAcl;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x060041F1 RID: 16881 RVA: 0x000EA584 File Offset: 0x000E8784
		// (set) Token: 0x060041F2 RID: 16882 RVA: 0x000EA58C File Offset: 0x000E878C
		public override SecurityIdentifier Group
		{
			get
			{
				return this.group;
			}
			set
			{
				this.group = value;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x060041F3 RID: 16883 RVA: 0x000EA595 File Offset: 0x000E8795
		public bool IsContainer
		{
			get
			{
				return this.is_container;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x060041F4 RID: 16884 RVA: 0x000EA59D File Offset: 0x000E879D
		public bool IsDiscretionaryAclCanonical
		{
			get
			{
				return this.DiscretionaryAcl.IsCanonical;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x060041F5 RID: 16885 RVA: 0x000EA5AA File Offset: 0x000E87AA
		public bool IsDS
		{
			get
			{
				return this.is_ds;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x060041F6 RID: 16886 RVA: 0x000EA5B2 File Offset: 0x000E87B2
		public bool IsSystemAclCanonical
		{
			get
			{
				return this.SystemAcl == null || this.SystemAcl.IsCanonical;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x060041F7 RID: 16887 RVA: 0x000EA5C9 File Offset: 0x000E87C9
		// (set) Token: 0x060041F8 RID: 16888 RVA: 0x000EA5D1 File Offset: 0x000E87D1
		public override SecurityIdentifier Owner
		{
			get
			{
				return this.owner;
			}
			set
			{
				this.owner = value;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x060041F9 RID: 16889 RVA: 0x000EA5DA File Offset: 0x000E87DA
		// (set) Token: 0x060041FA RID: 16890 RVA: 0x000EA5E2 File Offset: 0x000E87E2
		public SystemAcl SystemAcl
		{
			get
			{
				return this.system_acl;
			}
			set
			{
				if (value != null)
				{
					this.CheckAclConsistency(value);
				}
				this.system_acl = value;
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x060041FB RID: 16891 RVA: 0x000EA5F5 File Offset: 0x000E87F5
		internal override GenericAcl InternalSacl
		{
			get
			{
				return this.SystemAcl;
			}
		}

		// Token: 0x060041FC RID: 16892 RVA: 0x000EA5FD File Offset: 0x000E87FD
		public void PurgeAccessControl(SecurityIdentifier sid)
		{
			this.DiscretionaryAcl.Purge(sid);
		}

		// Token: 0x060041FD RID: 16893 RVA: 0x000EA60B File Offset: 0x000E880B
		public void PurgeAudit(SecurityIdentifier sid)
		{
			if (this.SystemAcl != null)
			{
				this.SystemAcl.Purge(sid);
			}
		}

		// Token: 0x060041FE RID: 16894 RVA: 0x000EA624 File Offset: 0x000E8824
		public void SetDiscretionaryAclProtection(bool isProtected, bool preserveInheritance)
		{
			this.DiscretionaryAcl.IsAefa = false;
			if (!isProtected)
			{
				this.flags &= ~ControlFlags.DiscretionaryAclProtected;
				return;
			}
			this.flags |= ControlFlags.DiscretionaryAclProtected;
			if (!preserveInheritance)
			{
				this.DiscretionaryAcl.RemoveInheritedAces();
			}
		}

		// Token: 0x060041FF RID: 16895 RVA: 0x000EA673 File Offset: 0x000E8873
		public void SetSystemAclProtection(bool isProtected, bool preserveInheritance)
		{
			if (!isProtected)
			{
				this.flags &= ~ControlFlags.SystemAclProtected;
				return;
			}
			this.flags |= ControlFlags.SystemAclProtected;
			if (!preserveInheritance && this.SystemAcl != null)
			{
				this.SystemAcl.RemoveInheritedAces();
			}
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x000EA6B3 File Offset: 0x000E88B3
		public void AddDiscretionaryAcl(byte revision, int trusted)
		{
			this.DiscretionaryAcl = new DiscretionaryAcl(this.IsContainer, this.IsDS, revision, trusted);
			this.flags |= ControlFlags.DiscretionaryAclPresent;
		}

		// Token: 0x06004201 RID: 16897 RVA: 0x000EA6DC File Offset: 0x000E88DC
		public void AddSystemAcl(byte revision, int trusted)
		{
			this.SystemAcl = new SystemAcl(this.IsContainer, this.IsDS, revision, trusted);
			this.flags |= ControlFlags.SystemAclPresent;
		}

		// Token: 0x06004202 RID: 16898 RVA: 0x000EA706 File Offset: 0x000E8906
		private void CheckAclConsistency(CommonAcl acl)
		{
			if (this.IsContainer != acl.IsContainer)
			{
				throw new ArgumentException("IsContainer must match between descriptor and ACL.");
			}
			if (this.IsDS != acl.IsDS)
			{
				throw new ArgumentException("IsDS must match between descriptor and ACL.");
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06004203 RID: 16899 RVA: 0x000EA73A File Offset: 0x000E893A
		internal override bool DaclIsUnmodifiedAefa
		{
			get
			{
				return this.DiscretionaryAcl.IsAefa;
			}
		}

		// Token: 0x0400216D RID: 8557
		private bool is_container;

		// Token: 0x0400216E RID: 8558
		private bool is_ds;

		// Token: 0x0400216F RID: 8559
		private ControlFlags flags;

		// Token: 0x04002170 RID: 8560
		private SecurityIdentifier owner;

		// Token: 0x04002171 RID: 8561
		private SecurityIdentifier group;

		// Token: 0x04002172 RID: 8562
		private SystemAcl system_acl;

		// Token: 0x04002173 RID: 8563
		private DiscretionaryAcl discretionary_acl;
	}
}
