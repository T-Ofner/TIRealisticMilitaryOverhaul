using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Security.Cryptography
{
	// Token: 0x0200064F RID: 1615
	[ComVisible(true)]
	[Serializable]
	public class CryptographicUnexpectedOperationException : CryptographicException
	{
		// Token: 0x060045E0 RID: 17888 RVA: 0x000F5629 File Offset: 0x000F3829
		public CryptographicUnexpectedOperationException()
		{
			base.SetErrorCode(-2146233295);
		}

		// Token: 0x060045E1 RID: 17889 RVA: 0x000F563C File Offset: 0x000F383C
		public CryptographicUnexpectedOperationException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233295);
		}

		// Token: 0x060045E2 RID: 17890 RVA: 0x000F5650 File Offset: 0x000F3850
		public CryptographicUnexpectedOperationException(string format, string insert)
			: base(string.Format(CultureInfo.CurrentCulture, format, insert))
		{
			base.SetErrorCode(-2146233295);
		}

		// Token: 0x060045E3 RID: 17891 RVA: 0x000F566F File Offset: 0x000F386F
		public CryptographicUnexpectedOperationException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233295);
		}

		// Token: 0x060045E4 RID: 17892 RVA: 0x000F5684 File Offset: 0x000F3884
		protected CryptographicUnexpectedOperationException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
