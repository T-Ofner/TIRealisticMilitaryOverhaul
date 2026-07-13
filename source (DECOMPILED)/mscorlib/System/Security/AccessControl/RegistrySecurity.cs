using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x0200060E RID: 1550
	public sealed class RegistrySecurity : NativeObjectSecurity
	{
		// Token: 0x060043CF RID: 17359 RVA: 0x000EE052 File Offset: 0x000EC252
		public RegistrySecurity()
			: base(true, ResourceType.RegistryKey)
		{
		}

		// Token: 0x060043D0 RID: 17360 RVA: 0x000EE05C File Offset: 0x000EC25C
		internal RegistrySecurity(string name, AccessControlSections includeSections)
			: base(true, ResourceType.RegistryKey, name, includeSections)
		{
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060043D1 RID: 17361 RVA: 0x000EE068 File Offset: 0x000EC268
		public override Type AccessRightType
		{
			get
			{
				return typeof(RegistryRights);
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060043D2 RID: 17362 RVA: 0x000EE074 File Offset: 0x000EC274
		public override Type AccessRuleType
		{
			get
			{
				return typeof(RegistryAccessRule);
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060043D3 RID: 17363 RVA: 0x000EE080 File Offset: 0x000EC280
		public override Type AuditRuleType
		{
			get
			{
				return typeof(RegistryAuditRule);
			}
		}

		// Token: 0x060043D4 RID: 17364 RVA: 0x000EE08C File Offset: 0x000EC28C
		public override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new RegistryAccessRule(identityReference, (RegistryRights)accessMask, isInherited, inheritanceFlags, propagationFlags, type);
		}

		// Token: 0x060043D5 RID: 17365 RVA: 0x000EA7FF File Offset: 0x000E89FF
		public void AddAccessRule(RegistryAccessRule rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x060043D6 RID: 17366 RVA: 0x000EA808 File Offset: 0x000E8A08
		public bool RemoveAccessRule(RegistryAccessRule rule)
		{
			return base.RemoveAccessRule(rule);
		}

		// Token: 0x060043D7 RID: 17367 RVA: 0x000EA811 File Offset: 0x000E8A11
		public void RemoveAccessRuleAll(RegistryAccessRule rule)
		{
			base.RemoveAccessRuleAll(rule);
		}

		// Token: 0x060043D8 RID: 17368 RVA: 0x000EA81A File Offset: 0x000E8A1A
		public void RemoveAccessRuleSpecific(RegistryAccessRule rule)
		{
			base.RemoveAccessRuleSpecific(rule);
		}

		// Token: 0x060043D9 RID: 17369 RVA: 0x000EA823 File Offset: 0x000E8A23
		public void ResetAccessRule(RegistryAccessRule rule)
		{
			base.ResetAccessRule(rule);
		}

		// Token: 0x060043DA RID: 17370 RVA: 0x000EA82C File Offset: 0x000E8A2C
		public void SetAccessRule(RegistryAccessRule rule)
		{
			base.SetAccessRule(rule);
		}

		// Token: 0x060043DB RID: 17371 RVA: 0x000EE09C File Offset: 0x000EC29C
		public override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new RegistryAuditRule(identityReference, (RegistryRights)accessMask, isInherited, inheritanceFlags, propagationFlags, flags);
		}

		// Token: 0x060043DC RID: 17372 RVA: 0x000EA840 File Offset: 0x000E8A40
		public void AddAuditRule(RegistryAuditRule rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x060043DD RID: 17373 RVA: 0x000EA849 File Offset: 0x000E8A49
		public bool RemoveAuditRule(RegistryAuditRule rule)
		{
			return base.RemoveAuditRule(rule);
		}

		// Token: 0x060043DE RID: 17374 RVA: 0x000EA852 File Offset: 0x000E8A52
		public void RemoveAuditRuleAll(RegistryAuditRule rule)
		{
			base.RemoveAuditRuleAll(rule);
		}

		// Token: 0x060043DF RID: 17375 RVA: 0x000EA85B File Offset: 0x000E8A5B
		public void RemoveAuditRuleSpecific(RegistryAuditRule rule)
		{
			base.RemoveAuditRuleSpecific(rule);
		}

		// Token: 0x060043E0 RID: 17376 RVA: 0x000EA864 File Offset: 0x000E8A64
		public void SetAuditRule(RegistryAuditRule rule)
		{
			base.SetAuditRule(rule);
		}
	}
}
