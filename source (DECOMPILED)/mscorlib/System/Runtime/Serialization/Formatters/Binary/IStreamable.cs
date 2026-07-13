using System;
using System.Security;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000707 RID: 1799
	internal interface IStreamable
	{
		// Token: 0x06004B67 RID: 19303
		[SecurityCritical]
		void Read(__BinaryParser input);

		// Token: 0x06004B68 RID: 19304
		void Write(__BinaryWriter sout);
	}
}
