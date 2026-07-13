using System;
using System.Diagnostics;

namespace TMPro
{
	// Token: 0x02000069 RID: 105
	[DebuggerDisplay("Item count = {m_Count}")]
	public struct TMP_TextProcessingStack<T>
	{
		// Token: 0x06000543 RID: 1347 RVA: 0x00023AD6 File Offset: 0x00021CD6
		public TMP_TextProcessingStack(T[] stack)
		{
			this.itemStack = stack;
			this.m_Capacity = stack.Length;
			this.index = 0;
			this.m_RolloverSize = 0;
			this.m_DefaultItem = default(T);
			this.m_Count = 0;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00023B09 File Offset: 0x00021D09
		public TMP_TextProcessingStack(int capacity)
		{
			this.itemStack = new T[capacity];
			this.m_Capacity = capacity;
			this.index = 0;
			this.m_RolloverSize = 0;
			this.m_DefaultItem = default(T);
			this.m_Count = 0;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00023B3F File Offset: 0x00021D3F
		public TMP_TextProcessingStack(int capacity, int rolloverSize)
		{
			this.itemStack = new T[capacity];
			this.m_Capacity = capacity;
			this.index = 0;
			this.m_RolloverSize = rolloverSize;
			this.m_DefaultItem = default(T);
			this.m_Count = 0;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00023B75 File Offset: 0x00021D75
		public int Count
		{
			get
			{
				return this.m_Count;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00023B7D File Offset: 0x00021D7D
		public T current
		{
			get
			{
				if (this.index > 0)
				{
					return this.itemStack[this.index - 1];
				}
				return this.itemStack[0];
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x00023BA8 File Offset: 0x00021DA8
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x00023BB0 File Offset: 0x00021DB0
		public int rolloverSize
		{
			get
			{
				return this.m_RolloverSize;
			}
			set
			{
				this.m_RolloverSize = value;
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00023BBC File Offset: 0x00021DBC
		internal static void SetDefault(TMP_TextProcessingStack<T>[] stack, T item)
		{
			for (int i = 0; i < stack.Length; i++)
			{
				stack[i].SetDefault(item);
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00023BE4 File Offset: 0x00021DE4
		public void Clear()
		{
			this.index = 0;
			this.m_Count = 0;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00023BF4 File Offset: 0x00021DF4
		public void SetDefault(T item)
		{
			if (this.itemStack == null)
			{
				this.m_Capacity = 4;
				this.itemStack = new T[this.m_Capacity];
				this.m_DefaultItem = default(T);
			}
			this.itemStack[0] = item;
			this.index = 1;
			this.m_Count = 1;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00023C48 File Offset: 0x00021E48
		public void Add(T item)
		{
			if (this.index < this.itemStack.Length)
			{
				this.itemStack[this.index] = item;
				this.index++;
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00023C7C File Offset: 0x00021E7C
		public T Remove()
		{
			this.index--;
			this.m_Count--;
			if (this.index <= 0)
			{
				this.m_Count = 0;
				this.index = 1;
				return this.itemStack[0];
			}
			return this.itemStack[this.index - 1];
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00023CDC File Offset: 0x00021EDC
		public void Push(T item)
		{
			if (this.index == this.m_Capacity)
			{
				this.m_Capacity *= 2;
				if (this.m_Capacity == 0)
				{
					this.m_Capacity = 4;
				}
				Array.Resize<T>(ref this.itemStack, this.m_Capacity);
			}
			this.itemStack[this.index] = item;
			if (this.m_RolloverSize == 0)
			{
				this.index++;
				this.m_Count++;
				return;
			}
			this.index = (this.index + 1) % this.m_RolloverSize;
			this.m_Count = ((this.m_Count < this.m_RolloverSize) ? (this.m_Count + 1) : this.m_RolloverSize);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00023D98 File Offset: 0x00021F98
		public T Pop()
		{
			if (this.index == 0 && this.m_RolloverSize == 0)
			{
				return default(T);
			}
			if (this.m_RolloverSize == 0)
			{
				this.index--;
			}
			else
			{
				this.index = (this.index - 1) % this.m_RolloverSize;
				this.index = ((this.index < 0) ? (this.index + this.m_RolloverSize) : this.index);
			}
			T t = this.itemStack[this.index];
			this.itemStack[this.index] = this.m_DefaultItem;
			this.m_Count = ((this.m_Count > 0) ? (this.m_Count - 1) : 0);
			return t;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00023E52 File Offset: 0x00022052
		public T Peek()
		{
			if (this.index == 0)
			{
				return this.m_DefaultItem;
			}
			return this.itemStack[this.index - 1];
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00023E76 File Offset: 0x00022076
		public T CurrentItem()
		{
			if (this.index > 0)
			{
				return this.itemStack[this.index - 1];
			}
			return this.itemStack[0];
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00023EA1 File Offset: 0x000220A1
		public T PreviousItem()
		{
			if (this.index > 1)
			{
				return this.itemStack[this.index - 2];
			}
			return this.itemStack[0];
		}

		// Token: 0x040004C6 RID: 1222
		public T[] itemStack;

		// Token: 0x040004C7 RID: 1223
		public int index;

		// Token: 0x040004C8 RID: 1224
		private T m_DefaultItem;

		// Token: 0x040004C9 RID: 1225
		private int m_Capacity;

		// Token: 0x040004CA RID: 1226
		private int m_RolloverSize;

		// Token: 0x040004CB RID: 1227
		private int m_Count;

		// Token: 0x040004CC RID: 1228
		private const int k_DefaultCapacity = 4;
	}
}
