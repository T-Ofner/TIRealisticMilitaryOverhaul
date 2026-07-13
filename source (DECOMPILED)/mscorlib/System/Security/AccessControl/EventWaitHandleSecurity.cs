using System;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005E9 RID: 1513
	public sealed class EventWaitHandleSecurity : NativeObjectSecurity
	{
		// Token: 0x06004259 RID: 16985 RVA: 0x000EB173 File Offset: 0x000E9373
		public EventWaitHandleSecurity()
			: base(false, ResourceType.KernelObject)
		{
		}

		// Token: 0x0600425A RID: 16986 RVA: 0x000EB17D File Offset: 0x000E937D
		internal EventWaitHandleSecurity(SafeHandle handle, AccessControlSections includeSections)
			: base(false, ResourceType.KernelObject, handle, includeSections)
		{
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x0600425B RID: 16987 RVA: 0x000EB189 File Offset: 0x000E9389
		public override Type AccessRightType
		{
			get
			{
				return typeof(EventWaitHandleRights);
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x0600425C RID: 16988 RVA: 0x000EB195 File Offset: 0x000E9395
		public override Type AccessRuleType
		{
			get
			{
				return typeof(EventWaitHandleAccessRule);
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x0600425D RID: 16989 RVA: 0x000EB1A1 File Offset: 0x000E93A1
		public override Type AuditRuleType
		{
			get
			{
				return typeof(EventWaitHandleAuditRule);
			}
		}

		// Token: 0x0600425E RID: 16990 RVA: 0x000EB1AD File Offset: 0x000E93AD
		public override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new EventWaitHandleAccessRule(identityReference, (EventWaitHandleRights)accessMask, type);
		}

		// Token: 0x0600425F RID: 16991 RVA: 0x000EA7FF File Offset: 0x000E89FF
		public void AddAccessRule(EventWaitHandleAccessRule rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x06004260 RID: 16992 RVA: 0x000EA808 File Offset: 0x000E8A08
		public bool RemoveAccessRule(EventWaitHandleAccessRule rule)
		{
			return base.RemoveAccessRule(rule);
		}

		// Token: 0x06004261 RID: 16993 RVA: 0x000EA811 File Offset: 0x000E8A11
		public void RemoveAccessRuleAll(EventWaitHandleAccessRule rule)
		{
			base.RemoveAccessRuleAll(rule);
		}

		// Token: 0x06004262 RID: 16994 RVA: 0x000EA81A File Offset: 0x000E8A1A
		public void RemoveAccessRuleSpecific(EventWaitHandleAccessRule rule)
		{
			base.RemoveAccessRuleSpecific(rule);
		}

		// Token: 0x06004263 RID: 16995 RVA: 0x000EA823 File Offset: 0x000E8A23
		public void ResetAccessRule(EventWaitHandleAccessRule rule)
		{
			base.ResetAccessRule(rule);
		}

		// Token: 0x06004264 RID: 16996 RVA: 0x000EA82C File Offset: 0x000E8A2C
		public void SetAccessRule(EventWaitHandleAccessRule rule)
		{
			base.SetAccessRule(rule);
		}

		// Token: 0x06004265 RID: 16997 RVA: 0x000EB1B8 File Offset: 0x000E93B8
		public override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new EventWaitHandleAuditRule(identityReference, (EventWaitHandleRights)accessMask, flags);
		}

		// Token: 0x06004266 RID: 16998 RVA: 0x000EA840 File Offset: 0x000E8A40
		public void AddAuditRule(EventWaitHandleAuditRule rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x06004267 RID: 16999 RVA: 0x000EA849 File Offset: 0x000E8A49
		public bool RemoveAuditRule(EventWaitHandleAuditRule rule)
		{
			return base.RemoveAuditRule(rule);
		}

		// Token: 0x06004268 RID: 17000 RVA: 0x000EA852 File Offset: 0x000E8A52
		public void RemoveAuditRuleAll(EventWaitHandleAuditRule rule)
		{
			base.RemoveAuditRuleAll(rule);
		}

		// Token: 0x06004269 RID: 17001 RVA: 0x000EA85B File Offset: 0x000E8A5B
		public void RemoveAuditRuleSpecific(EventWaitHandleAuditRule rule)
		{
			base.RemoveAuditRuleSpecific(rule);
		}

		// Token: 0x0600426A RID: 17002 RVA: 0x000EA864 File Offset: 0x000E8A64
		public void SetAuditRule(EventWaitHandleAuditRule rule)
		{
			base.SetAuditRule(rule);
		}

		// Token: 0x0600426B RID: 17003 RVA: 0x000EB1C3 File Offset: 0x000E93C3
		internal void Persist(SafeHandle handle)
		{
			base.PersistModifications(handle);
		}
	}
}
