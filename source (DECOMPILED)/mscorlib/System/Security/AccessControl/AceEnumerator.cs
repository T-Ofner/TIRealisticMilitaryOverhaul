using System;
using System.Collections;
using Unity;

namespace System.Security.AccessControl
{
	// Token: 0x020005C8 RID: 1480
	public sealed class AceEnumerator : IEnumerator
	{
		// Token: 0x06004179 RID: 16761 RVA: 0x000E8F8F File Offset: 0x000E718F
		internal AceEnumerator(GenericAcl owner)
		{
			this.current = -1;
			base..ctor();
			this.owner = owner;
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x0600417A RID: 16762 RVA: 0x000E8FA5 File Offset: 0x000E71A5
		public GenericAce Current
		{
			get
			{
				if (this.current >= 0)
				{
					return this.owner[this.current];
				}
				return null;
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x0600417B RID: 16763 RVA: 0x000E8FC3 File Offset: 0x000E71C3
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x0600417C RID: 16764 RVA: 0x000E8FCB File Offset: 0x000E71CB
		public bool MoveNext()
		{
			if (this.current + 1 == this.owner.Count)
			{
				return false;
			}
			this.current++;
			return true;
		}

		// Token: 0x0600417D RID: 16765 RVA: 0x000E8FF3 File Offset: 0x000E71F3
		public void Reset()
		{
			this.current = -1;
		}

		// Token: 0x0600417E RID: 16766 RVA: 0x0001FB35 File Offset: 0x0001DD35
		internal AceEnumerator()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04002126 RID: 8486
		private GenericAcl owner;

		// Token: 0x04002127 RID: 8487
		private int current;
	}
}
