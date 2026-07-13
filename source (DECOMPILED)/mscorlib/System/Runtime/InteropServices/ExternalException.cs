using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008DE RID: 2270
	[ComVisible(true)]
	[Serializable]
	public class ExternalException : SystemException
	{
		// Token: 0x06005566 RID: 21862 RVA: 0x0012905F File Offset: 0x0012725F
		public ExternalException()
			: base(Environment.GetResourceString("External component has thrown an exception."))
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06005567 RID: 21863 RVA: 0x0012907C File Offset: 0x0012727C
		public ExternalException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06005568 RID: 21864 RVA: 0x00129090 File Offset: 0x00127290
		public ExternalException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x06005569 RID: 21865 RVA: 0x00047AE8 File Offset: 0x00045CE8
		public ExternalException(string message, int errorCode)
			: base(message)
		{
			base.SetErrorCode(errorCode);
		}

		// Token: 0x0600556A RID: 21866 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected ExternalException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x0600556B RID: 21867 RVA: 0x001290A5 File Offset: 0x001272A5
		public virtual int ErrorCode
		{
			get
			{
				return base.HResult;
			}
		}

		// Token: 0x0600556C RID: 21868 RVA: 0x001290B0 File Offset: 0x001272B0
		public override string ToString()
		{
			string message = this.Message;
			string text = base.GetType().ToString() + " (0x" + base.HResult.ToString("X8", CultureInfo.InvariantCulture) + ")";
			if (!string.IsNullOrEmpty(message))
			{
				text = text + ": " + message;
			}
			Exception innerException = base.InnerException;
			if (innerException != null)
			{
				text = text + " ---> " + innerException.ToString();
			}
			if (this.StackTrace != null)
			{
				text = text + Environment.NewLine + this.StackTrace;
			}
			return text;
		}
	}
}
