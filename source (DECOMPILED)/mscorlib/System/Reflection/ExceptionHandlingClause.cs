using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000319 RID: 793
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public class ExceptionHandlingClause
	{
		// Token: 0x060022AD RID: 8877 RVA: 0x00002111 File Offset: 0x00000311
		protected ExceptionHandlingClause()
		{
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060022AE RID: 8878 RVA: 0x00081D66 File Offset: 0x0007FF66
		public virtual Type CatchType
		{
			get
			{
				return this.catch_type;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060022AF RID: 8879 RVA: 0x00081D6E File Offset: 0x0007FF6E
		public virtual int FilterOffset
		{
			get
			{
				return this.filter_offset;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060022B0 RID: 8880 RVA: 0x00081D76 File Offset: 0x0007FF76
		public virtual ExceptionHandlingClauseOptions Flags
		{
			get
			{
				return this.flags;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060022B1 RID: 8881 RVA: 0x00081D7E File Offset: 0x0007FF7E
		public virtual int HandlerLength
		{
			get
			{
				return this.handler_length;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060022B2 RID: 8882 RVA: 0x00081D86 File Offset: 0x0007FF86
		public virtual int HandlerOffset
		{
			get
			{
				return this.handler_offset;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x060022B3 RID: 8883 RVA: 0x00081D8E File Offset: 0x0007FF8E
		public virtual int TryLength
		{
			get
			{
				return this.try_length;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x060022B4 RID: 8884 RVA: 0x00081D96 File Offset: 0x0007FF96
		public virtual int TryOffset
		{
			get
			{
				return this.try_offset;
			}
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x00081DA0 File Offset: 0x0007FFA0
		public override string ToString()
		{
			string text = string.Format("Flags={0}, TryOffset={1}, TryLength={2}, HandlerOffset={3}, HandlerLength={4}", new object[] { this.flags, this.try_offset, this.try_length, this.handler_offset, this.handler_length });
			if (this.catch_type != null)
			{
				text = string.Format("{0}, CatchType={1}", text, this.catch_type);
			}
			if (this.flags == ExceptionHandlingClauseOptions.Filter)
			{
				text = string.Format("{0}, FilterOffset={1}", text, this.filter_offset);
			}
			return text;
		}

		// Token: 0x04001318 RID: 4888
		internal Type catch_type;

		// Token: 0x04001319 RID: 4889
		internal int filter_offset;

		// Token: 0x0400131A RID: 4890
		internal ExceptionHandlingClauseOptions flags;

		// Token: 0x0400131B RID: 4891
		internal int try_offset;

		// Token: 0x0400131C RID: 4892
		internal int try_length;

		// Token: 0x0400131D RID: 4893
		internal int handler_offset;

		// Token: 0x0400131E RID: 4894
		internal int handler_length;
	}
}
