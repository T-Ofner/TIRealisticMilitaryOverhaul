using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;

namespace System.Security.AccessControl
{
	// Token: 0x02000604 RID: 1540
	public abstract class ObjectSecurity
	{
		// Token: 0x0600433F RID: 17215 RVA: 0x00002111 File Offset: 0x00000311
		protected ObjectSecurity()
		{
		}

		// Token: 0x06004340 RID: 17216 RVA: 0x000ECD00 File Offset: 0x000EAF00
		protected ObjectSecurity(CommonSecurityDescriptor securityDescriptor)
		{
			if (securityDescriptor == null)
			{
				throw new ArgumentNullException("securityDescriptor");
			}
			this.descriptor = securityDescriptor;
			this.rw_lock = new ReaderWriterLock();
		}

		// Token: 0x06004341 RID: 17217 RVA: 0x000ECD28 File Offset: 0x000EAF28
		protected ObjectSecurity(bool isContainer, bool isDS)
			: this(new CommonSecurityDescriptor(isContainer, isDS, ControlFlags.None, null, null, null, new DiscretionaryAcl(isContainer, isDS, 0)))
		{
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06004342 RID: 17218
		public abstract Type AccessRightType { get; }

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06004343 RID: 17219
		public abstract Type AccessRuleType { get; }

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06004344 RID: 17220
		public abstract Type AuditRuleType { get; }

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06004345 RID: 17221 RVA: 0x000ECD50 File Offset: 0x000EAF50
		public bool AreAccessRulesCanonical
		{
			get
			{
				this.ReadLock();
				bool isDiscretionaryAclCanonical;
				try
				{
					isDiscretionaryAclCanonical = this.descriptor.IsDiscretionaryAclCanonical;
				}
				finally
				{
					this.ReadUnlock();
				}
				return isDiscretionaryAclCanonical;
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06004346 RID: 17222 RVA: 0x000ECD8C File Offset: 0x000EAF8C
		public bool AreAccessRulesProtected
		{
			get
			{
				this.ReadLock();
				bool flag;
				try
				{
					flag = (this.descriptor.ControlFlags & ControlFlags.DiscretionaryAclProtected) > ControlFlags.None;
				}
				finally
				{
					this.ReadUnlock();
				}
				return flag;
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06004347 RID: 17223 RVA: 0x000ECDD0 File Offset: 0x000EAFD0
		public bool AreAuditRulesCanonical
		{
			get
			{
				this.ReadLock();
				bool isSystemAclCanonical;
				try
				{
					isSystemAclCanonical = this.descriptor.IsSystemAclCanonical;
				}
				finally
				{
					this.ReadUnlock();
				}
				return isSystemAclCanonical;
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06004348 RID: 17224 RVA: 0x000ECE0C File Offset: 0x000EB00C
		public bool AreAuditRulesProtected
		{
			get
			{
				this.ReadLock();
				bool flag;
				try
				{
					flag = (this.descriptor.ControlFlags & ControlFlags.SystemAclProtected) > ControlFlags.None;
				}
				finally
				{
					this.ReadUnlock();
				}
				return flag;
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06004349 RID: 17225 RVA: 0x000ECE50 File Offset: 0x000EB050
		// (set) Token: 0x0600434A RID: 17226 RVA: 0x000ECE5E File Offset: 0x000EB05E
		internal AccessControlSections AccessControlSectionsModified
		{
			get
			{
				this.Reading();
				return this.sections_modified;
			}
			set
			{
				this.Writing();
				this.sections_modified = value;
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x0600434B RID: 17227 RVA: 0x000ECE6D File Offset: 0x000EB06D
		// (set) Token: 0x0600434C RID: 17228 RVA: 0x000ECE76 File Offset: 0x000EB076
		protected bool AccessRulesModified
		{
			get
			{
				return this.AreAccessControlSectionsModified(AccessControlSections.Access);
			}
			set
			{
				this.SetAccessControlSectionsModified(AccessControlSections.Access, value);
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x0600434D RID: 17229 RVA: 0x000ECE80 File Offset: 0x000EB080
		// (set) Token: 0x0600434E RID: 17230 RVA: 0x000ECE89 File Offset: 0x000EB089
		protected bool AuditRulesModified
		{
			get
			{
				return this.AreAccessControlSectionsModified(AccessControlSections.Audit);
			}
			set
			{
				this.SetAccessControlSectionsModified(AccessControlSections.Audit, value);
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x0600434F RID: 17231 RVA: 0x000ECE93 File Offset: 0x000EB093
		// (set) Token: 0x06004350 RID: 17232 RVA: 0x000ECE9C File Offset: 0x000EB09C
		protected bool GroupModified
		{
			get
			{
				return this.AreAccessControlSectionsModified(AccessControlSections.Group);
			}
			set
			{
				this.SetAccessControlSectionsModified(AccessControlSections.Group, value);
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06004351 RID: 17233 RVA: 0x000ECEA6 File Offset: 0x000EB0A6
		protected bool IsContainer
		{
			get
			{
				return this.descriptor.IsContainer;
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06004352 RID: 17234 RVA: 0x000ECEB3 File Offset: 0x000EB0B3
		protected bool IsDS
		{
			get
			{
				return this.descriptor.IsDS;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06004353 RID: 17235 RVA: 0x000ECEC0 File Offset: 0x000EB0C0
		// (set) Token: 0x06004354 RID: 17236 RVA: 0x000ECEC9 File Offset: 0x000EB0C9
		protected bool OwnerModified
		{
			get
			{
				return this.AreAccessControlSectionsModified(AccessControlSections.Owner);
			}
			set
			{
				this.SetAccessControlSectionsModified(AccessControlSections.Owner, value);
			}
		}

		// Token: 0x06004355 RID: 17237
		public abstract AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type);

		// Token: 0x06004356 RID: 17238
		public abstract AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags);

		// Token: 0x06004357 RID: 17239 RVA: 0x000ECED4 File Offset: 0x000EB0D4
		public IdentityReference GetGroup(Type targetType)
		{
			this.ReadLock();
			IdentityReference identityReference;
			try
			{
				if (this.descriptor.Group == null)
				{
					identityReference = null;
				}
				else
				{
					identityReference = this.descriptor.Group.Translate(targetType);
				}
			}
			finally
			{
				this.ReadUnlock();
			}
			return identityReference;
		}

		// Token: 0x06004358 RID: 17240 RVA: 0x000ECF2C File Offset: 0x000EB12C
		public IdentityReference GetOwner(Type targetType)
		{
			this.ReadLock();
			IdentityReference identityReference;
			try
			{
				if (this.descriptor.Owner == null)
				{
					identityReference = null;
				}
				else
				{
					identityReference = this.descriptor.Owner.Translate(targetType);
				}
			}
			finally
			{
				this.ReadUnlock();
			}
			return identityReference;
		}

		// Token: 0x06004359 RID: 17241 RVA: 0x000ECF84 File Offset: 0x000EB184
		public byte[] GetSecurityDescriptorBinaryForm()
		{
			this.ReadLock();
			byte[] array2;
			try
			{
				byte[] array = new byte[this.descriptor.BinaryLength];
				this.descriptor.GetBinaryForm(array, 0);
				array2 = array;
			}
			finally
			{
				this.ReadUnlock();
			}
			return array2;
		}

		// Token: 0x0600435A RID: 17242 RVA: 0x000ECFD4 File Offset: 0x000EB1D4
		public string GetSecurityDescriptorSddlForm(AccessControlSections includeSections)
		{
			this.ReadLock();
			string sddlForm;
			try
			{
				sddlForm = this.descriptor.GetSddlForm(includeSections);
			}
			finally
			{
				this.ReadUnlock();
			}
			return sddlForm;
		}

		// Token: 0x0600435B RID: 17243 RVA: 0x000ED010 File Offset: 0x000EB210
		public static bool IsSddlConversionSupported()
		{
			return GenericSecurityDescriptor.IsSddlConversionSupported();
		}

		// Token: 0x0600435C RID: 17244 RVA: 0x000ED017 File Offset: 0x000EB217
		public virtual bool ModifyAccessRule(AccessControlModification modification, AccessRule rule, out bool modified)
		{
			if (rule == null)
			{
				throw new ArgumentNullException("rule");
			}
			if (!this.AccessRuleType.IsAssignableFrom(rule.GetType()))
			{
				throw new ArgumentException("rule");
			}
			return this.ModifyAccess(modification, rule, out modified);
		}

		// Token: 0x0600435D RID: 17245 RVA: 0x000ED04E File Offset: 0x000EB24E
		public virtual bool ModifyAuditRule(AccessControlModification modification, AuditRule rule, out bool modified)
		{
			if (rule == null)
			{
				throw new ArgumentNullException("rule");
			}
			if (!this.AuditRuleType.IsAssignableFrom(rule.GetType()))
			{
				throw new ArgumentException("rule");
			}
			return this.ModifyAudit(modification, rule, out modified);
		}

		// Token: 0x0600435E RID: 17246 RVA: 0x000ED088 File Offset: 0x000EB288
		public virtual void PurgeAccessRules(IdentityReference identity)
		{
			if (null == identity)
			{
				throw new ArgumentNullException("identity");
			}
			this.WriteLock();
			try
			{
				this.descriptor.PurgeAccessControl(ObjectSecurity.SidFromIR(identity));
			}
			finally
			{
				this.WriteUnlock();
			}
		}

		// Token: 0x0600435F RID: 17247 RVA: 0x000ED0DC File Offset: 0x000EB2DC
		public virtual void PurgeAuditRules(IdentityReference identity)
		{
			if (null == identity)
			{
				throw new ArgumentNullException("identity");
			}
			this.WriteLock();
			try
			{
				this.descriptor.PurgeAudit(ObjectSecurity.SidFromIR(identity));
			}
			finally
			{
				this.WriteUnlock();
			}
		}

		// Token: 0x06004360 RID: 17248 RVA: 0x000ED130 File Offset: 0x000EB330
		public void SetAccessRuleProtection(bool isProtected, bool preserveInheritance)
		{
			this.WriteLock();
			try
			{
				this.descriptor.SetDiscretionaryAclProtection(isProtected, preserveInheritance);
			}
			finally
			{
				this.WriteUnlock();
			}
		}

		// Token: 0x06004361 RID: 17249 RVA: 0x000ED16C File Offset: 0x000EB36C
		public void SetAuditRuleProtection(bool isProtected, bool preserveInheritance)
		{
			this.WriteLock();
			try
			{
				this.descriptor.SetSystemAclProtection(isProtected, preserveInheritance);
			}
			finally
			{
				this.WriteUnlock();
			}
		}

		// Token: 0x06004362 RID: 17250 RVA: 0x000ED1A8 File Offset: 0x000EB3A8
		public void SetGroup(IdentityReference identity)
		{
			this.WriteLock();
			try
			{
				this.descriptor.Group = ObjectSecurity.SidFromIR(identity);
				this.GroupModified = true;
			}
			finally
			{
				this.WriteUnlock();
			}
		}

		// Token: 0x06004363 RID: 17251 RVA: 0x000ED1EC File Offset: 0x000EB3EC
		public void SetOwner(IdentityReference identity)
		{
			this.WriteLock();
			try
			{
				this.descriptor.Owner = ObjectSecurity.SidFromIR(identity);
				this.OwnerModified = true;
			}
			finally
			{
				this.WriteUnlock();
			}
		}

		// Token: 0x06004364 RID: 17252 RVA: 0x000ED230 File Offset: 0x000EB430
		public void SetSecurityDescriptorBinaryForm(byte[] binaryForm)
		{
			this.SetSecurityDescriptorBinaryForm(binaryForm, AccessControlSections.All);
		}

		// Token: 0x06004365 RID: 17253 RVA: 0x000ED23B File Offset: 0x000EB43B
		public void SetSecurityDescriptorBinaryForm(byte[] binaryForm, AccessControlSections includeSections)
		{
			this.CopySddlForm(new CommonSecurityDescriptor(this.IsContainer, this.IsDS, binaryForm, 0), includeSections);
		}

		// Token: 0x06004366 RID: 17254 RVA: 0x000ED257 File Offset: 0x000EB457
		public void SetSecurityDescriptorSddlForm(string sddlForm)
		{
			this.SetSecurityDescriptorSddlForm(sddlForm, AccessControlSections.All);
		}

		// Token: 0x06004367 RID: 17255 RVA: 0x000ED262 File Offset: 0x000EB462
		public void SetSecurityDescriptorSddlForm(string sddlForm, AccessControlSections includeSections)
		{
			this.CopySddlForm(new CommonSecurityDescriptor(this.IsContainer, this.IsDS, sddlForm), includeSections);
		}

		// Token: 0x06004368 RID: 17256 RVA: 0x000ED280 File Offset: 0x000EB480
		private void CopySddlForm(CommonSecurityDescriptor sourceDescriptor, AccessControlSections includeSections)
		{
			this.WriteLock();
			try
			{
				this.AccessControlSectionsModified |= includeSections;
				if ((includeSections & AccessControlSections.Audit) != AccessControlSections.None)
				{
					this.descriptor.SystemAcl = sourceDescriptor.SystemAcl;
				}
				if ((includeSections & AccessControlSections.Access) != AccessControlSections.None)
				{
					this.descriptor.DiscretionaryAcl = sourceDescriptor.DiscretionaryAcl;
				}
				if ((includeSections & AccessControlSections.Owner) != AccessControlSections.None)
				{
					this.descriptor.Owner = sourceDescriptor.Owner;
				}
				if ((includeSections & AccessControlSections.Group) != AccessControlSections.None)
				{
					this.descriptor.Group = sourceDescriptor.Group;
				}
			}
			finally
			{
				this.WriteUnlock();
			}
		}

		// Token: 0x06004369 RID: 17257
		protected abstract bool ModifyAccess(AccessControlModification modification, AccessRule rule, out bool modified);

		// Token: 0x0600436A RID: 17258
		protected abstract bool ModifyAudit(AccessControlModification modification, AuditRule rule, out bool modified);

		// Token: 0x0600436B RID: 17259 RVA: 0x00084437 File Offset: 0x00082637
		private Exception GetNotImplementedException()
		{
			return new NotImplementedException();
		}

		// Token: 0x0600436C RID: 17260 RVA: 0x000ED314 File Offset: 0x000EB514
		protected virtual void Persist(SafeHandle handle, AccessControlSections includeSections)
		{
			throw this.GetNotImplementedException();
		}

		// Token: 0x0600436D RID: 17261 RVA: 0x000ED314 File Offset: 0x000EB514
		protected virtual void Persist(string name, AccessControlSections includeSections)
		{
			throw this.GetNotImplementedException();
		}

		// Token: 0x0600436E RID: 17262 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		[HandleProcessCorruptedStateExceptions]
		protected virtual void Persist(bool enableOwnershipPrivilege, string name, AccessControlSections includeSections)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600436F RID: 17263 RVA: 0x000ED31C File Offset: 0x000EB51C
		private void Reading()
		{
			if (!this.rw_lock.IsReaderLockHeld && !this.rw_lock.IsWriterLockHeld)
			{
				throw new InvalidOperationException("Either a read or a write lock must be held.");
			}
		}

		// Token: 0x06004370 RID: 17264 RVA: 0x000ED343 File Offset: 0x000EB543
		protected void ReadLock()
		{
			this.rw_lock.AcquireReaderLock(-1);
		}

		// Token: 0x06004371 RID: 17265 RVA: 0x000ED351 File Offset: 0x000EB551
		protected void ReadUnlock()
		{
			this.rw_lock.ReleaseReaderLock();
		}

		// Token: 0x06004372 RID: 17266 RVA: 0x000ED35E File Offset: 0x000EB55E
		private void Writing()
		{
			if (!this.rw_lock.IsWriterLockHeld)
			{
				throw new InvalidOperationException("Write lock must be held.");
			}
		}

		// Token: 0x06004373 RID: 17267 RVA: 0x000ED378 File Offset: 0x000EB578
		protected void WriteLock()
		{
			this.rw_lock.AcquireWriterLock(-1);
		}

		// Token: 0x06004374 RID: 17268 RVA: 0x000ED386 File Offset: 0x000EB586
		protected void WriteUnlock()
		{
			this.rw_lock.ReleaseWriterLock();
		}

		// Token: 0x06004375 RID: 17269 RVA: 0x000ED394 File Offset: 0x000EB594
		internal AuthorizationRuleCollection InternalGetAccessRules(bool includeExplicit, bool includeInherited, Type targetType)
		{
			List<AuthorizationRule> list = new List<AuthorizationRule>();
			this.ReadLock();
			try
			{
				foreach (GenericAce genericAce in this.descriptor.DiscretionaryAcl)
				{
					QualifiedAce qualifiedAce = genericAce as QualifiedAce;
					if (!(null == qualifiedAce) && (!qualifiedAce.IsInherited || includeInherited) && (qualifiedAce.IsInherited || includeExplicit))
					{
						AccessControlType accessControlType;
						if (qualifiedAce.AceQualifier == AceQualifier.AccessAllowed)
						{
							accessControlType = AccessControlType.Allow;
						}
						else
						{
							if (AceQualifier.AccessDenied != qualifiedAce.AceQualifier)
							{
								continue;
							}
							accessControlType = AccessControlType.Deny;
						}
						AccessRule accessRule = this.InternalAccessRuleFactory(qualifiedAce, targetType, accessControlType);
						list.Add(accessRule);
					}
				}
			}
			finally
			{
				this.ReadUnlock();
			}
			return new AuthorizationRuleCollection(list.ToArray());
		}

		// Token: 0x06004376 RID: 17270 RVA: 0x000ED444 File Offset: 0x000EB644
		internal virtual AccessRule InternalAccessRuleFactory(QualifiedAce ace, Type targetType, AccessControlType type)
		{
			return this.AccessRuleFactory(ace.SecurityIdentifier.Translate(targetType), ace.AccessMask, ace.IsInherited, ace.InheritanceFlags, ace.PropagationFlags, type);
		}

		// Token: 0x06004377 RID: 17271 RVA: 0x000ED474 File Offset: 0x000EB674
		internal AuthorizationRuleCollection InternalGetAuditRules(bool includeExplicit, bool includeInherited, Type targetType)
		{
			List<AuthorizationRule> list = new List<AuthorizationRule>();
			this.ReadLock();
			try
			{
				if (this.descriptor.SystemAcl != null)
				{
					foreach (GenericAce genericAce in this.descriptor.SystemAcl)
					{
						QualifiedAce qualifiedAce = genericAce as QualifiedAce;
						if (!(null == qualifiedAce) && (!qualifiedAce.IsInherited || includeInherited) && (qualifiedAce.IsInherited || includeExplicit) && AceQualifier.SystemAudit == qualifiedAce.AceQualifier)
						{
							AuditRule auditRule = this.InternalAuditRuleFactory(qualifiedAce, targetType);
							list.Add(auditRule);
						}
					}
				}
			}
			finally
			{
				this.ReadUnlock();
			}
			return new AuthorizationRuleCollection(list.ToArray());
		}

		// Token: 0x06004378 RID: 17272 RVA: 0x000ED520 File Offset: 0x000EB720
		internal virtual AuditRule InternalAuditRuleFactory(QualifiedAce ace, Type targetType)
		{
			return this.AuditRuleFactory(ace.SecurityIdentifier.Translate(targetType), ace.AccessMask, ace.IsInherited, ace.InheritanceFlags, ace.PropagationFlags, ace.AuditFlags);
		}

		// Token: 0x06004379 RID: 17273 RVA: 0x000ED552 File Offset: 0x000EB752
		internal static SecurityIdentifier SidFromIR(IdentityReference identity)
		{
			if (null == identity)
			{
				throw new ArgumentNullException("identity");
			}
			return (SecurityIdentifier)identity.Translate(typeof(SecurityIdentifier));
		}

		// Token: 0x0600437A RID: 17274 RVA: 0x000ED57D File Offset: 0x000EB77D
		private bool AreAccessControlSectionsModified(AccessControlSections mask)
		{
			return (this.AccessControlSectionsModified & mask) > AccessControlSections.None;
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x000ED58A File Offset: 0x000EB78A
		private void SetAccessControlSectionsModified(AccessControlSections mask, bool modified)
		{
			if (modified)
			{
				this.AccessControlSectionsModified |= mask;
				return;
			}
			this.AccessControlSectionsModified &= ~mask;
		}

		// Token: 0x040021E4 RID: 8676
		internal CommonSecurityDescriptor descriptor;

		// Token: 0x040021E5 RID: 8677
		private AccessControlSections sections_modified;

		// Token: 0x040021E6 RID: 8678
		private ReaderWriterLock rw_lock;
	}
}
