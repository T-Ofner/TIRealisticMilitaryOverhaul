using System;
using System.Diagnostics;
using Unity;

namespace System.Runtime.ExceptionServices
{
	// Token: 0x0200082B RID: 2091
	public sealed class ExceptionDispatchInfo
	{
		// Token: 0x06005384 RID: 21380 RVA: 0x00125BF4 File Offset: 0x00123DF4
		private ExceptionDispatchInfo(Exception exception)
		{
			this.m_Exception = exception;
			StackTrace[] captured_traces = exception.captured_traces;
			int num = ((captured_traces == null) ? 0 : captured_traces.Length);
			StackTrace[] array = new StackTrace[num + 1];
			if (num != 0)
			{
				Array.Copy(captured_traces, 0, array, 0, num);
			}
			array[num] = new StackTrace(exception, 0, true);
			this.m_stackTrace = array;
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06005385 RID: 21381 RVA: 0x00125C47 File Offset: 0x00123E47
		internal object BinaryStackTraceArray
		{
			get
			{
				return this.m_stackTrace;
			}
		}

		// Token: 0x06005386 RID: 21382 RVA: 0x00125C4F File Offset: 0x00123E4F
		public static ExceptionDispatchInfo Capture(Exception source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source", Environment.GetResourceString("Object cannot be null."));
			}
			return new ExceptionDispatchInfo(source);
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06005387 RID: 21383 RVA: 0x00125C6F File Offset: 0x00123E6F
		public Exception SourceException
		{
			get
			{
				return this.m_Exception;
			}
		}

		// Token: 0x06005388 RID: 21384 RVA: 0x00125C77 File Offset: 0x00123E77
		public void Throw()
		{
			this.m_Exception.RestoreExceptionDispatchInfo(this);
			throw this.m_Exception;
		}

		// Token: 0x06005389 RID: 21385 RVA: 0x00125C8B File Offset: 0x00123E8B
		public static void Throw(Exception source)
		{
			ExceptionDispatchInfo.Capture(source).Throw();
		}

		// Token: 0x0600538A RID: 21386 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal ExceptionDispatchInfo()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04002B6B RID: 11115
		private Exception m_Exception;

		// Token: 0x04002B6C RID: 11116
		private object m_stackTrace;
	}
}
