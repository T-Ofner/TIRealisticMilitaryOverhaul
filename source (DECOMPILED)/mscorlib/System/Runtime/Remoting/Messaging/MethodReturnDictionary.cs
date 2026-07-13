using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200081B RID: 2075
	internal class MethodReturnDictionary : MessageDictionary
	{
		// Token: 0x060052FF RID: 21247 RVA: 0x00124B98 File Offset: 0x00122D98
		public MethodReturnDictionary(IMethodReturnMessage message)
			: base(message)
		{
			if (message.Exception == null)
			{
				base.MethodKeys = MethodReturnDictionary.InternalReturnKeys;
				return;
			}
			base.MethodKeys = MethodReturnDictionary.InternalExceptionKeys;
		}

		// Token: 0x04002B35 RID: 11061
		public static string[] InternalReturnKeys = new string[] { "__Uri", "__MethodName", "__TypeName", "__MethodSignature", "__OutArgs", "__Return", "__CallContext" };

		// Token: 0x04002B36 RID: 11062
		public static string[] InternalExceptionKeys = new string[] { "__CallContext" };
	}
}
