using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;

namespace System
{
	// Token: 0x02000127 RID: 295
	[ComVisible(true)]
	[Serializable]
	public class ArgumentNullException : ArgumentException
	{
		// Token: 0x06000A4E RID: 2638 RVA: 0x000329B0 File Offset: 0x00030BB0
		public ArgumentNullException()
			: base(Environment.GetResourceString("Value cannot be null."))
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x000329CD File Offset: 0x00030BCD
		public ArgumentNullException(string paramName)
			: base(Environment.GetResourceString("Value cannot be null."), paramName)
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x000329EB File Offset: 0x00030BEB
		public ArgumentNullException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x00032A00 File Offset: 0x00030C00
		public ArgumentNullException(string paramName, string message)
			: base(message, paramName)
		{
			base.SetErrorCode(-2147467261);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x00032A15 File Offset: 0x00030C15
		[SecurityCritical]
		protected ArgumentNullException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
