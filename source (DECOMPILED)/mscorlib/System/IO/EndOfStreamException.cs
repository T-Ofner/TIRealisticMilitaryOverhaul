using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.IO
{
	// Token: 0x02000391 RID: 913
	[ComVisible(true)]
	[Serializable]
	public class EndOfStreamException : IOException
	{
		// Token: 0x06002A85 RID: 10885 RVA: 0x00098334 File Offset: 0x00096534
		public EndOfStreamException()
			: base(Environment.GetResourceString("Attempted to read past the end of the stream."))
		{
			base.SetErrorCode(-2147024858);
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x00098351 File Offset: 0x00096551
		public EndOfStreamException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147024858);
		}

		// Token: 0x06002A87 RID: 10887 RVA: 0x00098365 File Offset: 0x00096565
		public EndOfStreamException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147024858);
		}

		// Token: 0x06002A88 RID: 10888 RVA: 0x0009830D File Offset: 0x0009650D
		protected EndOfStreamException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
