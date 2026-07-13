using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000163 RID: 355
	[ComVisible(true)]
	[Serializable]
	public class FormatException : SystemException
	{
		// Token: 0x06000F3A RID: 3898 RVA: 0x0003EB01 File Offset: 0x0003CD01
		public FormatException()
			: base(Environment.GetResourceString("One of the identified items was in an invalid format."))
		{
			base.SetErrorCode(-2146233033);
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0003EB1E File Offset: 0x0003CD1E
		public FormatException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233033);
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0003EB32 File Offset: 0x0003CD32
		public FormatException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233033);
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected FormatException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
