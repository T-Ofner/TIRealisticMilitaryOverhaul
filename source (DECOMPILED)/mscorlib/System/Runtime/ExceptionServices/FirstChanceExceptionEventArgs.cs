using System;
using System.Runtime.ConstrainedExecution;

namespace System.Runtime.ExceptionServices
{
	// Token: 0x0200082A RID: 2090
	public class FirstChanceExceptionEventArgs : EventArgs
	{
		// Token: 0x06005382 RID: 21378 RVA: 0x00125BDC File Offset: 0x00123DDC
		public FirstChanceExceptionEventArgs(Exception exception)
		{
			this.m_Exception = exception;
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06005383 RID: 21379 RVA: 0x00125BEB File Offset: 0x00123DEB
		public Exception Exception
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return this.m_Exception;
			}
		}

		// Token: 0x04002B6A RID: 11114
		private Exception m_Exception;
	}
}
