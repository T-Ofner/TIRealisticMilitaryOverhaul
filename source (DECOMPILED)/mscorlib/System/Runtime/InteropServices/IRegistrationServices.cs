using System;
using System.Reflection;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008E8 RID: 2280
	[ComVisible(true)]
	[Guid("CCBD682C-73A5-4568-B8B0-C7007E11ABA2")]
	public interface IRegistrationServices
	{
		// Token: 0x06005582 RID: 21890
		[SecurityCritical]
		bool RegisterAssembly(Assembly assembly, AssemblyRegistrationFlags flags);

		// Token: 0x06005583 RID: 21891
		[SecurityCritical]
		bool UnregisterAssembly(Assembly assembly);

		// Token: 0x06005584 RID: 21892
		[SecurityCritical]
		Type[] GetRegistrableTypesInAssembly(Assembly assembly);

		// Token: 0x06005585 RID: 21893
		[SecurityCritical]
		string GetProgIdForType(Type type);

		// Token: 0x06005586 RID: 21894
		[SecurityCritical]
		void RegisterTypeForComClients(Type type, ref Guid g);

		// Token: 0x06005587 RID: 21895
		Guid GetManagedCategoryGuid();

		// Token: 0x06005588 RID: 21896
		[SecurityCritical]
		bool TypeRequiresRegistration(Type type);

		// Token: 0x06005589 RID: 21897
		bool TypeRepresentsComType(Type type);
	}
}
