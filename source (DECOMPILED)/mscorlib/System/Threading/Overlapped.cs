using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x020004AA RID: 1194
	[ComVisible(true)]
	public class Overlapped
	{
		// Token: 0x060037F5 RID: 14325 RVA: 0x00002111 File Offset: 0x00000311
		public Overlapped()
		{
		}

		// Token: 0x060037F6 RID: 14326 RVA: 0x000CB484 File Offset: 0x000C9684
		[Obsolete("Not 64bit compatible.  Please use the constructor that takes IntPtr for the event handle")]
		public Overlapped(int offsetLo, int offsetHi, int hEvent, IAsyncResult ar)
		{
			this.offsetL = offsetLo;
			this.offsetH = offsetHi;
			this.evt = hEvent;
			this.ares = ar;
		}

		// Token: 0x060037F7 RID: 14327 RVA: 0x000CB4A9 File Offset: 0x000C96A9
		public Overlapped(int offsetLo, int offsetHi, IntPtr hEvent, IAsyncResult ar)
		{
			this.offsetL = offsetLo;
			this.offsetH = offsetHi;
			this.evt_ptr = hEvent;
			this.ares = ar;
		}

		// Token: 0x060037F8 RID: 14328 RVA: 0x000CB4CE File Offset: 0x000C96CE
		[CLSCompliant(false)]
		public unsafe static void Free(NativeOverlapped* nativeOverlappedPtr)
		{
			if ((IntPtr)((void*)nativeOverlappedPtr) == IntPtr.Zero)
			{
				throw new ArgumentNullException("nativeOverlappedPtr");
			}
			Marshal.FreeHGlobal((IntPtr)((void*)nativeOverlappedPtr));
		}

		// Token: 0x060037F9 RID: 14329 RVA: 0x000CB4F8 File Offset: 0x000C96F8
		[CLSCompliant(false)]
		public unsafe static Overlapped Unpack(NativeOverlapped* nativeOverlappedPtr)
		{
			if ((IntPtr)((void*)nativeOverlappedPtr) == IntPtr.Zero)
			{
				throw new ArgumentNullException("nativeOverlappedPtr");
			}
			return new Overlapped
			{
				offsetL = nativeOverlappedPtr->OffsetLow,
				offsetH = nativeOverlappedPtr->OffsetHigh,
				evt = (int)nativeOverlappedPtr->EventHandle
			};
		}

		// Token: 0x060037FA RID: 14330 RVA: 0x000CB550 File Offset: 0x000C9750
		[Obsolete("Use Pack(iocb, userData) instead")]
		[MonoTODO("Security - we need to propagate the call stack")]
		[CLSCompliant(false)]
		public unsafe NativeOverlapped* Pack(IOCompletionCallback iocb)
		{
			NativeOverlapped* ptr = (NativeOverlapped*)(void*)Marshal.AllocHGlobal(Marshal.SizeOf(typeof(NativeOverlapped)));
			ptr->OffsetLow = this.offsetL;
			ptr->OffsetHigh = this.offsetH;
			ptr->EventHandle = (IntPtr)this.evt;
			return ptr;
		}

		// Token: 0x060037FB RID: 14331 RVA: 0x000CB5A4 File Offset: 0x000C97A4
		[ComVisible(false)]
		[CLSCompliant(false)]
		[MonoTODO("handle userData")]
		public unsafe NativeOverlapped* Pack(IOCompletionCallback iocb, object userData)
		{
			NativeOverlapped* ptr = (NativeOverlapped*)(void*)Marshal.AllocHGlobal(Marshal.SizeOf(typeof(NativeOverlapped)));
			ptr->OffsetLow = this.offsetL;
			ptr->OffsetHigh = this.offsetH;
			ptr->EventHandle = this.evt_ptr;
			return ptr;
		}

		// Token: 0x060037FC RID: 14332 RVA: 0x000CB5F0 File Offset: 0x000C97F0
		[CLSCompliant(false)]
		[Obsolete("Use UnsafePack(iocb, userData) instead")]
		[SecurityPermission(SecurityAction.Demand, ControlEvidence = true, ControlPolicy = true)]
		public unsafe NativeOverlapped* UnsafePack(IOCompletionCallback iocb)
		{
			return this.Pack(iocb);
		}

		// Token: 0x060037FD RID: 14333 RVA: 0x000CB5F9 File Offset: 0x000C97F9
		[CLSCompliant(false)]
		[ComVisible(false)]
		public unsafe NativeOverlapped* UnsafePack(IOCompletionCallback iocb, object userData)
		{
			return this.Pack(iocb, userData);
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x060037FE RID: 14334 RVA: 0x000CB603 File Offset: 0x000C9803
		// (set) Token: 0x060037FF RID: 14335 RVA: 0x000CB60B File Offset: 0x000C980B
		public IAsyncResult AsyncResult
		{
			get
			{
				return this.ares;
			}
			set
			{
				this.ares = value;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06003800 RID: 14336 RVA: 0x000CB614 File Offset: 0x000C9814
		// (set) Token: 0x06003801 RID: 14337 RVA: 0x000CB61C File Offset: 0x000C981C
		[Obsolete("Not 64bit compatible.  Use EventHandleIntPtr instead.")]
		public int EventHandle
		{
			get
			{
				return this.evt;
			}
			set
			{
				this.evt = value;
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06003802 RID: 14338 RVA: 0x000CB625 File Offset: 0x000C9825
		// (set) Token: 0x06003803 RID: 14339 RVA: 0x000CB62D File Offset: 0x000C982D
		[ComVisible(false)]
		public IntPtr EventHandleIntPtr
		{
			get
			{
				return this.evt_ptr;
			}
			set
			{
				this.evt_ptr = value;
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06003804 RID: 14340 RVA: 0x000CB636 File Offset: 0x000C9836
		// (set) Token: 0x06003805 RID: 14341 RVA: 0x000CB63E File Offset: 0x000C983E
		public int OffsetHigh
		{
			get
			{
				return this.offsetH;
			}
			set
			{
				this.offsetH = value;
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06003806 RID: 14342 RVA: 0x000CB647 File Offset: 0x000C9847
		// (set) Token: 0x06003807 RID: 14343 RVA: 0x000CB64F File Offset: 0x000C984F
		public int OffsetLow
		{
			get
			{
				return this.offsetL;
			}
			set
			{
				this.offsetL = value;
			}
		}

		// Token: 0x04001D4B RID: 7499
		private IAsyncResult ares;

		// Token: 0x04001D4C RID: 7500
		private int offsetL;

		// Token: 0x04001D4D RID: 7501
		private int offsetH;

		// Token: 0x04001D4E RID: 7502
		private int evt;

		// Token: 0x04001D4F RID: 7503
		private IntPtr evt_ptr;
	}
}
