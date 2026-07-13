using System;
using System.Collections;
using Unity;

namespace System.Security
{
	// Token: 0x02000B5C RID: 2908
	[Serializable]
	public sealed class ReadOnlyPermissionSet : PermissionSet
	{
		// Token: 0x060065F8 RID: 26104 RVA: 0x0001FB35 File Offset: 0x0001DD35
		public ReadOnlyPermissionSet(SecurityElement permissionSetXml)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x060065F9 RID: 26105 RVA: 0x00032521 File Offset: 0x00030721
		protected override IPermission AddPermissionImpl(IPermission perm)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x060065FA RID: 26106 RVA: 0x00032521 File Offset: 0x00030721
		protected override IEnumerator GetEnumeratorImpl()
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x060065FB RID: 26107 RVA: 0x00032521 File Offset: 0x00030721
		protected override IPermission GetPermissionImpl(Type permClass)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x060065FC RID: 26108 RVA: 0x00032521 File Offset: 0x00030721
		protected override IPermission RemovePermissionImpl(Type permClass)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x060065FD RID: 26109 RVA: 0x00032521 File Offset: 0x00030721
		protected override IPermission SetPermissionImpl(IPermission perm)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}
}
