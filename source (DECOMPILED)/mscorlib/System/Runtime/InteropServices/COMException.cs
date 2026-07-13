using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security;
using Microsoft.Win32;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008D8 RID: 2264
	[ComVisible(true)]
	[Serializable]
	public class COMException : ExternalException
	{
		// Token: 0x06005549 RID: 21833 RVA: 0x00128DC3 File Offset: 0x00126FC3
		public COMException()
			: base(Environment.GetResourceString("Error HRESULT E_FAIL has been returned from a call to a COM component."))
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x0600554A RID: 21834 RVA: 0x00128DE0 File Offset: 0x00126FE0
		public COMException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x0600554B RID: 21835 RVA: 0x00128DF4 File Offset: 0x00126FF4
		public COMException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x0600554C RID: 21836 RVA: 0x00128E09 File Offset: 0x00127009
		public COMException(string message, int errorCode)
			: base(message)
		{
			base.SetErrorCode(errorCode);
		}

		// Token: 0x0600554D RID: 21837 RVA: 0x00128E19 File Offset: 0x00127019
		[SecuritySafeCritical]
		internal COMException(int hresult)
			: base(Win32Native.GetMessage(hresult))
		{
			base.SetErrorCode(hresult);
		}

		// Token: 0x0600554E RID: 21838 RVA: 0x00128E2E File Offset: 0x0012702E
		internal COMException(string message, int hresult, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(hresult);
		}

		// Token: 0x0600554F RID: 21839 RVA: 0x00128E3F File Offset: 0x0012703F
		protected COMException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x06005550 RID: 21840 RVA: 0x00128E4C File Offset: 0x0012704C
		public override string ToString()
		{
			string message = this.Message;
			string text = base.GetType().ToString() + " (0x" + base.HResult.ToString("X8", CultureInfo.InvariantCulture) + ")";
			if (message != null && message.Length > 0)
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
