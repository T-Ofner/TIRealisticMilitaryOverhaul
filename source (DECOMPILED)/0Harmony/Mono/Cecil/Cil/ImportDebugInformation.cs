using System;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil.Cil
{
	// Token: 0x020002F5 RID: 757
	internal sealed class ImportDebugInformation : DebugInformation
	{
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x0600135A RID: 4954 RVA: 0x0003DE48 File Offset: 0x0003C048
		public bool HasTargets
		{
			get
			{
				return !this.targets.IsNullOrEmpty<ImportTarget>();
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x0003DE58 File Offset: 0x0003C058
		public Collection<ImportTarget> Targets
		{
			get
			{
				if (this.targets == null)
				{
					Interlocked.CompareExchange<Collection<ImportTarget>>(ref this.targets, new Collection<ImportTarget>(), null);
				}
				return this.targets;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x0600135C RID: 4956 RVA: 0x0003DE7A File Offset: 0x0003C07A
		// (set) Token: 0x0600135D RID: 4957 RVA: 0x0003DE82 File Offset: 0x0003C082
		public ImportDebugInformation Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0003DE8B File Offset: 0x0003C08B
		public ImportDebugInformation()
		{
			this.token = new MetadataToken(TokenType.ImportScope);
		}

		// Token: 0x040009A7 RID: 2471
		internal ImportDebugInformation parent;

		// Token: 0x040009A8 RID: 2472
		internal Collection<ImportTarget> targets;
	}
}
