using System;

namespace FullSerializer.Internal
{
	// Token: 0x0200047B RID: 1147
	public static class fsOption
	{
		// Token: 0x06001878 RID: 6264 RVA: 0x0007ED3A File Offset: 0x0007CF3A
		public static fsOption<T> Just<T>(T value)
		{
			return new fsOption<T>(value);
		}
	}
}
