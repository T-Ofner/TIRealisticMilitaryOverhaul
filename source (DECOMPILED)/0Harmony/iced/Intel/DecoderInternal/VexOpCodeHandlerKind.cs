using System;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x020007A7 RID: 1959
	internal enum VexOpCodeHandlerKind : byte
	{
		// Token: 0x04003832 RID: 14386
		Invalid,
		// Token: 0x04003833 RID: 14387
		Invalid2,
		// Token: 0x04003834 RID: 14388
		Dup,
		// Token: 0x04003835 RID: 14389
		Invalid_NoModRM,
		// Token: 0x04003836 RID: 14390
		Bitness_DontReadModRM,
		// Token: 0x04003837 RID: 14391
		HandlerReference,
		// Token: 0x04003838 RID: 14392
		ArrayReference,
		// Token: 0x04003839 RID: 14393
		RM,
		// Token: 0x0400383A RID: 14394
		Group,
		// Token: 0x0400383B RID: 14395
		W,
		// Token: 0x0400383C RID: 14396
		MandatoryPrefix2_1,
		// Token: 0x0400383D RID: 14397
		MandatoryPrefix2_4,
		// Token: 0x0400383E RID: 14398
		MandatoryPrefix2_NoModRM,
		// Token: 0x0400383F RID: 14399
		VectorLength_NoModRM,
		// Token: 0x04003840 RID: 14400
		VectorLength,
		// Token: 0x04003841 RID: 14401
		Ed_V_Ib,
		// Token: 0x04003842 RID: 14402
		Ev_VX,
		// Token: 0x04003843 RID: 14403
		G_VK,
		// Token: 0x04003844 RID: 14404
		Gv_Ev_Gv,
		// Token: 0x04003845 RID: 14405
		Gv_Ev_Ib,
		// Token: 0x04003846 RID: 14406
		Gv_Ev_Id,
		// Token: 0x04003847 RID: 14407
		Gv_GPR_Ib,
		// Token: 0x04003848 RID: 14408
		Gv_Gv_Ev,
		// Token: 0x04003849 RID: 14409
		Gv_RX,
		// Token: 0x0400384A RID: 14410
		Gv_W,
		// Token: 0x0400384B RID: 14411
		GvM_VX_Ib,
		// Token: 0x0400384C RID: 14412
		HRIb,
		// Token: 0x0400384D RID: 14413
		Hv_Ed_Id,
		// Token: 0x0400384E RID: 14414
		Hv_Ev,
		// Token: 0x0400384F RID: 14415
		M,
		// Token: 0x04003850 RID: 14416
		MHV,
		// Token: 0x04003851 RID: 14417
		M_VK,
		// Token: 0x04003852 RID: 14418
		MV,
		// Token: 0x04003853 RID: 14419
		rDI_VX_RX,
		// Token: 0x04003854 RID: 14420
		RdRq,
		// Token: 0x04003855 RID: 14421
		Simple,
		// Token: 0x04003856 RID: 14422
		VHEv,
		// Token: 0x04003857 RID: 14423
		VHEvIb,
		// Token: 0x04003858 RID: 14424
		VHIs4W,
		// Token: 0x04003859 RID: 14425
		VHIs5W,
		// Token: 0x0400385A RID: 14426
		VHM,
		// Token: 0x0400385B RID: 14427
		VHW_2,
		// Token: 0x0400385C RID: 14428
		VHW_3,
		// Token: 0x0400385D RID: 14429
		VHW_4,
		// Token: 0x0400385E RID: 14430
		VHWIb_2,
		// Token: 0x0400385F RID: 14431
		VHWIb_4,
		// Token: 0x04003860 RID: 14432
		VHWIs4,
		// Token: 0x04003861 RID: 14433
		VHWIs5,
		// Token: 0x04003862 RID: 14434
		VK_HK_RK,
		// Token: 0x04003863 RID: 14435
		VK_R,
		// Token: 0x04003864 RID: 14436
		VK_RK,
		// Token: 0x04003865 RID: 14437
		VK_RK_Ib,
		// Token: 0x04003866 RID: 14438
		VK_WK,
		// Token: 0x04003867 RID: 14439
		VM,
		// Token: 0x04003868 RID: 14440
		VW_2,
		// Token: 0x04003869 RID: 14441
		VW_3,
		// Token: 0x0400386A RID: 14442
		VWH,
		// Token: 0x0400386B RID: 14443
		VWIb_2,
		// Token: 0x0400386C RID: 14444
		VWIb_3,
		// Token: 0x0400386D RID: 14445
		VX_Ev,
		// Token: 0x0400386E RID: 14446
		VX_VSIB_HX,
		// Token: 0x0400386F RID: 14447
		WHV,
		// Token: 0x04003870 RID: 14448
		WV,
		// Token: 0x04003871 RID: 14449
		WVIb,
		// Token: 0x04003872 RID: 14450
		VT_SIBMEM,
		// Token: 0x04003873 RID: 14451
		SIBMEM_VT,
		// Token: 0x04003874 RID: 14452
		VT,
		// Token: 0x04003875 RID: 14453
		VT_RT_HT,
		// Token: 0x04003876 RID: 14454
		Group8x64,
		// Token: 0x04003877 RID: 14455
		Bitness,
		// Token: 0x04003878 RID: 14456
		Null,
		// Token: 0x04003879 RID: 14457
		Options_DontReadModRM,
		// Token: 0x0400387A RID: 14458
		Gq_HK_RK,
		// Token: 0x0400387B RID: 14459
		VK_R_Ib,
		// Token: 0x0400387C RID: 14460
		Gv_Ev,
		// Token: 0x0400387D RID: 14461
		Ev,
		// Token: 0x0400387E RID: 14462
		K_Jb,
		// Token: 0x0400387F RID: 14463
		K_Jz,
		// Token: 0x04003880 RID: 14464
		Ev_Gv_Gv
	}
}
