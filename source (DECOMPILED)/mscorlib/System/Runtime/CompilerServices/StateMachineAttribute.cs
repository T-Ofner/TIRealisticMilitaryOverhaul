using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000852 RID: 2130
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	[Serializable]
	public class StateMachineAttribute : Attribute
	{
		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x0600540B RID: 21515 RVA: 0x001271D8 File Offset: 0x001253D8
		// (set) Token: 0x0600540C RID: 21516 RVA: 0x001271E0 File Offset: 0x001253E0
		public Type StateMachineType { get; private set; }

		// Token: 0x0600540D RID: 21517 RVA: 0x001271E9 File Offset: 0x001253E9
		public StateMachineAttribute(Type stateMachineType)
		{
			this.StateMachineType = stateMachineType;
		}
	}
}
