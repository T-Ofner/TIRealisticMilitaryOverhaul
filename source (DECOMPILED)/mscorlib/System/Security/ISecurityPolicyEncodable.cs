using System;
using System.Runtime.InteropServices;
using System.Security.Policy;

namespace System.Security
{
	// Token: 0x02000542 RID: 1346
	[ComVisible(true)]
	public interface ISecurityPolicyEncodable
	{
		// Token: 0x06003C88 RID: 15496
		void FromXml(SecurityElement e, PolicyLevel level);

		// Token: 0x06003C89 RID: 15497
		SecurityElement ToXml(PolicyLevel level);
	}
}
