using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography
{
	// Token: 0x02000669 RID: 1641
	[ComVisible(true)]
	public interface ICryptoTransform : IDisposable
	{
		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x0600468D RID: 18061
		int InputBlockSize { get; }

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x0600468E RID: 18062
		int OutputBlockSize { get; }

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x0600468F RID: 18063
		bool CanTransformMultipleBlocks { get; }

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x06004690 RID: 18064
		bool CanReuseTransform { get; }

		// Token: 0x06004691 RID: 18065
		int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset);

		// Token: 0x06004692 RID: 18066
		byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount);
	}
}
