using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Microsoft.Win32;

namespace System.Security.Cryptography
{
	// Token: 0x0200064E RID: 1614
	[ComVisible(true)]
	[Serializable]
	public class CryptographicException : SystemException
	{
		// Token: 0x060045D9 RID: 17881 RVA: 0x000F5587 File Offset: 0x000F3787
		public CryptographicException()
			: base(Environment.GetResourceString("Error occurred during a cryptographic operation."))
		{
			base.SetErrorCode(-2146233296);
		}

		// Token: 0x060045DA RID: 17882 RVA: 0x000F55A4 File Offset: 0x000F37A4
		public CryptographicException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146233296);
		}

		// Token: 0x060045DB RID: 17883 RVA: 0x000F55B8 File Offset: 0x000F37B8
		public CryptographicException(string format, string insert)
			: base(string.Format(CultureInfo.CurrentCulture, format, insert))
		{
			base.SetErrorCode(-2146233296);
		}

		// Token: 0x060045DC RID: 17884 RVA: 0x000F55D7 File Offset: 0x000F37D7
		public CryptographicException(string message, Exception inner)
			: base(message, inner)
		{
			base.SetErrorCode(-2146233296);
		}

		// Token: 0x060045DD RID: 17885 RVA: 0x000F55EC File Offset: 0x000F37EC
		[SecuritySafeCritical]
		public CryptographicException(int hr)
			: this(Win32Native.GetMessage(hr))
		{
			if (((long)hr & (long)((ulong)(-2147483648))) != (long)((ulong)(-2147483648)))
			{
				hr = (hr & 65535) | -2147024896;
			}
			base.SetErrorCode(hr);
		}

		// Token: 0x060045DE RID: 17886 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected CryptographicException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}

		// Token: 0x060045DF RID: 17887 RVA: 0x000F5621 File Offset: 0x000F3821
		private static void ThrowCryptographicException(int hr)
		{
			throw new CryptographicException(hr);
		}

		// Token: 0x040023E8 RID: 9192
		private const int FORMAT_MESSAGE_IGNORE_INSERTS = 512;

		// Token: 0x040023E9 RID: 9193
		private const int FORMAT_MESSAGE_FROM_SYSTEM = 4096;

		// Token: 0x040023EA RID: 9194
		private const int FORMAT_MESSAGE_ARGUMENT_ARRAY = 8192;
	}
}
