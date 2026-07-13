using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000124 RID: 292
	[ComVisible(true)]
	[Serializable]
	public class ApplicationException : Exception
	{
		// Token: 0x06000A36 RID: 2614 RVA: 0x00032596 File Offset: 0x00030796
		public ApplicationException()
			: base(Environment.GetResourceString("Error in the application."))
		{
			base.SetErrorCode(-2146232832);
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x000325B3 File Offset: 0x000307B3
		public ApplicationException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146232832);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x000325C7 File Offset: 0x000307C7
		public ApplicationException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146232832);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x000325DC File Offset: 0x000307DC
		protected ApplicationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
