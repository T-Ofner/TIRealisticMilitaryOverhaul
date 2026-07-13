using System;

namespace Mono.Cecil
{
	// Token: 0x0200028B RID: 651
	internal enum MetadataType : byte
	{
		// Token: 0x04000575 RID: 1397
		Void = 1,
		// Token: 0x04000576 RID: 1398
		Boolean,
		// Token: 0x04000577 RID: 1399
		Char,
		// Token: 0x04000578 RID: 1400
		SByte,
		// Token: 0x04000579 RID: 1401
		Byte,
		// Token: 0x0400057A RID: 1402
		Int16,
		// Token: 0x0400057B RID: 1403
		UInt16,
		// Token: 0x0400057C RID: 1404
		Int32,
		// Token: 0x0400057D RID: 1405
		UInt32,
		// Token: 0x0400057E RID: 1406
		Int64,
		// Token: 0x0400057F RID: 1407
		UInt64,
		// Token: 0x04000580 RID: 1408
		Single,
		// Token: 0x04000581 RID: 1409
		Double,
		// Token: 0x04000582 RID: 1410
		String,
		// Token: 0x04000583 RID: 1411
		Pointer,
		// Token: 0x04000584 RID: 1412
		ByReference,
		// Token: 0x04000585 RID: 1413
		ValueType,
		// Token: 0x04000586 RID: 1414
		Class,
		// Token: 0x04000587 RID: 1415
		Var,
		// Token: 0x04000588 RID: 1416
		Array,
		// Token: 0x04000589 RID: 1417
		GenericInstance,
		// Token: 0x0400058A RID: 1418
		TypedByReference,
		// Token: 0x0400058B RID: 1419
		IntPtr = 24,
		// Token: 0x0400058C RID: 1420
		UIntPtr,
		// Token: 0x0400058D RID: 1421
		FunctionPointer = 27,
		// Token: 0x0400058E RID: 1422
		Object,
		// Token: 0x0400058F RID: 1423
		MVar = 30,
		// Token: 0x04000590 RID: 1424
		RequiredModifier,
		// Token: 0x04000591 RID: 1425
		OptionalModifier,
		// Token: 0x04000592 RID: 1426
		Sentinel = 65,
		// Token: 0x04000593 RID: 1427
		Pinned = 69
	}
}
