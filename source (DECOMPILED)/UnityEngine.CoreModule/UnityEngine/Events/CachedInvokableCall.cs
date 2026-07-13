using System;
using System.Reflection;

namespace UnityEngine.Events
{
	// Token: 0x02000297 RID: 663
	internal class CachedInvokableCall<T> : InvokableCall<T>
	{
		// Token: 0x06001B76 RID: 7030 RVA: 0x0002C0D0 File Offset: 0x0002A2D0
		public CachedInvokableCall(Object target, MethodInfo theFunction, T argument)
			: base(target, theFunction)
		{
			this.m_Arg1 = argument;
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x0002C0E3 File Offset: 0x0002A2E3
		public override void Invoke(object[] args)
		{
			base.Invoke(this.m_Arg1);
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x0002C0E3 File Offset: 0x0002A2E3
		public override void Invoke(T arg0)
		{
			base.Invoke(this.m_Arg1);
		}

		// Token: 0x040008F0 RID: 2288
		private readonly T m_Arg1;
	}
}
