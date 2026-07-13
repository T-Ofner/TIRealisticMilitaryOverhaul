using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Serialization
{
	// Token: 0x020006ED RID: 1773
	[ComVisible(true)]
	[Serializable]
	public class SerializationException : SystemException
	{
		// Token: 0x06004AA8 RID: 19112 RVA: 0x0010B814 File Offset: 0x00109A14
		public SerializationException()
			: base(SerializationException._nullMessage)
		{
			base.SetErrorCode(-2146233076);
		}

		// Token: 0x06004AA9 RID: 19113 RVA: 0x0010B82C File Offset: 0x00109A2C
		public SerializationException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233076);
		}

		// Token: 0x06004AAA RID: 19114 RVA: 0x0010B840 File Offset: 0x00109A40
		public SerializationException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233076);
		}

		// Token: 0x06004AAB RID: 19115 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected SerializationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x04002706 RID: 9990
		private static string _nullMessage = Environment.GetResourceString("Serialization error.");
	}
}
