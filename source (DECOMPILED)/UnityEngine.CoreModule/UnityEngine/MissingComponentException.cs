using System;
using System.Runtime.Serialization;

namespace UnityEngine
{
	// Token: 0x020001F8 RID: 504
	[Serializable]
	public class MissingComponentException : SystemException
	{
		// Token: 0x060015C8 RID: 5576 RVA: 0x000233C9 File Offset: 0x000215C9
		public MissingComponentException()
			: base("A Unity Runtime error occurred!")
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x000233E4 File Offset: 0x000215E4
		public MissingComponentException(string message)
			: base(message)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x000233FB File Offset: 0x000215FB
		public MissingComponentException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x00023413 File Offset: 0x00021613
		protected MissingComponentException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x04000768 RID: 1896
		private const int Result = -2147467261;

		// Token: 0x04000769 RID: 1897
		private string unityStackTrace;
	}
}
