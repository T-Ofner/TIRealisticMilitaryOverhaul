using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;

namespace System.Threading.Tasks
{
	// Token: 0x0200051E RID: 1310
	[DebuggerTypeProxy(typeof(TaskScheduler.SystemThreadingTasks_TaskSchedulerDebugView))]
	[DebuggerDisplay("Id={Id}")]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, ExternalThreading = true)]
	public abstract class TaskScheduler
	{
		// Token: 0x06003BD8 RID: 15320
		[SecurityCritical]
		protected internal abstract void QueueTask(Task task);

		// Token: 0x06003BD9 RID: 15321
		[SecurityCritical]
		protected abstract bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued);

		// Token: 0x06003BDA RID: 15322
		[SecurityCritical]
		protected abstract IEnumerable<Task> GetScheduledTasks();

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06003BDB RID: 15323 RVA: 0x000D8976 File Offset: 0x000D6B76
		public virtual int MaximumConcurrencyLevel
		{
			get
			{
				return int.MaxValue;
			}
		}

		// Token: 0x06003BDC RID: 15324 RVA: 0x000D8980 File Offset: 0x000D6B80
		[SecuritySafeCritical]
		internal bool TryRunInline(Task task, bool taskWasPreviouslyQueued)
		{
			TaskScheduler executingTaskScheduler = task.ExecutingTaskScheduler;
			if (executingTaskScheduler != this && executingTaskScheduler != null)
			{
				return executingTaskScheduler.TryRunInline(task, taskWasPreviouslyQueued);
			}
			StackGuard currentStackGuard;
			if (executingTaskScheduler == null || task.m_action == null || task.IsDelegateInvoked || task.IsCanceled || !(currentStackGuard = Task.CurrentStackGuard).TryBeginInliningScope())
			{
				return false;
			}
			bool flag = false;
			try
			{
				task.FireTaskScheduledIfNeeded(this);
				flag = this.TryExecuteTaskInline(task, taskWasPreviouslyQueued);
			}
			finally
			{
				currentStackGuard.EndInliningScope();
			}
			if (flag && !task.IsDelegateInvoked && !task.IsCanceled)
			{
				throw new InvalidOperationException(Environment.GetResourceString("The TryExecuteTaskInline call to the underlying scheduler succeeded, but the task body was not invoked."));
			}
			return flag;
		}

		// Token: 0x06003BDD RID: 15325 RVA: 0x00015ED5 File Offset: 0x000140D5
		[SecurityCritical]
		protected internal virtual bool TryDequeue(Task task)
		{
			return false;
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x00002194 File Offset: 0x00000394
		internal virtual void NotifyWorkItemProgress()
		{
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06003BDF RID: 15327 RVA: 0x00003B29 File Offset: 0x00001D29
		internal virtual bool RequiresAtomicStartTransition
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003BE0 RID: 15328 RVA: 0x000D8A20 File Offset: 0x000D6C20
		[SecurityCritical]
		internal void InternalQueueTask(Task task)
		{
			task.FireTaskScheduledIfNeeded(this);
			this.QueueTask(task);
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x000D8A31 File Offset: 0x000D6C31
		protected TaskScheduler()
		{
			if (Debugger.IsAttached)
			{
				this.AddToActiveTaskSchedulers();
			}
		}

		// Token: 0x06003BE2 RID: 15330 RVA: 0x000D8A48 File Offset: 0x000D6C48
		private void AddToActiveTaskSchedulers()
		{
			ConditionalWeakTable<TaskScheduler, object> conditionalWeakTable = TaskScheduler.s_activeTaskSchedulers;
			if (conditionalWeakTable == null)
			{
				Interlocked.CompareExchange<ConditionalWeakTable<TaskScheduler, object>>(ref TaskScheduler.s_activeTaskSchedulers, new ConditionalWeakTable<TaskScheduler, object>(), null);
				conditionalWeakTable = TaskScheduler.s_activeTaskSchedulers;
			}
			conditionalWeakTable.Add(this, null);
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x000D8A7D File Offset: 0x000D6C7D
		public static TaskScheduler Default
		{
			get
			{
				return TaskScheduler.s_defaultTaskScheduler;
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06003BE4 RID: 15332 RVA: 0x000D8A84 File Offset: 0x000D6C84
		public static TaskScheduler Current
		{
			get
			{
				return TaskScheduler.InternalCurrent ?? TaskScheduler.Default;
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x000D8A94 File Offset: 0x000D6C94
		internal static bool IsDefault
		{
			get
			{
				return TaskScheduler.Current == TaskScheduler.Default;
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06003BE6 RID: 15334 RVA: 0x000D8AA4 File Offset: 0x000D6CA4
		internal static TaskScheduler InternalCurrent
		{
			get
			{
				Task internalCurrent = Task.InternalCurrent;
				if (internalCurrent == null || (internalCurrent.CreationOptions & TaskCreationOptions.HideScheduler) != TaskCreationOptions.None)
				{
					return null;
				}
				return internalCurrent.ExecutingTaskScheduler;
			}
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x000D8ACD File Offset: 0x000D6CCD
		public static TaskScheduler FromCurrentSynchronizationContext()
		{
			return new SynchronizationContextTaskScheduler();
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06003BE8 RID: 15336 RVA: 0x000D8AD4 File Offset: 0x000D6CD4
		public int Id
		{
			get
			{
				if (this.m_taskSchedulerId == 0)
				{
					int num;
					do
					{
						num = Interlocked.Increment(ref TaskScheduler.s_taskSchedulerIdCounter);
					}
					while (num == 0);
					Interlocked.CompareExchange(ref this.m_taskSchedulerId, num, 0);
				}
				return this.m_taskSchedulerId;
			}
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x000D8B11 File Offset: 0x000D6D11
		[SecurityCritical]
		protected bool TryExecuteTask(Task task)
		{
			if (task.ExecutingTaskScheduler != this)
			{
				throw new InvalidOperationException(Environment.GetResourceString("ExecuteTask may not be called for a task which was previously queued to a different TaskScheduler."));
			}
			return task.ExecuteEntry(true);
		}

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06003BEA RID: 15338 RVA: 0x000D8B34 File Offset: 0x000D6D34
		// (remove) Token: 0x06003BEB RID: 15339 RVA: 0x000D8B8C File Offset: 0x000D6D8C
		public static event EventHandler<UnobservedTaskExceptionEventArgs> UnobservedTaskException
		{
			[SecurityCritical]
			add
			{
				if (value != null)
				{
					RuntimeHelpers.PrepareContractedDelegate(value);
					object unobservedTaskExceptionLockObject = TaskScheduler._unobservedTaskExceptionLockObject;
					lock (unobservedTaskExceptionLockObject)
					{
						TaskScheduler._unobservedTaskException = (EventHandler<UnobservedTaskExceptionEventArgs>)Delegate.Combine(TaskScheduler._unobservedTaskException, value);
					}
				}
			}
			[SecurityCritical]
			remove
			{
				object unobservedTaskExceptionLockObject = TaskScheduler._unobservedTaskExceptionLockObject;
				lock (unobservedTaskExceptionLockObject)
				{
					TaskScheduler._unobservedTaskException = (EventHandler<UnobservedTaskExceptionEventArgs>)Delegate.Remove(TaskScheduler._unobservedTaskException, value);
				}
			}
		}

		// Token: 0x06003BEC RID: 15340 RVA: 0x000D8BDC File Offset: 0x000D6DDC
		internal static void PublishUnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs ueea)
		{
			object unobservedTaskExceptionLockObject = TaskScheduler._unobservedTaskExceptionLockObject;
			lock (unobservedTaskExceptionLockObject)
			{
				EventHandler<UnobservedTaskExceptionEventArgs> unobservedTaskException = TaskScheduler._unobservedTaskException;
				if (unobservedTaskException != null)
				{
					unobservedTaskException(sender, ueea);
				}
			}
		}

		// Token: 0x06003BED RID: 15341 RVA: 0x000D8C28 File Offset: 0x000D6E28
		[SecurityCritical]
		internal Task[] GetScheduledTasksForDebugger()
		{
			IEnumerable<Task> scheduledTasks = this.GetScheduledTasks();
			if (scheduledTasks == null)
			{
				return null;
			}
			Task[] array = scheduledTasks as Task[];
			if (array == null)
			{
				array = new List<Task>(scheduledTasks).ToArray();
			}
			Task[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				int id = array2[i].Id;
			}
			return array;
		}

		// Token: 0x06003BEE RID: 15342 RVA: 0x000D8C74 File Offset: 0x000D6E74
		[SecurityCritical]
		internal static TaskScheduler[] GetTaskSchedulersForDebugger()
		{
			if (TaskScheduler.s_activeTaskSchedulers == null)
			{
				return new TaskScheduler[] { TaskScheduler.s_defaultTaskScheduler };
			}
			ICollection<TaskScheduler> keys = TaskScheduler.s_activeTaskSchedulers.Keys;
			if (!keys.Contains(TaskScheduler.s_defaultTaskScheduler))
			{
				keys.Add(TaskScheduler.s_defaultTaskScheduler);
			}
			TaskScheduler[] array = new TaskScheduler[keys.Count];
			keys.CopyTo(array, 0);
			TaskScheduler[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				int id = array2[i].Id;
			}
			return array;
		}

		// Token: 0x04001F0F RID: 7951
		private static ConditionalWeakTable<TaskScheduler, object> s_activeTaskSchedulers;

		// Token: 0x04001F10 RID: 7952
		private static readonly TaskScheduler s_defaultTaskScheduler = new ThreadPoolTaskScheduler();

		// Token: 0x04001F11 RID: 7953
		internal static int s_taskSchedulerIdCounter;

		// Token: 0x04001F12 RID: 7954
		private volatile int m_taskSchedulerId;

		// Token: 0x04001F13 RID: 7955
		private static EventHandler<UnobservedTaskExceptionEventArgs> _unobservedTaskException;

		// Token: 0x04001F14 RID: 7956
		private static readonly object _unobservedTaskExceptionLockObject = new object();

		// Token: 0x0200051F RID: 1311
		internal sealed class SystemThreadingTasks_TaskSchedulerDebugView
		{
			// Token: 0x06003BF0 RID: 15344 RVA: 0x000D8CFE File Offset: 0x000D6EFE
			public SystemThreadingTasks_TaskSchedulerDebugView(TaskScheduler scheduler)
			{
				this.m_taskScheduler = scheduler;
			}

			// Token: 0x170009CB RID: 2507
			// (get) Token: 0x06003BF1 RID: 15345 RVA: 0x000D8D0D File Offset: 0x000D6F0D
			public int Id
			{
				get
				{
					return this.m_taskScheduler.Id;
				}
			}

			// Token: 0x170009CC RID: 2508
			// (get) Token: 0x06003BF2 RID: 15346 RVA: 0x000D8D1A File Offset: 0x000D6F1A
			public IEnumerable<Task> ScheduledTasks
			{
				[SecurityCritical]
				get
				{
					return this.m_taskScheduler.GetScheduledTasks();
				}
			}

			// Token: 0x04001F15 RID: 7957
			private readonly TaskScheduler m_taskScheduler;
		}
	}
}
