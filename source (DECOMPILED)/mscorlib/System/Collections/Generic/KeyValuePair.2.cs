using System;

namespace System.Collections.Generic
{
	// Token: 0x02000A27 RID: 2599
	[Serializable]
	public struct KeyValuePair<TKey, TValue>
	{
		// Token: 0x06005FE4 RID: 24548 RVA: 0x0013BACB File Offset: 0x00139CCB
		public KeyValuePair(TKey key, TValue value)
		{
			this.key = key;
			this.value = value;
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06005FE5 RID: 24549 RVA: 0x0013BADB File Offset: 0x00139CDB
		public TKey Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x17001121 RID: 4385
		// (get) Token: 0x06005FE6 RID: 24550 RVA: 0x0013BAE3 File Offset: 0x00139CE3
		public TValue Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06005FE7 RID: 24551 RVA: 0x0013BAEB File Offset: 0x00139CEB
		public override string ToString()
		{
			return KeyValuePair.PairToString(this.Key, this.Value);
		}

		// Token: 0x06005FE8 RID: 24552 RVA: 0x0013BB08 File Offset: 0x00139D08
		public void Deconstruct(out TKey key, out TValue value)
		{
			key = this.Key;
			value = this.Value;
		}

		// Token: 0x04003059 RID: 12377
		private TKey key;

		// Token: 0x0400305A RID: 12378
		private TValue value;
	}
}
