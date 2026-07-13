using System;

namespace System.Reflection.Emit
{
	// Token: 0x02000354 RID: 852
	internal class DynamicMethodTokenGenerator : TokenGenerator
	{
		// Token: 0x060025FC RID: 9724 RVA: 0x000888DB File Offset: 0x00086ADB
		public DynamicMethodTokenGenerator(DynamicMethod m)
		{
			this.m = m;
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x000888EA File Offset: 0x00086AEA
		public int GetToken(string str)
		{
			return this.m.AddRef(str);
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0007ED46 File Offset: 0x0007CF46
		public int GetToken(MethodBase method, Type[] opt_param_types)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x000888EA File Offset: 0x00086AEA
		public int GetToken(MemberInfo member, bool create_open_instance)
		{
			return this.m.AddRef(member);
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x000888EA File Offset: 0x00086AEA
		public int GetToken(SignatureHelper helper)
		{
			return this.m.AddRef(helper);
		}

		// Token: 0x040013F7 RID: 5111
		private DynamicMethod m;
	}
}
