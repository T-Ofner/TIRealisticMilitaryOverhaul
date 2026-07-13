using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x02000146 RID: 326
	[ComVisible(true)]
	[Serializable]
	public sealed class DataMisalignedException : SystemException
	{
		// Token: 0x06000CEB RID: 3307 RVA: 0x00037EC2 File Offset: 0x000360C2
		public DataMisalignedException()
			: base(Environment.GetResourceString("A datatype misalignment was detected in a load or store instruction."))
		{
			base.SetErrorCode(-2146233023);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x00037EDF File Offset: 0x000360DF
		public DataMisalignedException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233023);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00037EF3 File Offset: 0x000360F3
		public DataMisalignedException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233023);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x00031FC1 File Offset: 0x000301C1
		internal DataMisalignedException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
