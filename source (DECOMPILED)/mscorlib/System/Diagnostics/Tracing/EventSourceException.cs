using System;
using System.Runtime.Serialization;

namespace System.Diagnostics.Tracing
{
	// Token: 0x02000B18 RID: 2840
	[Serializable]
	public class EventSourceException : Exception
	{
		// Token: 0x060065EE RID: 26094 RVA: 0x0014FFA0 File Offset: 0x0014E1A0
		public EventSourceException()
			: base(Environment.GetResourceString("An error occurred when writing to a listener."))
		{
		}

		// Token: 0x060065EF RID: 26095 RVA: 0x00047B84 File Offset: 0x00045D84
		public EventSourceException(string message)
			: base(message)
		{
		}

		// Token: 0x060065F0 RID: 26096 RVA: 0x00047B8D File Offset: 0x00045D8D
		public EventSourceException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x060065F1 RID: 26097 RVA: 0x000325DC File Offset: 0x000307DC
		protected EventSourceException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060065F2 RID: 26098 RVA: 0x0014FFB2 File Offset: 0x0014E1B2
		internal EventSourceException(Exception innerException)
			: base(Environment.GetResourceString("An error occurred when writing to a listener."), innerException)
		{
		}
	}
}
