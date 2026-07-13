using System;

namespace System.Diagnostics.CodeAnalysis
{
	// Token: 0x02000A8E RID: 2702
	[Conditional("CODE_ANALYSIS")]
	[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = true)]
	public sealed class SuppressMessageAttribute : Attribute
	{
		// Token: 0x06006259 RID: 25177 RVA: 0x0014144D File Offset: 0x0013F64D
		public SuppressMessageAttribute(string category, string checkId)
		{
			this.category = category;
			this.checkId = checkId;
		}

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x0600625A RID: 25178 RVA: 0x00141463 File Offset: 0x0013F663
		public string Category
		{
			get
			{
				return this.category;
			}
		}

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x0600625B RID: 25179 RVA: 0x0014146B File Offset: 0x0013F66B
		public string CheckId
		{
			get
			{
				return this.checkId;
			}
		}

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x0600625C RID: 25180 RVA: 0x00141473 File Offset: 0x0013F673
		// (set) Token: 0x0600625D RID: 25181 RVA: 0x0014147B File Offset: 0x0013F67B
		public string Scope
		{
			get
			{
				return this.scope;
			}
			set
			{
				this.scope = value;
			}
		}

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x0600625E RID: 25182 RVA: 0x00141484 File Offset: 0x0013F684
		// (set) Token: 0x0600625F RID: 25183 RVA: 0x0014148C File Offset: 0x0013F68C
		public string Target
		{
			get
			{
				return this.target;
			}
			set
			{
				this.target = value;
			}
		}

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06006260 RID: 25184 RVA: 0x00141495 File Offset: 0x0013F695
		// (set) Token: 0x06006261 RID: 25185 RVA: 0x0014149D File Offset: 0x0013F69D
		public string MessageId
		{
			get
			{
				return this.messageId;
			}
			set
			{
				this.messageId = value;
			}
		}

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06006262 RID: 25186 RVA: 0x001414A6 File Offset: 0x0013F6A6
		// (set) Token: 0x06006263 RID: 25187 RVA: 0x001414AE File Offset: 0x0013F6AE
		public string Justification
		{
			get
			{
				return this.justification;
			}
			set
			{
				this.justification = value;
			}
		}

		// Token: 0x04003107 RID: 12551
		private string category;

		// Token: 0x04003108 RID: 12552
		private string justification;

		// Token: 0x04003109 RID: 12553
		private string checkId;

		// Token: 0x0400310A RID: 12554
		private string scope;

		// Token: 0x0400310B RID: 12555
		private string target;

		// Token: 0x0400310C RID: 12556
		private string messageId;
	}
}
