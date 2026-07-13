using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200084E RID: 2126
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	[Serializable]
	public sealed class IteratorStateMachineAttribute : StateMachineAttribute
	{
		// Token: 0x060053FF RID: 21503 RVA: 0x001270B0 File Offset: 0x001252B0
		public IteratorStateMachineAttribute(Type stateMachineType)
			: base(stateMachineType)
		{
		}
	}
}
