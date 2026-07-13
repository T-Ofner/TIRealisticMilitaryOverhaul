using System;

namespace System.Diagnostics.Contracts
{
	// Token: 0x02000A88 RID: 2696
	[Conditional("CONTRACTS_FULL")]
	[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
	public sealed class ContractOptionAttribute : Attribute
	{
		// Token: 0x06006226 RID: 25126 RVA: 0x00140F4A File Offset: 0x0013F14A
		public ContractOptionAttribute(string category, string setting, bool enabled)
		{
			this._category = category;
			this._setting = setting;
			this._enabled = enabled;
		}

		// Token: 0x06006227 RID: 25127 RVA: 0x00140F67 File Offset: 0x0013F167
		public ContractOptionAttribute(string category, string setting, string value)
		{
			this._category = category;
			this._setting = setting;
			this._value = value;
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06006228 RID: 25128 RVA: 0x00140F84 File Offset: 0x0013F184
		public string Category
		{
			get
			{
				return this._category;
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06006229 RID: 25129 RVA: 0x00140F8C File Offset: 0x0013F18C
		public string Setting
		{
			get
			{
				return this._setting;
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x0600622A RID: 25130 RVA: 0x00140F94 File Offset: 0x0013F194
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x0600622B RID: 25131 RVA: 0x00140F9C File Offset: 0x0013F19C
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x040030F1 RID: 12529
		private string _category;

		// Token: 0x040030F2 RID: 12530
		private string _setting;

		// Token: 0x040030F3 RID: 12531
		private bool _enabled;

		// Token: 0x040030F4 RID: 12532
		private string _value;
	}
}
