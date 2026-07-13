using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000744 RID: 1860
	internal sealed class NameInfo
	{
		// Token: 0x06004D1F RID: 19743 RVA: 0x00002111 File Offset: 0x00000311
		internal NameInfo()
		{
		}

		// Token: 0x06004D20 RID: 19744 RVA: 0x00116AE0 File Offset: 0x00114CE0
		internal void Init()
		{
			this.NIFullName = null;
			this.NIobjectId = 0L;
			this.NIassemId = 0L;
			this.NIprimitiveTypeEnum = InternalPrimitiveTypeE.Invalid;
			this.NItype = null;
			this.NIisSealed = false;
			this.NItransmitTypeOnObject = false;
			this.NItransmitTypeOnMember = false;
			this.NIisParentTypeOnObject = false;
			this.NIisArray = false;
			this.NIisArrayItem = false;
			this.NIarrayEnum = InternalArrayTypeE.Empty;
			this.NIsealedStatusChecked = false;
		}

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06004D21 RID: 19745 RVA: 0x00116B4A File Offset: 0x00114D4A
		public bool IsSealed
		{
			get
			{
				if (!this.NIsealedStatusChecked)
				{
					this.NIisSealed = this.NItype.IsSealed;
					this.NIsealedStatusChecked = true;
				}
				return this.NIisSealed;
			}
		}

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x06004D22 RID: 19746 RVA: 0x00116B72 File Offset: 0x00114D72
		// (set) Token: 0x06004D23 RID: 19747 RVA: 0x00116B93 File Offset: 0x00114D93
		public string NIname
		{
			get
			{
				if (this.NIFullName == null)
				{
					this.NIFullName = this.NItype.FullName;
				}
				return this.NIFullName;
			}
			set
			{
				this.NIFullName = value;
			}
		}

		// Token: 0x04002972 RID: 10610
		internal string NIFullName;

		// Token: 0x04002973 RID: 10611
		internal long NIobjectId;

		// Token: 0x04002974 RID: 10612
		internal long NIassemId;

		// Token: 0x04002975 RID: 10613
		internal InternalPrimitiveTypeE NIprimitiveTypeEnum;

		// Token: 0x04002976 RID: 10614
		internal Type NItype;

		// Token: 0x04002977 RID: 10615
		internal bool NIisSealed;

		// Token: 0x04002978 RID: 10616
		internal bool NIisArray;

		// Token: 0x04002979 RID: 10617
		internal bool NIisArrayItem;

		// Token: 0x0400297A RID: 10618
		internal bool NItransmitTypeOnObject;

		// Token: 0x0400297B RID: 10619
		internal bool NItransmitTypeOnMember;

		// Token: 0x0400297C RID: 10620
		internal bool NIisParentTypeOnObject;

		// Token: 0x0400297D RID: 10621
		internal InternalArrayTypeE NIarrayEnum;

		// Token: 0x0400297E RID: 10622
		private bool NIsealedStatusChecked;
	}
}
