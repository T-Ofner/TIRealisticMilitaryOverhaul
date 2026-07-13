using System;
using System.Runtime.ConstrainedExecution;
using System.Security;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A8B RID: 2699
	public sealed class ContractFailedEventArgs : EventArgs
	{
		// Token: 0x06006246 RID: 25158 RVA: 0x001412E4 File Offset: 0x0013F4E4
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public ContractFailedEventArgs(ContractFailureKind failureKind, string message, string condition, Exception originalException)
		{
			this._failureKind = failureKind;
			this._message = message;
			this._condition = condition;
			this._originalException = originalException;
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x06006247 RID: 25159 RVA: 0x00141309 File Offset: 0x0013F509
		public string Message
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06006248 RID: 25160 RVA: 0x00141311 File Offset: 0x0013F511
		public string Condition
		{
			get
			{
				return this._condition;
			}
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06006249 RID: 25161 RVA: 0x00141319 File Offset: 0x0013F519
		public ContractFailureKind FailureKind
		{
			get
			{
				return this._failureKind;
			}
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x0600624A RID: 25162 RVA: 0x00141321 File Offset: 0x0013F521
		public Exception OriginalException
		{
			get
			{
				return this._originalException;
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x0600624B RID: 25163 RVA: 0x00141329 File Offset: 0x0013F529
		public bool Handled
		{
			get
			{
				return this._handled;
			}
		}

		// Token: 0x0600624C RID: 25164 RVA: 0x00141331 File Offset: 0x0013F531
		[SecurityCritical]
		public void SetHandled()
		{
			this._handled = true;
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x0600624D RID: 25165 RVA: 0x0014133A File Offset: 0x0013F53A
		public bool Unwind
		{
			get
			{
				return this._unwind;
			}
		}

		// Token: 0x0600624E RID: 25166 RVA: 0x00141342 File Offset: 0x0013F542
		[SecurityCritical]
		public void SetUnwind()
		{
			this._unwind = true;
		}

		// Token: 0x040030FD RID: 12541
		private ContractFailureKind _failureKind;

		// Token: 0x040030FE RID: 12542
		private string _message;

		// Token: 0x040030FF RID: 12543
		private string _condition;

		// Token: 0x04003100 RID: 12544
		private Exception _originalException;

		// Token: 0x04003101 RID: 12545
		private bool _handled;

		// Token: 0x04003102 RID: 12546
		private bool _unwind;

		// Token: 0x04003103 RID: 12547
		internal Exception thrownDuringHandler;
	}
}
