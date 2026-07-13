using System;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Security.Permissions;
using System.Threading;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008EF RID: 2287
	[SecurityCritical]
	[SecurityPermission(SecurityAction.InheritanceDemand, UnmanagedCode = true)]
	[StructLayout(LayoutKind.Sequential)]
	public abstract class SafeHandle : CriticalFinalizerObject, IDisposable
	{
		// Token: 0x060055A3 RID: 21923 RVA: 0x00129364 File Offset: 0x00127564
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		protected SafeHandle(IntPtr invalidHandleValue, bool ownsHandle)
		{
			this.handle = invalidHandleValue;
			this._state = 4;
			this._ownsHandle = ownsHandle;
			if (!ownsHandle)
			{
				GC.SuppressFinalize(this);
			}
			this._fullyInitialized = true;
		}

		// Token: 0x060055A4 RID: 21924 RVA: 0x00129394 File Offset: 0x00127594
		[SecuritySafeCritical]
		~SafeHandle()
		{
			this.Dispose(false);
		}

		// Token: 0x060055A5 RID: 21925 RVA: 0x001293C4 File Offset: 0x001275C4
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		protected void SetHandle(IntPtr handle)
		{
			this.handle = handle;
		}

		// Token: 0x060055A6 RID: 21926 RVA: 0x001293CD File Offset: 0x001275CD
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public IntPtr DangerousGetHandle()
		{
			return this.handle;
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x060055A7 RID: 21927 RVA: 0x001293D5 File Offset: 0x001275D5
		public bool IsClosed
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return (this._state & 1) == 1;
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x060055A8 RID: 21928
		public abstract bool IsInvalid
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get;
		}

		// Token: 0x060055A9 RID: 21929 RVA: 0x001293E2 File Offset: 0x001275E2
		[SecurityCritical]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x060055AA RID: 21930 RVA: 0x001293E2 File Offset: 0x001275E2
		[SecuritySafeCritical]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060055AB RID: 21931 RVA: 0x001293EB File Offset: 0x001275EB
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[SecurityCritical]
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.InternalDispose();
				return;
			}
			this.InternalFinalize();
		}

		// Token: 0x060055AC RID: 21932
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		protected abstract bool ReleaseHandle();

		// Token: 0x060055AD RID: 21933 RVA: 0x00129400 File Offset: 0x00127600
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public void SetHandleAsInvalid()
		{
			try
			{
			}
			finally
			{
				int state;
				int num;
				do
				{
					state = this._state;
					num = state | 1;
				}
				while (Interlocked.CompareExchange(ref this._state, num, state) != state);
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x060055AE RID: 21934 RVA: 0x00129444 File Offset: 0x00127644
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public void DangerousAddRef(ref bool success)
		{
			try
			{
			}
			finally
			{
				if (!this._fullyInitialized)
				{
					throw new InvalidOperationException();
				}
				for (;;)
				{
					int state = this._state;
					if ((state & 1) != 0)
					{
						break;
					}
					int num = state + 4;
					if (Interlocked.CompareExchange(ref this._state, num, state) == state)
					{
						goto Block_5;
					}
				}
				throw new ObjectDisposedException(null, "Safe handle has been closed");
				Block_5:
				success = true;
			}
		}

		// Token: 0x060055AF RID: 21935 RVA: 0x001294A4 File Offset: 0x001276A4
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public void DangerousRelease()
		{
			this.DangerousReleaseInternal(false);
		}

		// Token: 0x060055B0 RID: 21936 RVA: 0x001294AD File Offset: 0x001276AD
		private void InternalDispose()
		{
			if (!this._fullyInitialized)
			{
				throw new InvalidOperationException();
			}
			this.DangerousReleaseInternal(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060055B1 RID: 21937 RVA: 0x001294CA File Offset: 0x001276CA
		private void InternalFinalize()
		{
			if (this._fullyInitialized)
			{
				this.DangerousReleaseInternal(true);
			}
		}

		// Token: 0x060055B2 RID: 21938 RVA: 0x001294DC File Offset: 0x001276DC
		private void DangerousReleaseInternal(bool dispose)
		{
			try
			{
			}
			finally
			{
				if (!this._fullyInitialized)
				{
					throw new InvalidOperationException();
				}
				bool flag;
				for (;;)
				{
					int state = this._state;
					if (dispose && (state & 2) != 0)
					{
						break;
					}
					if ((state & 2147483644) == 0)
					{
						goto Block_6;
					}
					flag = (state & 2147483644) == 4 && (state & 1) == 0 && this._ownsHandle && !this.IsInvalid;
					int num = (state & 2147483644) - 4;
					if ((state & 2147483644) == 4)
					{
						num |= 1;
					}
					if (dispose)
					{
						num |= 2;
					}
					if (Interlocked.CompareExchange(ref this._state, num, state) == state)
					{
						goto IL_00A0;
					}
				}
				flag = false;
				goto IL_00A0;
				Block_6:
				throw new ObjectDisposedException(null, "Safe handle has been closed");
				IL_00A0:
				if (flag)
				{
					this.ReleaseHandle();
				}
			}
		}

		// Token: 0x04002CDF RID: 11487
		protected IntPtr handle;

		// Token: 0x04002CE0 RID: 11488
		private int _state;

		// Token: 0x04002CE1 RID: 11489
		private bool _ownsHandle;

		// Token: 0x04002CE2 RID: 11490
		private bool _fullyInitialized;

		// Token: 0x04002CE3 RID: 11491
		private const int RefCount_Mask = 2147483644;

		// Token: 0x04002CE4 RID: 11492
		private const int RefCount_One = 4;

		// Token: 0x020008F0 RID: 2288
		private enum State
		{
			// Token: 0x04002CE6 RID: 11494
			Closed = 1,
			// Token: 0x04002CE7 RID: 11495
			Disposed
		}
	}
}
