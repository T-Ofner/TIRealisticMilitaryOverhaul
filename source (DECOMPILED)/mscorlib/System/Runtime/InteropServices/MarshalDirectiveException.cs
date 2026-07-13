using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008EA RID: 2282
	[ComVisible(true)]
	[Serializable]
	public class MarshalDirectiveException : SystemException
	{
		// Token: 0x0600558A RID: 21898 RVA: 0x001291EF File Offset: 0x001273EF
		public MarshalDirectiveException()
			: base(Environment.GetResourceString("Marshaling directives are invalid."))
		{
			base.SetErrorCode(-2146233035);
		}

		// Token: 0x0600558B RID: 21899 RVA: 0x0012920C File Offset: 0x0012740C
		public MarshalDirectiveException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233035);
		}

		// Token: 0x0600558C RID: 21900 RVA: 0x00129220 File Offset: 0x00127420
		public MarshalDirectiveException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233035);
		}

		// Token: 0x0600558D RID: 21901 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected MarshalDirectiveException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
