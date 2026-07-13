using System;
using System.Reflection;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x0200097E RID: 2430
	[Guid("AFBF15E6-C37C-11d2-B88E-00A0C9B471B8")]
	internal interface IExpando : IReflect
	{
		// Token: 0x060059CD RID: 22989
		FieldInfo AddField(string name);

		// Token: 0x060059CE RID: 22990
		PropertyInfo AddProperty(string name);

		// Token: 0x060059CF RID: 22991
		MethodInfo AddMethod(string name, Delegate method);

		// Token: 0x060059D0 RID: 22992
		void RemoveMember(MemberInfo m);
	}
}
