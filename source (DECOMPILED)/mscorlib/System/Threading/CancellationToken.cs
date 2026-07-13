using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;

namespace System.Threading
{
	// Token: 0x0200044E RID: 1102
	[ComVisible(false)]
	[DebuggerDisplay("IsCancellationRequested = {IsCancellationRequested}")]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public struct CancellationToken
	{
		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x060034C2 RID: 13506 RVA: 0x000C36D8 File Offset: 0x000C18D8
		public static CancellationToken None
		{
			get
			{
				return default(CancellationToken);
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x060034C3 RID: 13507 RVA: 0x000C36EE File Offset: 0x000C18EE
		public bool IsCancellationRequested
		{
			get
			{
				return this.m_source != null && this.m_source.IsCancellationRequested;
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x060034C4 RID: 13508 RVA: 0x000C3705 File Offset: 0x000C1905
		public bool CanBeCanceled
		{
			get
			{
				return this.m_source != null && this.m_source.CanBeCanceled;
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x060034C5 RID: 13509 RVA: 0x000C371C File Offset: 0x000C191C
		public WaitHandle WaitHandle
		{
			get
			{
				if (this.m_source == null)
				{
					this.InitializeDefaultSource();
				}
				return this.m_source.WaitHandle;
			}
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x000C3737 File Offset: 0x000C1937
		internal CancellationToken(CancellationTokenSource source)
		{
			this.m_source = source;
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x000C3740 File Offset: 0x000C1940
		public CancellationToken(bool canceled)
		{
			this = default(CancellationToken);
			if (canceled)
			{
				this.m_source = CancellationTokenSource.InternalGetStaticSource(canceled);
			}
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x000C3758 File Offset: 0x000C1958
		private static void ActionToActionObjShunt(object obj)
		{
			(obj as Action)();
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x000C3765 File Offset: 0x000C1965
		public CancellationTokenRegistration Register(Action callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			return this.Register(CancellationToken.s_ActionToActionObjShunt, callback, false, true);
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x000C3783 File Offset: 0x000C1983
		public CancellationTokenRegistration Register(Action callback, bool useSynchronizationContext)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			return this.Register(CancellationToken.s_ActionToActionObjShunt, callback, useSynchronizationContext, true);
		}

		// Token: 0x060034CB RID: 13515 RVA: 0x000C37A1 File Offset: 0x000C19A1
		public CancellationTokenRegistration Register(Action<object> callback, object state)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			return this.Register(callback, state, false, true);
		}

		// Token: 0x060034CC RID: 13516 RVA: 0x000C37BB File Offset: 0x000C19BB
		public CancellationTokenRegistration Register(Action<object> callback, object state, bool useSynchronizationContext)
		{
			return this.Register(callback, state, useSynchronizationContext, true);
		}

		// Token: 0x060034CD RID: 13517 RVA: 0x000C37C7 File Offset: 0x000C19C7
		internal CancellationTokenRegistration InternalRegisterWithoutEC(Action<object> callback, object state)
		{
			return this.Register(callback, state, false, false);
		}

		// Token: 0x060034CE RID: 13518 RVA: 0x000C37D4 File Offset: 0x000C19D4
		[SecuritySafeCritical]
		[MethodImpl(MethodImplOptions.NoInlining)]
		private CancellationTokenRegistration Register(Action<object> callback, object state, bool useSynchronizationContext, bool useExecutionContext)
		{
			StackCrawlMark stackCrawlMark = StackCrawlMark.LookForMyCaller;
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (!this.CanBeCanceled)
			{
				return default(CancellationTokenRegistration);
			}
			SynchronizationContext synchronizationContext = null;
			ExecutionContext executionContext = null;
			if (!this.IsCancellationRequested)
			{
				if (useSynchronizationContext)
				{
					synchronizationContext = SynchronizationContext.Current;
				}
				if (useExecutionContext)
				{
					executionContext = ExecutionContext.Capture(ref stackCrawlMark, ExecutionContext.CaptureOptions.OptimizeDefaultCase);
				}
			}
			return this.m_source.InternalRegister(callback, state, synchronizationContext, executionContext);
		}

		// Token: 0x060034CF RID: 13519 RVA: 0x000C3834 File Offset: 0x000C1A34
		public bool Equals(CancellationToken other)
		{
			if (this.m_source == null && other.m_source == null)
			{
				return true;
			}
			if (this.m_source == null)
			{
				return other.m_source == CancellationTokenSource.InternalGetStaticSource(false);
			}
			if (other.m_source == null)
			{
				return this.m_source == CancellationTokenSource.InternalGetStaticSource(false);
			}
			return this.m_source == other.m_source;
		}

		// Token: 0x060034D0 RID: 13520 RVA: 0x000C388F File Offset: 0x000C1A8F
		public override bool Equals(object other)
		{
			return other is CancellationToken && this.Equals((CancellationToken)other);
		}

		// Token: 0x060034D1 RID: 13521 RVA: 0x000C38A7 File Offset: 0x000C1AA7
		public override int GetHashCode()
		{
			if (this.m_source == null)
			{
				return CancellationTokenSource.InternalGetStaticSource(false).GetHashCode();
			}
			return this.m_source.GetHashCode();
		}

		// Token: 0x060034D2 RID: 13522 RVA: 0x000C38C8 File Offset: 0x000C1AC8
		public static bool operator ==(CancellationToken left, CancellationToken right)
		{
			return left.Equals(right);
		}

		// Token: 0x060034D3 RID: 13523 RVA: 0x000C38D2 File Offset: 0x000C1AD2
		public static bool operator !=(CancellationToken left, CancellationToken right)
		{
			return !left.Equals(right);
		}

		// Token: 0x060034D4 RID: 13524 RVA: 0x000C38DF File Offset: 0x000C1ADF
		public void ThrowIfCancellationRequested()
		{
			if (this.IsCancellationRequested)
			{
				this.ThrowOperationCanceledException();
			}
		}

		// Token: 0x060034D5 RID: 13525 RVA: 0x000C38EF File Offset: 0x000C1AEF
		internal void ThrowIfSourceDisposed()
		{
			if (this.m_source != null && this.m_source.IsDisposed)
			{
				CancellationToken.ThrowObjectDisposedException();
			}
		}

		// Token: 0x060034D6 RID: 13526 RVA: 0x000C390B File Offset: 0x000C1B0B
		private void ThrowOperationCanceledException()
		{
			throw new OperationCanceledException(Environment.GetResourceString("The operation was canceled."), this);
		}

		// Token: 0x060034D7 RID: 13527 RVA: 0x000C3922 File Offset: 0x000C1B22
		private static void ThrowObjectDisposedException()
		{
			throw new ObjectDisposedException(null, Environment.GetResourceString("The CancellationTokenSource associated with this CancellationToken has been disposed."));
		}

		// Token: 0x060034D8 RID: 13528 RVA: 0x000C3934 File Offset: 0x000C1B34
		private void InitializeDefaultSource()
		{
			this.m_source = CancellationTokenSource.InternalGetStaticSource(false);
		}

		// Token: 0x04001C2B RID: 7211
		private CancellationTokenSource m_source;

		// Token: 0x04001C2C RID: 7212
		private static readonly Action<object> s_ActionToActionObjShunt = new Action<object>(CancellationToken.ActionToActionObjShunt);
	}
}
