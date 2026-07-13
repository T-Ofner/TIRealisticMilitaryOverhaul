using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System
{
	// Token: 0x020001B4 RID: 436
	[ComVisible(true)]
	[Serializable]
	public class RankException : SystemException
	{
		// Token: 0x0600121E RID: 4638 RVA: 0x00049E61 File Offset: 0x00048061
		public RankException()
			: base(Environment.GetResourceString("Attempted to operate on an array with the incorrect number of dimensions."))
		{
			base.SetErrorCode(-2146233065);
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x00049E7E File Offset: 0x0004807E
		public RankException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233065);
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00049E92 File Offset: 0x00048092
		public RankException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146233065);
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected RankException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
