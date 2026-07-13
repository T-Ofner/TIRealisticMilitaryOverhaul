using System;

namespace Mono
{
	// Token: 0x020001BA RID: 442
	internal static class Disposable
	{
		// Token: 0x06000782 RID: 1922 RVA: 0x00018935 File Offset: 0x00016B35
		public static Disposable<T> Owned<T>(T value) where T : class, IDisposable
		{
			return new Disposable<T>(value, true);
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0001893E File Offset: 0x00016B3E
		public static Disposable<T> NotOwned<T>(T value) where T : class, IDisposable
		{
			return new Disposable<T>(value, false);
		}
	}
}
