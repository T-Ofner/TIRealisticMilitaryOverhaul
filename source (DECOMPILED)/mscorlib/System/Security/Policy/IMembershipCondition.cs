using System;
using System.Runtime.InteropServices;

namespace System.Security.Policy
{
	// Token: 0x0200056F RID: 1391
	[ComVisible(true)]
	public interface IMembershipCondition : ISecurityEncodable, ISecurityPolicyEncodable
	{
		// Token: 0x06003E5D RID: 15965
		bool Check(Evidence evidence);

		// Token: 0x06003E5E RID: 15966
		IMembershipCondition Copy();

		// Token: 0x06003E5F RID: 15967
		bool Equals(object obj);

		// Token: 0x06003E60 RID: 15968
		string ToString();
	}
}
