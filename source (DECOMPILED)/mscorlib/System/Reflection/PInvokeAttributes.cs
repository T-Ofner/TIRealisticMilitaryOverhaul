using System;

namespace System.Reflection
{
	// Token: 0x020002E9 RID: 745
	[Flags]
	[Serializable]
	internal enum PInvokeAttributes
	{
		// Token: 0x04001208 RID: 4616
		NoMangle = 1,
		// Token: 0x04001209 RID: 4617
		CharSetMask = 6,
		// Token: 0x0400120A RID: 4618
		CharSetNotSpec = 0,
		// Token: 0x0400120B RID: 4619
		CharSetAnsi = 2,
		// Token: 0x0400120C RID: 4620
		CharSetUnicode = 4,
		// Token: 0x0400120D RID: 4621
		CharSetAuto = 6,
		// Token: 0x0400120E RID: 4622
		BestFitUseAssem = 0,
		// Token: 0x0400120F RID: 4623
		BestFitEnabled = 16,
		// Token: 0x04001210 RID: 4624
		BestFitDisabled = 32,
		// Token: 0x04001211 RID: 4625
		BestFitMask = 48,
		// Token: 0x04001212 RID: 4626
		ThrowOnUnmappableCharUseAssem = 0,
		// Token: 0x04001213 RID: 4627
		ThrowOnUnmappableCharEnabled = 4096,
		// Token: 0x04001214 RID: 4628
		ThrowOnUnmappableCharDisabled = 8192,
		// Token: 0x04001215 RID: 4629
		ThrowOnUnmappableCharMask = 12288,
		// Token: 0x04001216 RID: 4630
		SupportsLastError = 64,
		// Token: 0x04001217 RID: 4631
		CallConvMask = 1792,
		// Token: 0x04001218 RID: 4632
		CallConvWinapi = 256,
		// Token: 0x04001219 RID: 4633
		CallConvCdecl = 512,
		// Token: 0x0400121A RID: 4634
		CallConvStdcall = 768,
		// Token: 0x0400121B RID: 4635
		CallConvThiscall = 1024,
		// Token: 0x0400121C RID: 4636
		CallConvFastcall = 1280,
		// Token: 0x0400121D RID: 4637
		MaxValue = 65535
	}
}
