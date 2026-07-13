using System;
using System.Collections;
using System.Runtime.InteropServices;
using Unity;

namespace System.Security.Permissions
{
	// Token: 0x0200059F RID: 1439
	[ComVisible(true)]
	[Serializable]
	public sealed class KeyContainerPermissionAccessEntryEnumerator : IEnumerator
	{
		// Token: 0x0600402E RID: 16430 RVA: 0x000E4F1D File Offset: 0x000E311D
		internal KeyContainerPermissionAccessEntryEnumerator(ArrayList list)
		{
			this.e = list.GetEnumerator();
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x0600402F RID: 16431 RVA: 0x000E4F31 File Offset: 0x000E3131
		public KeyContainerPermissionAccessEntry Current
		{
			get
			{
				return (KeyContainerPermissionAccessEntry)this.e.Current;
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06004030 RID: 16432 RVA: 0x000E4F43 File Offset: 0x000E3143
		object IEnumerator.Current
		{
			get
			{
				return this.e.Current;
			}
		}

		// Token: 0x06004031 RID: 16433 RVA: 0x000E4F50 File Offset: 0x000E3150
		public bool MoveNext()
		{
			return this.e.MoveNext();
		}

		// Token: 0x06004032 RID: 16434 RVA: 0x000E4F5D File Offset: 0x000E315D
		public void Reset()
		{
			this.e.Reset();
		}

		// Token: 0x06004033 RID: 16435 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal KeyContainerPermissionAccessEntryEnumerator()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04002088 RID: 8328
		private IEnumerator e;
	}
}
