using System;

namespace System.Reflection.Emit
{
	// Token: 0x0200036E RID: 878
	internal class ModuleBuilderTokenGenerator : TokenGenerator
	{
		// Token: 0x06002841 RID: 10305 RVA: 0x0008EB83 File Offset: 0x0008CD83
		public ModuleBuilderTokenGenerator(ModuleBuilder mb)
		{
			this.mb = mb;
		}

		// Token: 0x06002842 RID: 10306 RVA: 0x0008EB92 File Offset: 0x0008CD92
		public int GetToken(string str)
		{
			return this.mb.GetToken(str);
		}

		// Token: 0x06002843 RID: 10307 RVA: 0x0008EBA0 File Offset: 0x0008CDA0
		public int GetToken(MemberInfo member, bool create_open_instance)
		{
			return this.mb.GetToken(member, create_open_instance);
		}

		// Token: 0x06002844 RID: 10308 RVA: 0x0008EBAF File Offset: 0x0008CDAF
		public int GetToken(MethodBase method, Type[] opt_param_types)
		{
			return this.mb.GetToken(method, opt_param_types);
		}

		// Token: 0x06002845 RID: 10309 RVA: 0x0008EBBE File Offset: 0x0008CDBE
		public int GetToken(SignatureHelper helper)
		{
			return this.mb.GetToken(helper);
		}

		// Token: 0x040014A5 RID: 5285
		private ModuleBuilder mb;
	}
}
