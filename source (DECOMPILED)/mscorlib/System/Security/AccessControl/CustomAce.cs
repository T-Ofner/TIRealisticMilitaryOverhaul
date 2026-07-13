using System;

namespace System.Security.AccessControl
{
	// Token: 0x020005E2 RID: 1506
	public sealed class CustomAce : GenericAce
	{
		// Token: 0x06004222 RID: 16930 RVA: 0x000EA86D File Offset: 0x000E8A6D
		public CustomAce(AceType type, AceFlags flags, byte[] opaque)
			: base(type, flags)
		{
			this.SetOpaque(opaque);
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06004223 RID: 16931 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public override int BinaryLength
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06004224 RID: 16932 RVA: 0x000EA87E File Offset: 0x000E8A7E
		public int OpaqueLength
		{
			get
			{
				return this.opaque.Length;
			}
		}

		// Token: 0x06004225 RID: 16933 RVA: 0x0002126B File Offset: 0x0001F46B
		[MonoTODO]
		public override void GetBinaryForm(byte[] binaryForm, int offset)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004226 RID: 16934 RVA: 0x000EA888 File Offset: 0x000E8A88
		public byte[] GetOpaque()
		{
			return (byte[])this.opaque.Clone();
		}

		// Token: 0x06004227 RID: 16935 RVA: 0x000EA89A File Offset: 0x000E8A9A
		public void SetOpaque(byte[] opaque)
		{
			if (opaque == null)
			{
				this.opaque = null;
				return;
			}
			this.opaque = (byte[])opaque.Clone();
		}

		// Token: 0x06004228 RID: 16936 RVA: 0x00014B5A File Offset: 0x00012D5A
		internal override string GetSddlForm()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400219A RID: 8602
		private byte[] opaque;

		// Token: 0x0400219B RID: 8603
		[MonoTODO]
		public static readonly int MaxOpaqueLength;
	}
}
