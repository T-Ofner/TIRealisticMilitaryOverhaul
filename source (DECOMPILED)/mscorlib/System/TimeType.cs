using System;

namespace System
{
	// Token: 0x0200023C RID: 572
	internal class TimeType
	{
		// Token: 0x06001B2F RID: 6959 RVA: 0x00067236 File Offset: 0x00065436
		public TimeType(int offset, bool is_dst, string abbrev)
		{
			this.Offset = offset;
			this.IsDst = is_dst;
			this.Name = abbrev;
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x00067254 File Offset: 0x00065454
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				"offset: ",
				this.Offset,
				"s, is_dst: ",
				this.IsDst.ToString(),
				", zone name: ",
				this.Name
			});
		}

		// Token: 0x04000F3F RID: 3903
		public readonly int Offset;

		// Token: 0x04000F40 RID: 3904
		public readonly bool IsDst;

		// Token: 0x04000F41 RID: 3905
		public string Name;
	}
}
