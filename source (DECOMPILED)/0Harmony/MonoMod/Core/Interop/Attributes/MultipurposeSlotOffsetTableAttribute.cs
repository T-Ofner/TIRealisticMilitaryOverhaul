using System;
using System.Runtime.CompilerServices;

namespace MonoMod.Core.Interop.Attributes
{
	// Token: 0x020005D8 RID: 1496
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	internal sealed class MultipurposeSlotOffsetTableAttribute : Attribute
	{
		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x00063DEC File Offset: 0x00061FEC
		public int Bits { get; }

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001F5D RID: 8029 RVA: 0x00063DF4 File Offset: 0x00061FF4
		public Type HelperType { get; }

		// Token: 0x06001F5E RID: 8030 RVA: 0x00063DFC File Offset: 0x00061FFC
		public MultipurposeSlotOffsetTableAttribute(int bits, Type helperType)
		{
			this.Bits = bits;
			this.HelperType = helperType;
		}
	}
}
