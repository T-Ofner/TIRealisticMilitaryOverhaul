using System;

namespace System.Runtime.CompilerServices
{
	// Token: 0x0200084B RID: 2123
	public interface IAsyncStateMachine
	{
		// Token: 0x060053FB RID: 21499
		void MoveNext();

		// Token: 0x060053FC RID: 21500
		void SetStateMachine(IAsyncStateMachine stateMachine);
	}
}
