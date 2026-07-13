using System;

namespace System.Collections
{
	// Token: 0x020009AA RID: 2474
	[Serializable]
	public struct DictionaryEntry
	{
		// Token: 0x06005AA6 RID: 23206 RVA: 0x0012CBDB File Offset: 0x0012ADDB
		public DictionaryEntry(object key, object value)
		{
			this._key = key;
			this._value = value;
		}

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06005AA7 RID: 23207 RVA: 0x0012CBEB File Offset: 0x0012ADEB
		// (set) Token: 0x06005AA8 RID: 23208 RVA: 0x0012CBF3 File Offset: 0x0012ADF3
		public object Key
		{
			get
			{
				return this._key;
			}
			set
			{
				this._key = value;
			}
		}

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06005AA9 RID: 23209 RVA: 0x0012CBFC File Offset: 0x0012ADFC
		// (set) Token: 0x06005AAA RID: 23210 RVA: 0x0012CC04 File Offset: 0x0012AE04
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06005AAB RID: 23211 RVA: 0x0012CC0D File Offset: 0x0012AE0D
		public void Deconstruct(out object key, out object value)
		{
			key = this.Key;
			value = this.Value;
		}

		// Token: 0x04002EFF RID: 12031
		private object _key;

		// Token: 0x04002F00 RID: 12032
		private object _value;
	}
}
