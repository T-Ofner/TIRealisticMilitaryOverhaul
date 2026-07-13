using System;

namespace FullSerializer
{
	// Token: 0x02000469 RID: 1129
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
	public sealed class fsPropertyAttribute : Attribute
	{
		// Token: 0x060017DA RID: 6106 RVA: 0x0007BDBC File Offset: 0x00079FBC
		public fsPropertyAttribute()
			: this(string.Empty)
		{
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x0007BDC9 File Offset: 0x00079FC9
		public fsPropertyAttribute(string name)
		{
			this.Name = name;
		}

		// Token: 0x04001589 RID: 5513
		public string Name;

		// Token: 0x0400158A RID: 5514
		public Type Converter;
	}
}
