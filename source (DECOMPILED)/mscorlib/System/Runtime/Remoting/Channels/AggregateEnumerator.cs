using System;
using System.Collections;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000792 RID: 1938
	internal class AggregateEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x06004F68 RID: 20328 RVA: 0x0011DEA2 File Offset: 0x0011C0A2
		public AggregateEnumerator(IDictionary[] dics)
		{
			this.dictionaries = dics;
			this.Reset();
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06004F69 RID: 20329 RVA: 0x0011DEB7 File Offset: 0x0011C0B7
		public DictionaryEntry Entry
		{
			get
			{
				return this.currente.Entry;
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06004F6A RID: 20330 RVA: 0x0011DEC4 File Offset: 0x0011C0C4
		public object Key
		{
			get
			{
				return this.currente.Key;
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06004F6B RID: 20331 RVA: 0x0011DED1 File Offset: 0x0011C0D1
		public object Value
		{
			get
			{
				return this.currente.Value;
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06004F6C RID: 20332 RVA: 0x0011DEDE File Offset: 0x0011C0DE
		public object Current
		{
			get
			{
				return this.currente.Current;
			}
		}

		// Token: 0x06004F6D RID: 20333 RVA: 0x0011DEEC File Offset: 0x0011C0EC
		public bool MoveNext()
		{
			if (this.pos >= this.dictionaries.Length)
			{
				return false;
			}
			if (this.currente.MoveNext())
			{
				return true;
			}
			this.pos++;
			if (this.pos >= this.dictionaries.Length)
			{
				return false;
			}
			this.currente = this.dictionaries[this.pos].GetEnumerator();
			return this.MoveNext();
		}

		// Token: 0x06004F6E RID: 20334 RVA: 0x0011DF58 File Offset: 0x0011C158
		public void Reset()
		{
			this.pos = 0;
			if (this.dictionaries.Length != 0)
			{
				this.currente = this.dictionaries[0].GetEnumerator();
			}
		}

		// Token: 0x04002A43 RID: 10819
		private IDictionary[] dictionaries;

		// Token: 0x04002A44 RID: 10820
		private int pos;

		// Token: 0x04002A45 RID: 10821
		private IDictionaryEnumerator currente;
	}
}
