using System;

namespace UnityModManagerNet
{
	/// <summary>
	/// [0.18.0]
	/// </summary>
	// Token: 0x02000023 RID: 35
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
	public class CopyFieldsAttribute : Attribute
	{
		// Token: 0x0600008F RID: 143 RVA: 0x00007221 File Offset: 0x00005421
		public CopyFieldsAttribute(CopyFieldMask Mask)
		{
			this.Mask = Mask;
		}

		// Token: 0x04000078 RID: 120
		public CopyFieldMask Mask;
	}
}
