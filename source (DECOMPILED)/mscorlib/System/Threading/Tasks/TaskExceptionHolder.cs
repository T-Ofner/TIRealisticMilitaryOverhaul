using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.ExceptionServices;
using System.Security;

namespace System.Threading.Tasks
{
	// Token: 0x02000519 RID: 1305
	internal class TaskExceptionHolder
	{
		// Token: 0x06003B65 RID: 15205 RVA: 0x000D73B1 File Offset: 0x000D55B1
		internal TaskExceptionHolder(Task task)
		{
			this.m_task = task;
			TaskExceptionHolder.EnsureADUnloadCallbackRegistered();
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x000D73C5 File Offset: 0x000D55C5
		[SecuritySafeCritical]
		private static bool ShouldFailFastOnUnobservedException()
		{
			return CLRConfig.CheckThrowUnobservedTaskExceptions();
		}

		// Token: 0x06003B67 RID: 15207 RVA: 0x000D73CC File Offset: 0x000D55CC
		private static void EnsureADUnloadCallbackRegistered()
		{
			if (TaskExceptionHolder.s_adUnloadEventHandler == null && Interlocked.CompareExchange<EventHandler>(ref TaskExceptionHolder.s_adUnloadEventHandler, new EventHandler(TaskExceptionHolder.AppDomainUnloadCallback), null) == null)
			{
				AppDomain.CurrentDomain.DomainUnload += TaskExceptionHolder.s_adUnloadEventHandler;
			}
		}

		// Token: 0x06003B68 RID: 15208 RVA: 0x000D7401 File Offset: 0x000D5601
		private static void AppDomainUnloadCallback(object sender, EventArgs e)
		{
			TaskExceptionHolder.s_domainUnloadStarted = true;
		}

		// Token: 0x06003B69 RID: 15209 RVA: 0x000D740C File Offset: 0x000D560C
		protected override void Finalize()
		{
			try
			{
				if (this.m_faultExceptions != null && !this.m_isHandled && !Environment.HasShutdownStarted && !AppDomain.CurrentDomain.IsFinalizingForUnload() && !TaskExceptionHolder.s_domainUnloadStarted)
				{
					foreach (ExceptionDispatchInfo exceptionDispatchInfo in this.m_faultExceptions)
					{
						Exception sourceException = exceptionDispatchInfo.SourceException;
						AggregateException ex = sourceException as AggregateException;
						if (ex != null)
						{
							using (IEnumerator<Exception> enumerator2 = ex.Flatten().InnerExceptions.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									if (enumerator2.Current is ThreadAbortException)
									{
										return;
									}
								}
								continue;
							}
						}
						if (sourceException is ThreadAbortException)
						{
							return;
						}
					}
					AggregateException ex2 = new AggregateException(Environment.GetResourceString("A Task's exception(s) were not observed either by Waiting on the Task or accessing its Exception property. As a result, the unobserved exception was rethrown by the finalizer thread."), this.m_faultExceptions);
					UnobservedTaskExceptionEventArgs e = new UnobservedTaskExceptionEventArgs(ex2);
					TaskScheduler.PublishUnobservedTaskException(this.m_task, e);
					if (TaskExceptionHolder.s_failFastOnUnobservedException && !e.m_observed)
					{
						throw ex2;
					}
				}
			}
			finally
			{
				base.Finalize();
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06003B6A RID: 15210 RVA: 0x000D7574 File Offset: 0x000D5774
		internal bool ContainsFaultList
		{
			get
			{
				return this.m_faultExceptions != null;
			}
		}

		// Token: 0x06003B6B RID: 15211 RVA: 0x000D7581 File Offset: 0x000D5781
		internal void Add(object exceptionObject)
		{
			this.Add(exceptionObject, false);
		}

		// Token: 0x06003B6C RID: 15212 RVA: 0x000D758B File Offset: 0x000D578B
		internal void Add(object exceptionObject, bool representsCancellation)
		{
			if (representsCancellation)
			{
				this.SetCancellationException(exceptionObject);
				return;
			}
			this.AddFaultException(exceptionObject);
		}

		// Token: 0x06003B6D RID: 15213 RVA: 0x000D75A0 File Offset: 0x000D57A0
		private void SetCancellationException(object exceptionObject)
		{
			OperationCanceledException ex = exceptionObject as OperationCanceledException;
			if (ex != null)
			{
				this.m_cancellationException = ExceptionDispatchInfo.Capture(ex);
			}
			else
			{
				ExceptionDispatchInfo exceptionDispatchInfo = exceptionObject as ExceptionDispatchInfo;
				this.m_cancellationException = exceptionDispatchInfo;
			}
			this.MarkAsHandled(false);
		}

		// Token: 0x06003B6E RID: 15214 RVA: 0x000D75DC File Offset: 0x000D57DC
		private void AddFaultException(object exceptionObject)
		{
			List<ExceptionDispatchInfo> list = this.m_faultExceptions;
			if (list == null)
			{
				list = (this.m_faultExceptions = new List<ExceptionDispatchInfo>(1));
			}
			Exception ex = exceptionObject as Exception;
			if (ex != null)
			{
				list.Add(ExceptionDispatchInfo.Capture(ex));
			}
			else
			{
				ExceptionDispatchInfo exceptionDispatchInfo = exceptionObject as ExceptionDispatchInfo;
				if (exceptionDispatchInfo != null)
				{
					list.Add(exceptionDispatchInfo);
				}
				else
				{
					IEnumerable<Exception> enumerable = exceptionObject as IEnumerable<Exception>;
					if (enumerable != null)
					{
						using (IEnumerator<Exception> enumerator = enumerable.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								Exception ex2 = enumerator.Current;
								list.Add(ExceptionDispatchInfo.Capture(ex2));
							}
							goto IL_00B3;
						}
					}
					IEnumerable<ExceptionDispatchInfo> enumerable2 = exceptionObject as IEnumerable<ExceptionDispatchInfo>;
					if (enumerable2 == null)
					{
						throw new ArgumentException(Environment.GetResourceString("(Internal)Expected an Exception or an IEnumerable<Exception>"), "exceptionObject");
					}
					list.AddRange(enumerable2);
				}
			}
			IL_00B3:
			for (int i = 0; i < list.Count; i++)
			{
				Type type = list[i].SourceException.GetType();
				if (type != typeof(ThreadAbortException) && type != typeof(AppDomainUnloadedException))
				{
					this.MarkAsUnhandled();
					return;
				}
				if (i == list.Count - 1)
				{
					this.MarkAsHandled(false);
				}
			}
		}

		// Token: 0x06003B6F RID: 15215 RVA: 0x000D7718 File Offset: 0x000D5918
		private void MarkAsUnhandled()
		{
			if (this.m_isHandled)
			{
				GC.ReRegisterForFinalize(this);
				this.m_isHandled = false;
			}
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x000D7733 File Offset: 0x000D5933
		internal void MarkAsHandled(bool calledFromFinalizer)
		{
			if (!this.m_isHandled)
			{
				if (!calledFromFinalizer)
				{
					GC.SuppressFinalize(this);
				}
				this.m_isHandled = true;
			}
		}

		// Token: 0x06003B71 RID: 15217 RVA: 0x000D7754 File Offset: 0x000D5954
		internal AggregateException CreateExceptionObject(bool calledFromFinalizer, Exception includeThisException)
		{
			List<ExceptionDispatchInfo> faultExceptions = this.m_faultExceptions;
			this.MarkAsHandled(calledFromFinalizer);
			if (includeThisException == null)
			{
				return new AggregateException(faultExceptions);
			}
			Exception[] array = new Exception[faultExceptions.Count + 1];
			for (int i = 0; i < array.Length - 1; i++)
			{
				array[i] = faultExceptions[i].SourceException;
			}
			array[array.Length - 1] = includeThisException;
			return new AggregateException(array);
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x000D77B6 File Offset: 0x000D59B6
		internal ReadOnlyCollection<ExceptionDispatchInfo> GetExceptionDispatchInfos()
		{
			IList<ExceptionDispatchInfo> faultExceptions = this.m_faultExceptions;
			this.MarkAsHandled(false);
			return new ReadOnlyCollection<ExceptionDispatchInfo>(faultExceptions);
		}

		// Token: 0x06003B73 RID: 15219 RVA: 0x000D77CC File Offset: 0x000D59CC
		internal ExceptionDispatchInfo GetCancellationExceptionDispatchInfo()
		{
			return this.m_cancellationException;
		}

		// Token: 0x04001EFE RID: 7934
		private static readonly bool s_failFastOnUnobservedException = TaskExceptionHolder.ShouldFailFastOnUnobservedException();

		// Token: 0x04001EFF RID: 7935
		private static volatile bool s_domainUnloadStarted;

		// Token: 0x04001F00 RID: 7936
		private static volatile EventHandler s_adUnloadEventHandler;

		// Token: 0x04001F01 RID: 7937
		private readonly Task m_task;

		// Token: 0x04001F02 RID: 7938
		private volatile List<ExceptionDispatchInfo> m_faultExceptions;

		// Token: 0x04001F03 RID: 7939
		private ExceptionDispatchInfo m_cancellationException;

		// Token: 0x04001F04 RID: 7940
		private volatile bool m_isHandled;
	}
}
