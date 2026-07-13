using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;

namespace System.Security.AccessControl
{
	// Token: 0x020005F7 RID: 1527
	public sealed class MutexSecurity : NativeObjectSecurity
	{
		// Token: 0x060042DE RID: 17118 RVA: 0x000EB173 File Offset: 0x000E9373
		public MutexSecurity()
			: base(false, ResourceType.KernelObject)
		{
		}

		// Token: 0x060042DF RID: 17119 RVA: 0x000EC0DA File Offset: 0x000EA2DA
		public MutexSecurity(string name, AccessControlSections includeSections)
			: base(false, ResourceType.KernelObject, name, includeSections, new NativeObjectSecurity.ExceptionFromErrorCode(MutexSecurity.MutexExceptionFromErrorCode), null)
		{
		}

		// Token: 0x060042E0 RID: 17120 RVA: 0x000EC0F3 File Offset: 0x000EA2F3
		internal MutexSecurity(SafeHandle handle, AccessControlSections includeSections)
			: base(false, ResourceType.KernelObject, handle, includeSections, new NativeObjectSecurity.ExceptionFromErrorCode(MutexSecurity.MutexExceptionFromErrorCode), null)
		{
		}

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x060042E1 RID: 17121 RVA: 0x000EC10C File Offset: 0x000EA30C
		public override Type AccessRightType
		{
			get
			{
				return typeof(MutexRights);
			}
		}

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x060042E2 RID: 17122 RVA: 0x000EC118 File Offset: 0x000EA318
		public override Type AccessRuleType
		{
			get
			{
				return typeof(MutexAccessRule);
			}
		}

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x060042E3 RID: 17123 RVA: 0x000EC124 File Offset: 0x000EA324
		public override Type AuditRuleType
		{
			get
			{
				return typeof(MutexAuditRule);
			}
		}

		// Token: 0x060042E4 RID: 17124 RVA: 0x000EC130 File Offset: 0x000EA330
		public override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new MutexAccessRule(identityReference, (MutexRights)accessMask, type);
		}

		// Token: 0x060042E5 RID: 17125 RVA: 0x000EA7FF File Offset: 0x000E89FF
		public void AddAccessRule(MutexAccessRule rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x060042E6 RID: 17126 RVA: 0x000EA808 File Offset: 0x000E8A08
		public bool RemoveAccessRule(MutexAccessRule rule)
		{
			return base.RemoveAccessRule(rule);
		}

		// Token: 0x060042E7 RID: 17127 RVA: 0x000EA811 File Offset: 0x000E8A11
		public void RemoveAccessRuleAll(MutexAccessRule rule)
		{
			base.RemoveAccessRuleAll(rule);
		}

		// Token: 0x060042E8 RID: 17128 RVA: 0x000EA81A File Offset: 0x000E8A1A
		public void RemoveAccessRuleSpecific(MutexAccessRule rule)
		{
			base.RemoveAccessRuleSpecific(rule);
		}

		// Token: 0x060042E9 RID: 17129 RVA: 0x000EA823 File Offset: 0x000E8A23
		public void ResetAccessRule(MutexAccessRule rule)
		{
			base.ResetAccessRule(rule);
		}

		// Token: 0x060042EA RID: 17130 RVA: 0x000EA82C File Offset: 0x000E8A2C
		public void SetAccessRule(MutexAccessRule rule)
		{
			base.SetAccessRule(rule);
		}

		// Token: 0x060042EB RID: 17131 RVA: 0x000EC13B File Offset: 0x000EA33B
		public override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new MutexAuditRule(identityReference, (MutexRights)accessMask, flags);
		}

		// Token: 0x060042EC RID: 17132 RVA: 0x000EA840 File Offset: 0x000E8A40
		public void AddAuditRule(MutexAuditRule rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x060042ED RID: 17133 RVA: 0x000EA849 File Offset: 0x000E8A49
		public bool RemoveAuditRule(MutexAuditRule rule)
		{
			return base.RemoveAuditRule(rule);
		}

		// Token: 0x060042EE RID: 17134 RVA: 0x000EA852 File Offset: 0x000E8A52
		public void RemoveAuditRuleAll(MutexAuditRule rule)
		{
			base.RemoveAuditRuleAll(rule);
		}

		// Token: 0x060042EF RID: 17135 RVA: 0x000EA85B File Offset: 0x000E8A5B
		public void RemoveAuditRuleSpecific(MutexAuditRule rule)
		{
			base.RemoveAuditRuleSpecific(rule);
		}

		// Token: 0x060042F0 RID: 17136 RVA: 0x000EA864 File Offset: 0x000E8A64
		public void SetAuditRule(MutexAuditRule rule)
		{
			base.SetAuditRule(rule);
		}

		// Token: 0x060042F1 RID: 17137 RVA: 0x000EC146 File Offset: 0x000EA346
		private static Exception MutexExceptionFromErrorCode(int errorCode, string name, SafeHandle handle, object context)
		{
			if (errorCode == 2)
			{
				return new WaitHandleCannotBeOpenedException();
			}
			return NativeObjectSecurity.DefaultExceptionFromErrorCode(errorCode, name, handle, context);
		}
	}
}
