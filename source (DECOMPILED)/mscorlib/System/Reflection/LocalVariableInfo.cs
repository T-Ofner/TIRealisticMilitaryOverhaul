using System;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x0200031C RID: 796
	[ComVisible(true)]
	[StructLayout(LayoutKind.Sequential)]
	public class LocalVariableInfo
	{
		// Token: 0x060022E2 RID: 8930 RVA: 0x00002111 File Offset: 0x00000311
		protected LocalVariableInfo()
		{
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x060022E3 RID: 8931 RVA: 0x0008207F File Offset: 0x0008027F
		public virtual bool IsPinned
		{
			get
			{
				return this.is_pinned;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x00082087 File Offset: 0x00080287
		public virtual int LocalIndex
		{
			get
			{
				return (int)this.position;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x060022E5 RID: 8933 RVA: 0x0008208F File Offset: 0x0008028F
		public virtual Type LocalType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x00082098 File Offset: 0x00080298
		public override string ToString()
		{
			if (this.is_pinned)
			{
				return string.Format("{0} ({1}) (pinned)", this.type, this.position);
			}
			return string.Format("{0} ({1})", this.type, this.position);
		}

		// Token: 0x04001324 RID: 4900
		internal Type type;

		// Token: 0x04001325 RID: 4901
		internal bool is_pinned;

		// Token: 0x04001326 RID: 4902
		internal ushort position;
	}
}
