using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Threading
{
	// Token: 0x02000469 RID: 1129
	[ComVisible(false)]
	[Serializable]
	public class AbandonedMutexException : SystemException
	{
		// Token: 0x060035B1 RID: 13745 RVA: 0x000C6E4A File Offset: 0x000C504A
		public AbandonedMutexException()
			: base(Environment.GetResourceString("The wait completed due to an abandoned mutex."))
		{
			base.SetErrorCode(-2146233043);
		}

		// Token: 0x060035B2 RID: 13746 RVA: 0x000C6E6E File Offset: 0x000C506E
		public AbandonedMutexException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233043);
		}

		// Token: 0x060035B3 RID: 13747 RVA: 0x000C6E89 File Offset: 0x000C5089
		public AbandonedMutexException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233043);
		}

		// Token: 0x060035B4 RID: 13748 RVA: 0x000C6EA5 File Offset: 0x000C50A5
		public AbandonedMutexException(int location, WaitHandle handle)
			: base(Environment.GetResourceString("The wait completed due to an abandoned mutex."))
		{
			base.SetErrorCode(-2146233043);
			this.SetupException(location, handle);
		}

		// Token: 0x060035B5 RID: 13749 RVA: 0x000C6ED1 File Offset: 0x000C50D1
		public AbandonedMutexException(string message, int location, WaitHandle handle)
			: base(message)
		{
			base.SetErrorCode(-2146233043);
			this.SetupException(location, handle);
		}

		// Token: 0x060035B6 RID: 13750 RVA: 0x000C6EF4 File Offset: 0x000C50F4
		public AbandonedMutexException(string message, Exception inner, int location, WaitHandle handle)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233043);
			this.SetupException(location, handle);
		}

		// Token: 0x060035B7 RID: 13751 RVA: 0x000C6F19 File Offset: 0x000C5119
		private void SetupException(int location, WaitHandle handle)
		{
			this.m_MutexIndex = location;
			if (handle != null)
			{
				this.m_Mutex = handle as Mutex;
			}
		}

		// Token: 0x060035B8 RID: 13752 RVA: 0x000C6F31 File Offset: 0x000C5131
		protected AbandonedMutexException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x060035B9 RID: 13753 RVA: 0x000C6F42 File Offset: 0x000C5142
		public Mutex Mutex
		{
			get
			{
				return this.m_Mutex;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x060035BA RID: 13754 RVA: 0x000C6F4A File Offset: 0x000C514A
		public int MutexIndex
		{
			get
			{
				return this.m_MutexIndex;
			}
		}

		// Token: 0x04001CA2 RID: 7330
		private int m_MutexIndex = -1;

		// Token: 0x04001CA3 RID: 7331
		private Mutex m_Mutex;
	}
}
