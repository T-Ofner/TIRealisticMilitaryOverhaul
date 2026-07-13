using System;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000671 RID: 1649
	internal enum EvexOpCodeHandlerKind : byte
	{
		// Token: 0x04003466 RID: 13414
		Invalid,
		// Token: 0x04003467 RID: 13415
		Invalid2,
		// Token: 0x04003468 RID: 13416
		Dup,
		// Token: 0x04003469 RID: 13417
		HandlerReference,
		// Token: 0x0400346A RID: 13418
		ArrayReference,
		// Token: 0x0400346B RID: 13419
		RM,
		// Token: 0x0400346C RID: 13420
		Group,
		// Token: 0x0400346D RID: 13421
		W,
		// Token: 0x0400346E RID: 13422
		MandatoryPrefix2,
		// Token: 0x0400346F RID: 13423
		VectorLength,
		// Token: 0x04003470 RID: 13424
		VectorLength_er,
		// Token: 0x04003471 RID: 13425
		Ed_V_Ib,
		// Token: 0x04003472 RID: 13426
		Ev_VX,
		// Token: 0x04003473 RID: 13427
		Ev_VX_Ib,
		// Token: 0x04003474 RID: 13428
		Gv_W_er,
		// Token: 0x04003475 RID: 13429
		GvM_VX_Ib,
		// Token: 0x04003476 RID: 13430
		HkWIb_3,
		// Token: 0x04003477 RID: 13431
		HkWIb_3b,
		// Token: 0x04003478 RID: 13432
		HWIb,
		// Token: 0x04003479 RID: 13433
		KkHW_3,
		// Token: 0x0400347A RID: 13434
		KkHW_3b,
		// Token: 0x0400347B RID: 13435
		KkHWIb_sae_3,
		// Token: 0x0400347C RID: 13436
		KkHWIb_sae_3b,
		// Token: 0x0400347D RID: 13437
		KkHWIb_3,
		// Token: 0x0400347E RID: 13438
		KkHWIb_3b,
		// Token: 0x0400347F RID: 13439
		KkWIb_3,
		// Token: 0x04003480 RID: 13440
		KkWIb_3b,
		// Token: 0x04003481 RID: 13441
		KP1HW,
		// Token: 0x04003482 RID: 13442
		KR,
		// Token: 0x04003483 RID: 13443
		MV,
		// Token: 0x04003484 RID: 13444
		V_H_Ev_er,
		// Token: 0x04003485 RID: 13445
		V_H_Ev_Ib,
		// Token: 0x04003486 RID: 13446
		VHM,
		// Token: 0x04003487 RID: 13447
		VHW_3,
		// Token: 0x04003488 RID: 13448
		VHW_4,
		// Token: 0x04003489 RID: 13449
		VHWIb,
		// Token: 0x0400348A RID: 13450
		VK,
		// Token: 0x0400348B RID: 13451
		Vk_VSIB,
		// Token: 0x0400348C RID: 13452
		VkEv_REXW_2,
		// Token: 0x0400348D RID: 13453
		VkEv_REXW_3,
		// Token: 0x0400348E RID: 13454
		VkHM,
		// Token: 0x0400348F RID: 13455
		VkHW_3,
		// Token: 0x04003490 RID: 13456
		VkHW_3b,
		// Token: 0x04003491 RID: 13457
		VkHW_5,
		// Token: 0x04003492 RID: 13458
		VkHW_er_4,
		// Token: 0x04003493 RID: 13459
		VkHW_er_4b,
		// Token: 0x04003494 RID: 13460
		VkHWIb_3,
		// Token: 0x04003495 RID: 13461
		VkHWIb_3b,
		// Token: 0x04003496 RID: 13462
		VkHWIb_5,
		// Token: 0x04003497 RID: 13463
		VkHWIb_er_4,
		// Token: 0x04003498 RID: 13464
		VkHWIb_er_4b,
		// Token: 0x04003499 RID: 13465
		VkM,
		// Token: 0x0400349A RID: 13466
		VkW_3,
		// Token: 0x0400349B RID: 13467
		VkW_3b,
		// Token: 0x0400349C RID: 13468
		VkW_4,
		// Token: 0x0400349D RID: 13469
		VkW_4b,
		// Token: 0x0400349E RID: 13470
		VkW_er_4,
		// Token: 0x0400349F RID: 13471
		VkW_er_5,
		// Token: 0x040034A0 RID: 13472
		VkW_er_6,
		// Token: 0x040034A1 RID: 13473
		VkWIb_3,
		// Token: 0x040034A2 RID: 13474
		VkWIb_3b,
		// Token: 0x040034A3 RID: 13475
		VkWIb_er,
		// Token: 0x040034A4 RID: 13476
		VM,
		// Token: 0x040034A5 RID: 13477
		VSIB_k1,
		// Token: 0x040034A6 RID: 13478
		VSIB_k1_VX,
		// Token: 0x040034A7 RID: 13479
		VW,
		// Token: 0x040034A8 RID: 13480
		VW_er,
		// Token: 0x040034A9 RID: 13481
		VX_Ev,
		// Token: 0x040034AA RID: 13482
		WkHV,
		// Token: 0x040034AB RID: 13483
		WkV_3,
		// Token: 0x040034AC RID: 13484
		WkV_4a,
		// Token: 0x040034AD RID: 13485
		WkV_4b,
		// Token: 0x040034AE RID: 13486
		WkVIb,
		// Token: 0x040034AF RID: 13487
		WkVIb_er,
		// Token: 0x040034B0 RID: 13488
		WV,
		// Token: 0x040034B1 RID: 13489
		VkHW_er_ur_3,
		// Token: 0x040034B2 RID: 13490
		VkHW_er_ur_3b
	}
}
