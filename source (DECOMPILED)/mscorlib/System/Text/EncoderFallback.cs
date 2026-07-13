using System;
using System.Threading;

namespace System.Text
{
	// Token: 0x02000277 RID: 631
	[Serializable]
	public abstract class EncoderFallback
	{
		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06001CCD RID: 7373 RVA: 0x0006C66C File Offset: 0x0006A86C
		private static object InternalSyncObject
		{
			get
			{
				if (EncoderFallback.s_InternalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange<object>(ref EncoderFallback.s_InternalSyncObject, obj, null);
				}
				return EncoderFallback.s_InternalSyncObject;
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06001CCE RID: 7374 RVA: 0x0006C698 File Offset: 0x0006A898
		public static EncoderFallback ReplacementFallback
		{
			get
			{
				if (EncoderFallback.replacementFallback == null)
				{
					object internalSyncObject = EncoderFallback.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (EncoderFallback.replacementFallback == null)
						{
							EncoderFallback.replacementFallback = new EncoderReplacementFallback();
						}
					}
				}
				return EncoderFallback.replacementFallback;
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x0006C6F8 File Offset: 0x0006A8F8
		public static EncoderFallback ExceptionFallback
		{
			get
			{
				if (EncoderFallback.exceptionFallback == null)
				{
					object internalSyncObject = EncoderFallback.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (EncoderFallback.exceptionFallback == null)
						{
							EncoderFallback.exceptionFallback = new EncoderExceptionFallback();
						}
					}
				}
				return EncoderFallback.exceptionFallback;
			}
		}

		// Token: 0x06001CD0 RID: 7376
		public abstract EncoderFallbackBuffer CreateFallbackBuffer();

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001CD1 RID: 7377
		public abstract int MaxCharCount { get; }

		// Token: 0x04000FE7 RID: 4071
		internal bool bIsMicrosoftBestFitFallback;

		// Token: 0x04000FE8 RID: 4072
		private static volatile EncoderFallback replacementFallback;

		// Token: 0x04000FE9 RID: 4073
		private static volatile EncoderFallback exceptionFallback;

		// Token: 0x04000FEA RID: 4074
		private static object s_InternalSyncObject;
	}
}
