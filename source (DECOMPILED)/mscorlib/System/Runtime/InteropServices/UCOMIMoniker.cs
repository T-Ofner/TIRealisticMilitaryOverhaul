using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x02000932 RID: 2354
	[Obsolete]
	[Guid("0000000f-0000-0000-c000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface UCOMIMoniker
	{
		// Token: 0x0600571A RID: 22298
		void GetClassID(out Guid pClassID);

		// Token: 0x0600571B RID: 22299
		[PreserveSig]
		int IsDirty();

		// Token: 0x0600571C RID: 22300
		void Load(UCOMIStream pStm);

		// Token: 0x0600571D RID: 22301
		void Save(UCOMIStream pStm, [MarshalAs(UnmanagedType.Bool)] bool fClearDirty);

		// Token: 0x0600571E RID: 22302
		void GetSizeMax(out long pcbSize);

		// Token: 0x0600571F RID: 22303
		void BindToObject(UCOMIBindCtx pbc, UCOMIMoniker pmkToLeft, [In] ref Guid riidResult, [MarshalAs(UnmanagedType.Interface)] out object ppvResult);

		// Token: 0x06005720 RID: 22304
		void BindToStorage(UCOMIBindCtx pbc, UCOMIMoniker pmkToLeft, [In] ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppvObj);

		// Token: 0x06005721 RID: 22305
		void Reduce(UCOMIBindCtx pbc, int dwReduceHowFar, ref UCOMIMoniker ppmkToLeft, out UCOMIMoniker ppmkReduced);

		// Token: 0x06005722 RID: 22306
		void ComposeWith(UCOMIMoniker pmkRight, [MarshalAs(UnmanagedType.Bool)] bool fOnlyIfNotGeneric, out UCOMIMoniker ppmkComposite);

		// Token: 0x06005723 RID: 22307
		void Enum([MarshalAs(UnmanagedType.Bool)] bool fForward, out UCOMIEnumMoniker ppenumMoniker);

		// Token: 0x06005724 RID: 22308
		void IsEqual(UCOMIMoniker pmkOtherMoniker);

		// Token: 0x06005725 RID: 22309
		void Hash(out int pdwHash);

		// Token: 0x06005726 RID: 22310
		void IsRunning(UCOMIBindCtx pbc, UCOMIMoniker pmkToLeft, UCOMIMoniker pmkNewlyRunning);

		// Token: 0x06005727 RID: 22311
		void GetTimeOfLastChange(UCOMIBindCtx pbc, UCOMIMoniker pmkToLeft, out FILETIME pFileTime);

		// Token: 0x06005728 RID: 22312
		void Inverse(out UCOMIMoniker ppmk);

		// Token: 0x06005729 RID: 22313
		void CommonPrefixWith(UCOMIMoniker pmkOther, out UCOMIMoniker ppmkPrefix);

		// Token: 0x0600572A RID: 22314
		void RelativePathTo(UCOMIMoniker pmkOther, out UCOMIMoniker ppmkRelPath);

		// Token: 0x0600572B RID: 22315
		void GetDisplayName(UCOMIBindCtx pbc, UCOMIMoniker pmkToLeft, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDisplayName);

		// Token: 0x0600572C RID: 22316
		void ParseDisplayName(UCOMIBindCtx pbc, UCOMIMoniker pmkToLeft, [MarshalAs(UnmanagedType.LPWStr)] string pszDisplayName, out int pchEaten, out UCOMIMoniker ppmkOut);

		// Token: 0x0600572D RID: 22317
		void IsSystemMoniker(out int pdwMksys);
	}
}
