using System;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x02000541 RID: 1345
	[ComVisible(true)]
	public interface ISecurityEncodable
	{
		// Token: 0x06003C86 RID: 15494
		void FromXml(SecurityElement e);

		// Token: 0x06003C87 RID: 15495
		SecurityElement ToXml();
	}
}
