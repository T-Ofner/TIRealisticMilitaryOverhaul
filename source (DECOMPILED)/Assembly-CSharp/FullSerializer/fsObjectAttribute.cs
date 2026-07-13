using System;

namespace FullSerializer
{
	// Token: 0x02000467 RID: 1127
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	public sealed class fsObjectAttribute : Attribute
	{
		// Token: 0x060017D1 RID: 6097 RVA: 0x0007BD77 File Offset: 0x00079F77
		public fsObjectAttribute()
		{
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0007BD86 File Offset: 0x00079F86
		public fsObjectAttribute(string versionString, params Type[] previousModels)
		{
			this.VersionString = versionString;
			this.PreviousModels = previousModels;
		}

		// Token: 0x04001584 RID: 5508
		public Type[] PreviousModels;

		// Token: 0x04001585 RID: 5509
		public string VersionString;

		// Token: 0x04001586 RID: 5510
		public fsMemberSerialization MemberSerialization = fsMemberSerialization.Default;

		// Token: 0x04001587 RID: 5511
		public Type Converter;

		// Token: 0x04001588 RID: 5512
		public Type Processor;
	}
}
