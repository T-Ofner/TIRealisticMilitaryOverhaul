using System;
using System.Threading;

namespace System.IO
{
	// Token: 0x020003DA RID: 986
	internal class FileStreamAsyncResult : IAsyncResult
	{
		// Token: 0x06002E6B RID: 11883 RVA: 0x000A60F7 File Offset: 0x000A42F7
		public FileStreamAsyncResult(AsyncCallback cb, object state)
		{
			this.state = state;
			this.realcb = cb;
			if (this.realcb != null)
			{
				this.cb = new AsyncCallback(FileStreamAsyncResult.CBWrapper);
			}
			this.wh = new ManualResetEvent(false);
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x000A6133 File Offset: 0x000A4333
		private static void CBWrapper(IAsyncResult ares)
		{
			((FileStreamAsyncResult)ares).realcb.BeginInvoke(ares, null, null);
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x000A6149 File Offset: 0x000A4349
		public void SetComplete(Exception e)
		{
			this.exc = e;
			this.completed = true;
			this.wh.Set();
			if (this.cb != null)
			{
				this.cb(this);
			}
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x000A6179 File Offset: 0x000A4379
		public void SetComplete(Exception e, int nbytes)
		{
			this.BytesRead = nbytes;
			this.SetComplete(e);
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x000A6189 File Offset: 0x000A4389
		public void SetComplete(Exception e, int nbytes, bool synch)
		{
			this.completedSynch = synch;
			this.SetComplete(e, nbytes);
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06002E70 RID: 11888 RVA: 0x000A619A File Offset: 0x000A439A
		public object AsyncState
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06002E71 RID: 11889 RVA: 0x000A61A2 File Offset: 0x000A43A2
		public bool CompletedSynchronously
		{
			get
			{
				return this.completedSynch;
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06002E72 RID: 11890 RVA: 0x000A61AA File Offset: 0x000A43AA
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				return this.wh;
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06002E73 RID: 11891 RVA: 0x000A61B2 File Offset: 0x000A43B2
		public bool IsCompleted
		{
			get
			{
				return this.completed;
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06002E74 RID: 11892 RVA: 0x000A61BA File Offset: 0x000A43BA
		public Exception Exception
		{
			get
			{
				return this.exc;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06002E75 RID: 11893 RVA: 0x000A61C2 File Offset: 0x000A43C2
		// (set) Token: 0x06002E76 RID: 11894 RVA: 0x000A61CA File Offset: 0x000A43CA
		public bool Done
		{
			get
			{
				return this.done;
			}
			set
			{
				this.done = value;
			}
		}

		// Token: 0x04001808 RID: 6152
		private object state;

		// Token: 0x04001809 RID: 6153
		private bool completed;

		// Token: 0x0400180A RID: 6154
		private bool done;

		// Token: 0x0400180B RID: 6155
		private Exception exc;

		// Token: 0x0400180C RID: 6156
		private ManualResetEvent wh;

		// Token: 0x0400180D RID: 6157
		private AsyncCallback cb;

		// Token: 0x0400180E RID: 6158
		private bool completedSynch;

		// Token: 0x0400180F RID: 6159
		public byte[] Buffer;

		// Token: 0x04001810 RID: 6160
		public int Offset;

		// Token: 0x04001811 RID: 6161
		public int Count;

		// Token: 0x04001812 RID: 6162
		public int OriginalCount;

		// Token: 0x04001813 RID: 6163
		public int BytesRead;

		// Token: 0x04001814 RID: 6164
		private AsyncCallback realcb;
	}
}
