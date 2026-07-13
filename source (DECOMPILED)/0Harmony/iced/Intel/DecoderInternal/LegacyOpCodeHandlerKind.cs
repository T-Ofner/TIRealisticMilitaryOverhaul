using System;

namespace Iced.Intel.DecoderInternal
{
	// Token: 0x02000675 RID: 1653
	internal enum LegacyOpCodeHandlerKind : byte
	{
		// Token: 0x040034C3 RID: 13507
		Bitness,
		// Token: 0x040034C4 RID: 13508
		Bitness_DontReadModRM,
		// Token: 0x040034C5 RID: 13509
		Invalid,
		// Token: 0x040034C6 RID: 13510
		Invalid_NoModRM,
		// Token: 0x040034C7 RID: 13511
		Invalid2,
		// Token: 0x040034C8 RID: 13512
		Dup,
		// Token: 0x040034C9 RID: 13513
		Null,
		// Token: 0x040034CA RID: 13514
		HandlerReference,
		// Token: 0x040034CB RID: 13515
		ArrayReference,
		// Token: 0x040034CC RID: 13516
		RM,
		// Token: 0x040034CD RID: 13517
		Options3,
		// Token: 0x040034CE RID: 13518
		Options5,
		// Token: 0x040034CF RID: 13519
		Options_DontReadModRM,
		// Token: 0x040034D0 RID: 13520
		AnotherTable,
		// Token: 0x040034D1 RID: 13521
		Group,
		// Token: 0x040034D2 RID: 13522
		Group8x64,
		// Token: 0x040034D3 RID: 13523
		Group8x8,
		// Token: 0x040034D4 RID: 13524
		MandatoryPrefix,
		// Token: 0x040034D5 RID: 13525
		MandatoryPrefix4,
		// Token: 0x040034D6 RID: 13526
		Ev_REXW_1a,
		// Token: 0x040034D7 RID: 13527
		MandatoryPrefix_NoModRM,
		// Token: 0x040034D8 RID: 13528
		MandatoryPrefix3,
		// Token: 0x040034D9 RID: 13529
		D3NOW,
		// Token: 0x040034DA RID: 13530
		EVEX,
		// Token: 0x040034DB RID: 13531
		VEX2,
		// Token: 0x040034DC RID: 13532
		VEX3,
		// Token: 0x040034DD RID: 13533
		XOP,
		// Token: 0x040034DE RID: 13534
		AL_DX,
		// Token: 0x040034DF RID: 13535
		Ap,
		// Token: 0x040034E0 RID: 13536
		B_BM,
		// Token: 0x040034E1 RID: 13537
		B_Ev,
		// Token: 0x040034E2 RID: 13538
		B_MIB,
		// Token: 0x040034E3 RID: 13539
		BM_B,
		// Token: 0x040034E4 RID: 13540
		BranchIw,
		// Token: 0x040034E5 RID: 13541
		BranchSimple,
		// Token: 0x040034E6 RID: 13542
		C_R_3a,
		// Token: 0x040034E7 RID: 13543
		C_R_3b,
		// Token: 0x040034E8 RID: 13544
		DX_AL,
		// Token: 0x040034E9 RID: 13545
		DX_eAX,
		// Token: 0x040034EA RID: 13546
		eAX_DX,
		// Token: 0x040034EB RID: 13547
		Eb_1,
		// Token: 0x040034EC RID: 13548
		Eb_2,
		// Token: 0x040034ED RID: 13549
		Eb_CL,
		// Token: 0x040034EE RID: 13550
		Eb_Gb_1,
		// Token: 0x040034EF RID: 13551
		Eb_Gb_2,
		// Token: 0x040034F0 RID: 13552
		Eb_Ib_1,
		// Token: 0x040034F1 RID: 13553
		Eb_Ib_2,
		// Token: 0x040034F2 RID: 13554
		Eb1,
		// Token: 0x040034F3 RID: 13555
		Ed_V_Ib,
		// Token: 0x040034F4 RID: 13556
		Ep,
		// Token: 0x040034F5 RID: 13557
		Ev_3a,
		// Token: 0x040034F6 RID: 13558
		Ev_3b,
		// Token: 0x040034F7 RID: 13559
		Ev_4,
		// Token: 0x040034F8 RID: 13560
		Ev_CL,
		// Token: 0x040034F9 RID: 13561
		Ev_Gv_32_64,
		// Token: 0x040034FA RID: 13562
		Ev_Gv_3a,
		// Token: 0x040034FB RID: 13563
		Ev_Gv_3b,
		// Token: 0x040034FC RID: 13564
		Ev_Gv_4,
		// Token: 0x040034FD RID: 13565
		Ev_Gv_CL,
		// Token: 0x040034FE RID: 13566
		Ev_Gv_Ib,
		// Token: 0x040034FF RID: 13567
		Ev_Gv_REX,
		// Token: 0x04003500 RID: 13568
		Ev_Ib_3,
		// Token: 0x04003501 RID: 13569
		Ev_Ib_4,
		// Token: 0x04003502 RID: 13570
		Ev_Ib2_3,
		// Token: 0x04003503 RID: 13571
		Ev_Ib2_4,
		// Token: 0x04003504 RID: 13572
		Ev_Iz_3,
		// Token: 0x04003505 RID: 13573
		Ev_Iz_4,
		// Token: 0x04003506 RID: 13574
		Ev_P,
		// Token: 0x04003507 RID: 13575
		Ev_REXW,
		// Token: 0x04003508 RID: 13576
		Ev_Sw,
		// Token: 0x04003509 RID: 13577
		Ev_VX,
		// Token: 0x0400350A RID: 13578
		Ev1,
		// Token: 0x0400350B RID: 13579
		Evj,
		// Token: 0x0400350C RID: 13580
		Evw,
		// Token: 0x0400350D RID: 13581
		Ew,
		// Token: 0x0400350E RID: 13582
		Gb_Eb,
		// Token: 0x0400350F RID: 13583
		Gdq_Ev,
		// Token: 0x04003510 RID: 13584
		Gv_Eb,
		// Token: 0x04003511 RID: 13585
		Gv_Eb_REX,
		// Token: 0x04003512 RID: 13586
		Gv_Ev_32_64,
		// Token: 0x04003513 RID: 13587
		Gv_Ev_3a,
		// Token: 0x04003514 RID: 13588
		Gv_Ev_3b,
		// Token: 0x04003515 RID: 13589
		Gv_Ev_Ib,
		// Token: 0x04003516 RID: 13590
		Gv_Ev_Ib_REX,
		// Token: 0x04003517 RID: 13591
		Gv_Ev_Iz,
		// Token: 0x04003518 RID: 13592
		Gv_Ev_REX,
		// Token: 0x04003519 RID: 13593
		Gv_Ev2,
		// Token: 0x0400351A RID: 13594
		Gv_Ev3,
		// Token: 0x0400351B RID: 13595
		Gv_Ew,
		// Token: 0x0400351C RID: 13596
		Gv_M,
		// Token: 0x0400351D RID: 13597
		Gv_M_as,
		// Token: 0x0400351E RID: 13598
		Gv_Ma,
		// Token: 0x0400351F RID: 13599
		Gv_Mp_2,
		// Token: 0x04003520 RID: 13600
		Gv_Mp_3,
		// Token: 0x04003521 RID: 13601
		Gv_Mv,
		// Token: 0x04003522 RID: 13602
		Gv_N,
		// Token: 0x04003523 RID: 13603
		Gv_N_Ib_REX,
		// Token: 0x04003524 RID: 13604
		Gv_RX,
		// Token: 0x04003525 RID: 13605
		Gv_W,
		// Token: 0x04003526 RID: 13606
		GvM_VX_Ib,
		// Token: 0x04003527 RID: 13607
		Ib,
		// Token: 0x04003528 RID: 13608
		Ib3,
		// Token: 0x04003529 RID: 13609
		IbReg,
		// Token: 0x0400352A RID: 13610
		IbReg2,
		// Token: 0x0400352B RID: 13611
		Iw_Ib,
		// Token: 0x0400352C RID: 13612
		Jb,
		// Token: 0x0400352D RID: 13613
		Jb2,
		// Token: 0x0400352E RID: 13614
		Jdisp,
		// Token: 0x0400352F RID: 13615
		Jx,
		// Token: 0x04003530 RID: 13616
		Jz,
		// Token: 0x04003531 RID: 13617
		M_1,
		// Token: 0x04003532 RID: 13618
		M_2,
		// Token: 0x04003533 RID: 13619
		M_REXW_2,
		// Token: 0x04003534 RID: 13620
		M_REXW_4,
		// Token: 0x04003535 RID: 13621
		MemBx,
		// Token: 0x04003536 RID: 13622
		Mf_1,
		// Token: 0x04003537 RID: 13623
		Mf_2a,
		// Token: 0x04003538 RID: 13624
		Mf_2b,
		// Token: 0x04003539 RID: 13625
		MIB_B,
		// Token: 0x0400353A RID: 13626
		MP,
		// Token: 0x0400353B RID: 13627
		Ms,
		// Token: 0x0400353C RID: 13628
		MV,
		// Token: 0x0400353D RID: 13629
		Mv_Gv,
		// Token: 0x0400353E RID: 13630
		Mv_Gv_REXW,
		// Token: 0x0400353F RID: 13631
		NIb,
		// Token: 0x04003540 RID: 13632
		Ob_Reg,
		// Token: 0x04003541 RID: 13633
		Ov_Reg,
		// Token: 0x04003542 RID: 13634
		P_Ev,
		// Token: 0x04003543 RID: 13635
		P_Ev_Ib,
		// Token: 0x04003544 RID: 13636
		P_Q,
		// Token: 0x04003545 RID: 13637
		P_Q_Ib,
		// Token: 0x04003546 RID: 13638
		P_R,
		// Token: 0x04003547 RID: 13639
		P_W,
		// Token: 0x04003548 RID: 13640
		PushEv,
		// Token: 0x04003549 RID: 13641
		PushIb2,
		// Token: 0x0400354A RID: 13642
		PushIz,
		// Token: 0x0400354B RID: 13643
		PushOpSizeReg_4a,
		// Token: 0x0400354C RID: 13644
		PushOpSizeReg_4b,
		// Token: 0x0400354D RID: 13645
		PushSimple2,
		// Token: 0x0400354E RID: 13646
		PushSimpleReg,
		// Token: 0x0400354F RID: 13647
		Q_P,
		// Token: 0x04003550 RID: 13648
		R_C_3a,
		// Token: 0x04003551 RID: 13649
		R_C_3b,
		// Token: 0x04003552 RID: 13650
		rDI_P_N,
		// Token: 0x04003553 RID: 13651
		rDI_VX_RX,
		// Token: 0x04003554 RID: 13652
		Reg,
		// Token: 0x04003555 RID: 13653
		Reg_Ib2,
		// Token: 0x04003556 RID: 13654
		Reg_Iz,
		// Token: 0x04003557 RID: 13655
		Reg_Ob,
		// Token: 0x04003558 RID: 13656
		Reg_Ov,
		// Token: 0x04003559 RID: 13657
		Reg_Xb,
		// Token: 0x0400355A RID: 13658
		Reg_Xv,
		// Token: 0x0400355B RID: 13659
		Reg_Xv2,
		// Token: 0x0400355C RID: 13660
		Reg_Yb,
		// Token: 0x0400355D RID: 13661
		Reg_Yv,
		// Token: 0x0400355E RID: 13662
		RegIb,
		// Token: 0x0400355F RID: 13663
		RegIb3,
		// Token: 0x04003560 RID: 13664
		RegIz2,
		// Token: 0x04003561 RID: 13665
		Reservednop,
		// Token: 0x04003562 RID: 13666
		RIb,
		// Token: 0x04003563 RID: 13667
		RIbIb,
		// Token: 0x04003564 RID: 13668
		Rv,
		// Token: 0x04003565 RID: 13669
		Rv_32_64,
		// Token: 0x04003566 RID: 13670
		RvMw_Gw,
		// Token: 0x04003567 RID: 13671
		Simple,
		// Token: 0x04003568 RID: 13672
		Simple_ModRM,
		// Token: 0x04003569 RID: 13673
		Simple2_3a,
		// Token: 0x0400356A RID: 13674
		Simple2_3b,
		// Token: 0x0400356B RID: 13675
		Simple2Iw,
		// Token: 0x0400356C RID: 13676
		Simple3,
		// Token: 0x0400356D RID: 13677
		Simple4,
		// Token: 0x0400356E RID: 13678
		Simple5,
		// Token: 0x0400356F RID: 13679
		Simple5_ModRM_as,
		// Token: 0x04003570 RID: 13680
		SimpleReg,
		// Token: 0x04003571 RID: 13681
		ST_STi,
		// Token: 0x04003572 RID: 13682
		STi,
		// Token: 0x04003573 RID: 13683
		STi_ST,
		// Token: 0x04003574 RID: 13684
		Sw_Ev,
		// Token: 0x04003575 RID: 13685
		V_Ev,
		// Token: 0x04003576 RID: 13686
		VM,
		// Token: 0x04003577 RID: 13687
		VN,
		// Token: 0x04003578 RID: 13688
		VQ,
		// Token: 0x04003579 RID: 13689
		VRIbIb,
		// Token: 0x0400357A RID: 13690
		VW_2,
		// Token: 0x0400357B RID: 13691
		VW_3,
		// Token: 0x0400357C RID: 13692
		VWIb_2,
		// Token: 0x0400357D RID: 13693
		VWIb_3,
		// Token: 0x0400357E RID: 13694
		VX_E_Ib,
		// Token: 0x0400357F RID: 13695
		VX_Ev,
		// Token: 0x04003580 RID: 13696
		Wbinvd,
		// Token: 0x04003581 RID: 13697
		WV,
		// Token: 0x04003582 RID: 13698
		Xb_Yb,
		// Token: 0x04003583 RID: 13699
		Xchg_Reg_rAX,
		// Token: 0x04003584 RID: 13700
		Xv_Yv,
		// Token: 0x04003585 RID: 13701
		Yb_Reg,
		// Token: 0x04003586 RID: 13702
		Yb_Xb,
		// Token: 0x04003587 RID: 13703
		Yv_Reg,
		// Token: 0x04003588 RID: 13704
		Yv_Reg2,
		// Token: 0x04003589 RID: 13705
		Yv_Xv,
		// Token: 0x0400358A RID: 13706
		Simple4b,
		// Token: 0x0400358B RID: 13707
		Options1632_1,
		// Token: 0x0400358C RID: 13708
		Options1632_2,
		// Token: 0x0400358D RID: 13709
		M_Sw,
		// Token: 0x0400358E RID: 13710
		Sw_M,
		// Token: 0x0400358F RID: 13711
		Rq,
		// Token: 0x04003590 RID: 13712
		Gd_Rd,
		// Token: 0x04003591 RID: 13713
		PrefixEsCsSsDs,
		// Token: 0x04003592 RID: 13714
		PrefixFsGs,
		// Token: 0x04003593 RID: 13715
		Prefix66,
		// Token: 0x04003594 RID: 13716
		Prefix67,
		// Token: 0x04003595 RID: 13717
		PrefixF0,
		// Token: 0x04003596 RID: 13718
		PrefixF2,
		// Token: 0x04003597 RID: 13719
		PrefixF3,
		// Token: 0x04003598 RID: 13720
		PrefixREX,
		// Token: 0x04003599 RID: 13721
		Simple5_a32
	}
}
