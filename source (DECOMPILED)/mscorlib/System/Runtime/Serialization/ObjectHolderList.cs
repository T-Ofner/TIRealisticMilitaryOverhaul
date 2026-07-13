using System;

namespace System.Runtime.Serialization
{
	// Token: 0x020006DF RID: 1759
	internal class ObjectHolderList
	{
		// Token: 0x06004A78 RID: 19064 RVA: 0x0010AEC6 File Offset: 0x001090C6
		internal ObjectHolderList()
			: this(8)
		{
		}

		// Token: 0x06004A79 RID: 19065 RVA: 0x0010AECF File Offset: 0x001090CF
		internal ObjectHolderList(int startingSize)
		{
			this.m_count = 0;
			this.m_values = new ObjectHolder[startingSize];
		}

		// Token: 0x06004A7A RID: 19066 RVA: 0x0010AEEC File Offset: 0x001090EC
		internal virtual void Add(ObjectHolder value)
		{
			if (this.m_count == this.m_values.Length)
			{
				this.EnlargeArray();
			}
			ObjectHolder[] values = this.m_values;
			int count = this.m_count;
			this.m_count = count + 1;
			values[count] = value;
		}

		// Token: 0x06004A7B RID: 19067 RVA: 0x0010AF28 File Offset: 0x00109128
		internal ObjectHolderListEnumerator GetFixupEnumerator()
		{
			return new ObjectHolderListEnumerator(this, true);
		}

		// Token: 0x06004A7C RID: 19068 RVA: 0x0010AF34 File Offset: 0x00109134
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
			ObjectHolder[] array = new ObjectHolder[num];
			Array.Copy(this.m_values, array, this.m_count);
			this.m_values = array;
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06004A7D RID: 19069 RVA: 0x0010AF8E File Offset: 0x0010918E
		internal int Version
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06004A7E RID: 19070 RVA: 0x0010AF8E File Offset: 0x0010918E
		internal int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x040026F0 RID: 9968
		internal const int DefaultInitialSize = 8;

		// Token: 0x040026F1 RID: 9969
		internal ObjectHolder[] m_values;

		// Token: 0x040026F2 RID: 9970
		internal int m_count;
	}
}
