using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E6 RID: 2278
	[ComVisible(true)]
	[Serializable]
	public class InvalidOleVariantTypeException : SystemException
	{
		// Token: 0x0600557E RID: 21886 RVA: 0x001291A9 File Offset: 0x001273A9
		public InvalidOleVariantTypeException()
			: base(Environment.GetResourceString("Specified OLE variant was invalid."))
		{
			base.SetErrorCode(-2146233039);
		}

		// Token: 0x0600557F RID: 21887 RVA: 0x001291C6 File Offset: 0x001273C6
		public InvalidOleVariantTypeException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233039);
		}

		// Token: 0x06005580 RID: 21888 RVA: 0x001291DA File Offset: 0x001273DA
		public InvalidOleVariantTypeException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233039);
		}

		// Token: 0x06005581 RID: 21889 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected InvalidOleVariantTypeException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
