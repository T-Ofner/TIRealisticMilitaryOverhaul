using System;

namespace Zenject
{
	// Token: 0x0200017B RID: 379
	public class ValidationMarker
	{
		// Token: 0x060007B0 RID: 1968 RVA: 0x0001484C File Offset: 0x00012A4C
		public ValidationMarker(Type markedType, bool instantiateFailed)
		{
			this.MarkedType = markedType;
			this.InstantiateFailed = instantiateFailed;
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00014862 File Offset: 0x00012A62
		public ValidationMarker(Type markedType)
			: this(markedType, false)
		{
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0001486C File Offset: 0x00012A6C
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00014874 File Offset: 0x00012A74
		public bool InstantiateFailed { get; private set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0001487D File Offset: 0x00012A7D
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x00014885 File Offset: 0x00012A85
		public Type MarkedType { get; private set; }
	}
}
