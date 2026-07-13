using System;
using System.Reflection;
using System.Security;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000923 RID: 2339
	[ComVisible(true)]
	[Guid("475e398f-8afa-43a7-a3be-f4ef8d6787c9")]
	[ClassInterface(ClassInterfaceType.None)]
	public class RegistrationServices : IRegistrationServices
	{
		// Token: 0x060056DE RID: 22238 RVA: 0x0012ABE5 File Offset: 0x00128DE5
		public virtual Guid GetManagedCategoryGuid()
		{
			return RegistrationServices.guidManagedCategory;
		}

		// Token: 0x060056DF RID: 22239 RVA: 0x0012ABEC File Offset: 0x00128DEC
		[SecurityCritical]
		public virtual string GetProgIdForType(Type type)
		{
			return Marshal.GenerateProgIdForType(type);
		}

		// Token: 0x060056E0 RID: 22240 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityCritical]
		[MonoTODO("implement")]
		public virtual Type[] GetRegistrableTypesInAssembly(Assembly assembly)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056E1 RID: 22241 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityCritical]
		[MonoTODO("implement")]
		public virtual bool RegisterAssembly(Assembly assembly, AssemblyRegistrationFlags flags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056E2 RID: 22242 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("implement")]
		[SecurityCritical]
		public virtual void RegisterTypeForComClients(Type type, ref Guid g)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056E3 RID: 22243 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecuritySafeCritical]
		[MonoTODO("implement")]
		public virtual bool TypeRepresentsComType(Type type)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056E4 RID: 22244 RVA: 0x0002126B File Offset: 0x0001F46B
		[SecurityCritical]
		[MonoTODO("implement")]
		public virtual bool TypeRequiresRegistration(Type type)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056E5 RID: 22245 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("implement")]
		[SecurityCritical]
		public virtual bool UnregisterAssembly(Assembly assembly)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056E6 RID: 22246 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("implement")]
		[ComVisible(false)]
		public virtual int RegisterTypeForComClients(Type type, RegistrationClassContext classContext, RegistrationConnectionType flags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060056E7 RID: 22247 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO("implement")]
		[ComVisible(false)]
		public virtual void UnregisterTypeForComClients(int cookie)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04002DD7 RID: 11735
		private static Guid guidManagedCategory = new Guid("{62C8FE65-4EBB-45e7-B440-6E39B2CDBF29}");
	}
}
