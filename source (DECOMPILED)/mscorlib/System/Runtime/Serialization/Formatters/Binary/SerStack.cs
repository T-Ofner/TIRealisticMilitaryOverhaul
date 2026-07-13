using System;
using System.Diagnostics;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200073E RID: 1854
	internal sealed class SerStack
	{
		// Token: 0x06004D00 RID: 19712 RVA: 0x00116422 File Offset: 0x00114622
		internal SerStack()
		{
			this.stackId = "System";
		}

		// Token: 0x06004D01 RID: 19713 RVA: 0x00116448 File Offset: 0x00114648
		internal SerStack(string stackId)
		{
			this.stackId = stackId;
		}

		// Token: 0x06004D02 RID: 19714 RVA: 0x0011646C File Offset: 0x0011466C
		internal void Push(object obj)
		{
			if (this.top == this.objects.Length - 1)
			{
				this.IncreaseCapacity();
			}
			object[] array = this.objects;
			int num = this.top + 1;
			this.top = num;
			array[num] = obj;
		}

		// Token: 0x06004D03 RID: 19715 RVA: 0x001164AC File Offset: 0x001146AC
		internal object Pop()
		{
			if (this.top < 0)
			{
				return null;
			}
			object obj = this.objects[this.top];
			object[] array = this.objects;
			int num = this.top;
			this.top = num - 1;
			array[num] = null;
			return obj;
		}

		// Token: 0x06004D04 RID: 19716 RVA: 0x001164EC File Offset: 0x001146EC
		internal void IncreaseCapacity()
		{
			object[] array = new object[this.objects.Length * 2];
			Array.Copy(this.objects, 0, array, 0, this.objects.Length);
			this.objects = array;
		}

		// Token: 0x06004D05 RID: 19717 RVA: 0x00116526 File Offset: 0x00114726
		internal object Peek()
		{
			if (this.top < 0)
			{
				return null;
			}
			return this.objects[this.top];
		}

		// Token: 0x06004D06 RID: 19718 RVA: 0x00116540 File Offset: 0x00114740
		internal object PeekPeek()
		{
			if (this.top < 1)
			{
				return null;
			}
			return this.objects[this.top - 1];
		}

		// Token: 0x06004D07 RID: 19719 RVA: 0x0011655C File Offset: 0x0011475C
		internal int Count()
		{
			return this.top + 1;
		}

		// Token: 0x06004D08 RID: 19720 RVA: 0x00116566 File Offset: 0x00114766
		internal bool IsEmpty()
		{
			return this.top <= 0;
		}

		// Token: 0x06004D09 RID: 19721 RVA: 0x00116574 File Offset: 0x00114774
		[Conditional("SER_LOGGING")]
		internal void Dump()
		{
			for (int i = 0; i < this.Count(); i++)
			{
			}
		}

		// Token: 0x0400295C RID: 10588
		internal object[] objects = new object[5];

		// Token: 0x0400295D RID: 10589
		internal string stackId;

		// Token: 0x0400295E RID: 10590
		internal int top = -1;

		// Token: 0x0400295F RID: 10591
		internal int next;
	}
}
