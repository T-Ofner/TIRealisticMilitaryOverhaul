using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020006DD RID: 1757
	[Serializable]
	internal class FixupHolderList
	{
		// Token: 0x06004A6A RID: 19050 RVA: 0x0010AC3B File Offset: 0x00108E3B
		internal FixupHolderList()
			: this(2)
		{
		}

		// Token: 0x06004A6B RID: 19051 RVA: 0x0010AC44 File Offset: 0x00108E44
		internal FixupHolderList(int startingSize)
		{
			this.m_count = 0;
			this.m_values = new FixupHolder[startingSize];
		}

		// Token: 0x06004A6C RID: 19052 RVA: 0x0010AC60 File Offset: 0x00108E60
		internal virtual void Add(long id, object fixupInfo)
		{
			if (this.m_count == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			this.m_values[this.m_count].m_id = id;
			FixupHolder[] values = this.m_values;
			int count = this.m_count;
			this.m_count = count + 1;
			values[count].m_fixupInfo = fixupInfo;
		}

		// Token: 0x06004A6D RID: 19053 RVA: 0x0010ACB4 File Offset: 0x00108EB4
		internal virtual void Add(FixupHolder fixup)
		{
			if (this.m_count == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			FixupHolder[] values = this.m_values;
			int count = this.m_count;
			this.m_count = count + 1;
			values[count] = fixup;
		}

		// Token: 0x06004A6E RID: 19054 RVA: 0x0010ACF0 File Offset: 0x00108EF0
		private void EnlargeArray()
		{
			int num = this.m_values.Length * 2;
			if (num < 0)
			{
				if (num == 2147483647)
				{
					throw new SerializationException(Environment.GetResourceString("The internal array cannot expand to greater than Int32.MaxValue elements."));
				}
				num = int.MaxValue;
			}
			FixupHolder[] array = new FixupHolder[num];
			Array.Copy(this.m_values, array, this.m_count);
			this.m_values = array;
		}

		// Token: 0x040026E8 RID: 9960
		internal const int InitialSize = 2;

		// Token: 0x040026E9 RID: 9961
		internal FixupHolder[] m_values;

		// Token: 0x040026EA RID: 9962
		internal int m_count;
	}
}
