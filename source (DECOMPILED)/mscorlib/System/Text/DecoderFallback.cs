using System;
using System.Threading;

namespace System.Text
{
	// Token: 0x0200026C RID: 620
	[Serializable]
	public abstract class DecoderFallback
	{
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001C6C RID: 7276 RVA: 0x0006B31C File Offset: 0x0006951C
		private static object InternalSyncObject
		{
			get
			{
				if (DecoderFallback.s_InternalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange<object>(ref DecoderFallback.s_InternalSyncObject, obj, null);
				}
				return DecoderFallback.s_InternalSyncObject;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06001C6D RID: 7277 RVA: 0x0006B348 File Offset: 0x00069548
		public static DecoderFallback ReplacementFallback
		{
			get
			{
				if (DecoderFallback.replacementFallback == null)
				{
					object internalSyncObject = DecoderFallback.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (DecoderFallback.replacementFallback == null)
						{
							DecoderFallback.replacementFallback = new DecoderReplacementFallback();
						}
					}
				}
				return DecoderFallback.replacementFallback;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x0006B3A8 File Offset: 0x000695A8
		public static DecoderFallback ExceptionFallback
		{
			get
			{
				if (DecoderFallback.exceptionFallback == null)
				{
					object internalSyncObject = DecoderFallback.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (DecoderFallback.exceptionFallback == null)
						{
							DecoderFallback.exceptionFallback = new DecoderExceptionFallback();
						}
					}
				}
				return DecoderFallback.exceptionFallback;
			}
		}

		// Token: 0x06001C6F RID: 7279
		public abstract DecoderFallbackBuffer CreateFallbackBuffer();

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001C70 RID: 7280
		public abstract int MaxCharCount { get; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001C71 RID: 7281 RVA: 0x0006B408 File Offset: 0x00069608
		internal bool IsMicrosoftBestFitFallback
		{
			get
			{
				return this.bIsMicrosoftBestFitFallback;
			}
		}

		// Token: 0x04000FCC RID: 4044
		internal bool bIsMicrosoftBestFitFallback;

		// Token: 0x04000FCD RID: 4045
		private static volatile DecoderFallback replacementFallback;

		// Token: 0x04000FCE RID: 4046
		private static volatile DecoderFallback exceptionFallback;

		// Token: 0x04000FCF RID: 4047
		private static object s_InternalSyncObject;
	}
}
