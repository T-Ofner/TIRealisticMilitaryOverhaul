using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Collections.Generic
{
	// Token: 0x02000A57 RID: 2647
	[ComVisible(true)]
	[Serializable]
	public class KeyNotFoundException : SystemException, ISerializable
	{
		// Token: 0x060060FA RID: 24826 RVA: 0x0013EC98 File Offset: 0x0013CE98
		public KeyNotFoundException()
			: base(Environment.GetResourceString("The given key was not present in the dictionary."))
		{
			base.SetErrorCode(-2146232969);
		}

		// Token: 0x060060FB RID: 24827 RVA: 0x0013ECB5 File Offset: 0x0013CEB5
		public KeyNotFoundException(string message)
			: base(message)
		{
			base.SetErrorCode(-2146232969);
		}

		// Token: 0x060060FC RID: 24828 RVA: 0x0013ECC9 File Offset: 0x0013CEC9
		public KeyNotFoundException(string message, Exception innerException)
			: base(message, innerException)
		{
			base.SetErrorCode(-2146232969);
		}

		// Token: 0x060060FD RID: 24829 RVA: 0x00031FC1 File Offset: 0x000301C1
		protected KeyNotFoundException(SerializationInfo info, StreamingContext context)
			: base(info, context)
		{
		}
	}
}
