using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x020002E2 RID: 738
	[ComVisible(true)]
	[Serializable]
	public class InvalidFilterCriteriaException : ApplicationException
	{
		// Token: 0x0600205E RID: 8286 RVA: 0x0007E337 File Offset: 0x0007C537
		public InvalidFilterCriteriaException()
			: base(Environment.GetResourceString("Specified filter criteria was invalid."))
		{
			base.SetErrorCode(-2146232831);
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x0007E354 File Offset: 0x0007C554
		public InvalidFilterCriteriaException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146232831);
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x0007E368 File Offset: 0x0007C568
		public InvalidFilterCriteriaException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146232831);
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x0007E37D File Offset: 0x0007C57D
		protected InvalidFilterCriteriaException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
