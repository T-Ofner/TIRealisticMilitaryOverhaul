using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Cecil.Metadata
{
	// Token: 0x020002C2 RID: 706
	internal class StringHeap : Heap
	{
		// Token: 0x060011C2 RID: 4546 RVA: 0x00038367 File Offset: 0x00036567
		public StringHeap(byte[] data)
			: base(data)
		{
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x0003837C File Offset: 0x0003657C
		public string Read(uint index)
		{
			if (index == 0U)
			{
				return string.Empty;
			}
			string text;
			if (this.strings.TryGetValue(index, out text))
			{
				return text;
			}
			if ((ulong)index > (ulong)((long)(this.data.Length - 1)))
			{
				return string.Empty;
			}
			text = this.ReadStringAt(index);
			if (text.Length != 0)
			{
				this.strings.Add(index, text);
			}
			return text;
		}

		// Token: 0x060011C4 RID: 4548 RVA: 0x000383D8 File Offset: 0x000365D8
		protected virtual string ReadStringAt(uint index)
		{
			int num = 0;
			int num2 = (int)index;
			while (this.data[num2] != 0)
			{
				num++;
				num2++;
			}
			return Encoding.UTF8.GetString(this.data, (int)index, num);
		}

		// Token: 0x040006C6 RID: 1734
		private readonly Dictionary<uint, string> strings = new Dictionary<uint, string>();
	}
}
