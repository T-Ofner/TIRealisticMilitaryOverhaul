using System;
using System.Reflection;

namespace System.Runtime.InteropServices.Expando
{
	// Token: 0x02000971 RID: 2417
	[Guid("AFBF15E6-C37C-11d2-B88E-00A0C9B471B8")]
	[ComVisible(true)]
	public interface IExpando : IReflect
	{
		// Token: 0x060059A0 RID: 22944
		FieldInfo AddField(string name);

		// Token: 0x060059A1 RID: 22945
		PropertyInfo AddProperty(string name);

		// Token: 0x060059A2 RID: 22946
		MethodInfo AddMethod(string name, Delegate method);

		// Token: 0x060059A3 RID: 22947
		void RemoveMember(MemberInfo m);
	}
}
