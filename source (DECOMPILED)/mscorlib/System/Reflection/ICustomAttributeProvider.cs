using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x020002DF RID: 735
	[ComVisible(true)]
	public interface ICustomAttributeProvider
	{
		// Token: 0x0600205A RID: 8282
		object[] GetCustomAttributes(Type attributeType, bool inherit);

		// Token: 0x0600205B RID: 8283
		object[] GetCustomAttributes(bool inherit);

		// Token: 0x0600205C RID: 8284
		bool IsDefined(Type attributeType, bool inherit);
	}
}
