using System;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x02000605 RID: 1541
	public abstract class ObjectSecurity<T> : NativeObjectSecurity where T : struct
	{
		// Token: 0x0600437C RID: 17276 RVA: 0x000ED5AD File Offset: 0x000EB7AD
		protected ObjectSecurity(bool isContainer, ResourceType resourceType)
			: base(isContainer, resourceType)
		{
		}

		// Token: 0x0600437D RID: 17277 RVA: 0x000ED5B7 File Offset: 0x000EB7B7
		protected ObjectSecurity(bool isContainer, ResourceType resourceType, SafeHandle safeHandle, AccessControlSections includeSections)
			: base(isContainer, resourceType, safeHandle, includeSections)
		{
		}

		// Token: 0x0600437E RID: 17278 RVA: 0x000ED5C4 File Offset: 0x000EB7C4
		protected ObjectSecurity(bool isContainer, ResourceType resourceType, string name, AccessControlSections includeSections)
			: base(isContainer, resourceType, name, includeSections)
		{
		}

		// Token: 0x0600437F RID: 17279 RVA: 0x000ED5D1 File Offset: 0x000EB7D1
		protected ObjectSecurity(bool isContainer, ResourceType resourceType, SafeHandle safeHandle, AccessControlSections includeSections, NativeObjectSecurity.ExceptionFromErrorCode exceptionFromErrorCode, object exceptionContext)
			: base(isContainer, resourceType, safeHandle, includeSections, exceptionFromErrorCode, exceptionContext)
		{
		}

		// Token: 0x06004380 RID: 17280 RVA: 0x000ED5E2 File Offset: 0x000EB7E2
		protected ObjectSecurity(bool isContainer, ResourceType resourceType, string name, AccessControlSections includeSections, NativeObjectSecurity.ExceptionFromErrorCode exceptionFromErrorCode, object exceptionContext)
			: base(isContainer, resourceType, name, includeSections, exceptionFromErrorCode, exceptionContext)
		{
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06004381 RID: 17281 RVA: 0x000ED5F3 File Offset: 0x000EB7F3
		public override Type AccessRightType
		{
			get
			{
				return typeof(T);
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06004382 RID: 17282 RVA: 0x000ED5FF File Offset: 0x000EB7FF
		public override Type AccessRuleType
		{
			get
			{
				return typeof(AccessRule<T>);
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06004383 RID: 17283 RVA: 0x000ED60B File Offset: 0x000EB80B
		public override Type AuditRuleType
		{
			get
			{
				return typeof(AuditRule<T>);
			}
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x000ED617 File Offset: 0x000EB817
		public override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new AccessRule<T>(identityReference, accessMask, isInherited, inheritanceFlags, propagationFlags, type);
		}

		// Token: 0x06004385 RID: 17285 RVA: 0x000EA7FF File Offset: 0x000E89FF
		public virtual void AddAccessRule(AccessRule<T> rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x06004386 RID: 17286 RVA: 0x000EA808 File Offset: 0x000E8A08
		public virtual bool RemoveAccessRule(AccessRule<T> rule)
		{
			return base.RemoveAccessRule(rule);
		}

		// Token: 0x06004387 RID: 17287 RVA: 0x000EA811 File Offset: 0x000E8A11
		public virtual void RemoveAccessRuleAll(AccessRule<T> rule)
		{
			base.RemoveAccessRuleAll(rule);
		}

		// Token: 0x06004388 RID: 17288 RVA: 0x000EA81A File Offset: 0x000E8A1A
		public virtual void RemoveAccessRuleSpecific(AccessRule<T> rule)
		{
			base.RemoveAccessRuleSpecific(rule);
		}

		// Token: 0x06004389 RID: 17289 RVA: 0x000EA823 File Offset: 0x000E8A23
		public virtual void ResetAccessRule(AccessRule<T> rule)
		{
			base.ResetAccessRule(rule);
		}

		// Token: 0x0600438A RID: 17290 RVA: 0x000EA82C File Offset: 0x000E8A2C
		public virtual void SetAccessRule(AccessRule<T> rule)
		{
			base.SetAccessRule(rule);
		}

		// Token: 0x0600438B RID: 17291 RVA: 0x000ED627 File Offset: 0x000EB827
		public override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new AuditRule<T>(identityReference, accessMask, isInherited, inheritanceFlags, propagationFlags, flags);
		}

		// Token: 0x0600438C RID: 17292 RVA: 0x000EA840 File Offset: 0x000E8A40
		public virtual void AddAuditRule(AuditRule<T> rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x0600438D RID: 17293 RVA: 0x000EA849 File Offset: 0x000E8A49
		public virtual bool RemoveAuditRule(AuditRule<T> rule)
		{
			return base.RemoveAuditRule(rule);
		}

		// Token: 0x0600438E RID: 17294 RVA: 0x000EA852 File Offset: 0x000E8A52
		public virtual void RemoveAuditRuleAll(AuditRule<T> rule)
		{
			base.RemoveAuditRuleAll(rule);
		}

		// Token: 0x0600438F RID: 17295 RVA: 0x000EA85B File Offset: 0x000E8A5B
		public virtual void RemoveAuditRuleSpecific(AuditRule<T> rule)
		{
			base.RemoveAuditRuleSpecific(rule);
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x000EA864 File Offset: 0x000E8A64
		public virtual void SetAuditRule(AuditRule<T> rule)
		{
			base.SetAuditRule(rule);
		}

		// Token: 0x06004391 RID: 17297 RVA: 0x000ED638 File Offset: 0x000EB838
		protected void Persist(SafeHandle handle)
		{
			base.WriteLock();
			try
			{
				this.Persist(handle, base.AccessControlSectionsModified);
			}
			finally
			{
				base.WriteUnlock();
			}
		}

		// Token: 0x06004392 RID: 17298 RVA: 0x000ED674 File Offset: 0x000EB874
		protected void Persist(string name)
		{
			base.WriteLock();
			try
			{
				this.Persist(name, base.AccessControlSectionsModified);
			}
			finally
			{
				base.WriteUnlock();
			}
		}
	}
}
