using System;
using System.Runtime.Serialization;

namespace UnityEngine
{
	// Token: 0x020001F9 RID: 505
	[Serializable]
	public class UnassignedReferenceException : SystemException
	{
		// Token: 0x060015CC RID: 5580 RVA: 0x000233C9 File Offset: 0x000215C9
		public UnassignedReferenceException()
			: base("A Unity Runtime error occurred!")
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x000233E4 File Offset: 0x000215E4
		public UnassignedReferenceException(string message)
			: base(message)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x000233FB File Offset: 0x000215FB
		public UnassignedReferenceException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.HResult = -2147467261;
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x00023413 File Offset: 0x00021613
		protected UnassignedReferenceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x0400076A RID: 1898
		private const int Result = -2147467261;

		// Token: 0x0400076B RID: 1899
		private string unityStackTrace;
	}
}
