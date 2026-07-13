using System;
using System.Text;

namespace PavonisInteractive.TerraInvicta
{
	// Token: 0x0200070C RID: 1804
	public struct ResourceValue
	{
		// Token: 0x06002B25 RID: 11045 RVA: 0x000EB206 File Offset: 0x000E9406
		public ResourceValue(FactionResource resource, float value)
		{
			this.resource = resource;
			this.value = value;
		}

		// Token: 0x06002B26 RID: 11046 RVA: 0x000EB216 File Offset: 0x000E9416
		public bool Equality(ResourceValue checkValue)
		{
			return this.resource == checkValue.resource && this.value == checkValue.value;
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x000EB236 File Offset: 0x000E9436
		public override string ToString()
		{
			return new StringBuilder(TIUtilities.InlineResourceStr(this.resource)).Append(TIUtilities.FormatBigOrSmallNumber(this.value, 1, 7, 0, true, false)).ToString();
		}

		// Token: 0x040020D0 RID: 8400
		public FactionResource resource;

		// Token: 0x040020D1 RID: 8401
		public float value;
	}
}
