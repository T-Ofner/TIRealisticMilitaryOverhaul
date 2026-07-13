using System;
using System.Collections;
using System.Runtime.InteropServices;
using Unity;

namespace System.Security.Policy
{
	// Token: 0x0200055B RID: 1371
	[ComVisible(true)]
	public sealed class ApplicationTrustEnumerator : IEnumerator
	{
		// Token: 0x06003DAF RID: 15791 RVA: 0x000DD955 File Offset: 0x000DBB55
		internal ApplicationTrustEnumerator(ApplicationTrustCollection collection)
		{
			this.e = collection.GetEnumerator();
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06003DB0 RID: 15792 RVA: 0x000DD969 File Offset: 0x000DBB69
		public ApplicationTrust Current
		{
			get
			{
				return (ApplicationTrust)this.e.Current;
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06003DB1 RID: 15793 RVA: 0x000DD97B File Offset: 0x000DBB7B
		object IEnumerator.Current
		{
			get
			{
				return this.e.Current;
			}
		}

		// Token: 0x06003DB2 RID: 15794 RVA: 0x000DD988 File Offset: 0x000DBB88
		[SecuritySafeCritical]
		public bool MoveNext()
		{
			return this.e.MoveNext();
		}

		// Token: 0x06003DB3 RID: 15795 RVA: 0x000DD995 File Offset: 0x000DBB95
		public void Reset()
		{
			this.e.Reset();
		}

		// Token: 0x06003DB4 RID: 15796 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal ApplicationTrustEnumerator()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001FA5 RID: 8101
		private IEnumerator e;
	}
}
