using System;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002F9 RID: 761
	internal sealed class BinaryCustomDebugInformation : CustomDebugInformation
	{
		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x0003DECA File Offset: 0x0003C0CA
		// (set) Token: 0x06001365 RID: 4965 RVA: 0x0003DED2 File Offset: 0x0003C0D2
		public byte[] Data
		{
			get
			{
				return this.data;
			}
			set
			{
				this.data = value;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x0001908C File Offset: 0x0001728C
		public override CustomDebugInformationKind Kind
		{
			get
			{
				return CustomDebugInformationKind.Binary;
			}
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0003DEDB File Offset: 0x0003C0DB
		public BinaryCustomDebugInformation(Guid identifier, byte[] data)
			: base(identifier)
		{
			this.data = data;
		}

		// Token: 0x040009B2 RID: 2482
		private byte[] data;
	}
}
