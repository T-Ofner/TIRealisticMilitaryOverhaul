using System;

namespace System.Threading.Tasks
{
	// Token: 0x020004F4 RID: 1268
	internal class Shared<T>
	{
		// Token: 0x06003A10 RID: 14864 RVA: 0x000D295D File Offset: 0x000D0B5D
		internal Shared(T value)
		{
			this.Value = value;
		}

		// Token: 0x04001E6D RID: 7789
		internal T Value;
	}
}
