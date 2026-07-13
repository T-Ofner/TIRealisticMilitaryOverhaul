using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata;

namespace System.Runtime.Serialization.Formatters
{
	// Token: 0x02000702 RID: 1794
	[ComVisible(true)]
	[SoapType(Embedded = true)]
	[Serializable]
	public sealed class ServerFault
	{
		// Token: 0x06004B45 RID: 19269 RVA: 0x0010CD1D File Offset: 0x0010AF1D
		internal ServerFault(Exception exception)
		{
			this.exception = exception;
		}

		// Token: 0x06004B46 RID: 19270 RVA: 0x0010CD2C File Offset: 0x0010AF2C
		public ServerFault(string exceptionType, string message, string stackTrace)
		{
			this.exceptionType = exceptionType;
			this.message = message;
			this.stackTrace = stackTrace;
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06004B47 RID: 19271 RVA: 0x0010CD49 File Offset: 0x0010AF49
		// (set) Token: 0x06004B48 RID: 19272 RVA: 0x0010CD51 File Offset: 0x0010AF51
		public string ExceptionType
		{
			get
			{
				return this.exceptionType;
			}
			set
			{
				this.exceptionType = value;
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06004B49 RID: 19273 RVA: 0x0010CD5A File Offset: 0x0010AF5A
		// (set) Token: 0x06004B4A RID: 19274 RVA: 0x0010CD62 File Offset: 0x0010AF62
		public string ExceptionMessage
		{
			get
			{
				return this.message;
			}
			set
			{
				this.message = value;
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06004B4B RID: 19275 RVA: 0x0010CD6B File Offset: 0x0010AF6B
		// (set) Token: 0x06004B4C RID: 19276 RVA: 0x0010CD73 File Offset: 0x0010AF73
		public string StackTrace
		{
			get
			{
				return this.stackTrace;
			}
			set
			{
				this.stackTrace = value;
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06004B4D RID: 19277 RVA: 0x0010CD7C File Offset: 0x0010AF7C
		internal Exception Exception
		{
			get
			{
				return this.exception;
			}
		}

		// Token: 0x04002747 RID: 10055
		private string exceptionType;

		// Token: 0x04002748 RID: 10056
		private string message;

		// Token: 0x04002749 RID: 10057
		private string stackTrace;

		// Token: 0x0400274A RID: 10058
		private Exception exception;
	}
}
