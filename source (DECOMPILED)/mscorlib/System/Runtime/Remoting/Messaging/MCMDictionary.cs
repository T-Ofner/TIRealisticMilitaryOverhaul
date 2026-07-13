using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000815 RID: 2069
	internal class MCMDictionary : MessageDictionary
	{
		// Token: 0x060052A1 RID: 21153 RVA: 0x00123900 File Offset: 0x00121B00
		public MCMDictionary(IMethodMessage message)
			: base(message)
		{
			base.MethodKeys = MCMDictionary.InternalKeys;
		}

		// Token: 0x04002B19 RID: 11033
		public static string[] InternalKeys = new string[] { "__Uri", "__MethodName", "__TypeName", "__MethodSignature", "__Args", "__CallContext" };
	}
}
