using System;
using System.Runtime.InteropServices;

namespace System.Threading
{
	// Token: 0x020004A5 RID: 1189
	[ComVisible(true)]
	public struct LockCookie
	{
		// Token: 0x060037D3 RID: 14291 RVA: 0x000CB047 File Offset: 0x000C9247
		internal LockCookie(int thread_id)
		{
			this.ThreadId = thread_id;
			this.ReaderLocks = 0;
			this.WriterLocks = 0;
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x000CB05E File Offset: 0x000C925E
		internal LockCookie(int thread_id, int reader_locks, int writer_locks)
		{
			this.ThreadId = thread_id;
			this.ReaderLocks = reader_locks;
			this.WriterLocks = writer_locks;
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x000CB075 File Offset: 0x000C9275
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x000CB087 File Offset: 0x000C9287
		public bool Equals(LockCookie obj)
		{
			return this.ThreadId == obj.ThreadId && this.ReaderLocks == obj.ReaderLocks && this.WriterLocks == obj.WriterLocks;
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x000CB0B6 File Offset: 0x000C92B6
		public override bool Equals(object obj)
		{
			return obj is LockCookie && obj.Equals(this);
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x000CB0D3 File Offset: 0x000C92D3
		public static bool operator ==(LockCookie a, LockCookie b)
		{
			return a.Equals(b);
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x000CB0DD File Offset: 0x000C92DD
		public static bool operator !=(LockCookie a, LockCookie b)
		{
			return !a.Equals(b);
		}

		// Token: 0x04001D41 RID: 7489
		internal int ThreadId;

		// Token: 0x04001D42 RID: 7490
		internal int ReaderLocks;

		// Token: 0x04001D43 RID: 7491
		internal int WriterLocks;
	}
}
