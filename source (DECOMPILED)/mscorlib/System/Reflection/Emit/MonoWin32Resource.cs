using System;

namespace System.Reflection.Emit
{
	// Token: 0x02000346 RID: 838
	internal struct MonoWin32Resource
	{
		// Token: 0x060024F4 RID: 9460 RVA: 0x00084CAA File Offset: 0x00082EAA
		public MonoWin32Resource(int res_type, int res_id, int lang_id, byte[] data)
		{
			this.res_type = res_type;
			this.res_id = res_id;
			this.lang_id = lang_id;
			this.data = data;
		}

		// Token: 0x04001393 RID: 5011
		public int res_type;

		// Token: 0x04001394 RID: 5012
		public int res_id;

		// Token: 0x04001395 RID: 5013
		public int lang_id;

		// Token: 0x04001396 RID: 5014
		public byte[] data;
	}
}
