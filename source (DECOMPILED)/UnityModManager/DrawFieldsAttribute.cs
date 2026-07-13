using System;

namespace UnityModManagerNet
{
	/// <summary>
	/// Specifies which fields to render. By default only with attribute Draw. [0.18.0]
	/// </summary>
	// Token: 0x02000014 RID: 20
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field, AllowMultiple = false)]
	public class DrawFieldsAttribute : Attribute
	{
		// Token: 0x06000075 RID: 117 RVA: 0x00006E68 File Offset: 0x00005068
		public DrawFieldsAttribute(DrawFieldMask Mask)
		{
			this.Mask = Mask;
		}

		// Token: 0x0400004F RID: 79
		public DrawFieldMask Mask;
	}
}
