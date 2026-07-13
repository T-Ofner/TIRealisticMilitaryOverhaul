using System;

namespace System.Runtime.InteropServices.ComTypes
{
	// Token: 0x02000980 RID: 2432
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("0000000f-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IMoniker
	{
		// Token: 0x060059D1 RID: 22993
		void GetClassID(out Guid pClassID);

		// Token: 0x060059D2 RID: 22994
		[PreserveSig]
		int IsDirty();

		// Token: 0x060059D3 RID: 22995
		void Load(IStream pStm);

		// Token: 0x060059D4 RID: 22996
		void Save(IStream pStm, [MarshalAs(UnmanagedType.Bool)] bool fClearDirty);

		// Token: 0x060059D5 RID: 22997
		void GetSizeMax(out long pcbSize);

		// Token: 0x060059D6 RID: 22998
		void BindToObject(IBindCtx pbc, IMoniker pmkToLeft, [In] ref Guid riidResult, [MarshalAs(UnmanagedType.Interface)] out object ppvResult);

		// Token: 0x060059D7 RID: 22999
		void BindToStorage(IBindCtx pbc, IMoniker pmkToLeft, [In] ref Guid riid, [MarshalAs(UnmanagedType.Interface)] out object ppvObj);

		// Token: 0x060059D8 RID: 23000
		void Reduce(IBindCtx pbc, int dwReduceHowFar, ref IMoniker ppmkToLeft, out IMoniker ppmkReduced);

		// Token: 0x060059D9 RID: 23001
		void ComposeWith(IMoniker pmkRight, [MarshalAs(UnmanagedType.Bool)] bool fOnlyIfNotGeneric, out IMoniker ppmkComposite);

		// Token: 0x060059DA RID: 23002
		void Enum([MarshalAs(UnmanagedType.Bool)] bool fForward, out IEnumMoniker ppenumMoniker);

		// Token: 0x060059DB RID: 23003
		[PreserveSig]
		int IsEqual(IMoniker pmkOtherMoniker);

		// Token: 0x060059DC RID: 23004
		void Hash(out int pdwHash);

		// Token: 0x060059DD RID: 23005
		[PreserveSig]
		int IsRunning(IBindCtx pbc, IMoniker pmkToLeft, IMoniker pmkNewlyRunning);

		// Token: 0x060059DE RID: 23006
		void GetTimeOfLastChange(IBindCtx pbc, IMoniker pmkToLeft, out FILETIME pFileTime);

		// Token: 0x060059DF RID: 23007
		void Inverse(out IMoniker ppmk);

		// Token: 0x060059E0 RID: 23008
		void CommonPrefixWith(IMoniker pmkOther, out IMoniker ppmkPrefix);

		// Token: 0x060059E1 RID: 23009
		void RelativePathTo(IMoniker pmkOther, out IMoniker ppmkRelPath);

		// Token: 0x060059E2 RID: 23010
		void GetDisplayName(IBindCtx pbc, IMoniker pmkToLeft, [MarshalAs(UnmanagedType.LPWStr)] out string ppszDisplayName);

		// Token: 0x060059E3 RID: 23011
		void ParseDisplayName(IBindCtx pbc, IMoniker pmkToLeft, [MarshalAs(UnmanagedType.LPWStr)] string pszDisplayName, out int pchEaten, out IMoniker ppmkOut);

		// Token: 0x060059E4 RID: 23012
		[PreserveSig]
		int IsSystemMoniker(out int pdwMksys);
	}
}
