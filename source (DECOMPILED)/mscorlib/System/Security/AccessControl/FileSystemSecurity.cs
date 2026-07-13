using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Unity;

namespace System.Security.AccessControl
{
	// Token: 0x020005EE RID: 1518
	public abstract class FileSystemSecurity : NativeObjectSecurity
	{
		// Token: 0x0600427B RID: 17019 RVA: 0x000EB26F File Offset: 0x000E946F
		internal FileSystemSecurity(bool isContainer)
			: base(isContainer, ResourceType.FileObject)
		{
		}

		// Token: 0x0600427C RID: 17020 RVA: 0x000EB279 File Offset: 0x000E9479
		internal FileSystemSecurity(bool isContainer, string name, AccessControlSections includeSections)
			: base(isContainer, ResourceType.FileObject, name, includeSections)
		{
		}

		// Token: 0x0600427D RID: 17021 RVA: 0x000EB285 File Offset: 0x000E9485
		internal FileSystemSecurity(bool isContainer, SafeHandle handle, AccessControlSections includeSections)
			: base(isContainer, ResourceType.FileObject, handle, includeSections)
		{
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x0600427E RID: 17022 RVA: 0x000EB291 File Offset: 0x000E9491
		public override Type AccessRightType
		{
			get
			{
				return typeof(FileSystemRights);
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x0600427F RID: 17023 RVA: 0x000EB29D File Offset: 0x000E949D
		public override Type AccessRuleType
		{
			get
			{
				return typeof(FileSystemAccessRule);
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06004280 RID: 17024 RVA: 0x000EB2A9 File Offset: 0x000E94A9
		public override Type AuditRuleType
		{
			get
			{
				return typeof(FileSystemAuditRule);
			}
		}

		// Token: 0x06004281 RID: 17025 RVA: 0x000EB2B5 File Offset: 0x000E94B5
		public sealed override AccessRule AccessRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AccessControlType type)
		{
			return new FileSystemAccessRule(identityReference, (FileSystemRights)accessMask, isInherited, inheritanceFlags, propagationFlags, type);
		}

		// Token: 0x06004282 RID: 17026 RVA: 0x000EA7FF File Offset: 0x000E89FF
		public void AddAccessRule(FileSystemAccessRule rule)
		{
			base.AddAccessRule(rule);
		}

		// Token: 0x06004283 RID: 17027 RVA: 0x000EA808 File Offset: 0x000E8A08
		public bool RemoveAccessRule(FileSystemAccessRule rule)
		{
			return base.RemoveAccessRule(rule);
		}

		// Token: 0x06004284 RID: 17028 RVA: 0x000EA811 File Offset: 0x000E8A11
		public void RemoveAccessRuleAll(FileSystemAccessRule rule)
		{
			base.RemoveAccessRuleAll(rule);
		}

		// Token: 0x06004285 RID: 17029 RVA: 0x000EA81A File Offset: 0x000E8A1A
		public void RemoveAccessRuleSpecific(FileSystemAccessRule rule)
		{
			base.RemoveAccessRuleSpecific(rule);
		}

		// Token: 0x06004286 RID: 17030 RVA: 0x000EA823 File Offset: 0x000E8A23
		public void ResetAccessRule(FileSystemAccessRule rule)
		{
			base.ResetAccessRule(rule);
		}

		// Token: 0x06004287 RID: 17031 RVA: 0x000EA82C File Offset: 0x000E8A2C
		public void SetAccessRule(FileSystemAccessRule rule)
		{
			base.SetAccessRule(rule);
		}

		// Token: 0x06004288 RID: 17032 RVA: 0x000EB2C5 File Offset: 0x000E94C5
		public sealed override AuditRule AuditRuleFactory(IdentityReference identityReference, int accessMask, bool isInherited, InheritanceFlags inheritanceFlags, PropagationFlags propagationFlags, AuditFlags flags)
		{
			return new FileSystemAuditRule(identityReference, (FileSystemRights)accessMask, isInherited, inheritanceFlags, propagationFlags, flags);
		}

		// Token: 0x06004289 RID: 17033 RVA: 0x000EA840 File Offset: 0x000E8A40
		public void AddAuditRule(FileSystemAuditRule rule)
		{
			base.AddAuditRule(rule);
		}

		// Token: 0x0600428A RID: 17034 RVA: 0x000EA849 File Offset: 0x000E8A49
		public bool RemoveAuditRule(FileSystemAuditRule rule)
		{
			return base.RemoveAuditRule(rule);
		}

		// Token: 0x0600428B RID: 17035 RVA: 0x000EA852 File Offset: 0x000E8A52
		public void RemoveAuditRuleAll(FileSystemAuditRule rule)
		{
			base.RemoveAuditRuleAll(rule);
		}

		// Token: 0x0600428C RID: 17036 RVA: 0x000EA85B File Offset: 0x000E8A5B
		public void RemoveAuditRuleSpecific(FileSystemAuditRule rule)
		{
			base.RemoveAuditRuleSpecific(rule);
		}

		// Token: 0x0600428D RID: 17037 RVA: 0x000EA864 File Offset: 0x000E8A64
		public void SetAuditRule(FileSystemAuditRule rule)
		{
			base.SetAuditRule(rule);
		}

		// Token: 0x0600428E RID: 17038 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal FileSystemSecurity()
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}
