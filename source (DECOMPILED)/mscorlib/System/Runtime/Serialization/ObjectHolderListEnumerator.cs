using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020006E0 RID: 1760
	internal class ObjectHolderListEnumerator
	{
		// Token: 0x06004A7F RID: 19071 RVA: 0x0010AF96 File Offset: 0x00109196
		internal ObjectHolderListEnumerator(ObjectHolderList list, bool isFixupEnumerator)
		{
			this.m_list = list;
			this.m_startingVersion = this.m_list.Version;
			this.m_currPos = -1;
			this.m_isFixupEnumerator = isFixupEnumerator;
		}

		// Token: 0x06004A80 RID: 19072 RVA: 0x0010AFC4 File Offset: 0x001091C4
		internal bool MoveNext()
		{
			if (this.m_isFixupEnumerator)
			{
				int num;
				do
				{
					num = this.m_currPos + 1;
					this.m_currPos = num;
				}
				while (num < this.m_list.Count && this.m_list.m_values[this.m_currPos].CompletelyFixed);
				return this.m_currPos != this.m_list.Count;
			}
			this.m_currPos++;
			return this.m_currPos != this.m_list.Count;
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06004A81 RID: 19073 RVA: 0x0010B04B File Offset: 0x0010924B
		internal ObjectHolder Current
		{
			get
			{
				return this.m_list.m_values[this.m_currPos];
			}
		}

		// Token: 0x040026F3 RID: 9971
		private bool m_isFixupEnumerator;

		// Token: 0x040026F4 RID: 9972
		private ObjectHolderList m_list;

		// Token: 0x040026F5 RID: 9973
		private int m_startingVersion;

		// Token: 0x040026F6 RID: 9974
		private int m_currPos;
	}
}
