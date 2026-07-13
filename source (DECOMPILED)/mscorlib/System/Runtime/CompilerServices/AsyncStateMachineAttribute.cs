using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000845 RID: 2117
	[AttributeUsage(AttributeTargets.Method, Inherited = false, AllowMultiple = false)]
	[Serializable]
	public sealed class AsyncStateMachineAttribute : StateMachineAttribute
	{
		// Token: 0x060053F0 RID: 21488 RVA: 0x001270B0 File Offset: 0x001252B0
		public AsyncStateMachineAttribute(Type stateMachineType)
			: base(stateMachineType)
		{
		}
	}
}
