using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x020008BE RID: 2238
	[ComVisible(true)]
	[Serializable]
	public enum UnmanagedType
	{
		// Token: 0x04002C6C RID: 11372
		Bool = 2,
		// Token: 0x04002C6D RID: 11373
		I1,
		// Token: 0x04002C6E RID: 11374
		U1,
		// Token: 0x04002C6F RID: 11375
		I2,
		// Token: 0x04002C70 RID: 11376
		U2,
		// Token: 0x04002C71 RID: 11377
		I4,
		// Token: 0x04002C72 RID: 11378
		U4,
		// Token: 0x04002C73 RID: 11379
		I8,
		// Token: 0x04002C74 RID: 11380
		U8,
		// Token: 0x04002C75 RID: 11381
		R4,
		// Token: 0x04002C76 RID: 11382
		R8,
		// Token: 0x04002C77 RID: 11383
		Currency = 15,
		// Token: 0x04002C78 RID: 11384
		BStr = 19,
		// Token: 0x04002C79 RID: 11385
		LPStr,
		// Token: 0x04002C7A RID: 11386
		LPWStr,
		// Token: 0x04002C7B RID: 11387
		LPTStr,
		// Token: 0x04002C7C RID: 11388
		ByValTStr,
		// Token: 0x04002C7D RID: 11389
		IUnknown = 25,
		// Token: 0x04002C7E RID: 11390
		IDispatch,
		// Token: 0x04002C7F RID: 11391
		Struct,
		// Token: 0x04002C80 RID: 11392
		Interface,
		// Token: 0x04002C81 RID: 11393
		SafeArray,
		// Token: 0x04002C82 RID: 11394
		ByValArray,
		// Token: 0x04002C83 RID: 11395
		SysInt,
		// Token: 0x04002C84 RID: 11396
		SysUInt,
		// Token: 0x04002C85 RID: 11397
		VBByRefStr = 34,
		// Token: 0x04002C86 RID: 11398
		AnsiBStr,
		// Token: 0x04002C87 RID: 11399
		TBStr,
		// Token: 0x04002C88 RID: 11400
		VariantBool,
		// Token: 0x04002C89 RID: 11401
		FunctionPtr,
		// Token: 0x04002C8A RID: 11402
		AsAny = 40,
		// Token: 0x04002C8B RID: 11403
		LPArray = 42,
		// Token: 0x04002C8C RID: 11404
		LPStruct,
		// Token: 0x04002C8D RID: 11405
		CustomMarshaler,
		// Token: 0x04002C8E RID: 11406
		Error,
		// Token: 0x04002C8F RID: 11407
		[ComVisible(false)]
		IInspectable,
		// Token: 0x04002C90 RID: 11408
		[ComVisible(false)]
		HString,
		// Token: 0x04002C91 RID: 11409
		[ComVisible(false)]
		LPUTF8Str
	}
}
