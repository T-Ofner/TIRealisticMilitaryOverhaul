using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using Mono.Cecil.Cil;

namespace Mono.Cecil.Pdb
{
	// Token: 0x02000339 RID: 825
	[Guid("0B97726E-9E6D-4f05-9A26-424022093CAA")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface ISymUnmanagedWriter2
	{
		// Token: 0x060014CE RID: 5326
		void DefineDocument([MarshalAs(UnmanagedType.LPWStr)] [In] string url, [In] ref Guid langauge, [In] ref Guid languageVendor, [In] ref Guid documentType, [MarshalAs(UnmanagedType.Interface)] out ISymUnmanagedDocumentWriter pRetVal);

		// Token: 0x060014CF RID: 5327
		void SetUserEntryPoint([In] int methodToken);

		// Token: 0x060014D0 RID: 5328
		void OpenMethod([In] int methodToken);

		// Token: 0x060014D1 RID: 5329
		void CloseMethod();

		// Token: 0x060014D2 RID: 5330
		void OpenScope([In] int startOffset, out int pRetVal);

		// Token: 0x060014D3 RID: 5331
		void CloseScope([In] int endOffset);

		// Token: 0x060014D4 RID: 5332
		void SetScopeRange_Placeholder();

		// Token: 0x060014D5 RID: 5333
		void DefineLocalVariable_Placeholder();

		// Token: 0x060014D6 RID: 5334
		void DefineParameter_Placeholder();

		// Token: 0x060014D7 RID: 5335
		void DefineField_Placeholder();

		// Token: 0x060014D8 RID: 5336
		void DefineGlobalVariable_Placeholder();

		// Token: 0x060014D9 RID: 5337
		void Close();

		// Token: 0x060014DA RID: 5338
		void SetSymAttribute(uint parent, string name, uint data, IntPtr signature);

		// Token: 0x060014DB RID: 5339
		void OpenNamespace([MarshalAs(UnmanagedType.LPWStr)] [In] string name);

		// Token: 0x060014DC RID: 5340
		void CloseNamespace();

		// Token: 0x060014DD RID: 5341
		void UsingNamespace([MarshalAs(UnmanagedType.LPWStr)] [In] string fullName);

		// Token: 0x060014DE RID: 5342
		void SetMethodSourceRange_Placeholder();

		// Token: 0x060014DF RID: 5343
		void Initialize([MarshalAs(UnmanagedType.IUnknown)] [In] object emitter, [MarshalAs(UnmanagedType.LPWStr)] [In] string filename, [In] IStream pIStream, [In] bool fFullBuild);

		// Token: 0x060014E0 RID: 5344
		void GetDebugInfo(out ImageDebugDirectory pIDD, [In] int cData, out int pcData, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] [Out] byte[] data);

		// Token: 0x060014E1 RID: 5345
		void DefineSequencePoints([MarshalAs(UnmanagedType.Interface)] [In] ISymUnmanagedDocumentWriter document, [In] int spCount, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] offsets, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] lines, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] columns, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] endLines, [MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 1)] [In] int[] endColumns);

		// Token: 0x060014E2 RID: 5346
		void RemapToken_Placeholder();

		// Token: 0x060014E3 RID: 5347
		void Initialize2_Placeholder();

		// Token: 0x060014E4 RID: 5348
		void DefineConstant_Placeholder();

		// Token: 0x060014E5 RID: 5349
		void Abort_Placeholder();

		// Token: 0x060014E6 RID: 5350
		void DefineLocalVariable2([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [In] int attributes, [In] int sigToken, [In] int addrKind, [In] int addr1, [In] int addr2, [In] int addr3, [In] int startOffset, [In] int endOffset);

		// Token: 0x060014E7 RID: 5351
		void DefineGlobalVariable2_Placeholder();

		// Token: 0x060014E8 RID: 5352
		void DefineConstant2([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [MarshalAs(UnmanagedType.Struct)] [In] object variant, [In] int sigToken);
	}
}
