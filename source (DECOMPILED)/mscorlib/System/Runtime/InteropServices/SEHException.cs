using System;
using System.Runtime.Serialization;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008F1 RID: 2289
	[ComVisible(true)]
	[Serializable]
	public class SEHException : ExternalException
	{
		// Token: 0x060055B3 RID: 21939 RVA: 0x001295A4 File Offset: 0x001277A4
		public SEHException()
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x060055B4 RID: 21940 RVA: 0x00128DE0 File Offset: 0x00126FE0
		public SEHException(string message)
			: base(message)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x060055B5 RID: 21941 RVA: 0x00128DF4 File Offset: 0x00126FF4
		public SEHException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2147467259);
		}

		// Token: 0x060055B6 RID: 21942 RVA: 0x00128E3F File Offset: 0x0012703F
		protected SEHException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060055B7 RID: 21943 RVA: 0x00015ED5 File Offset: 0x000140D5
		public virtual bool CanResume()
		{
			return false;
		}
	}
}
