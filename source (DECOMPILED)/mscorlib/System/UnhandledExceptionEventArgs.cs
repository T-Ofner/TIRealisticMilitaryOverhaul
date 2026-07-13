using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020001E7 RID: 487
	[ComVisible(true)]
	[Serializable]
	public class UnhandledExceptionEventArgs : EventArgs
	{
		// Token: 0x06001671 RID: 5745 RVA: 0x00059335 File Offset: 0x00057535
		public UnhandledExceptionEventArgs(object exception, bool isTerminating)
		{
			this._Exception = exception;
			this._IsTerminating = isTerminating;
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06001672 RID: 5746 RVA: 0x0005934B File Offset: 0x0005754B
		public object ExceptionObject
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return this._Exception;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06001673 RID: 5747 RVA: 0x00059353 File Offset: 0x00057553
		public bool IsTerminating
		{
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			get
			{
				return this._IsTerminating;
			}
		}

		// Token: 0x04000BC3 RID: 3011
		private object _Exception;

		// Token: 0x04000BC4 RID: 3012
		private bool _IsTerminating;
	}
}
