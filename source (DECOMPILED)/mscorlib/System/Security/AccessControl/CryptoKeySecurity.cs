using System;
using System.Security.Principal;

namespace System.Security.AccessControl
{
	// Token: 0x020005E1 RID: 1505
	public sealed class CryptoKeySecurity : NativeObjectSecurity
	{
		// Token: 0x06004210 RID: 16912 RVA: 0x000EA7BC File Offset: 0x000E89BC
		public CryptoKeySecurity()
			: base(false, ResourceType.Unknown)
		{
		}

		// Token: 0x06004211 RID: 16913 RVA: 0x000EA7C6 File Offset: 0x000E89C6
		public CryptoKeySecurity(CommonSecurityDescriptor securityDescriptor)
			: base(securityDescriptor, ResourceType.Unknown)
		{
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06004212 RID: 16914 RVA: 0x000EA7D0 File Offset: 0x000E89D0
		public override Type AccessRightType
		{
			get
			{
				return typeof(CryptoKeyRights);
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06004213 RID: 16915 RVA: 0x000EA7DC File Offset: 0x000E89DC
		public override Type AccessRuleType
		{
			get
			{
				return typeof(CryptoKeyAccessRule);
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06004214 RID: 16916 RVA: 0x000EA7E8 File Offset: 0x000E89E8
		public override Type AuditRuleType
		{
			get
			{
				return typeof(CryptoKeyAuditRule);
			}
		}

		// Token: 0x06004215 RID: 16917 RVA: 0x000EA7F4 File Offset: 0x000E89F4
		public sealed override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new CryptoKeyAccessRule(identityReference, (CryptoKeyRights)accessMask, type);
		}

		// Token: 0x06004216 RID: 16918 RVA: 0x000EA7FF File Offset: 0x000E89FF
		public void AddAccessRule(CryptoKeyAccessRule rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x06004217 RID: 16919 RVA: 0x000EA808 File Offset: 0x000E8A08
		public bool RemoveAccessRule(CryptoKeyAccessRule rule)
		{
			return base.RemoveAccessRule(rule);
		}

		// Token: 0x06004218 RID: 16920 RVA: 0x000EA811 File Offset: 0x000E8A11
		public void RemoveAccessRuleAll(CryptoKeyAccessRule rule)
		{
			base.RemoveAccessRuleAll(rule);
		}

		// Token: 0x06004219 RID: 16921 RVA: 0x000EA81A File Offset: 0x000E8A1A
		public void RemoveAccessRuleSpecific(CryptoKeyAccessRule rule)
		{
			base.RemoveAccessRuleSpecific(rule);
		}

		// Token: 0x0600421A RID: 16922 RVA: 0x000EA823 File Offset: 0x000E8A23
		public void ResetAccessRule(CryptoKeyAccessRule rule)
		{
			base.ResetAccessRule(rule);
		}

		// Token: 0x0600421B RID: 16923 RVA: 0x000EA82C File Offset: 0x000E8A2C
		public void SetAccessRule(CryptoKeyAccessRule rule)
		{
			base.SetAccessRule(rule);
		}

		// Token: 0x0600421C RID: 16924 RVA: 0x000EA835 File Offset: 0x000E8A35
		public sealed override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new CryptoKeyAuditRule(identityReference, (CryptoKeyRights)accessMask, flags);
		}

		// Token: 0x0600421D RID: 16925 RVA: 0x000EA840 File Offset: 0x000E8A40
		public void AddAuditRule(CryptoKeyAuditRule rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x0600421E RID: 16926 RVA: 0x000EA849 File Offset: 0x000E8A49
		public bool RemoveAuditRule(CryptoKeyAuditRule rule)
		{
			return base.RemoveAuditRule(rule);
		}

		// Token: 0x0600421F RID: 16927 RVA: 0x000EA852 File Offset: 0x000E8A52
		public void RemoveAuditRuleAll(CryptoKeyAuditRule rule)
		{
			base.RemoveAuditRuleAll(rule);
		}

		// Token: 0x06004220 RID: 16928 RVA: 0x000EA85B File Offset: 0x000E8A5B
		public void RemoveAuditRuleSpecific(CryptoKeyAuditRule rule)
		{
			base.RemoveAuditRuleSpecific(rule);
		}

		// Token: 0x06004221 RID: 16929 RVA: 0x000EA864 File Offset: 0x000E8A64
		public void SetAuditRule(CryptoKeyAuditRule rule)
		{
			base.SetAuditRule(rule);
		}
	}
}
