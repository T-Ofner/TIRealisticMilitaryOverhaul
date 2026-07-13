using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000206 RID: 518
	internal sealed class UnitySynchronizationContext : SynchronizationContext
	{
		// Token: 0x06001638 RID: 5688 RVA: 0x00023FED File Offset: 0x000221ED
		private UnitySynchronizationContext(int mainThreadID)
		{
			this.m_AsyncWorkQueue = new List<UnitySynchronizationContext.WorkRequest>(20);
			this.m_MainThreadID = mainThreadID;
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x0002401F File Offset: 0x0002221F
		private UnitySynchronizationContext(List<UnitySynchronizationContext.WorkRequest> queue, int mainThreadID)
		{
			this.m_AsyncWorkQueue = queue;
			this.m_MainThreadID = mainThreadID;
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x0002404C File Offset: 0x0002224C
		public override void Send(SendOrPostCallback callback, object state)
		{
			bool flag = this.m_MainThreadID == Thread.CurrentThread.ManagedThreadId;
			if (flag)
			{
				callback(state);
			}
			else
			{
				using (ManualResetEvent manualResetEvent = new ManualResetEvent(false))
				{
					List<UnitySynchronizationContext.WorkRequest> asyncWorkQueue = this.m_AsyncWorkQueue;
					lock (asyncWorkQueue)
					{
						this.m_AsyncWorkQueue.Add(new UnitySynchronizationContext.WorkRequest(callback, state, manualResetEvent));
					}
					manualResetEvent.WaitOne();
				}
			}
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x000240E8 File Offset: 0x000222E8
		public override void OperationStarted()
		{
			Interlocked.Increment(ref this.m_TrackedCount);
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x000240F7 File Offset: 0x000222F7
		public override void OperationCompleted()
		{
			Interlocked.Decrement(ref this.m_TrackedCount);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00024108 File Offset: 0x00022308
		public override void Post(SendOrPostCallback callback, object state)
		{
			List<UnitySynchronizationContext.WorkRequest> asyncWorkQueue = this.m_AsyncWorkQueue;
			lock (asyncWorkQueue)
			{
				this.m_AsyncWorkQueue.Add(new UnitySynchronizationContext.WorkRequest(callback, state, null));
			}
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x00024154 File Offset: 0x00022354
		public override SynchronizationContext CreateCopy()
		{
			return new UnitySynchronizationContext(this.m_AsyncWorkQueue, this.m_MainThreadID);
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00024178 File Offset: 0x00022378
		private void Exec()
		{
			List<UnitySynchronizationContext.WorkRequest> asyncWorkQueue = this.m_AsyncWorkQueue;
			lock (asyncWorkQueue)
			{
				this.m_CurrentFrameWork.AddRange(this.m_AsyncWorkQueue);
				this.m_AsyncWorkQueue.Clear();
			}
			while (this.m_CurrentFrameWork.Count > 0)
			{
				UnitySynchronizationContext.WorkRequest workRequest = this.m_CurrentFrameWork[0];
				this.m_CurrentFrameWork.Remove(workRequest);
				workRequest.Invoke();
			}
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x00024208 File Offset: 0x00022408
		private bool HasPendingTasks()
		{
			return this.m_AsyncWorkQueue.Count != 0 || this.m_TrackedCount != 0;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x00024233 File Offset: 0x00022433
		[RequiredByNativeCode]
		private static void InitializeSynchronizationContext()
		{
			SynchronizationContext.SetSynchronizationContext(new UnitySynchronizationContext(Thread.CurrentThread.ManagedThreadId));
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x0002424C File Offset: 0x0002244C
		[RequiredByNativeCode]
		private static void ExecuteTasks()
		{
			UnitySynchronizationContext unitySynchronizationContext = SynchronizationContext.Current as UnitySynchronizationContext;
			bool flag = unitySynchronizationContext != null;
			if (flag)
			{
				unitySynchronizationContext.Exec();
			}
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x00024274 File Offset: 0x00022474
		[RequiredByNativeCode]
		private static bool ExecutePendingTasks(long millisecondsTimeout)
		{
			UnitySynchronizationContext unitySynchronizationContext = SynchronizationContext.Current as UnitySynchronizationContext;
			bool flag = unitySynchronizationContext == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				while (unitySynchronizationContext.HasPendingTasks())
				{
					bool flag3 = stopwatch.ElapsedMilliseconds > millisecondsTimeout;
					if (flag3)
					{
						break;
					}
					unitySynchronizationContext.Exec();
					Thread.Sleep(1);
				}
				flag2 = !unitySynchronizationContext.HasPendingTasks();
			}
			return flag2;
		}

		// Token: 0x0400078C RID: 1932
		private const int kAwqInitialCapacity = 20;

		// Token: 0x0400078D RID: 1933
		private readonly List<UnitySynchronizationContext.WorkRequest> m_AsyncWorkQueue;

		// Token: 0x0400078E RID: 1934
		private readonly List<UnitySynchronizationContext.WorkRequest> m_CurrentFrameWork = new List<UnitySynchronizationContext.WorkRequest>(20);

		// Token: 0x0400078F RID: 1935
		private readonly int m_MainThreadID;

		// Token: 0x04000790 RID: 1936
		private int m_TrackedCount = 0;

		// Token: 0x02000207 RID: 519
		private struct WorkRequest
		{
			// Token: 0x06001644 RID: 5700 RVA: 0x000242E4 File Offset: 0x000224E4
			public WorkRequest(SendOrPostCallback callback, object state, ManualResetEvent waitHandle = null)
			{
				this.m_DelagateCallback = callback;
				this.m_DelagateState = state;
				this.m_WaitHandle = waitHandle;
			}

			// Token: 0x06001645 RID: 5701 RVA: 0x000242FC File Offset: 0x000224FC
			public void Invoke()
			{
				try
				{
					this.m_DelagateCallback(this.m_DelagateState);
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
				bool flag = this.m_WaitHandle != null;
				if (flag)
				{
					this.m_WaitHandle.Set();
				}
			}

			// Token: 0x04000791 RID: 1937
			private readonly SendOrPostCallback m_DelagateCallback;

			// Token: 0x04000792 RID: 1938
			private readonly object m_DelagateState;

			// Token: 0x04000793 RID: 1939
			private readonly ManualResetEvent m_WaitHandle;
		}
	}
}
