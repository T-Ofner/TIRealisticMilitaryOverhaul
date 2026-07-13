using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001C7 RID: 455
	[ComVisible(true)]
	[Serializable]
	public class SystemException : Exception
	{
		// Token: 0x0600142B RID: 5163 RVA: 0x00051CA8 File Offset: 0x0004FEA8
		public SystemException()
			: base(Environment.GetResourceString("System error."))
		{
			base.SetErrorCode(-2146233087);
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x00051CC5 File Offset: 0x0004FEC5
		public SystemException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233087);
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00051CD9 File Offset: 0x0004FED9
		public SystemException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233087);
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x000325DC File Offset: 0x000307DC
		protected SystemException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
