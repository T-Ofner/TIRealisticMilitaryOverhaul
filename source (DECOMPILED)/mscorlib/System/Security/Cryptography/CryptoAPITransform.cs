using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography
{
	// Token: 0x02000697 RID: 1687
	[ComVisible(true)]
	public sealed class CryptoAPITransform : ICryptoTransform, IDisposable
	{
		// Token: 0x06004837 RID: 18487 RVA: 0x00101F7F File Offset: 0x0010017F
		internal CryptoAPITransform()
		{
			this.m_disposed = false;
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06004838 RID: 18488 RVA: 0x00003B29 File Offset: 0x00001D29
		public bool CanReuseTransform
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06004839 RID: 18489 RVA: 0x00003B29 File Offset: 0x00001D29
		public bool CanTransformMultipleBlocks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x0600483A RID: 18490 RVA: 0x00015ED5 File Offset: 0x000140D5
		public int InputBlockSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x0600483B RID: 18491 RVA: 0x00101F8E File Offset: 0x0010018E
		public IntPtr KeyHandle
		{
			[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
			get
			{
				return IntPtr.Zero;
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x0600483C RID: 18492 RVA: 0x00015ED5 File Offset: 0x000140D5
		public int OutputBlockSize
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600483D RID: 18493 RVA: 0x00101F95 File Offset: 0x00100195
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600483E RID: 18494 RVA: 0x00101FA4 File Offset: 0x001001A4
		public void Clear()
		{
			this.Dispose(false);
		}

		// Token: 0x0600483F RID: 18495 RVA: 0x00101FAD File Offset: 0x001001AD
		private void Dispose(bool disposing)
		{
			if (!this.m_disposed)
			{
				this.m_disposed = true;
			}
		}

		// Token: 0x06004840 RID: 18496 RVA: 0x00015ED5 File Offset: 0x000140D5
		[SecuritySafeCritical]
		public int TransformBlock(byte[] inputBuffer, int inputOffset, int inputCount, byte[] outputBuffer, int outputOffset)
		{
			return 0;
		}

		// Token: 0x06004841 RID: 18497 RVA: 0x0000A42E File Offset: 0x0000862E
		[SecuritySafeCritical]
		public byte[] TransformFinalBlock(byte[] inputBuffer, int inputOffset, int inputCount)
		{
			return null;
		}

		// Token: 0x06004842 RID: 18498 RVA: 0x00002194 File Offset: 0x00000394
		[ComVisible(false)]
		public void Reset()
		{
		}

		// Token: 0x04002521 RID: 9505
		private bool m_disposed;
	}
}
