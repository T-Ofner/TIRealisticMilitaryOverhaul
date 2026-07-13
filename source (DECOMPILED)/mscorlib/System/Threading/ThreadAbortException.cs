using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System.Threading
{
	// Token: 0x02000486 RID: 1158
	[ComVisible(true)]
	[Serializable]
	public sealed class ThreadAbortException : SystemException
	{
		// Token: 0x060036F8 RID: 14072 RVA: 0x000C9096 File Offset: 0x000C7296
		private ThreadAbortException()
			: base(Exception.GetMessageFromNativeResources(Exception.ExceptionMessageKind.ThreadAbort))
		{
			base.SetErrorCode(-2146233040);
		}

		// Token: 0x060036F9 RID: 14073 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal ThreadAbortException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060036FA RID: 14074 RVA: 0x000C90AF File Offset: 0x000C72AF
		public object ExceptionState
		{
			[SecuritySafeCritical]
			get
			{
				return Thread.CurrentThread.AbortReason;
			}
		}
	}
}
