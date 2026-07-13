using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace System.IO
{
	// Token: 0x02000396 RID: 918
	internal abstract class Iterator<TSource> : IEnumerable<TSource>, IEnumerable, IEnumerator<TSource>, IDisposable, IEnumerator
	{
		// Token: 0x06002AC9 RID: 10953 RVA: 0x00098DA6 File Offset: 0x00096FA6
		public Iterator()
		{
			this.threadId = Thread.CurrentThread.ManagedThreadId;
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06002ACA RID: 10954 RVA: 0x00098DBE File Offset: 0x00096FBE
		public TSource Current
		{
			get
			{
				return this.current;
			}
		}

		// Token: 0x06002ACB RID: 10955
		protected abstract Iterator<TSource> Clone();

		// Token: 0x06002ACC RID: 10956 RVA: 0x00098DC6 File Offset: 0x00096FC6
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x00098DD5 File Offset: 0x00096FD5
		protected virtual void Dispose(bool disposing)
		{
			this.current = default(TSource);
			this.state = -1;
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x00098DEA File Offset: 0x00096FEA
		public IEnumerator<TSource> GetEnumerator()
		{
			if (this.threadId == Thread.CurrentThread.ManagedThreadId && this.state == 0)
			{
				this.state = 1;
				return this;
			}
			Iterator<TSource> iterator = this.Clone();
			iterator.state = 1;
			return iterator;
		}

		// Token: 0x06002ACF RID: 10959
		public abstract bool MoveNext();

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06002AD0 RID: 10960 RVA: 0x00098E1C File Offset: 0x0009701C
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x00098E29 File Offset: 0x00097029
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x00014B5A File Offset: 0x00012D5A
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		// Token: 0x04001689 RID: 5769
		private int threadId;

		// Token: 0x0400168A RID: 5770
		internal int state;

		// Token: 0x0400168B RID: 5771
		internal TSource current;
	}
}
