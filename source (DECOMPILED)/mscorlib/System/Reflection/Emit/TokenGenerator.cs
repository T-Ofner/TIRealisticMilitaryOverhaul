using System;

namespace System.Reflection.Emit
{
	// Token: 0x02000361 RID: 865
	internal interface TokenGenerator
	{
		// Token: 0x060026F6 RID: 9974
		int GetToken(string str);

		// Token: 0x060026F7 RID: 9975
		int GetToken(MemberInfo member, bool create_open_instance);

		// Token: 0x060026F8 RID: 9976
		int GetToken(MethodBase method, Type[] opt_param_types);

		// Token: 0x060026F9 RID: 9977
		int GetToken(SignatureHelper helper);
	}
}
