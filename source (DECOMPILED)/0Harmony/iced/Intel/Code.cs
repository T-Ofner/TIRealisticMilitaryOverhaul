using System;

namespace Iced.Intel
{
	// Token: 0x020005FF RID: 1535
	internal enum Code
	{
		// Token: 0x040015C7 RID: 5575
		INVALID,
		// Token: 0x040015C8 RID: 5576
		DeclareByte,
		// Token: 0x040015C9 RID: 5577
		DeclareWord,
		// Token: 0x040015CA RID: 5578
		DeclareDword,
		// Token: 0x040015CB RID: 5579
		DeclareQword,
		// Token: 0x040015CC RID: 5580
		Add_rm8_r8,
		// Token: 0x040015CD RID: 5581
		Add_rm16_r16,
		// Token: 0x040015CE RID: 5582
		Add_rm32_r32,
		// Token: 0x040015CF RID: 5583
		Add_rm64_r64,
		// Token: 0x040015D0 RID: 5584
		Add_r8_rm8,
		// Token: 0x040015D1 RID: 5585
		Add_r16_rm16,
		// Token: 0x040015D2 RID: 5586
		Add_r32_rm32,
		// Token: 0x040015D3 RID: 5587
		Add_r64_rm64,
		// Token: 0x040015D4 RID: 5588
		Add_AL_imm8,
		// Token: 0x040015D5 RID: 5589
		Add_AX_imm16,
		// Token: 0x040015D6 RID: 5590
		Add_EAX_imm32,
		// Token: 0x040015D7 RID: 5591
		Add_RAX_imm32,
		// Token: 0x040015D8 RID: 5592
		Pushw_ES,
		// Token: 0x040015D9 RID: 5593
		Pushd_ES,
		// Token: 0x040015DA RID: 5594
		Popw_ES,
		// Token: 0x040015DB RID: 5595
		Popd_ES,
		// Token: 0x040015DC RID: 5596
		Or_rm8_r8,
		// Token: 0x040015DD RID: 5597
		Or_rm16_r16,
		// Token: 0x040015DE RID: 5598
		Or_rm32_r32,
		// Token: 0x040015DF RID: 5599
		Or_rm64_r64,
		// Token: 0x040015E0 RID: 5600
		Or_r8_rm8,
		// Token: 0x040015E1 RID: 5601
		Or_r16_rm16,
		// Token: 0x040015E2 RID: 5602
		Or_r32_rm32,
		// Token: 0x040015E3 RID: 5603
		Or_r64_rm64,
		// Token: 0x040015E4 RID: 5604
		Or_AL_imm8,
		// Token: 0x040015E5 RID: 5605
		Or_AX_imm16,
		// Token: 0x040015E6 RID: 5606
		Or_EAX_imm32,
		// Token: 0x040015E7 RID: 5607
		Or_RAX_imm32,
		// Token: 0x040015E8 RID: 5608
		Pushw_CS,
		// Token: 0x040015E9 RID: 5609
		Pushd_CS,
		// Token: 0x040015EA RID: 5610
		Popw_CS,
		// Token: 0x040015EB RID: 5611
		Adc_rm8_r8,
		// Token: 0x040015EC RID: 5612
		Adc_rm16_r16,
		// Token: 0x040015ED RID: 5613
		Adc_rm32_r32,
		// Token: 0x040015EE RID: 5614
		Adc_rm64_r64,
		// Token: 0x040015EF RID: 5615
		Adc_r8_rm8,
		// Token: 0x040015F0 RID: 5616
		Adc_r16_rm16,
		// Token: 0x040015F1 RID: 5617
		Adc_r32_rm32,
		// Token: 0x040015F2 RID: 5618
		Adc_r64_rm64,
		// Token: 0x040015F3 RID: 5619
		Adc_AL_imm8,
		// Token: 0x040015F4 RID: 5620
		Adc_AX_imm16,
		// Token: 0x040015F5 RID: 5621
		Adc_EAX_imm32,
		// Token: 0x040015F6 RID: 5622
		Adc_RAX_imm32,
		// Token: 0x040015F7 RID: 5623
		Pushw_SS,
		// Token: 0x040015F8 RID: 5624
		Pushd_SS,
		// Token: 0x040015F9 RID: 5625
		Popw_SS,
		// Token: 0x040015FA RID: 5626
		Popd_SS,
		// Token: 0x040015FB RID: 5627
		Sbb_rm8_r8,
		// Token: 0x040015FC RID: 5628
		Sbb_rm16_r16,
		// Token: 0x040015FD RID: 5629
		Sbb_rm32_r32,
		// Token: 0x040015FE RID: 5630
		Sbb_rm64_r64,
		// Token: 0x040015FF RID: 5631
		Sbb_r8_rm8,
		// Token: 0x04001600 RID: 5632
		Sbb_r16_rm16,
		// Token: 0x04001601 RID: 5633
		Sbb_r32_rm32,
		// Token: 0x04001602 RID: 5634
		Sbb_r64_rm64,
		// Token: 0x04001603 RID: 5635
		Sbb_AL_imm8,
		// Token: 0x04001604 RID: 5636
		Sbb_AX_imm16,
		// Token: 0x04001605 RID: 5637
		Sbb_EAX_imm32,
		// Token: 0x04001606 RID: 5638
		Sbb_RAX_imm32,
		// Token: 0x04001607 RID: 5639
		Pushw_DS,
		// Token: 0x04001608 RID: 5640
		Pushd_DS,
		// Token: 0x04001609 RID: 5641
		Popw_DS,
		// Token: 0x0400160A RID: 5642
		Popd_DS,
		// Token: 0x0400160B RID: 5643
		And_rm8_r8,
		// Token: 0x0400160C RID: 5644
		And_rm16_r16,
		// Token: 0x0400160D RID: 5645
		And_rm32_r32,
		// Token: 0x0400160E RID: 5646
		And_rm64_r64,
		// Token: 0x0400160F RID: 5647
		And_r8_rm8,
		// Token: 0x04001610 RID: 5648
		And_r16_rm16,
		// Token: 0x04001611 RID: 5649
		And_r32_rm32,
		// Token: 0x04001612 RID: 5650
		And_r64_rm64,
		// Token: 0x04001613 RID: 5651
		And_AL_imm8,
		// Token: 0x04001614 RID: 5652
		And_AX_imm16,
		// Token: 0x04001615 RID: 5653
		And_EAX_imm32,
		// Token: 0x04001616 RID: 5654
		And_RAX_imm32,
		// Token: 0x04001617 RID: 5655
		Daa,
		// Token: 0x04001618 RID: 5656
		Sub_rm8_r8,
		// Token: 0x04001619 RID: 5657
		Sub_rm16_r16,
		// Token: 0x0400161A RID: 5658
		Sub_rm32_r32,
		// Token: 0x0400161B RID: 5659
		Sub_rm64_r64,
		// Token: 0x0400161C RID: 5660
		Sub_r8_rm8,
		// Token: 0x0400161D RID: 5661
		Sub_r16_rm16,
		// Token: 0x0400161E RID: 5662
		Sub_r32_rm32,
		// Token: 0x0400161F RID: 5663
		Sub_r64_rm64,
		// Token: 0x04001620 RID: 5664
		Sub_AL_imm8,
		// Token: 0x04001621 RID: 5665
		Sub_AX_imm16,
		// Token: 0x04001622 RID: 5666
		Sub_EAX_imm32,
		// Token: 0x04001623 RID: 5667
		Sub_RAX_imm32,
		// Token: 0x04001624 RID: 5668
		Das,
		// Token: 0x04001625 RID: 5669
		Xor_rm8_r8,
		// Token: 0x04001626 RID: 5670
		Xor_rm16_r16,
		// Token: 0x04001627 RID: 5671
		Xor_rm32_r32,
		// Token: 0x04001628 RID: 5672
		Xor_rm64_r64,
		// Token: 0x04001629 RID: 5673
		Xor_r8_rm8,
		// Token: 0x0400162A RID: 5674
		Xor_r16_rm16,
		// Token: 0x0400162B RID: 5675
		Xor_r32_rm32,
		// Token: 0x0400162C RID: 5676
		Xor_r64_rm64,
		// Token: 0x0400162D RID: 5677
		Xor_AL_imm8,
		// Token: 0x0400162E RID: 5678
		Xor_AX_imm16,
		// Token: 0x0400162F RID: 5679
		Xor_EAX_imm32,
		// Token: 0x04001630 RID: 5680
		Xor_RAX_imm32,
		// Token: 0x04001631 RID: 5681
		Aaa,
		// Token: 0x04001632 RID: 5682
		Cmp_rm8_r8,
		// Token: 0x04001633 RID: 5683
		Cmp_rm16_r16,
		// Token: 0x04001634 RID: 5684
		Cmp_rm32_r32,
		// Token: 0x04001635 RID: 5685
		Cmp_rm64_r64,
		// Token: 0x04001636 RID: 5686
		Cmp_r8_rm8,
		// Token: 0x04001637 RID: 5687
		Cmp_r16_rm16,
		// Token: 0x04001638 RID: 5688
		Cmp_r32_rm32,
		// Token: 0x04001639 RID: 5689
		Cmp_r64_rm64,
		// Token: 0x0400163A RID: 5690
		Cmp_AL_imm8,
		// Token: 0x0400163B RID: 5691
		Cmp_AX_imm16,
		// Token: 0x0400163C RID: 5692
		Cmp_EAX_imm32,
		// Token: 0x0400163D RID: 5693
		Cmp_RAX_imm32,
		// Token: 0x0400163E RID: 5694
		Aas,
		// Token: 0x0400163F RID: 5695
		Inc_r16,
		// Token: 0x04001640 RID: 5696
		Inc_r32,
		// Token: 0x04001641 RID: 5697
		Dec_r16,
		// Token: 0x04001642 RID: 5698
		Dec_r32,
		// Token: 0x04001643 RID: 5699
		Push_r16,
		// Token: 0x04001644 RID: 5700
		Push_r32,
		// Token: 0x04001645 RID: 5701
		Push_r64,
		// Token: 0x04001646 RID: 5702
		Pop_r16,
		// Token: 0x04001647 RID: 5703
		Pop_r32,
		// Token: 0x04001648 RID: 5704
		Pop_r64,
		// Token: 0x04001649 RID: 5705
		Pushaw,
		// Token: 0x0400164A RID: 5706
		Pushad,
		// Token: 0x0400164B RID: 5707
		Popaw,
		// Token: 0x0400164C RID: 5708
		Popad,
		// Token: 0x0400164D RID: 5709
		Bound_r16_m1616,
		// Token: 0x0400164E RID: 5710
		Bound_r32_m3232,
		// Token: 0x0400164F RID: 5711
		Arpl_rm16_r16,
		// Token: 0x04001650 RID: 5712
		Arpl_r32m16_r32,
		// Token: 0x04001651 RID: 5713
		Movsxd_r16_rm16,
		// Token: 0x04001652 RID: 5714
		Movsxd_r32_rm32,
		// Token: 0x04001653 RID: 5715
		Movsxd_r64_rm32,
		// Token: 0x04001654 RID: 5716
		Push_imm16,
		// Token: 0x04001655 RID: 5717
		Pushd_imm32,
		// Token: 0x04001656 RID: 5718
		Pushq_imm32,
		// Token: 0x04001657 RID: 5719
		Imul_r16_rm16_imm16,
		// Token: 0x04001658 RID: 5720
		Imul_r32_rm32_imm32,
		// Token: 0x04001659 RID: 5721
		Imul_r64_rm64_imm32,
		// Token: 0x0400165A RID: 5722
		Pushw_imm8,
		// Token: 0x0400165B RID: 5723
		Pushd_imm8,
		// Token: 0x0400165C RID: 5724
		Pushq_imm8,
		// Token: 0x0400165D RID: 5725
		Imul_r16_rm16_imm8,
		// Token: 0x0400165E RID: 5726
		Imul_r32_rm32_imm8,
		// Token: 0x0400165F RID: 5727
		Imul_r64_rm64_imm8,
		// Token: 0x04001660 RID: 5728
		Insb_m8_DX,
		// Token: 0x04001661 RID: 5729
		Insw_m16_DX,
		// Token: 0x04001662 RID: 5730
		Insd_m32_DX,
		// Token: 0x04001663 RID: 5731
		Outsb_DX_m8,
		// Token: 0x04001664 RID: 5732
		Outsw_DX_m16,
		// Token: 0x04001665 RID: 5733
		Outsd_DX_m32,
		// Token: 0x04001666 RID: 5734
		Jo_rel8_16,
		// Token: 0x04001667 RID: 5735
		Jo_rel8_32,
		// Token: 0x04001668 RID: 5736
		Jo_rel8_64,
		// Token: 0x04001669 RID: 5737
		Jno_rel8_16,
		// Token: 0x0400166A RID: 5738
		Jno_rel8_32,
		// Token: 0x0400166B RID: 5739
		Jno_rel8_64,
		// Token: 0x0400166C RID: 5740
		Jb_rel8_16,
		// Token: 0x0400166D RID: 5741
		Jb_rel8_32,
		// Token: 0x0400166E RID: 5742
		Jb_rel8_64,
		// Token: 0x0400166F RID: 5743
		Jae_rel8_16,
		// Token: 0x04001670 RID: 5744
		Jae_rel8_32,
		// Token: 0x04001671 RID: 5745
		Jae_rel8_64,
		// Token: 0x04001672 RID: 5746
		Je_rel8_16,
		// Token: 0x04001673 RID: 5747
		Je_rel8_32,
		// Token: 0x04001674 RID: 5748
		Je_rel8_64,
		// Token: 0x04001675 RID: 5749
		Jne_rel8_16,
		// Token: 0x04001676 RID: 5750
		Jne_rel8_32,
		// Token: 0x04001677 RID: 5751
		Jne_rel8_64,
		// Token: 0x04001678 RID: 5752
		Jbe_rel8_16,
		// Token: 0x04001679 RID: 5753
		Jbe_rel8_32,
		// Token: 0x0400167A RID: 5754
		Jbe_rel8_64,
		// Token: 0x0400167B RID: 5755
		Ja_rel8_16,
		// Token: 0x0400167C RID: 5756
		Ja_rel8_32,
		// Token: 0x0400167D RID: 5757
		Ja_rel8_64,
		// Token: 0x0400167E RID: 5758
		Js_rel8_16,
		// Token: 0x0400167F RID: 5759
		Js_rel8_32,
		// Token: 0x04001680 RID: 5760
		Js_rel8_64,
		// Token: 0x04001681 RID: 5761
		Jns_rel8_16,
		// Token: 0x04001682 RID: 5762
		Jns_rel8_32,
		// Token: 0x04001683 RID: 5763
		Jns_rel8_64,
		// Token: 0x04001684 RID: 5764
		Jp_rel8_16,
		// Token: 0x04001685 RID: 5765
		Jp_rel8_32,
		// Token: 0x04001686 RID: 5766
		Jp_rel8_64,
		// Token: 0x04001687 RID: 5767
		Jnp_rel8_16,
		// Token: 0x04001688 RID: 5768
		Jnp_rel8_32,
		// Token: 0x04001689 RID: 5769
		Jnp_rel8_64,
		// Token: 0x0400168A RID: 5770
		Jl_rel8_16,
		// Token: 0x0400168B RID: 5771
		Jl_rel8_32,
		// Token: 0x0400168C RID: 5772
		Jl_rel8_64,
		// Token: 0x0400168D RID: 5773
		Jge_rel8_16,
		// Token: 0x0400168E RID: 5774
		Jge_rel8_32,
		// Token: 0x0400168F RID: 5775
		Jge_rel8_64,
		// Token: 0x04001690 RID: 5776
		Jle_rel8_16,
		// Token: 0x04001691 RID: 5777
		Jle_rel8_32,
		// Token: 0x04001692 RID: 5778
		Jle_rel8_64,
		// Token: 0x04001693 RID: 5779
		Jg_rel8_16,
		// Token: 0x04001694 RID: 5780
		Jg_rel8_32,
		// Token: 0x04001695 RID: 5781
		Jg_rel8_64,
		// Token: 0x04001696 RID: 5782
		Add_rm8_imm8,
		// Token: 0x04001697 RID: 5783
		Or_rm8_imm8,
		// Token: 0x04001698 RID: 5784
		Adc_rm8_imm8,
		// Token: 0x04001699 RID: 5785
		Sbb_rm8_imm8,
		// Token: 0x0400169A RID: 5786
		And_rm8_imm8,
		// Token: 0x0400169B RID: 5787
		Sub_rm8_imm8,
		// Token: 0x0400169C RID: 5788
		Xor_rm8_imm8,
		// Token: 0x0400169D RID: 5789
		Cmp_rm8_imm8,
		// Token: 0x0400169E RID: 5790
		Add_rm16_imm16,
		// Token: 0x0400169F RID: 5791
		Add_rm32_imm32,
		// Token: 0x040016A0 RID: 5792
		Add_rm64_imm32,
		// Token: 0x040016A1 RID: 5793
		Or_rm16_imm16,
		// Token: 0x040016A2 RID: 5794
		Or_rm32_imm32,
		// Token: 0x040016A3 RID: 5795
		Or_rm64_imm32,
		// Token: 0x040016A4 RID: 5796
		Adc_rm16_imm16,
		// Token: 0x040016A5 RID: 5797
		Adc_rm32_imm32,
		// Token: 0x040016A6 RID: 5798
		Adc_rm64_imm32,
		// Token: 0x040016A7 RID: 5799
		Sbb_rm16_imm16,
		// Token: 0x040016A8 RID: 5800
		Sbb_rm32_imm32,
		// Token: 0x040016A9 RID: 5801
		Sbb_rm64_imm32,
		// Token: 0x040016AA RID: 5802
		And_rm16_imm16,
		// Token: 0x040016AB RID: 5803
		And_rm32_imm32,
		// Token: 0x040016AC RID: 5804
		And_rm64_imm32,
		// Token: 0x040016AD RID: 5805
		Sub_rm16_imm16,
		// Token: 0x040016AE RID: 5806
		Sub_rm32_imm32,
		// Token: 0x040016AF RID: 5807
		Sub_rm64_imm32,
		// Token: 0x040016B0 RID: 5808
		Xor_rm16_imm16,
		// Token: 0x040016B1 RID: 5809
		Xor_rm32_imm32,
		// Token: 0x040016B2 RID: 5810
		Xor_rm64_imm32,
		// Token: 0x040016B3 RID: 5811
		Cmp_rm16_imm16,
		// Token: 0x040016B4 RID: 5812
		Cmp_rm32_imm32,
		// Token: 0x040016B5 RID: 5813
		Cmp_rm64_imm32,
		// Token: 0x040016B6 RID: 5814
		Add_rm8_imm8_82,
		// Token: 0x040016B7 RID: 5815
		Or_rm8_imm8_82,
		// Token: 0x040016B8 RID: 5816
		Adc_rm8_imm8_82,
		// Token: 0x040016B9 RID: 5817
		Sbb_rm8_imm8_82,
		// Token: 0x040016BA RID: 5818
		And_rm8_imm8_82,
		// Token: 0x040016BB RID: 5819
		Sub_rm8_imm8_82,
		// Token: 0x040016BC RID: 5820
		Xor_rm8_imm8_82,
		// Token: 0x040016BD RID: 5821
		Cmp_rm8_imm8_82,
		// Token: 0x040016BE RID: 5822
		Add_rm16_imm8,
		// Token: 0x040016BF RID: 5823
		Add_rm32_imm8,
		// Token: 0x040016C0 RID: 5824
		Add_rm64_imm8,
		// Token: 0x040016C1 RID: 5825
		Or_rm16_imm8,
		// Token: 0x040016C2 RID: 5826
		Or_rm32_imm8,
		// Token: 0x040016C3 RID: 5827
		Or_rm64_imm8,
		// Token: 0x040016C4 RID: 5828
		Adc_rm16_imm8,
		// Token: 0x040016C5 RID: 5829
		Adc_rm32_imm8,
		// Token: 0x040016C6 RID: 5830
		Adc_rm64_imm8,
		// Token: 0x040016C7 RID: 5831
		Sbb_rm16_imm8,
		// Token: 0x040016C8 RID: 5832
		Sbb_rm32_imm8,
		// Token: 0x040016C9 RID: 5833
		Sbb_rm64_imm8,
		// Token: 0x040016CA RID: 5834
		And_rm16_imm8,
		// Token: 0x040016CB RID: 5835
		And_rm32_imm8,
		// Token: 0x040016CC RID: 5836
		And_rm64_imm8,
		// Token: 0x040016CD RID: 5837
		Sub_rm16_imm8,
		// Token: 0x040016CE RID: 5838
		Sub_rm32_imm8,
		// Token: 0x040016CF RID: 5839
		Sub_rm64_imm8,
		// Token: 0x040016D0 RID: 5840
		Xor_rm16_imm8,
		// Token: 0x040016D1 RID: 5841
		Xor_rm32_imm8,
		// Token: 0x040016D2 RID: 5842
		Xor_rm64_imm8,
		// Token: 0x040016D3 RID: 5843
		Cmp_rm16_imm8,
		// Token: 0x040016D4 RID: 5844
		Cmp_rm32_imm8,
		// Token: 0x040016D5 RID: 5845
		Cmp_rm64_imm8,
		// Token: 0x040016D6 RID: 5846
		Test_rm8_r8,
		// Token: 0x040016D7 RID: 5847
		Test_rm16_r16,
		// Token: 0x040016D8 RID: 5848
		Test_rm32_r32,
		// Token: 0x040016D9 RID: 5849
		Test_rm64_r64,
		// Token: 0x040016DA RID: 5850
		Xchg_rm8_r8,
		// Token: 0x040016DB RID: 5851
		Xchg_rm16_r16,
		// Token: 0x040016DC RID: 5852
		Xchg_rm32_r32,
		// Token: 0x040016DD RID: 5853
		Xchg_rm64_r64,
		// Token: 0x040016DE RID: 5854
		Mov_rm8_r8,
		// Token: 0x040016DF RID: 5855
		Mov_rm16_r16,
		// Token: 0x040016E0 RID: 5856
		Mov_rm32_r32,
		// Token: 0x040016E1 RID: 5857
		Mov_rm64_r64,
		// Token: 0x040016E2 RID: 5858
		Mov_r8_rm8,
		// Token: 0x040016E3 RID: 5859
		Mov_r16_rm16,
		// Token: 0x040016E4 RID: 5860
		Mov_r32_rm32,
		// Token: 0x040016E5 RID: 5861
		Mov_r64_rm64,
		// Token: 0x040016E6 RID: 5862
		Mov_rm16_Sreg,
		// Token: 0x040016E7 RID: 5863
		Mov_r32m16_Sreg,
		// Token: 0x040016E8 RID: 5864
		Mov_r64m16_Sreg,
		// Token: 0x040016E9 RID: 5865
		Lea_r16_m,
		// Token: 0x040016EA RID: 5866
		Lea_r32_m,
		// Token: 0x040016EB RID: 5867
		Lea_r64_m,
		// Token: 0x040016EC RID: 5868
		Mov_Sreg_rm16,
		// Token: 0x040016ED RID: 5869
		Mov_Sreg_r32m16,
		// Token: 0x040016EE RID: 5870
		Mov_Sreg_r64m16,
		// Token: 0x040016EF RID: 5871
		Pop_rm16,
		// Token: 0x040016F0 RID: 5872
		Pop_rm32,
		// Token: 0x040016F1 RID: 5873
		Pop_rm64,
		// Token: 0x040016F2 RID: 5874
		Nopw,
		// Token: 0x040016F3 RID: 5875
		Nopd,
		// Token: 0x040016F4 RID: 5876
		Nopq,
		// Token: 0x040016F5 RID: 5877
		Xchg_r16_AX,
		// Token: 0x040016F6 RID: 5878
		Xchg_r32_EAX,
		// Token: 0x040016F7 RID: 5879
		Xchg_r64_RAX,
		// Token: 0x040016F8 RID: 5880
		Pause,
		// Token: 0x040016F9 RID: 5881
		Cbw,
		// Token: 0x040016FA RID: 5882
		Cwde,
		// Token: 0x040016FB RID: 5883
		Cdqe,
		// Token: 0x040016FC RID: 5884
		Cwd,
		// Token: 0x040016FD RID: 5885
		Cdq,
		// Token: 0x040016FE RID: 5886
		Cqo,
		// Token: 0x040016FF RID: 5887
		Call_ptr1616,
		// Token: 0x04001700 RID: 5888
		Call_ptr1632,
		// Token: 0x04001701 RID: 5889
		Wait,
		// Token: 0x04001702 RID: 5890
		Pushfw,
		// Token: 0x04001703 RID: 5891
		Pushfd,
		// Token: 0x04001704 RID: 5892
		Pushfq,
		// Token: 0x04001705 RID: 5893
		Popfw,
		// Token: 0x04001706 RID: 5894
		Popfd,
		// Token: 0x04001707 RID: 5895
		Popfq,
		// Token: 0x04001708 RID: 5896
		Sahf,
		// Token: 0x04001709 RID: 5897
		Lahf,
		// Token: 0x0400170A RID: 5898
		Mov_AL_moffs8,
		// Token: 0x0400170B RID: 5899
		Mov_AX_moffs16,
		// Token: 0x0400170C RID: 5900
		Mov_EAX_moffs32,
		// Token: 0x0400170D RID: 5901
		Mov_RAX_moffs64,
		// Token: 0x0400170E RID: 5902
		Mov_moffs8_AL,
		// Token: 0x0400170F RID: 5903
		Mov_moffs16_AX,
		// Token: 0x04001710 RID: 5904
		Mov_moffs32_EAX,
		// Token: 0x04001711 RID: 5905
		Mov_moffs64_RAX,
		// Token: 0x04001712 RID: 5906
		Movsb_m8_m8,
		// Token: 0x04001713 RID: 5907
		Movsw_m16_m16,
		// Token: 0x04001714 RID: 5908
		Movsd_m32_m32,
		// Token: 0x04001715 RID: 5909
		Movsq_m64_m64,
		// Token: 0x04001716 RID: 5910
		Cmpsb_m8_m8,
		// Token: 0x04001717 RID: 5911
		Cmpsw_m16_m16,
		// Token: 0x04001718 RID: 5912
		Cmpsd_m32_m32,
		// Token: 0x04001719 RID: 5913
		Cmpsq_m64_m64,
		// Token: 0x0400171A RID: 5914
		Test_AL_imm8,
		// Token: 0x0400171B RID: 5915
		Test_AX_imm16,
		// Token: 0x0400171C RID: 5916
		Test_EAX_imm32,
		// Token: 0x0400171D RID: 5917
		Test_RAX_imm32,
		// Token: 0x0400171E RID: 5918
		Stosb_m8_AL,
		// Token: 0x0400171F RID: 5919
		Stosw_m16_AX,
		// Token: 0x04001720 RID: 5920
		Stosd_m32_EAX,
		// Token: 0x04001721 RID: 5921
		Stosq_m64_RAX,
		// Token: 0x04001722 RID: 5922
		Lodsb_AL_m8,
		// Token: 0x04001723 RID: 5923
		Lodsw_AX_m16,
		// Token: 0x04001724 RID: 5924
		Lodsd_EAX_m32,
		// Token: 0x04001725 RID: 5925
		Lodsq_RAX_m64,
		// Token: 0x04001726 RID: 5926
		Scasb_AL_m8,
		// Token: 0x04001727 RID: 5927
		Scasw_AX_m16,
		// Token: 0x04001728 RID: 5928
		Scasd_EAX_m32,
		// Token: 0x04001729 RID: 5929
		Scasq_RAX_m64,
		// Token: 0x0400172A RID: 5930
		Mov_r8_imm8,
		// Token: 0x0400172B RID: 5931
		Mov_r16_imm16,
		// Token: 0x0400172C RID: 5932
		Mov_r32_imm32,
		// Token: 0x0400172D RID: 5933
		Mov_r64_imm64,
		// Token: 0x0400172E RID: 5934
		Rol_rm8_imm8,
		// Token: 0x0400172F RID: 5935
		Ror_rm8_imm8,
		// Token: 0x04001730 RID: 5936
		Rcl_rm8_imm8,
		// Token: 0x04001731 RID: 5937
		Rcr_rm8_imm8,
		// Token: 0x04001732 RID: 5938
		Shl_rm8_imm8,
		// Token: 0x04001733 RID: 5939
		Shr_rm8_imm8,
		// Token: 0x04001734 RID: 5940
		Sal_rm8_imm8,
		// Token: 0x04001735 RID: 5941
		Sar_rm8_imm8,
		// Token: 0x04001736 RID: 5942
		Rol_rm16_imm8,
		// Token: 0x04001737 RID: 5943
		Rol_rm32_imm8,
		// Token: 0x04001738 RID: 5944
		Rol_rm64_imm8,
		// Token: 0x04001739 RID: 5945
		Ror_rm16_imm8,
		// Token: 0x0400173A RID: 5946
		Ror_rm32_imm8,
		// Token: 0x0400173B RID: 5947
		Ror_rm64_imm8,
		// Token: 0x0400173C RID: 5948
		Rcl_rm16_imm8,
		// Token: 0x0400173D RID: 5949
		Rcl_rm32_imm8,
		// Token: 0x0400173E RID: 5950
		Rcl_rm64_imm8,
		// Token: 0x0400173F RID: 5951
		Rcr_rm16_imm8,
		// Token: 0x04001740 RID: 5952
		Rcr_rm32_imm8,
		// Token: 0x04001741 RID: 5953
		Rcr_rm64_imm8,
		// Token: 0x04001742 RID: 5954
		Shl_rm16_imm8,
		// Token: 0x04001743 RID: 5955
		Shl_rm32_imm8,
		// Token: 0x04001744 RID: 5956
		Shl_rm64_imm8,
		// Token: 0x04001745 RID: 5957
		Shr_rm16_imm8,
		// Token: 0x04001746 RID: 5958
		Shr_rm32_imm8,
		// Token: 0x04001747 RID: 5959
		Shr_rm64_imm8,
		// Token: 0x04001748 RID: 5960
		Sal_rm16_imm8,
		// Token: 0x04001749 RID: 5961
		Sal_rm32_imm8,
		// Token: 0x0400174A RID: 5962
		Sal_rm64_imm8,
		// Token: 0x0400174B RID: 5963
		Sar_rm16_imm8,
		// Token: 0x0400174C RID: 5964
		Sar_rm32_imm8,
		// Token: 0x0400174D RID: 5965
		Sar_rm64_imm8,
		// Token: 0x0400174E RID: 5966
		Retnw_imm16,
		// Token: 0x0400174F RID: 5967
		Retnd_imm16,
		// Token: 0x04001750 RID: 5968
		Retnq_imm16,
		// Token: 0x04001751 RID: 5969
		Retnw,
		// Token: 0x04001752 RID: 5970
		Retnd,
		// Token: 0x04001753 RID: 5971
		Retnq,
		// Token: 0x04001754 RID: 5972
		Les_r16_m1616,
		// Token: 0x04001755 RID: 5973
		Les_r32_m1632,
		// Token: 0x04001756 RID: 5974
		Lds_r16_m1616,
		// Token: 0x04001757 RID: 5975
		Lds_r32_m1632,
		// Token: 0x04001758 RID: 5976
		Mov_rm8_imm8,
		// Token: 0x04001759 RID: 5977
		Xabort_imm8,
		// Token: 0x0400175A RID: 5978
		Mov_rm16_imm16,
		// Token: 0x0400175B RID: 5979
		Mov_rm32_imm32,
		// Token: 0x0400175C RID: 5980
		Mov_rm64_imm32,
		// Token: 0x0400175D RID: 5981
		Xbegin_rel16,
		// Token: 0x0400175E RID: 5982
		Xbegin_rel32,
		// Token: 0x0400175F RID: 5983
		Enterw_imm16_imm8,
		// Token: 0x04001760 RID: 5984
		Enterd_imm16_imm8,
		// Token: 0x04001761 RID: 5985
		Enterq_imm16_imm8,
		// Token: 0x04001762 RID: 5986
		Leavew,
		// Token: 0x04001763 RID: 5987
		Leaved,
		// Token: 0x04001764 RID: 5988
		Leaveq,
		// Token: 0x04001765 RID: 5989
		Retfw_imm16,
		// Token: 0x04001766 RID: 5990
		Retfd_imm16,
		// Token: 0x04001767 RID: 5991
		Retfq_imm16,
		// Token: 0x04001768 RID: 5992
		Retfw,
		// Token: 0x04001769 RID: 5993
		Retfd,
		// Token: 0x0400176A RID: 5994
		Retfq,
		// Token: 0x0400176B RID: 5995
		Int3,
		// Token: 0x0400176C RID: 5996
		Int_imm8,
		// Token: 0x0400176D RID: 5997
		Into,
		// Token: 0x0400176E RID: 5998
		Iretw,
		// Token: 0x0400176F RID: 5999
		Iretd,
		// Token: 0x04001770 RID: 6000
		Iretq,
		// Token: 0x04001771 RID: 6001
		Rol_rm8_1,
		// Token: 0x04001772 RID: 6002
		Ror_rm8_1,
		// Token: 0x04001773 RID: 6003
		Rcl_rm8_1,
		// Token: 0x04001774 RID: 6004
		Rcr_rm8_1,
		// Token: 0x04001775 RID: 6005
		Shl_rm8_1,
		// Token: 0x04001776 RID: 6006
		Shr_rm8_1,
		// Token: 0x04001777 RID: 6007
		Sal_rm8_1,
		// Token: 0x04001778 RID: 6008
		Sar_rm8_1,
		// Token: 0x04001779 RID: 6009
		Rol_rm16_1,
		// Token: 0x0400177A RID: 6010
		Rol_rm32_1,
		// Token: 0x0400177B RID: 6011
		Rol_rm64_1,
		// Token: 0x0400177C RID: 6012
		Ror_rm16_1,
		// Token: 0x0400177D RID: 6013
		Ror_rm32_1,
		// Token: 0x0400177E RID: 6014
		Ror_rm64_1,
		// Token: 0x0400177F RID: 6015
		Rcl_rm16_1,
		// Token: 0x04001780 RID: 6016
		Rcl_rm32_1,
		// Token: 0x04001781 RID: 6017
		Rcl_rm64_1,
		// Token: 0x04001782 RID: 6018
		Rcr_rm16_1,
		// Token: 0x04001783 RID: 6019
		Rcr_rm32_1,
		// Token: 0x04001784 RID: 6020
		Rcr_rm64_1,
		// Token: 0x04001785 RID: 6021
		Shl_rm16_1,
		// Token: 0x04001786 RID: 6022
		Shl_rm32_1,
		// Token: 0x04001787 RID: 6023
		Shl_rm64_1,
		// Token: 0x04001788 RID: 6024
		Shr_rm16_1,
		// Token: 0x04001789 RID: 6025
		Shr_rm32_1,
		// Token: 0x0400178A RID: 6026
		Shr_rm64_1,
		// Token: 0x0400178B RID: 6027
		Sal_rm16_1,
		// Token: 0x0400178C RID: 6028
		Sal_rm32_1,
		// Token: 0x0400178D RID: 6029
		Sal_rm64_1,
		// Token: 0x0400178E RID: 6030
		Sar_rm16_1,
		// Token: 0x0400178F RID: 6031
		Sar_rm32_1,
		// Token: 0x04001790 RID: 6032
		Sar_rm64_1,
		// Token: 0x04001791 RID: 6033
		Rol_rm8_CL,
		// Token: 0x04001792 RID: 6034
		Ror_rm8_CL,
		// Token: 0x04001793 RID: 6035
		Rcl_rm8_CL,
		// Token: 0x04001794 RID: 6036
		Rcr_rm8_CL,
		// Token: 0x04001795 RID: 6037
		Shl_rm8_CL,
		// Token: 0x04001796 RID: 6038
		Shr_rm8_CL,
		// Token: 0x04001797 RID: 6039
		Sal_rm8_CL,
		// Token: 0x04001798 RID: 6040
		Sar_rm8_CL,
		// Token: 0x04001799 RID: 6041
		Rol_rm16_CL,
		// Token: 0x0400179A RID: 6042
		Rol_rm32_CL,
		// Token: 0x0400179B RID: 6043
		Rol_rm64_CL,
		// Token: 0x0400179C RID: 6044
		Ror_rm16_CL,
		// Token: 0x0400179D RID: 6045
		Ror_rm32_CL,
		// Token: 0x0400179E RID: 6046
		Ror_rm64_CL,
		// Token: 0x0400179F RID: 6047
		Rcl_rm16_CL,
		// Token: 0x040017A0 RID: 6048
		Rcl_rm32_CL,
		// Token: 0x040017A1 RID: 6049
		Rcl_rm64_CL,
		// Token: 0x040017A2 RID: 6050
		Rcr_rm16_CL,
		// Token: 0x040017A3 RID: 6051
		Rcr_rm32_CL,
		// Token: 0x040017A4 RID: 6052
		Rcr_rm64_CL,
		// Token: 0x040017A5 RID: 6053
		Shl_rm16_CL,
		// Token: 0x040017A6 RID: 6054
		Shl_rm32_CL,
		// Token: 0x040017A7 RID: 6055
		Shl_rm64_CL,
		// Token: 0x040017A8 RID: 6056
		Shr_rm16_CL,
		// Token: 0x040017A9 RID: 6057
		Shr_rm32_CL,
		// Token: 0x040017AA RID: 6058
		Shr_rm64_CL,
		// Token: 0x040017AB RID: 6059
		Sal_rm16_CL,
		// Token: 0x040017AC RID: 6060
		Sal_rm32_CL,
		// Token: 0x040017AD RID: 6061
		Sal_rm64_CL,
		// Token: 0x040017AE RID: 6062
		Sar_rm16_CL,
		// Token: 0x040017AF RID: 6063
		Sar_rm32_CL,
		// Token: 0x040017B0 RID: 6064
		Sar_rm64_CL,
		// Token: 0x040017B1 RID: 6065
		Aam_imm8,
		// Token: 0x040017B2 RID: 6066
		Aad_imm8,
		// Token: 0x040017B3 RID: 6067
		Salc,
		// Token: 0x040017B4 RID: 6068
		Xlat_m8,
		// Token: 0x040017B5 RID: 6069
		Fadd_m32fp,
		// Token: 0x040017B6 RID: 6070
		Fmul_m32fp,
		// Token: 0x040017B7 RID: 6071
		Fcom_m32fp,
		// Token: 0x040017B8 RID: 6072
		Fcomp_m32fp,
		// Token: 0x040017B9 RID: 6073
		Fsub_m32fp,
		// Token: 0x040017BA RID: 6074
		Fsubr_m32fp,
		// Token: 0x040017BB RID: 6075
		Fdiv_m32fp,
		// Token: 0x040017BC RID: 6076
		Fdivr_m32fp,
		// Token: 0x040017BD RID: 6077
		Fadd_st0_sti,
		// Token: 0x040017BE RID: 6078
		Fmul_st0_sti,
		// Token: 0x040017BF RID: 6079
		Fcom_st0_sti,
		// Token: 0x040017C0 RID: 6080
		Fcomp_st0_sti,
		// Token: 0x040017C1 RID: 6081
		Fsub_st0_sti,
		// Token: 0x040017C2 RID: 6082
		Fsubr_st0_sti,
		// Token: 0x040017C3 RID: 6083
		Fdiv_st0_sti,
		// Token: 0x040017C4 RID: 6084
		Fdivr_st0_sti,
		// Token: 0x040017C5 RID: 6085
		Fld_m32fp,
		// Token: 0x040017C6 RID: 6086
		Fst_m32fp,
		// Token: 0x040017C7 RID: 6087
		Fstp_m32fp,
		// Token: 0x040017C8 RID: 6088
		Fldenv_m14byte,
		// Token: 0x040017C9 RID: 6089
		Fldenv_m28byte,
		// Token: 0x040017CA RID: 6090
		Fldcw_m2byte,
		// Token: 0x040017CB RID: 6091
		Fnstenv_m14byte,
		// Token: 0x040017CC RID: 6092
		Fstenv_m14byte,
		// Token: 0x040017CD RID: 6093
		Fnstenv_m28byte,
		// Token: 0x040017CE RID: 6094
		Fstenv_m28byte,
		// Token: 0x040017CF RID: 6095
		Fnstcw_m2byte,
		// Token: 0x040017D0 RID: 6096
		Fstcw_m2byte,
		// Token: 0x040017D1 RID: 6097
		Fld_sti,
		// Token: 0x040017D2 RID: 6098
		Fxch_st0_sti,
		// Token: 0x040017D3 RID: 6099
		Fnop,
		// Token: 0x040017D4 RID: 6100
		Fstpnce_sti,
		// Token: 0x040017D5 RID: 6101
		Fchs,
		// Token: 0x040017D6 RID: 6102
		Fabs,
		// Token: 0x040017D7 RID: 6103
		Ftst,
		// Token: 0x040017D8 RID: 6104
		Fxam,
		// Token: 0x040017D9 RID: 6105
		Fld1,
		// Token: 0x040017DA RID: 6106
		Fldl2t,
		// Token: 0x040017DB RID: 6107
		Fldl2e,
		// Token: 0x040017DC RID: 6108
		Fldpi,
		// Token: 0x040017DD RID: 6109
		Fldlg2,
		// Token: 0x040017DE RID: 6110
		Fldln2,
		// Token: 0x040017DF RID: 6111
		Fldz,
		// Token: 0x040017E0 RID: 6112
		F2xm1,
		// Token: 0x040017E1 RID: 6113
		Fyl2x,
		// Token: 0x040017E2 RID: 6114
		Fptan,
		// Token: 0x040017E3 RID: 6115
		Fpatan,
		// Token: 0x040017E4 RID: 6116
		Fxtract,
		// Token: 0x040017E5 RID: 6117
		Fprem1,
		// Token: 0x040017E6 RID: 6118
		Fdecstp,
		// Token: 0x040017E7 RID: 6119
		Fincstp,
		// Token: 0x040017E8 RID: 6120
		Fprem,
		// Token: 0x040017E9 RID: 6121
		Fyl2xp1,
		// Token: 0x040017EA RID: 6122
		Fsqrt,
		// Token: 0x040017EB RID: 6123
		Fsincos,
		// Token: 0x040017EC RID: 6124
		Frndint,
		// Token: 0x040017ED RID: 6125
		Fscale,
		// Token: 0x040017EE RID: 6126
		Fsin,
		// Token: 0x040017EF RID: 6127
		Fcos,
		// Token: 0x040017F0 RID: 6128
		Fiadd_m32int,
		// Token: 0x040017F1 RID: 6129
		Fimul_m32int,
		// Token: 0x040017F2 RID: 6130
		Ficom_m32int,
		// Token: 0x040017F3 RID: 6131
		Ficomp_m32int,
		// Token: 0x040017F4 RID: 6132
		Fisub_m32int,
		// Token: 0x040017F5 RID: 6133
		Fisubr_m32int,
		// Token: 0x040017F6 RID: 6134
		Fidiv_m32int,
		// Token: 0x040017F7 RID: 6135
		Fidivr_m32int,
		// Token: 0x040017F8 RID: 6136
		Fcmovb_st0_sti,
		// Token: 0x040017F9 RID: 6137
		Fcmove_st0_sti,
		// Token: 0x040017FA RID: 6138
		Fcmovbe_st0_sti,
		// Token: 0x040017FB RID: 6139
		Fcmovu_st0_sti,
		// Token: 0x040017FC RID: 6140
		Fucompp,
		// Token: 0x040017FD RID: 6141
		Fild_m32int,
		// Token: 0x040017FE RID: 6142
		Fisttp_m32int,
		// Token: 0x040017FF RID: 6143
		Fist_m32int,
		// Token: 0x04001800 RID: 6144
		Fistp_m32int,
		// Token: 0x04001801 RID: 6145
		Fld_m80fp,
		// Token: 0x04001802 RID: 6146
		Fstp_m80fp,
		// Token: 0x04001803 RID: 6147
		Fcmovnb_st0_sti,
		// Token: 0x04001804 RID: 6148
		Fcmovne_st0_sti,
		// Token: 0x04001805 RID: 6149
		Fcmovnbe_st0_sti,
		// Token: 0x04001806 RID: 6150
		Fcmovnu_st0_sti,
		// Token: 0x04001807 RID: 6151
		Fneni,
		// Token: 0x04001808 RID: 6152
		Feni,
		// Token: 0x04001809 RID: 6153
		Fndisi,
		// Token: 0x0400180A RID: 6154
		Fdisi,
		// Token: 0x0400180B RID: 6155
		Fnclex,
		// Token: 0x0400180C RID: 6156
		Fclex,
		// Token: 0x0400180D RID: 6157
		Fninit,
		// Token: 0x0400180E RID: 6158
		Finit,
		// Token: 0x0400180F RID: 6159
		Fnsetpm,
		// Token: 0x04001810 RID: 6160
		Fsetpm,
		// Token: 0x04001811 RID: 6161
		Frstpm,
		// Token: 0x04001812 RID: 6162
		Fucomi_st0_sti,
		// Token: 0x04001813 RID: 6163
		Fcomi_st0_sti,
		// Token: 0x04001814 RID: 6164
		Fadd_m64fp,
		// Token: 0x04001815 RID: 6165
		Fmul_m64fp,
		// Token: 0x04001816 RID: 6166
		Fcom_m64fp,
		// Token: 0x04001817 RID: 6167
		Fcomp_m64fp,
		// Token: 0x04001818 RID: 6168
		Fsub_m64fp,
		// Token: 0x04001819 RID: 6169
		Fsubr_m64fp,
		// Token: 0x0400181A RID: 6170
		Fdiv_m64fp,
		// Token: 0x0400181B RID: 6171
		Fdivr_m64fp,
		// Token: 0x0400181C RID: 6172
		Fadd_sti_st0,
		// Token: 0x0400181D RID: 6173
		Fmul_sti_st0,
		// Token: 0x0400181E RID: 6174
		Fcom_st0_sti_DCD0,
		// Token: 0x0400181F RID: 6175
		Fcomp_st0_sti_DCD8,
		// Token: 0x04001820 RID: 6176
		Fsubr_sti_st0,
		// Token: 0x04001821 RID: 6177
		Fsub_sti_st0,
		// Token: 0x04001822 RID: 6178
		Fdivr_sti_st0,
		// Token: 0x04001823 RID: 6179
		Fdiv_sti_st0,
		// Token: 0x04001824 RID: 6180
		Fld_m64fp,
		// Token: 0x04001825 RID: 6181
		Fisttp_m64int,
		// Token: 0x04001826 RID: 6182
		Fst_m64fp,
		// Token: 0x04001827 RID: 6183
		Fstp_m64fp,
		// Token: 0x04001828 RID: 6184
		Frstor_m94byte,
		// Token: 0x04001829 RID: 6185
		Frstor_m108byte,
		// Token: 0x0400182A RID: 6186
		Fnsave_m94byte,
		// Token: 0x0400182B RID: 6187
		Fsave_m94byte,
		// Token: 0x0400182C RID: 6188
		Fnsave_m108byte,
		// Token: 0x0400182D RID: 6189
		Fsave_m108byte,
		// Token: 0x0400182E RID: 6190
		Fnstsw_m2byte,
		// Token: 0x0400182F RID: 6191
		Fstsw_m2byte,
		// Token: 0x04001830 RID: 6192
		Ffree_sti,
		// Token: 0x04001831 RID: 6193
		Fxch_st0_sti_DDC8,
		// Token: 0x04001832 RID: 6194
		Fst_sti,
		// Token: 0x04001833 RID: 6195
		Fstp_sti,
		// Token: 0x04001834 RID: 6196
		Fucom_st0_sti,
		// Token: 0x04001835 RID: 6197
		Fucomp_st0_sti,
		// Token: 0x04001836 RID: 6198
		Fiadd_m16int,
		// Token: 0x04001837 RID: 6199
		Fimul_m16int,
		// Token: 0x04001838 RID: 6200
		Ficom_m16int,
		// Token: 0x04001839 RID: 6201
		Ficomp_m16int,
		// Token: 0x0400183A RID: 6202
		Fisub_m16int,
		// Token: 0x0400183B RID: 6203
		Fisubr_m16int,
		// Token: 0x0400183C RID: 6204
		Fidiv_m16int,
		// Token: 0x0400183D RID: 6205
		Fidivr_m16int,
		// Token: 0x0400183E RID: 6206
		Faddp_sti_st0,
		// Token: 0x0400183F RID: 6207
		Fmulp_sti_st0,
		// Token: 0x04001840 RID: 6208
		Fcomp_st0_sti_DED0,
		// Token: 0x04001841 RID: 6209
		Fcompp,
		// Token: 0x04001842 RID: 6210
		Fsubrp_sti_st0,
		// Token: 0x04001843 RID: 6211
		Fsubp_sti_st0,
		// Token: 0x04001844 RID: 6212
		Fdivrp_sti_st0,
		// Token: 0x04001845 RID: 6213
		Fdivp_sti_st0,
		// Token: 0x04001846 RID: 6214
		Fild_m16int,
		// Token: 0x04001847 RID: 6215
		Fisttp_m16int,
		// Token: 0x04001848 RID: 6216
		Fist_m16int,
		// Token: 0x04001849 RID: 6217
		Fistp_m16int,
		// Token: 0x0400184A RID: 6218
		Fbld_m80bcd,
		// Token: 0x0400184B RID: 6219
		Fild_m64int,
		// Token: 0x0400184C RID: 6220
		Fbstp_m80bcd,
		// Token: 0x0400184D RID: 6221
		Fistp_m64int,
		// Token: 0x0400184E RID: 6222
		Ffreep_sti,
		// Token: 0x0400184F RID: 6223
		Fxch_st0_sti_DFC8,
		// Token: 0x04001850 RID: 6224
		Fstp_sti_DFD0,
		// Token: 0x04001851 RID: 6225
		Fstp_sti_DFD8,
		// Token: 0x04001852 RID: 6226
		Fnstsw_AX,
		// Token: 0x04001853 RID: 6227
		Fstsw_AX,
		// Token: 0x04001854 RID: 6228
		Fstdw_AX,
		// Token: 0x04001855 RID: 6229
		Fstsg_AX,
		// Token: 0x04001856 RID: 6230
		Fucomip_st0_sti,
		// Token: 0x04001857 RID: 6231
		Fcomip_st0_sti,
		// Token: 0x04001858 RID: 6232
		Loopne_rel8_16_CX,
		// Token: 0x04001859 RID: 6233
		Loopne_rel8_32_CX,
		// Token: 0x0400185A RID: 6234
		Loopne_rel8_16_ECX,
		// Token: 0x0400185B RID: 6235
		Loopne_rel8_32_ECX,
		// Token: 0x0400185C RID: 6236
		Loopne_rel8_64_ECX,
		// Token: 0x0400185D RID: 6237
		Loopne_rel8_16_RCX,
		// Token: 0x0400185E RID: 6238
		Loopne_rel8_64_RCX,
		// Token: 0x0400185F RID: 6239
		Loope_rel8_16_CX,
		// Token: 0x04001860 RID: 6240
		Loope_rel8_32_CX,
		// Token: 0x04001861 RID: 6241
		Loope_rel8_16_ECX,
		// Token: 0x04001862 RID: 6242
		Loope_rel8_32_ECX,
		// Token: 0x04001863 RID: 6243
		Loope_rel8_64_ECX,
		// Token: 0x04001864 RID: 6244
		Loope_rel8_16_RCX,
		// Token: 0x04001865 RID: 6245
		Loope_rel8_64_RCX,
		// Token: 0x04001866 RID: 6246
		Loop_rel8_16_CX,
		// Token: 0x04001867 RID: 6247
		Loop_rel8_32_CX,
		// Token: 0x04001868 RID: 6248
		Loop_rel8_16_ECX,
		// Token: 0x04001869 RID: 6249
		Loop_rel8_32_ECX,
		// Token: 0x0400186A RID: 6250
		Loop_rel8_64_ECX,
		// Token: 0x0400186B RID: 6251
		Loop_rel8_16_RCX,
		// Token: 0x0400186C RID: 6252
		Loop_rel8_64_RCX,
		// Token: 0x0400186D RID: 6253
		Jcxz_rel8_16,
		// Token: 0x0400186E RID: 6254
		Jcxz_rel8_32,
		// Token: 0x0400186F RID: 6255
		Jecxz_rel8_16,
		// Token: 0x04001870 RID: 6256
		Jecxz_rel8_32,
		// Token: 0x04001871 RID: 6257
		Jecxz_rel8_64,
		// Token: 0x04001872 RID: 6258
		Jrcxz_rel8_16,
		// Token: 0x04001873 RID: 6259
		Jrcxz_rel8_64,
		// Token: 0x04001874 RID: 6260
		In_AL_imm8,
		// Token: 0x04001875 RID: 6261
		In_AX_imm8,
		// Token: 0x04001876 RID: 6262
		In_EAX_imm8,
		// Token: 0x04001877 RID: 6263
		Out_imm8_AL,
		// Token: 0x04001878 RID: 6264
		Out_imm8_AX,
		// Token: 0x04001879 RID: 6265
		Out_imm8_EAX,
		// Token: 0x0400187A RID: 6266
		Call_rel16,
		// Token: 0x0400187B RID: 6267
		Call_rel32_32,
		// Token: 0x0400187C RID: 6268
		Call_rel32_64,
		// Token: 0x0400187D RID: 6269
		Jmp_rel16,
		// Token: 0x0400187E RID: 6270
		Jmp_rel32_32,
		// Token: 0x0400187F RID: 6271
		Jmp_rel32_64,
		// Token: 0x04001880 RID: 6272
		Jmp_ptr1616,
		// Token: 0x04001881 RID: 6273
		Jmp_ptr1632,
		// Token: 0x04001882 RID: 6274
		Jmp_rel8_16,
		// Token: 0x04001883 RID: 6275
		Jmp_rel8_32,
		// Token: 0x04001884 RID: 6276
		Jmp_rel8_64,
		// Token: 0x04001885 RID: 6277
		In_AL_DX,
		// Token: 0x04001886 RID: 6278
		In_AX_DX,
		// Token: 0x04001887 RID: 6279
		In_EAX_DX,
		// Token: 0x04001888 RID: 6280
		Out_DX_AL,
		// Token: 0x04001889 RID: 6281
		Out_DX_AX,
		// Token: 0x0400188A RID: 6282
		Out_DX_EAX,
		// Token: 0x0400188B RID: 6283
		Int1,
		// Token: 0x0400188C RID: 6284
		Hlt,
		// Token: 0x0400188D RID: 6285
		Cmc,
		// Token: 0x0400188E RID: 6286
		Test_rm8_imm8,
		// Token: 0x0400188F RID: 6287
		Test_rm8_imm8_F6r1,
		// Token: 0x04001890 RID: 6288
		Not_rm8,
		// Token: 0x04001891 RID: 6289
		Neg_rm8,
		// Token: 0x04001892 RID: 6290
		Mul_rm8,
		// Token: 0x04001893 RID: 6291
		Imul_rm8,
		// Token: 0x04001894 RID: 6292
		Div_rm8,
		// Token: 0x04001895 RID: 6293
		Idiv_rm8,
		// Token: 0x04001896 RID: 6294
		Test_rm16_imm16,
		// Token: 0x04001897 RID: 6295
		Test_rm32_imm32,
		// Token: 0x04001898 RID: 6296
		Test_rm64_imm32,
		// Token: 0x04001899 RID: 6297
		Test_rm16_imm16_F7r1,
		// Token: 0x0400189A RID: 6298
		Test_rm32_imm32_F7r1,
		// Token: 0x0400189B RID: 6299
		Test_rm64_imm32_F7r1,
		// Token: 0x0400189C RID: 6300
		Not_rm16,
		// Token: 0x0400189D RID: 6301
		Not_rm32,
		// Token: 0x0400189E RID: 6302
		Not_rm64,
		// Token: 0x0400189F RID: 6303
		Neg_rm16,
		// Token: 0x040018A0 RID: 6304
		Neg_rm32,
		// Token: 0x040018A1 RID: 6305
		Neg_rm64,
		// Token: 0x040018A2 RID: 6306
		Mul_rm16,
		// Token: 0x040018A3 RID: 6307
		Mul_rm32,
		// Token: 0x040018A4 RID: 6308
		Mul_rm64,
		// Token: 0x040018A5 RID: 6309
		Imul_rm16,
		// Token: 0x040018A6 RID: 6310
		Imul_rm32,
		// Token: 0x040018A7 RID: 6311
		Imul_rm64,
		// Token: 0x040018A8 RID: 6312
		Div_rm16,
		// Token: 0x040018A9 RID: 6313
		Div_rm32,
		// Token: 0x040018AA RID: 6314
		Div_rm64,
		// Token: 0x040018AB RID: 6315
		Idiv_rm16,
		// Token: 0x040018AC RID: 6316
		Idiv_rm32,
		// Token: 0x040018AD RID: 6317
		Idiv_rm64,
		// Token: 0x040018AE RID: 6318
		Clc,
		// Token: 0x040018AF RID: 6319
		Stc,
		// Token: 0x040018B0 RID: 6320
		Cli,
		// Token: 0x040018B1 RID: 6321
		Sti,
		// Token: 0x040018B2 RID: 6322
		Cld,
		// Token: 0x040018B3 RID: 6323
		Std,
		// Token: 0x040018B4 RID: 6324
		Inc_rm8,
		// Token: 0x040018B5 RID: 6325
		Dec_rm8,
		// Token: 0x040018B6 RID: 6326
		Inc_rm16,
		// Token: 0x040018B7 RID: 6327
		Inc_rm32,
		// Token: 0x040018B8 RID: 6328
		Inc_rm64,
		// Token: 0x040018B9 RID: 6329
		Dec_rm16,
		// Token: 0x040018BA RID: 6330
		Dec_rm32,
		// Token: 0x040018BB RID: 6331
		Dec_rm64,
		// Token: 0x040018BC RID: 6332
		Call_rm16,
		// Token: 0x040018BD RID: 6333
		Call_rm32,
		// Token: 0x040018BE RID: 6334
		Call_rm64,
		// Token: 0x040018BF RID: 6335
		Call_m1616,
		// Token: 0x040018C0 RID: 6336
		Call_m1632,
		// Token: 0x040018C1 RID: 6337
		Call_m1664,
		// Token: 0x040018C2 RID: 6338
		Jmp_rm16,
		// Token: 0x040018C3 RID: 6339
		Jmp_rm32,
		// Token: 0x040018C4 RID: 6340
		Jmp_rm64,
		// Token: 0x040018C5 RID: 6341
		Jmp_m1616,
		// Token: 0x040018C6 RID: 6342
		Jmp_m1632,
		// Token: 0x040018C7 RID: 6343
		Jmp_m1664,
		// Token: 0x040018C8 RID: 6344
		Push_rm16,
		// Token: 0x040018C9 RID: 6345
		Push_rm32,
		// Token: 0x040018CA RID: 6346
		Push_rm64,
		// Token: 0x040018CB RID: 6347
		Sldt_rm16,
		// Token: 0x040018CC RID: 6348
		Sldt_r32m16,
		// Token: 0x040018CD RID: 6349
		Sldt_r64m16,
		// Token: 0x040018CE RID: 6350
		Str_rm16,
		// Token: 0x040018CF RID: 6351
		Str_r32m16,
		// Token: 0x040018D0 RID: 6352
		Str_r64m16,
		// Token: 0x040018D1 RID: 6353
		Lldt_rm16,
		// Token: 0x040018D2 RID: 6354
		Lldt_r32m16,
		// Token: 0x040018D3 RID: 6355
		Lldt_r64m16,
		// Token: 0x040018D4 RID: 6356
		Ltr_rm16,
		// Token: 0x040018D5 RID: 6357
		Ltr_r32m16,
		// Token: 0x040018D6 RID: 6358
		Ltr_r64m16,
		// Token: 0x040018D7 RID: 6359
		Verr_rm16,
		// Token: 0x040018D8 RID: 6360
		Verr_r32m16,
		// Token: 0x040018D9 RID: 6361
		Verr_r64m16,
		// Token: 0x040018DA RID: 6362
		Verw_rm16,
		// Token: 0x040018DB RID: 6363
		Verw_r32m16,
		// Token: 0x040018DC RID: 6364
		Verw_r64m16,
		// Token: 0x040018DD RID: 6365
		Jmpe_rm16,
		// Token: 0x040018DE RID: 6366
		Jmpe_rm32,
		// Token: 0x040018DF RID: 6367
		Sgdt_m1632_16,
		// Token: 0x040018E0 RID: 6368
		Sgdt_m1632,
		// Token: 0x040018E1 RID: 6369
		Sgdt_m1664,
		// Token: 0x040018E2 RID: 6370
		Sidt_m1632_16,
		// Token: 0x040018E3 RID: 6371
		Sidt_m1632,
		// Token: 0x040018E4 RID: 6372
		Sidt_m1664,
		// Token: 0x040018E5 RID: 6373
		Lgdt_m1632_16,
		// Token: 0x040018E6 RID: 6374
		Lgdt_m1632,
		// Token: 0x040018E7 RID: 6375
		Lgdt_m1664,
		// Token: 0x040018E8 RID: 6376
		Lidt_m1632_16,
		// Token: 0x040018E9 RID: 6377
		Lidt_m1632,
		// Token: 0x040018EA RID: 6378
		Lidt_m1664,
		// Token: 0x040018EB RID: 6379
		Smsw_rm16,
		// Token: 0x040018EC RID: 6380
		Smsw_r32m16,
		// Token: 0x040018ED RID: 6381
		Smsw_r64m16,
		// Token: 0x040018EE RID: 6382
		Rstorssp_m64,
		// Token: 0x040018EF RID: 6383
		Lmsw_rm16,
		// Token: 0x040018F0 RID: 6384
		Lmsw_r32m16,
		// Token: 0x040018F1 RID: 6385
		Lmsw_r64m16,
		// Token: 0x040018F2 RID: 6386
		Invlpg_m,
		// Token: 0x040018F3 RID: 6387
		Enclv,
		// Token: 0x040018F4 RID: 6388
		Vmcall,
		// Token: 0x040018F5 RID: 6389
		Vmlaunch,
		// Token: 0x040018F6 RID: 6390
		Vmresume,
		// Token: 0x040018F7 RID: 6391
		Vmxoff,
		// Token: 0x040018F8 RID: 6392
		Pconfig,
		// Token: 0x040018F9 RID: 6393
		Monitorw,
		// Token: 0x040018FA RID: 6394
		Monitord,
		// Token: 0x040018FB RID: 6395
		Monitorq,
		// Token: 0x040018FC RID: 6396
		Mwait,
		// Token: 0x040018FD RID: 6397
		Clac,
		// Token: 0x040018FE RID: 6398
		Stac,
		// Token: 0x040018FF RID: 6399
		Encls,
		// Token: 0x04001900 RID: 6400
		Xgetbv,
		// Token: 0x04001901 RID: 6401
		Xsetbv,
		// Token: 0x04001902 RID: 6402
		Vmfunc,
		// Token: 0x04001903 RID: 6403
		Xend,
		// Token: 0x04001904 RID: 6404
		Xtest,
		// Token: 0x04001905 RID: 6405
		Enclu,
		// Token: 0x04001906 RID: 6406
		Vmrunw,
		// Token: 0x04001907 RID: 6407
		Vmrund,
		// Token: 0x04001908 RID: 6408
		Vmrunq,
		// Token: 0x04001909 RID: 6409
		Vmmcall,
		// Token: 0x0400190A RID: 6410
		Vmloadw,
		// Token: 0x0400190B RID: 6411
		Vmloadd,
		// Token: 0x0400190C RID: 6412
		Vmloadq,
		// Token: 0x0400190D RID: 6413
		Vmsavew,
		// Token: 0x0400190E RID: 6414
		Vmsaved,
		// Token: 0x0400190F RID: 6415
		Vmsaveq,
		// Token: 0x04001910 RID: 6416
		Stgi,
		// Token: 0x04001911 RID: 6417
		Clgi,
		// Token: 0x04001912 RID: 6418
		Skinit,
		// Token: 0x04001913 RID: 6419
		Invlpgaw,
		// Token: 0x04001914 RID: 6420
		Invlpgad,
		// Token: 0x04001915 RID: 6421
		Invlpgaq,
		// Token: 0x04001916 RID: 6422
		Setssbsy,
		// Token: 0x04001917 RID: 6423
		Saveprevssp,
		// Token: 0x04001918 RID: 6424
		Rdpkru,
		// Token: 0x04001919 RID: 6425
		Wrpkru,
		// Token: 0x0400191A RID: 6426
		Swapgs,
		// Token: 0x0400191B RID: 6427
		Rdtscp,
		// Token: 0x0400191C RID: 6428
		Monitorxw,
		// Token: 0x0400191D RID: 6429
		Monitorxd,
		// Token: 0x0400191E RID: 6430
		Monitorxq,
		// Token: 0x0400191F RID: 6431
		Mcommit,
		// Token: 0x04001920 RID: 6432
		Mwaitx,
		// Token: 0x04001921 RID: 6433
		Clzerow,
		// Token: 0x04001922 RID: 6434
		Clzerod,
		// Token: 0x04001923 RID: 6435
		Clzeroq,
		// Token: 0x04001924 RID: 6436
		Rdpru,
		// Token: 0x04001925 RID: 6437
		Lar_r16_rm16,
		// Token: 0x04001926 RID: 6438
		Lar_r32_r32m16,
		// Token: 0x04001927 RID: 6439
		Lar_r64_r64m16,
		// Token: 0x04001928 RID: 6440
		Lsl_r16_rm16,
		// Token: 0x04001929 RID: 6441
		Lsl_r32_r32m16,
		// Token: 0x0400192A RID: 6442
		Lsl_r64_r64m16,
		// Token: 0x0400192B RID: 6443
		Storeall,
		// Token: 0x0400192C RID: 6444
		Loadall286,
		// Token: 0x0400192D RID: 6445
		Syscall,
		// Token: 0x0400192E RID: 6446
		Clts,
		// Token: 0x0400192F RID: 6447
		Loadall386,
		// Token: 0x04001930 RID: 6448
		Sysretd,
		// Token: 0x04001931 RID: 6449
		Sysretq,
		// Token: 0x04001932 RID: 6450
		Invd,
		// Token: 0x04001933 RID: 6451
		Wbinvd,
		// Token: 0x04001934 RID: 6452
		Wbnoinvd,
		// Token: 0x04001935 RID: 6453
		Cl1invmb,
		// Token: 0x04001936 RID: 6454
		Ud2,
		// Token: 0x04001937 RID: 6455
		Reservednop_rm16_r16_0F0D,
		// Token: 0x04001938 RID: 6456
		Reservednop_rm32_r32_0F0D,
		// Token: 0x04001939 RID: 6457
		Reservednop_rm64_r64_0F0D,
		// Token: 0x0400193A RID: 6458
		Prefetch_m8,
		// Token: 0x0400193B RID: 6459
		Prefetchw_m8,
		// Token: 0x0400193C RID: 6460
		Prefetchwt1_m8,
		// Token: 0x0400193D RID: 6461
		Femms,
		// Token: 0x0400193E RID: 6462
		Umov_rm8_r8,
		// Token: 0x0400193F RID: 6463
		Umov_rm16_r16,
		// Token: 0x04001940 RID: 6464
		Umov_rm32_r32,
		// Token: 0x04001941 RID: 6465
		Umov_r8_rm8,
		// Token: 0x04001942 RID: 6466
		Umov_r16_rm16,
		// Token: 0x04001943 RID: 6467
		Umov_r32_rm32,
		// Token: 0x04001944 RID: 6468
		Movups_xmm_xmmm128,
		// Token: 0x04001945 RID: 6469
		VEX_Vmovups_xmm_xmmm128,
		// Token: 0x04001946 RID: 6470
		VEX_Vmovups_ymm_ymmm256,
		// Token: 0x04001947 RID: 6471
		EVEX_Vmovups_xmm_k1z_xmmm128,
		// Token: 0x04001948 RID: 6472
		EVEX_Vmovups_ymm_k1z_ymmm256,
		// Token: 0x04001949 RID: 6473
		EVEX_Vmovups_zmm_k1z_zmmm512,
		// Token: 0x0400194A RID: 6474
		Movupd_xmm_xmmm128,
		// Token: 0x0400194B RID: 6475
		VEX_Vmovupd_xmm_xmmm128,
		// Token: 0x0400194C RID: 6476
		VEX_Vmovupd_ymm_ymmm256,
		// Token: 0x0400194D RID: 6477
		EVEX_Vmovupd_xmm_k1z_xmmm128,
		// Token: 0x0400194E RID: 6478
		EVEX_Vmovupd_ymm_k1z_ymmm256,
		// Token: 0x0400194F RID: 6479
		EVEX_Vmovupd_zmm_k1z_zmmm512,
		// Token: 0x04001950 RID: 6480
		Movss_xmm_xmmm32,
		// Token: 0x04001951 RID: 6481
		VEX_Vmovss_xmm_xmm_xmm,
		// Token: 0x04001952 RID: 6482
		VEX_Vmovss_xmm_m32,
		// Token: 0x04001953 RID: 6483
		EVEX_Vmovss_xmm_k1z_xmm_xmm,
		// Token: 0x04001954 RID: 6484
		EVEX_Vmovss_xmm_k1z_m32,
		// Token: 0x04001955 RID: 6485
		Movsd_xmm_xmmm64,
		// Token: 0x04001956 RID: 6486
		VEX_Vmovsd_xmm_xmm_xmm,
		// Token: 0x04001957 RID: 6487
		VEX_Vmovsd_xmm_m64,
		// Token: 0x04001958 RID: 6488
		EVEX_Vmovsd_xmm_k1z_xmm_xmm,
		// Token: 0x04001959 RID: 6489
		EVEX_Vmovsd_xmm_k1z_m64,
		// Token: 0x0400195A RID: 6490
		Movups_xmmm128_xmm,
		// Token: 0x0400195B RID: 6491
		VEX_Vmovups_xmmm128_xmm,
		// Token: 0x0400195C RID: 6492
		VEX_Vmovups_ymmm256_ymm,
		// Token: 0x0400195D RID: 6493
		EVEX_Vmovups_xmmm128_k1z_xmm,
		// Token: 0x0400195E RID: 6494
		EVEX_Vmovups_ymmm256_k1z_ymm,
		// Token: 0x0400195F RID: 6495
		EVEX_Vmovups_zmmm512_k1z_zmm,
		// Token: 0x04001960 RID: 6496
		Movupd_xmmm128_xmm,
		// Token: 0x04001961 RID: 6497
		VEX_Vmovupd_xmmm128_xmm,
		// Token: 0x04001962 RID: 6498
		VEX_Vmovupd_ymmm256_ymm,
		// Token: 0x04001963 RID: 6499
		EVEX_Vmovupd_xmmm128_k1z_xmm,
		// Token: 0x04001964 RID: 6500
		EVEX_Vmovupd_ymmm256_k1z_ymm,
		// Token: 0x04001965 RID: 6501
		EVEX_Vmovupd_zmmm512_k1z_zmm,
		// Token: 0x04001966 RID: 6502
		Movss_xmmm32_xmm,
		// Token: 0x04001967 RID: 6503
		VEX_Vmovss_xmm_xmm_xmm_0F11,
		// Token: 0x04001968 RID: 6504
		VEX_Vmovss_m32_xmm,
		// Token: 0x04001969 RID: 6505
		EVEX_Vmovss_xmm_k1z_xmm_xmm_0F11,
		// Token: 0x0400196A RID: 6506
		EVEX_Vmovss_m32_k1_xmm,
		// Token: 0x0400196B RID: 6507
		Movsd_xmmm64_xmm,
		// Token: 0x0400196C RID: 6508
		VEX_Vmovsd_xmm_xmm_xmm_0F11,
		// Token: 0x0400196D RID: 6509
		VEX_Vmovsd_m64_xmm,
		// Token: 0x0400196E RID: 6510
		EVEX_Vmovsd_xmm_k1z_xmm_xmm_0F11,
		// Token: 0x0400196F RID: 6511
		EVEX_Vmovsd_m64_k1_xmm,
		// Token: 0x04001970 RID: 6512
		Movhlps_xmm_xmm,
		// Token: 0x04001971 RID: 6513
		Movlps_xmm_m64,
		// Token: 0x04001972 RID: 6514
		VEX_Vmovhlps_xmm_xmm_xmm,
		// Token: 0x04001973 RID: 6515
		VEX_Vmovlps_xmm_xmm_m64,
		// Token: 0x04001974 RID: 6516
		EVEX_Vmovhlps_xmm_xmm_xmm,
		// Token: 0x04001975 RID: 6517
		EVEX_Vmovlps_xmm_xmm_m64,
		// Token: 0x04001976 RID: 6518
		Movlpd_xmm_m64,
		// Token: 0x04001977 RID: 6519
		VEX_Vmovlpd_xmm_xmm_m64,
		// Token: 0x04001978 RID: 6520
		EVEX_Vmovlpd_xmm_xmm_m64,
		// Token: 0x04001979 RID: 6521
		Movsldup_xmm_xmmm128,
		// Token: 0x0400197A RID: 6522
		VEX_Vmovsldup_xmm_xmmm128,
		// Token: 0x0400197B RID: 6523
		VEX_Vmovsldup_ymm_ymmm256,
		// Token: 0x0400197C RID: 6524
		EVEX_Vmovsldup_xmm_k1z_xmmm128,
		// Token: 0x0400197D RID: 6525
		EVEX_Vmovsldup_ymm_k1z_ymmm256,
		// Token: 0x0400197E RID: 6526
		EVEX_Vmovsldup_zmm_k1z_zmmm512,
		// Token: 0x0400197F RID: 6527
		Movddup_xmm_xmmm64,
		// Token: 0x04001980 RID: 6528
		VEX_Vmovddup_xmm_xmmm64,
		// Token: 0x04001981 RID: 6529
		VEX_Vmovddup_ymm_ymmm256,
		// Token: 0x04001982 RID: 6530
		EVEX_Vmovddup_xmm_k1z_xmmm64,
		// Token: 0x04001983 RID: 6531
		EVEX_Vmovddup_ymm_k1z_ymmm256,
		// Token: 0x04001984 RID: 6532
		EVEX_Vmovddup_zmm_k1z_zmmm512,
		// Token: 0x04001985 RID: 6533
		Movlps_m64_xmm,
		// Token: 0x04001986 RID: 6534
		VEX_Vmovlps_m64_xmm,
		// Token: 0x04001987 RID: 6535
		EVEX_Vmovlps_m64_xmm,
		// Token: 0x04001988 RID: 6536
		Movlpd_m64_xmm,
		// Token: 0x04001989 RID: 6537
		VEX_Vmovlpd_m64_xmm,
		// Token: 0x0400198A RID: 6538
		EVEX_Vmovlpd_m64_xmm,
		// Token: 0x0400198B RID: 6539
		Unpcklps_xmm_xmmm128,
		// Token: 0x0400198C RID: 6540
		VEX_Vunpcklps_xmm_xmm_xmmm128,
		// Token: 0x0400198D RID: 6541
		VEX_Vunpcklps_ymm_ymm_ymmm256,
		// Token: 0x0400198E RID: 6542
		EVEX_Vunpcklps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400198F RID: 6543
		EVEX_Vunpcklps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001990 RID: 6544
		EVEX_Vunpcklps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001991 RID: 6545
		Unpcklpd_xmm_xmmm128,
		// Token: 0x04001992 RID: 6546
		VEX_Vunpcklpd_xmm_xmm_xmmm128,
		// Token: 0x04001993 RID: 6547
		VEX_Vunpcklpd_ymm_ymm_ymmm256,
		// Token: 0x04001994 RID: 6548
		EVEX_Vunpcklpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001995 RID: 6549
		EVEX_Vunpcklpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001996 RID: 6550
		EVEX_Vunpcklpd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001997 RID: 6551
		Unpckhps_xmm_xmmm128,
		// Token: 0x04001998 RID: 6552
		VEX_Vunpckhps_xmm_xmm_xmmm128,
		// Token: 0x04001999 RID: 6553
		VEX_Vunpckhps_ymm_ymm_ymmm256,
		// Token: 0x0400199A RID: 6554
		EVEX_Vunpckhps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400199B RID: 6555
		EVEX_Vunpckhps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400199C RID: 6556
		EVEX_Vunpckhps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x0400199D RID: 6557
		Unpckhpd_xmm_xmmm128,
		// Token: 0x0400199E RID: 6558
		VEX_Vunpckhpd_xmm_xmm_xmmm128,
		// Token: 0x0400199F RID: 6559
		VEX_Vunpckhpd_ymm_ymm_ymmm256,
		// Token: 0x040019A0 RID: 6560
		EVEX_Vunpckhpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040019A1 RID: 6561
		EVEX_Vunpckhpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040019A2 RID: 6562
		EVEX_Vunpckhpd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x040019A3 RID: 6563
		Movlhps_xmm_xmm,
		// Token: 0x040019A4 RID: 6564
		VEX_Vmovlhps_xmm_xmm_xmm,
		// Token: 0x040019A5 RID: 6565
		EVEX_Vmovlhps_xmm_xmm_xmm,
		// Token: 0x040019A6 RID: 6566
		Movhps_xmm_m64,
		// Token: 0x040019A7 RID: 6567
		VEX_Vmovhps_xmm_xmm_m64,
		// Token: 0x040019A8 RID: 6568
		EVEX_Vmovhps_xmm_xmm_m64,
		// Token: 0x040019A9 RID: 6569
		Movhpd_xmm_m64,
		// Token: 0x040019AA RID: 6570
		VEX_Vmovhpd_xmm_xmm_m64,
		// Token: 0x040019AB RID: 6571
		EVEX_Vmovhpd_xmm_xmm_m64,
		// Token: 0x040019AC RID: 6572
		Movshdup_xmm_xmmm128,
		// Token: 0x040019AD RID: 6573
		VEX_Vmovshdup_xmm_xmmm128,
		// Token: 0x040019AE RID: 6574
		VEX_Vmovshdup_ymm_ymmm256,
		// Token: 0x040019AF RID: 6575
		EVEX_Vmovshdup_xmm_k1z_xmmm128,
		// Token: 0x040019B0 RID: 6576
		EVEX_Vmovshdup_ymm_k1z_ymmm256,
		// Token: 0x040019B1 RID: 6577
		EVEX_Vmovshdup_zmm_k1z_zmmm512,
		// Token: 0x040019B2 RID: 6578
		Movhps_m64_xmm,
		// Token: 0x040019B3 RID: 6579
		VEX_Vmovhps_m64_xmm,
		// Token: 0x040019B4 RID: 6580
		EVEX_Vmovhps_m64_xmm,
		// Token: 0x040019B5 RID: 6581
		Movhpd_m64_xmm,
		// Token: 0x040019B6 RID: 6582
		VEX_Vmovhpd_m64_xmm,
		// Token: 0x040019B7 RID: 6583
		EVEX_Vmovhpd_m64_xmm,
		// Token: 0x040019B8 RID: 6584
		Reservednop_rm16_r16_0F18,
		// Token: 0x040019B9 RID: 6585
		Reservednop_rm32_r32_0F18,
		// Token: 0x040019BA RID: 6586
		Reservednop_rm64_r64_0F18,
		// Token: 0x040019BB RID: 6587
		Reservednop_rm16_r16_0F19,
		// Token: 0x040019BC RID: 6588
		Reservednop_rm32_r32_0F19,
		// Token: 0x040019BD RID: 6589
		Reservednop_rm64_r64_0F19,
		// Token: 0x040019BE RID: 6590
		Reservednop_rm16_r16_0F1A,
		// Token: 0x040019BF RID: 6591
		Reservednop_rm32_r32_0F1A,
		// Token: 0x040019C0 RID: 6592
		Reservednop_rm64_r64_0F1A,
		// Token: 0x040019C1 RID: 6593
		Reservednop_rm16_r16_0F1B,
		// Token: 0x040019C2 RID: 6594
		Reservednop_rm32_r32_0F1B,
		// Token: 0x040019C3 RID: 6595
		Reservednop_rm64_r64_0F1B,
		// Token: 0x040019C4 RID: 6596
		Reservednop_rm16_r16_0F1C,
		// Token: 0x040019C5 RID: 6597
		Reservednop_rm32_r32_0F1C,
		// Token: 0x040019C6 RID: 6598
		Reservednop_rm64_r64_0F1C,
		// Token: 0x040019C7 RID: 6599
		Reservednop_rm16_r16_0F1D,
		// Token: 0x040019C8 RID: 6600
		Reservednop_rm32_r32_0F1D,
		// Token: 0x040019C9 RID: 6601
		Reservednop_rm64_r64_0F1D,
		// Token: 0x040019CA RID: 6602
		Reservednop_rm16_r16_0F1E,
		// Token: 0x040019CB RID: 6603
		Reservednop_rm32_r32_0F1E,
		// Token: 0x040019CC RID: 6604
		Reservednop_rm64_r64_0F1E,
		// Token: 0x040019CD RID: 6605
		Reservednop_rm16_r16_0F1F,
		// Token: 0x040019CE RID: 6606
		Reservednop_rm32_r32_0F1F,
		// Token: 0x040019CF RID: 6607
		Reservednop_rm64_r64_0F1F,
		// Token: 0x040019D0 RID: 6608
		Prefetchnta_m8,
		// Token: 0x040019D1 RID: 6609
		Prefetcht0_m8,
		// Token: 0x040019D2 RID: 6610
		Prefetcht1_m8,
		// Token: 0x040019D3 RID: 6611
		Prefetcht2_m8,
		// Token: 0x040019D4 RID: 6612
		Bndldx_bnd_mib,
		// Token: 0x040019D5 RID: 6613
		Bndmov_bnd_bndm64,
		// Token: 0x040019D6 RID: 6614
		Bndmov_bnd_bndm128,
		// Token: 0x040019D7 RID: 6615
		Bndcl_bnd_rm32,
		// Token: 0x040019D8 RID: 6616
		Bndcl_bnd_rm64,
		// Token: 0x040019D9 RID: 6617
		Bndcu_bnd_rm32,
		// Token: 0x040019DA RID: 6618
		Bndcu_bnd_rm64,
		// Token: 0x040019DB RID: 6619
		Bndstx_mib_bnd,
		// Token: 0x040019DC RID: 6620
		Bndmov_bndm64_bnd,
		// Token: 0x040019DD RID: 6621
		Bndmov_bndm128_bnd,
		// Token: 0x040019DE RID: 6622
		Bndmk_bnd_m32,
		// Token: 0x040019DF RID: 6623
		Bndmk_bnd_m64,
		// Token: 0x040019E0 RID: 6624
		Bndcn_bnd_rm32,
		// Token: 0x040019E1 RID: 6625
		Bndcn_bnd_rm64,
		// Token: 0x040019E2 RID: 6626
		Cldemote_m8,
		// Token: 0x040019E3 RID: 6627
		Rdsspd_r32,
		// Token: 0x040019E4 RID: 6628
		Rdsspq_r64,
		// Token: 0x040019E5 RID: 6629
		Endbr64,
		// Token: 0x040019E6 RID: 6630
		Endbr32,
		// Token: 0x040019E7 RID: 6631
		Nop_rm16,
		// Token: 0x040019E8 RID: 6632
		Nop_rm32,
		// Token: 0x040019E9 RID: 6633
		Nop_rm64,
		// Token: 0x040019EA RID: 6634
		Mov_r32_cr,
		// Token: 0x040019EB RID: 6635
		Mov_r64_cr,
		// Token: 0x040019EC RID: 6636
		Mov_r32_dr,
		// Token: 0x040019ED RID: 6637
		Mov_r64_dr,
		// Token: 0x040019EE RID: 6638
		Mov_cr_r32,
		// Token: 0x040019EF RID: 6639
		Mov_cr_r64,
		// Token: 0x040019F0 RID: 6640
		Mov_dr_r32,
		// Token: 0x040019F1 RID: 6641
		Mov_dr_r64,
		// Token: 0x040019F2 RID: 6642
		Mov_r32_tr,
		// Token: 0x040019F3 RID: 6643
		Mov_tr_r32,
		// Token: 0x040019F4 RID: 6644
		Movaps_xmm_xmmm128,
		// Token: 0x040019F5 RID: 6645
		VEX_Vmovaps_xmm_xmmm128,
		// Token: 0x040019F6 RID: 6646
		VEX_Vmovaps_ymm_ymmm256,
		// Token: 0x040019F7 RID: 6647
		EVEX_Vmovaps_xmm_k1z_xmmm128,
		// Token: 0x040019F8 RID: 6648
		EVEX_Vmovaps_ymm_k1z_ymmm256,
		// Token: 0x040019F9 RID: 6649
		EVEX_Vmovaps_zmm_k1z_zmmm512,
		// Token: 0x040019FA RID: 6650
		Movapd_xmm_xmmm128,
		// Token: 0x040019FB RID: 6651
		VEX_Vmovapd_xmm_xmmm128,
		// Token: 0x040019FC RID: 6652
		VEX_Vmovapd_ymm_ymmm256,
		// Token: 0x040019FD RID: 6653
		EVEX_Vmovapd_xmm_k1z_xmmm128,
		// Token: 0x040019FE RID: 6654
		EVEX_Vmovapd_ymm_k1z_ymmm256,
		// Token: 0x040019FF RID: 6655
		EVEX_Vmovapd_zmm_k1z_zmmm512,
		// Token: 0x04001A00 RID: 6656
		Movaps_xmmm128_xmm,
		// Token: 0x04001A01 RID: 6657
		VEX_Vmovaps_xmmm128_xmm,
		// Token: 0x04001A02 RID: 6658
		VEX_Vmovaps_ymmm256_ymm,
		// Token: 0x04001A03 RID: 6659
		EVEX_Vmovaps_xmmm128_k1z_xmm,
		// Token: 0x04001A04 RID: 6660
		EVEX_Vmovaps_ymmm256_k1z_ymm,
		// Token: 0x04001A05 RID: 6661
		EVEX_Vmovaps_zmmm512_k1z_zmm,
		// Token: 0x04001A06 RID: 6662
		Movapd_xmmm128_xmm,
		// Token: 0x04001A07 RID: 6663
		VEX_Vmovapd_xmmm128_xmm,
		// Token: 0x04001A08 RID: 6664
		VEX_Vmovapd_ymmm256_ymm,
		// Token: 0x04001A09 RID: 6665
		EVEX_Vmovapd_xmmm128_k1z_xmm,
		// Token: 0x04001A0A RID: 6666
		EVEX_Vmovapd_ymmm256_k1z_ymm,
		// Token: 0x04001A0B RID: 6667
		EVEX_Vmovapd_zmmm512_k1z_zmm,
		// Token: 0x04001A0C RID: 6668
		Cvtpi2ps_xmm_mmm64,
		// Token: 0x04001A0D RID: 6669
		Cvtpi2pd_xmm_mmm64,
		// Token: 0x04001A0E RID: 6670
		Cvtsi2ss_xmm_rm32,
		// Token: 0x04001A0F RID: 6671
		Cvtsi2ss_xmm_rm64,
		// Token: 0x04001A10 RID: 6672
		VEX_Vcvtsi2ss_xmm_xmm_rm32,
		// Token: 0x04001A11 RID: 6673
		VEX_Vcvtsi2ss_xmm_xmm_rm64,
		// Token: 0x04001A12 RID: 6674
		EVEX_Vcvtsi2ss_xmm_xmm_rm32_er,
		// Token: 0x04001A13 RID: 6675
		EVEX_Vcvtsi2ss_xmm_xmm_rm64_er,
		// Token: 0x04001A14 RID: 6676
		Cvtsi2sd_xmm_rm32,
		// Token: 0x04001A15 RID: 6677
		Cvtsi2sd_xmm_rm64,
		// Token: 0x04001A16 RID: 6678
		VEX_Vcvtsi2sd_xmm_xmm_rm32,
		// Token: 0x04001A17 RID: 6679
		VEX_Vcvtsi2sd_xmm_xmm_rm64,
		// Token: 0x04001A18 RID: 6680
		EVEX_Vcvtsi2sd_xmm_xmm_rm32_er,
		// Token: 0x04001A19 RID: 6681
		EVEX_Vcvtsi2sd_xmm_xmm_rm64_er,
		// Token: 0x04001A1A RID: 6682
		Movntps_m128_xmm,
		// Token: 0x04001A1B RID: 6683
		VEX_Vmovntps_m128_xmm,
		// Token: 0x04001A1C RID: 6684
		VEX_Vmovntps_m256_ymm,
		// Token: 0x04001A1D RID: 6685
		EVEX_Vmovntps_m128_xmm,
		// Token: 0x04001A1E RID: 6686
		EVEX_Vmovntps_m256_ymm,
		// Token: 0x04001A1F RID: 6687
		EVEX_Vmovntps_m512_zmm,
		// Token: 0x04001A20 RID: 6688
		Movntpd_m128_xmm,
		// Token: 0x04001A21 RID: 6689
		VEX_Vmovntpd_m128_xmm,
		// Token: 0x04001A22 RID: 6690
		VEX_Vmovntpd_m256_ymm,
		// Token: 0x04001A23 RID: 6691
		EVEX_Vmovntpd_m128_xmm,
		// Token: 0x04001A24 RID: 6692
		EVEX_Vmovntpd_m256_ymm,
		// Token: 0x04001A25 RID: 6693
		EVEX_Vmovntpd_m512_zmm,
		// Token: 0x04001A26 RID: 6694
		Movntss_m32_xmm,
		// Token: 0x04001A27 RID: 6695
		Movntsd_m64_xmm,
		// Token: 0x04001A28 RID: 6696
		Cvttps2pi_mm_xmmm64,
		// Token: 0x04001A29 RID: 6697
		Cvttpd2pi_mm_xmmm128,
		// Token: 0x04001A2A RID: 6698
		Cvttss2si_r32_xmmm32,
		// Token: 0x04001A2B RID: 6699
		Cvttss2si_r64_xmmm32,
		// Token: 0x04001A2C RID: 6700
		VEX_Vcvttss2si_r32_xmmm32,
		// Token: 0x04001A2D RID: 6701
		VEX_Vcvttss2si_r64_xmmm32,
		// Token: 0x04001A2E RID: 6702
		EVEX_Vcvttss2si_r32_xmmm32_sae,
		// Token: 0x04001A2F RID: 6703
		EVEX_Vcvttss2si_r64_xmmm32_sae,
		// Token: 0x04001A30 RID: 6704
		Cvttsd2si_r32_xmmm64,
		// Token: 0x04001A31 RID: 6705
		Cvttsd2si_r64_xmmm64,
		// Token: 0x04001A32 RID: 6706
		VEX_Vcvttsd2si_r32_xmmm64,
		// Token: 0x04001A33 RID: 6707
		VEX_Vcvttsd2si_r64_xmmm64,
		// Token: 0x04001A34 RID: 6708
		EVEX_Vcvttsd2si_r32_xmmm64_sae,
		// Token: 0x04001A35 RID: 6709
		EVEX_Vcvttsd2si_r64_xmmm64_sae,
		// Token: 0x04001A36 RID: 6710
		Cvtps2pi_mm_xmmm64,
		// Token: 0x04001A37 RID: 6711
		Cvtpd2pi_mm_xmmm128,
		// Token: 0x04001A38 RID: 6712
		Cvtss2si_r32_xmmm32,
		// Token: 0x04001A39 RID: 6713
		Cvtss2si_r64_xmmm32,
		// Token: 0x04001A3A RID: 6714
		VEX_Vcvtss2si_r32_xmmm32,
		// Token: 0x04001A3B RID: 6715
		VEX_Vcvtss2si_r64_xmmm32,
		// Token: 0x04001A3C RID: 6716
		EVEX_Vcvtss2si_r32_xmmm32_er,
		// Token: 0x04001A3D RID: 6717
		EVEX_Vcvtss2si_r64_xmmm32_er,
		// Token: 0x04001A3E RID: 6718
		Cvtsd2si_r32_xmmm64,
		// Token: 0x04001A3F RID: 6719
		Cvtsd2si_r64_xmmm64,
		// Token: 0x04001A40 RID: 6720
		VEX_Vcvtsd2si_r32_xmmm64,
		// Token: 0x04001A41 RID: 6721
		VEX_Vcvtsd2si_r64_xmmm64,
		// Token: 0x04001A42 RID: 6722
		EVEX_Vcvtsd2si_r32_xmmm64_er,
		// Token: 0x04001A43 RID: 6723
		EVEX_Vcvtsd2si_r64_xmmm64_er,
		// Token: 0x04001A44 RID: 6724
		Ucomiss_xmm_xmmm32,
		// Token: 0x04001A45 RID: 6725
		VEX_Vucomiss_xmm_xmmm32,
		// Token: 0x04001A46 RID: 6726
		EVEX_Vucomiss_xmm_xmmm32_sae,
		// Token: 0x04001A47 RID: 6727
		Ucomisd_xmm_xmmm64,
		// Token: 0x04001A48 RID: 6728
		VEX_Vucomisd_xmm_xmmm64,
		// Token: 0x04001A49 RID: 6729
		EVEX_Vucomisd_xmm_xmmm64_sae,
		// Token: 0x04001A4A RID: 6730
		Comiss_xmm_xmmm32,
		// Token: 0x04001A4B RID: 6731
		Comisd_xmm_xmmm64,
		// Token: 0x04001A4C RID: 6732
		VEX_Vcomiss_xmm_xmmm32,
		// Token: 0x04001A4D RID: 6733
		VEX_Vcomisd_xmm_xmmm64,
		// Token: 0x04001A4E RID: 6734
		EVEX_Vcomiss_xmm_xmmm32_sae,
		// Token: 0x04001A4F RID: 6735
		EVEX_Vcomisd_xmm_xmmm64_sae,
		// Token: 0x04001A50 RID: 6736
		Wrmsr,
		// Token: 0x04001A51 RID: 6737
		Rdtsc,
		// Token: 0x04001A52 RID: 6738
		Rdmsr,
		// Token: 0x04001A53 RID: 6739
		Rdpmc,
		// Token: 0x04001A54 RID: 6740
		Sysenter,
		// Token: 0x04001A55 RID: 6741
		Sysexitd,
		// Token: 0x04001A56 RID: 6742
		Sysexitq,
		// Token: 0x04001A57 RID: 6743
		Getsecd,
		// Token: 0x04001A58 RID: 6744
		Cmovo_r16_rm16,
		// Token: 0x04001A59 RID: 6745
		Cmovo_r32_rm32,
		// Token: 0x04001A5A RID: 6746
		Cmovo_r64_rm64,
		// Token: 0x04001A5B RID: 6747
		Cmovno_r16_rm16,
		// Token: 0x04001A5C RID: 6748
		Cmovno_r32_rm32,
		// Token: 0x04001A5D RID: 6749
		Cmovno_r64_rm64,
		// Token: 0x04001A5E RID: 6750
		Cmovb_r16_rm16,
		// Token: 0x04001A5F RID: 6751
		Cmovb_r32_rm32,
		// Token: 0x04001A60 RID: 6752
		Cmovb_r64_rm64,
		// Token: 0x04001A61 RID: 6753
		Cmovae_r16_rm16,
		// Token: 0x04001A62 RID: 6754
		Cmovae_r32_rm32,
		// Token: 0x04001A63 RID: 6755
		Cmovae_r64_rm64,
		// Token: 0x04001A64 RID: 6756
		Cmove_r16_rm16,
		// Token: 0x04001A65 RID: 6757
		Cmove_r32_rm32,
		// Token: 0x04001A66 RID: 6758
		Cmove_r64_rm64,
		// Token: 0x04001A67 RID: 6759
		Cmovne_r16_rm16,
		// Token: 0x04001A68 RID: 6760
		Cmovne_r32_rm32,
		// Token: 0x04001A69 RID: 6761
		Cmovne_r64_rm64,
		// Token: 0x04001A6A RID: 6762
		Cmovbe_r16_rm16,
		// Token: 0x04001A6B RID: 6763
		Cmovbe_r32_rm32,
		// Token: 0x04001A6C RID: 6764
		Cmovbe_r64_rm64,
		// Token: 0x04001A6D RID: 6765
		Cmova_r16_rm16,
		// Token: 0x04001A6E RID: 6766
		Cmova_r32_rm32,
		// Token: 0x04001A6F RID: 6767
		Cmova_r64_rm64,
		// Token: 0x04001A70 RID: 6768
		Cmovs_r16_rm16,
		// Token: 0x04001A71 RID: 6769
		Cmovs_r32_rm32,
		// Token: 0x04001A72 RID: 6770
		Cmovs_r64_rm64,
		// Token: 0x04001A73 RID: 6771
		Cmovns_r16_rm16,
		// Token: 0x04001A74 RID: 6772
		Cmovns_r32_rm32,
		// Token: 0x04001A75 RID: 6773
		Cmovns_r64_rm64,
		// Token: 0x04001A76 RID: 6774
		Cmovp_r16_rm16,
		// Token: 0x04001A77 RID: 6775
		Cmovp_r32_rm32,
		// Token: 0x04001A78 RID: 6776
		Cmovp_r64_rm64,
		// Token: 0x04001A79 RID: 6777
		Cmovnp_r16_rm16,
		// Token: 0x04001A7A RID: 6778
		Cmovnp_r32_rm32,
		// Token: 0x04001A7B RID: 6779
		Cmovnp_r64_rm64,
		// Token: 0x04001A7C RID: 6780
		Cmovl_r16_rm16,
		// Token: 0x04001A7D RID: 6781
		Cmovl_r32_rm32,
		// Token: 0x04001A7E RID: 6782
		Cmovl_r64_rm64,
		// Token: 0x04001A7F RID: 6783
		Cmovge_r16_rm16,
		// Token: 0x04001A80 RID: 6784
		Cmovge_r32_rm32,
		// Token: 0x04001A81 RID: 6785
		Cmovge_r64_rm64,
		// Token: 0x04001A82 RID: 6786
		Cmovle_r16_rm16,
		// Token: 0x04001A83 RID: 6787
		Cmovle_r32_rm32,
		// Token: 0x04001A84 RID: 6788
		Cmovle_r64_rm64,
		// Token: 0x04001A85 RID: 6789
		Cmovg_r16_rm16,
		// Token: 0x04001A86 RID: 6790
		Cmovg_r32_rm32,
		// Token: 0x04001A87 RID: 6791
		Cmovg_r64_rm64,
		// Token: 0x04001A88 RID: 6792
		VEX_Kandw_kr_kr_kr,
		// Token: 0x04001A89 RID: 6793
		VEX_Kandq_kr_kr_kr,
		// Token: 0x04001A8A RID: 6794
		VEX_Kandb_kr_kr_kr,
		// Token: 0x04001A8B RID: 6795
		VEX_Kandd_kr_kr_kr,
		// Token: 0x04001A8C RID: 6796
		VEX_Kandnw_kr_kr_kr,
		// Token: 0x04001A8D RID: 6797
		VEX_Kandnq_kr_kr_kr,
		// Token: 0x04001A8E RID: 6798
		VEX_Kandnb_kr_kr_kr,
		// Token: 0x04001A8F RID: 6799
		VEX_Kandnd_kr_kr_kr,
		// Token: 0x04001A90 RID: 6800
		VEX_Knotw_kr_kr,
		// Token: 0x04001A91 RID: 6801
		VEX_Knotq_kr_kr,
		// Token: 0x04001A92 RID: 6802
		VEX_Knotb_kr_kr,
		// Token: 0x04001A93 RID: 6803
		VEX_Knotd_kr_kr,
		// Token: 0x04001A94 RID: 6804
		VEX_Korw_kr_kr_kr,
		// Token: 0x04001A95 RID: 6805
		VEX_Korq_kr_kr_kr,
		// Token: 0x04001A96 RID: 6806
		VEX_Korb_kr_kr_kr,
		// Token: 0x04001A97 RID: 6807
		VEX_Kord_kr_kr_kr,
		// Token: 0x04001A98 RID: 6808
		VEX_Kxnorw_kr_kr_kr,
		// Token: 0x04001A99 RID: 6809
		VEX_Kxnorq_kr_kr_kr,
		// Token: 0x04001A9A RID: 6810
		VEX_Kxnorb_kr_kr_kr,
		// Token: 0x04001A9B RID: 6811
		VEX_Kxnord_kr_kr_kr,
		// Token: 0x04001A9C RID: 6812
		VEX_Kxorw_kr_kr_kr,
		// Token: 0x04001A9D RID: 6813
		VEX_Kxorq_kr_kr_kr,
		// Token: 0x04001A9E RID: 6814
		VEX_Kxorb_kr_kr_kr,
		// Token: 0x04001A9F RID: 6815
		VEX_Kxord_kr_kr_kr,
		// Token: 0x04001AA0 RID: 6816
		VEX_Kaddw_kr_kr_kr,
		// Token: 0x04001AA1 RID: 6817
		VEX_Kaddq_kr_kr_kr,
		// Token: 0x04001AA2 RID: 6818
		VEX_Kaddb_kr_kr_kr,
		// Token: 0x04001AA3 RID: 6819
		VEX_Kaddd_kr_kr_kr,
		// Token: 0x04001AA4 RID: 6820
		VEX_Kunpckwd_kr_kr_kr,
		// Token: 0x04001AA5 RID: 6821
		VEX_Kunpckdq_kr_kr_kr,
		// Token: 0x04001AA6 RID: 6822
		VEX_Kunpckbw_kr_kr_kr,
		// Token: 0x04001AA7 RID: 6823
		Movmskps_r32_xmm,
		// Token: 0x04001AA8 RID: 6824
		Movmskps_r64_xmm,
		// Token: 0x04001AA9 RID: 6825
		VEX_Vmovmskps_r32_xmm,
		// Token: 0x04001AAA RID: 6826
		VEX_Vmovmskps_r64_xmm,
		// Token: 0x04001AAB RID: 6827
		VEX_Vmovmskps_r32_ymm,
		// Token: 0x04001AAC RID: 6828
		VEX_Vmovmskps_r64_ymm,
		// Token: 0x04001AAD RID: 6829
		Movmskpd_r32_xmm,
		// Token: 0x04001AAE RID: 6830
		Movmskpd_r64_xmm,
		// Token: 0x04001AAF RID: 6831
		VEX_Vmovmskpd_r32_xmm,
		// Token: 0x04001AB0 RID: 6832
		VEX_Vmovmskpd_r64_xmm,
		// Token: 0x04001AB1 RID: 6833
		VEX_Vmovmskpd_r32_ymm,
		// Token: 0x04001AB2 RID: 6834
		VEX_Vmovmskpd_r64_ymm,
		// Token: 0x04001AB3 RID: 6835
		Sqrtps_xmm_xmmm128,
		// Token: 0x04001AB4 RID: 6836
		VEX_Vsqrtps_xmm_xmmm128,
		// Token: 0x04001AB5 RID: 6837
		VEX_Vsqrtps_ymm_ymmm256,
		// Token: 0x04001AB6 RID: 6838
		EVEX_Vsqrtps_xmm_k1z_xmmm128b32,
		// Token: 0x04001AB7 RID: 6839
		EVEX_Vsqrtps_ymm_k1z_ymmm256b32,
		// Token: 0x04001AB8 RID: 6840
		EVEX_Vsqrtps_zmm_k1z_zmmm512b32_er,
		// Token: 0x04001AB9 RID: 6841
		Sqrtpd_xmm_xmmm128,
		// Token: 0x04001ABA RID: 6842
		VEX_Vsqrtpd_xmm_xmmm128,
		// Token: 0x04001ABB RID: 6843
		VEX_Vsqrtpd_ymm_ymmm256,
		// Token: 0x04001ABC RID: 6844
		EVEX_Vsqrtpd_xmm_k1z_xmmm128b64,
		// Token: 0x04001ABD RID: 6845
		EVEX_Vsqrtpd_ymm_k1z_ymmm256b64,
		// Token: 0x04001ABE RID: 6846
		EVEX_Vsqrtpd_zmm_k1z_zmmm512b64_er,
		// Token: 0x04001ABF RID: 6847
		Sqrtss_xmm_xmmm32,
		// Token: 0x04001AC0 RID: 6848
		VEX_Vsqrtss_xmm_xmm_xmmm32,
		// Token: 0x04001AC1 RID: 6849
		EVEX_Vsqrtss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04001AC2 RID: 6850
		Sqrtsd_xmm_xmmm64,
		// Token: 0x04001AC3 RID: 6851
		VEX_Vsqrtsd_xmm_xmm_xmmm64,
		// Token: 0x04001AC4 RID: 6852
		EVEX_Vsqrtsd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x04001AC5 RID: 6853
		Rsqrtps_xmm_xmmm128,
		// Token: 0x04001AC6 RID: 6854
		VEX_Vrsqrtps_xmm_xmmm128,
		// Token: 0x04001AC7 RID: 6855
		VEX_Vrsqrtps_ymm_ymmm256,
		// Token: 0x04001AC8 RID: 6856
		Rsqrtss_xmm_xmmm32,
		// Token: 0x04001AC9 RID: 6857
		VEX_Vrsqrtss_xmm_xmm_xmmm32,
		// Token: 0x04001ACA RID: 6858
		Rcpps_xmm_xmmm128,
		// Token: 0x04001ACB RID: 6859
		VEX_Vrcpps_xmm_xmmm128,
		// Token: 0x04001ACC RID: 6860
		VEX_Vrcpps_ymm_ymmm256,
		// Token: 0x04001ACD RID: 6861
		Rcpss_xmm_xmmm32,
		// Token: 0x04001ACE RID: 6862
		VEX_Vrcpss_xmm_xmm_xmmm32,
		// Token: 0x04001ACF RID: 6863
		Andps_xmm_xmmm128,
		// Token: 0x04001AD0 RID: 6864
		VEX_Vandps_xmm_xmm_xmmm128,
		// Token: 0x04001AD1 RID: 6865
		VEX_Vandps_ymm_ymm_ymmm256,
		// Token: 0x04001AD2 RID: 6866
		EVEX_Vandps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001AD3 RID: 6867
		EVEX_Vandps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001AD4 RID: 6868
		EVEX_Vandps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001AD5 RID: 6869
		Andpd_xmm_xmmm128,
		// Token: 0x04001AD6 RID: 6870
		VEX_Vandpd_xmm_xmm_xmmm128,
		// Token: 0x04001AD7 RID: 6871
		VEX_Vandpd_ymm_ymm_ymmm256,
		// Token: 0x04001AD8 RID: 6872
		EVEX_Vandpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001AD9 RID: 6873
		EVEX_Vandpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001ADA RID: 6874
		EVEX_Vandpd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001ADB RID: 6875
		Andnps_xmm_xmmm128,
		// Token: 0x04001ADC RID: 6876
		VEX_Vandnps_xmm_xmm_xmmm128,
		// Token: 0x04001ADD RID: 6877
		VEX_Vandnps_ymm_ymm_ymmm256,
		// Token: 0x04001ADE RID: 6878
		EVEX_Vandnps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001ADF RID: 6879
		EVEX_Vandnps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001AE0 RID: 6880
		EVEX_Vandnps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001AE1 RID: 6881
		Andnpd_xmm_xmmm128,
		// Token: 0x04001AE2 RID: 6882
		VEX_Vandnpd_xmm_xmm_xmmm128,
		// Token: 0x04001AE3 RID: 6883
		VEX_Vandnpd_ymm_ymm_ymmm256,
		// Token: 0x04001AE4 RID: 6884
		EVEX_Vandnpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001AE5 RID: 6885
		EVEX_Vandnpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001AE6 RID: 6886
		EVEX_Vandnpd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001AE7 RID: 6887
		Orps_xmm_xmmm128,
		// Token: 0x04001AE8 RID: 6888
		VEX_Vorps_xmm_xmm_xmmm128,
		// Token: 0x04001AE9 RID: 6889
		VEX_Vorps_ymm_ymm_ymmm256,
		// Token: 0x04001AEA RID: 6890
		EVEX_Vorps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001AEB RID: 6891
		EVEX_Vorps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001AEC RID: 6892
		EVEX_Vorps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001AED RID: 6893
		Orpd_xmm_xmmm128,
		// Token: 0x04001AEE RID: 6894
		VEX_Vorpd_xmm_xmm_xmmm128,
		// Token: 0x04001AEF RID: 6895
		VEX_Vorpd_ymm_ymm_ymmm256,
		// Token: 0x04001AF0 RID: 6896
		EVEX_Vorpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001AF1 RID: 6897
		EVEX_Vorpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001AF2 RID: 6898
		EVEX_Vorpd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001AF3 RID: 6899
		Xorps_xmm_xmmm128,
		// Token: 0x04001AF4 RID: 6900
		VEX_Vxorps_xmm_xmm_xmmm128,
		// Token: 0x04001AF5 RID: 6901
		VEX_Vxorps_ymm_ymm_ymmm256,
		// Token: 0x04001AF6 RID: 6902
		EVEX_Vxorps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001AF7 RID: 6903
		EVEX_Vxorps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001AF8 RID: 6904
		EVEX_Vxorps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001AF9 RID: 6905
		Xorpd_xmm_xmmm128,
		// Token: 0x04001AFA RID: 6906
		VEX_Vxorpd_xmm_xmm_xmmm128,
		// Token: 0x04001AFB RID: 6907
		VEX_Vxorpd_ymm_ymm_ymmm256,
		// Token: 0x04001AFC RID: 6908
		EVEX_Vxorpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001AFD RID: 6909
		EVEX_Vxorpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001AFE RID: 6910
		EVEX_Vxorpd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001AFF RID: 6911
		Addps_xmm_xmmm128,
		// Token: 0x04001B00 RID: 6912
		VEX_Vaddps_xmm_xmm_xmmm128,
		// Token: 0x04001B01 RID: 6913
		VEX_Vaddps_ymm_ymm_ymmm256,
		// Token: 0x04001B02 RID: 6914
		EVEX_Vaddps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001B03 RID: 6915
		EVEX_Vaddps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001B04 RID: 6916
		EVEX_Vaddps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04001B05 RID: 6917
		Addpd_xmm_xmmm128,
		// Token: 0x04001B06 RID: 6918
		VEX_Vaddpd_xmm_xmm_xmmm128,
		// Token: 0x04001B07 RID: 6919
		VEX_Vaddpd_ymm_ymm_ymmm256,
		// Token: 0x04001B08 RID: 6920
		EVEX_Vaddpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001B09 RID: 6921
		EVEX_Vaddpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001B0A RID: 6922
		EVEX_Vaddpd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04001B0B RID: 6923
		Addss_xmm_xmmm32,
		// Token: 0x04001B0C RID: 6924
		VEX_Vaddss_xmm_xmm_xmmm32,
		// Token: 0x04001B0D RID: 6925
		EVEX_Vaddss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04001B0E RID: 6926
		Addsd_xmm_xmmm64,
		// Token: 0x04001B0F RID: 6927
		VEX_Vaddsd_xmm_xmm_xmmm64,
		// Token: 0x04001B10 RID: 6928
		EVEX_Vaddsd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x04001B11 RID: 6929
		Mulps_xmm_xmmm128,
		// Token: 0x04001B12 RID: 6930
		VEX_Vmulps_xmm_xmm_xmmm128,
		// Token: 0x04001B13 RID: 6931
		VEX_Vmulps_ymm_ymm_ymmm256,
		// Token: 0x04001B14 RID: 6932
		EVEX_Vmulps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001B15 RID: 6933
		EVEX_Vmulps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001B16 RID: 6934
		EVEX_Vmulps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04001B17 RID: 6935
		Mulpd_xmm_xmmm128,
		// Token: 0x04001B18 RID: 6936
		VEX_Vmulpd_xmm_xmm_xmmm128,
		// Token: 0x04001B19 RID: 6937
		VEX_Vmulpd_ymm_ymm_ymmm256,
		// Token: 0x04001B1A RID: 6938
		EVEX_Vmulpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001B1B RID: 6939
		EVEX_Vmulpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001B1C RID: 6940
		EVEX_Vmulpd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04001B1D RID: 6941
		Mulss_xmm_xmmm32,
		// Token: 0x04001B1E RID: 6942
		VEX_Vmulss_xmm_xmm_xmmm32,
		// Token: 0x04001B1F RID: 6943
		EVEX_Vmulss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04001B20 RID: 6944
		Mulsd_xmm_xmmm64,
		// Token: 0x04001B21 RID: 6945
		VEX_Vmulsd_xmm_xmm_xmmm64,
		// Token: 0x04001B22 RID: 6946
		EVEX_Vmulsd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x04001B23 RID: 6947
		Cvtps2pd_xmm_xmmm64,
		// Token: 0x04001B24 RID: 6948
		VEX_Vcvtps2pd_xmm_xmmm64,
		// Token: 0x04001B25 RID: 6949
		VEX_Vcvtps2pd_ymm_xmmm128,
		// Token: 0x04001B26 RID: 6950
		EVEX_Vcvtps2pd_xmm_k1z_xmmm64b32,
		// Token: 0x04001B27 RID: 6951
		EVEX_Vcvtps2pd_ymm_k1z_xmmm128b32,
		// Token: 0x04001B28 RID: 6952
		EVEX_Vcvtps2pd_zmm_k1z_ymmm256b32_sae,
		// Token: 0x04001B29 RID: 6953
		Cvtpd2ps_xmm_xmmm128,
		// Token: 0x04001B2A RID: 6954
		VEX_Vcvtpd2ps_xmm_xmmm128,
		// Token: 0x04001B2B RID: 6955
		VEX_Vcvtpd2ps_xmm_ymmm256,
		// Token: 0x04001B2C RID: 6956
		EVEX_Vcvtpd2ps_xmm_k1z_xmmm128b64,
		// Token: 0x04001B2D RID: 6957
		EVEX_Vcvtpd2ps_xmm_k1z_ymmm256b64,
		// Token: 0x04001B2E RID: 6958
		EVEX_Vcvtpd2ps_ymm_k1z_zmmm512b64_er,
		// Token: 0x04001B2F RID: 6959
		Cvtss2sd_xmm_xmmm32,
		// Token: 0x04001B30 RID: 6960
		VEX_Vcvtss2sd_xmm_xmm_xmmm32,
		// Token: 0x04001B31 RID: 6961
		EVEX_Vcvtss2sd_xmm_k1z_xmm_xmmm32_sae,
		// Token: 0x04001B32 RID: 6962
		Cvtsd2ss_xmm_xmmm64,
		// Token: 0x04001B33 RID: 6963
		VEX_Vcvtsd2ss_xmm_xmm_xmmm64,
		// Token: 0x04001B34 RID: 6964
		EVEX_Vcvtsd2ss_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x04001B35 RID: 6965
		Cvtdq2ps_xmm_xmmm128,
		// Token: 0x04001B36 RID: 6966
		VEX_Vcvtdq2ps_xmm_xmmm128,
		// Token: 0x04001B37 RID: 6967
		VEX_Vcvtdq2ps_ymm_ymmm256,
		// Token: 0x04001B38 RID: 6968
		EVEX_Vcvtdq2ps_xmm_k1z_xmmm128b32,
		// Token: 0x04001B39 RID: 6969
		EVEX_Vcvtdq2ps_ymm_k1z_ymmm256b32,
		// Token: 0x04001B3A RID: 6970
		EVEX_Vcvtdq2ps_zmm_k1z_zmmm512b32_er,
		// Token: 0x04001B3B RID: 6971
		EVEX_Vcvtqq2ps_xmm_k1z_xmmm128b64,
		// Token: 0x04001B3C RID: 6972
		EVEX_Vcvtqq2ps_xmm_k1z_ymmm256b64,
		// Token: 0x04001B3D RID: 6973
		EVEX_Vcvtqq2ps_ymm_k1z_zmmm512b64_er,
		// Token: 0x04001B3E RID: 6974
		Cvtps2dq_xmm_xmmm128,
		// Token: 0x04001B3F RID: 6975
		VEX_Vcvtps2dq_xmm_xmmm128,
		// Token: 0x04001B40 RID: 6976
		VEX_Vcvtps2dq_ymm_ymmm256,
		// Token: 0x04001B41 RID: 6977
		EVEX_Vcvtps2dq_xmm_k1z_xmmm128b32,
		// Token: 0x04001B42 RID: 6978
		EVEX_Vcvtps2dq_ymm_k1z_ymmm256b32,
		// Token: 0x04001B43 RID: 6979
		EVEX_Vcvtps2dq_zmm_k1z_zmmm512b32_er,
		// Token: 0x04001B44 RID: 6980
		Cvttps2dq_xmm_xmmm128,
		// Token: 0x04001B45 RID: 6981
		VEX_Vcvttps2dq_xmm_xmmm128,
		// Token: 0x04001B46 RID: 6982
		VEX_Vcvttps2dq_ymm_ymmm256,
		// Token: 0x04001B47 RID: 6983
		EVEX_Vcvttps2dq_xmm_k1z_xmmm128b32,
		// Token: 0x04001B48 RID: 6984
		EVEX_Vcvttps2dq_ymm_k1z_ymmm256b32,
		// Token: 0x04001B49 RID: 6985
		EVEX_Vcvttps2dq_zmm_k1z_zmmm512b32_sae,
		// Token: 0x04001B4A RID: 6986
		Subps_xmm_xmmm128,
		// Token: 0x04001B4B RID: 6987
		VEX_Vsubps_xmm_xmm_xmmm128,
		// Token: 0x04001B4C RID: 6988
		VEX_Vsubps_ymm_ymm_ymmm256,
		// Token: 0x04001B4D RID: 6989
		EVEX_Vsubps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001B4E RID: 6990
		EVEX_Vsubps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001B4F RID: 6991
		EVEX_Vsubps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04001B50 RID: 6992
		Subpd_xmm_xmmm128,
		// Token: 0x04001B51 RID: 6993
		VEX_Vsubpd_xmm_xmm_xmmm128,
		// Token: 0x04001B52 RID: 6994
		VEX_Vsubpd_ymm_ymm_ymmm256,
		// Token: 0x04001B53 RID: 6995
		EVEX_Vsubpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001B54 RID: 6996
		EVEX_Vsubpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001B55 RID: 6997
		EVEX_Vsubpd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04001B56 RID: 6998
		Subss_xmm_xmmm32,
		// Token: 0x04001B57 RID: 6999
		VEX_Vsubss_xmm_xmm_xmmm32,
		// Token: 0x04001B58 RID: 7000
		EVEX_Vsubss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04001B59 RID: 7001
		Subsd_xmm_xmmm64,
		// Token: 0x04001B5A RID: 7002
		VEX_Vsubsd_xmm_xmm_xmmm64,
		// Token: 0x04001B5B RID: 7003
		EVEX_Vsubsd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x04001B5C RID: 7004
		Minps_xmm_xmmm128,
		// Token: 0x04001B5D RID: 7005
		VEX_Vminps_xmm_xmm_xmmm128,
		// Token: 0x04001B5E RID: 7006
		VEX_Vminps_ymm_ymm_ymmm256,
		// Token: 0x04001B5F RID: 7007
		EVEX_Vminps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001B60 RID: 7008
		EVEX_Vminps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001B61 RID: 7009
		EVEX_Vminps_zmm_k1z_zmm_zmmm512b32_sae,
		// Token: 0x04001B62 RID: 7010
		Minpd_xmm_xmmm128,
		// Token: 0x04001B63 RID: 7011
		VEX_Vminpd_xmm_xmm_xmmm128,
		// Token: 0x04001B64 RID: 7012
		VEX_Vminpd_ymm_ymm_ymmm256,
		// Token: 0x04001B65 RID: 7013
		EVEX_Vminpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001B66 RID: 7014
		EVEX_Vminpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001B67 RID: 7015
		EVEX_Vminpd_zmm_k1z_zmm_zmmm512b64_sae,
		// Token: 0x04001B68 RID: 7016
		Minss_xmm_xmmm32,
		// Token: 0x04001B69 RID: 7017
		VEX_Vminss_xmm_xmm_xmmm32,
		// Token: 0x04001B6A RID: 7018
		EVEX_Vminss_xmm_k1z_xmm_xmmm32_sae,
		// Token: 0x04001B6B RID: 7019
		Minsd_xmm_xmmm64,
		// Token: 0x04001B6C RID: 7020
		VEX_Vminsd_xmm_xmm_xmmm64,
		// Token: 0x04001B6D RID: 7021
		EVEX_Vminsd_xmm_k1z_xmm_xmmm64_sae,
		// Token: 0x04001B6E RID: 7022
		Divps_xmm_xmmm128,
		// Token: 0x04001B6F RID: 7023
		VEX_Vdivps_xmm_xmm_xmmm128,
		// Token: 0x04001B70 RID: 7024
		VEX_Vdivps_ymm_ymm_ymmm256,
		// Token: 0x04001B71 RID: 7025
		EVEX_Vdivps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001B72 RID: 7026
		EVEX_Vdivps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001B73 RID: 7027
		EVEX_Vdivps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04001B74 RID: 7028
		Divpd_xmm_xmmm128,
		// Token: 0x04001B75 RID: 7029
		VEX_Vdivpd_xmm_xmm_xmmm128,
		// Token: 0x04001B76 RID: 7030
		VEX_Vdivpd_ymm_ymm_ymmm256,
		// Token: 0x04001B77 RID: 7031
		EVEX_Vdivpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001B78 RID: 7032
		EVEX_Vdivpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001B79 RID: 7033
		EVEX_Vdivpd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04001B7A RID: 7034
		Divss_xmm_xmmm32,
		// Token: 0x04001B7B RID: 7035
		VEX_Vdivss_xmm_xmm_xmmm32,
		// Token: 0x04001B7C RID: 7036
		EVEX_Vdivss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04001B7D RID: 7037
		Divsd_xmm_xmmm64,
		// Token: 0x04001B7E RID: 7038
		VEX_Vdivsd_xmm_xmm_xmmm64,
		// Token: 0x04001B7F RID: 7039
		EVEX_Vdivsd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x04001B80 RID: 7040
		Maxps_xmm_xmmm128,
		// Token: 0x04001B81 RID: 7041
		VEX_Vmaxps_xmm_xmm_xmmm128,
		// Token: 0x04001B82 RID: 7042
		VEX_Vmaxps_ymm_ymm_ymmm256,
		// Token: 0x04001B83 RID: 7043
		EVEX_Vmaxps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001B84 RID: 7044
		EVEX_Vmaxps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001B85 RID: 7045
		EVEX_Vmaxps_zmm_k1z_zmm_zmmm512b32_sae,
		// Token: 0x04001B86 RID: 7046
		Maxpd_xmm_xmmm128,
		// Token: 0x04001B87 RID: 7047
		VEX_Vmaxpd_xmm_xmm_xmmm128,
		// Token: 0x04001B88 RID: 7048
		VEX_Vmaxpd_ymm_ymm_ymmm256,
		// Token: 0x04001B89 RID: 7049
		EVEX_Vmaxpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001B8A RID: 7050
		EVEX_Vmaxpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001B8B RID: 7051
		EVEX_Vmaxpd_zmm_k1z_zmm_zmmm512b64_sae,
		// Token: 0x04001B8C RID: 7052
		Maxss_xmm_xmmm32,
		// Token: 0x04001B8D RID: 7053
		VEX_Vmaxss_xmm_xmm_xmmm32,
		// Token: 0x04001B8E RID: 7054
		EVEX_Vmaxss_xmm_k1z_xmm_xmmm32_sae,
		// Token: 0x04001B8F RID: 7055
		Maxsd_xmm_xmmm64,
		// Token: 0x04001B90 RID: 7056
		VEX_Vmaxsd_xmm_xmm_xmmm64,
		// Token: 0x04001B91 RID: 7057
		EVEX_Vmaxsd_xmm_k1z_xmm_xmmm64_sae,
		// Token: 0x04001B92 RID: 7058
		Punpcklbw_mm_mmm32,
		// Token: 0x04001B93 RID: 7059
		Punpcklbw_xmm_xmmm128,
		// Token: 0x04001B94 RID: 7060
		VEX_Vpunpcklbw_xmm_xmm_xmmm128,
		// Token: 0x04001B95 RID: 7061
		VEX_Vpunpcklbw_ymm_ymm_ymmm256,
		// Token: 0x04001B96 RID: 7062
		EVEX_Vpunpcklbw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001B97 RID: 7063
		EVEX_Vpunpcklbw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001B98 RID: 7064
		EVEX_Vpunpcklbw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001B99 RID: 7065
		Punpcklwd_mm_mmm32,
		// Token: 0x04001B9A RID: 7066
		Punpcklwd_xmm_xmmm128,
		// Token: 0x04001B9B RID: 7067
		VEX_Vpunpcklwd_xmm_xmm_xmmm128,
		// Token: 0x04001B9C RID: 7068
		VEX_Vpunpcklwd_ymm_ymm_ymmm256,
		// Token: 0x04001B9D RID: 7069
		EVEX_Vpunpcklwd_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001B9E RID: 7070
		EVEX_Vpunpcklwd_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001B9F RID: 7071
		EVEX_Vpunpcklwd_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001BA0 RID: 7072
		Punpckldq_mm_mmm32,
		// Token: 0x04001BA1 RID: 7073
		Punpckldq_xmm_xmmm128,
		// Token: 0x04001BA2 RID: 7074
		VEX_Vpunpckldq_xmm_xmm_xmmm128,
		// Token: 0x04001BA3 RID: 7075
		VEX_Vpunpckldq_ymm_ymm_ymmm256,
		// Token: 0x04001BA4 RID: 7076
		EVEX_Vpunpckldq_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001BA5 RID: 7077
		EVEX_Vpunpckldq_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001BA6 RID: 7078
		EVEX_Vpunpckldq_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001BA7 RID: 7079
		Packsswb_mm_mmm64,
		// Token: 0x04001BA8 RID: 7080
		Packsswb_xmm_xmmm128,
		// Token: 0x04001BA9 RID: 7081
		VEX_Vpacksswb_xmm_xmm_xmmm128,
		// Token: 0x04001BAA RID: 7082
		VEX_Vpacksswb_ymm_ymm_ymmm256,
		// Token: 0x04001BAB RID: 7083
		EVEX_Vpacksswb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001BAC RID: 7084
		EVEX_Vpacksswb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001BAD RID: 7085
		EVEX_Vpacksswb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001BAE RID: 7086
		Pcmpgtb_mm_mmm64,
		// Token: 0x04001BAF RID: 7087
		Pcmpgtb_xmm_xmmm128,
		// Token: 0x04001BB0 RID: 7088
		VEX_Vpcmpgtb_xmm_xmm_xmmm128,
		// Token: 0x04001BB1 RID: 7089
		VEX_Vpcmpgtb_ymm_ymm_ymmm256,
		// Token: 0x04001BB2 RID: 7090
		EVEX_Vpcmpgtb_kr_k1_xmm_xmmm128,
		// Token: 0x04001BB3 RID: 7091
		EVEX_Vpcmpgtb_kr_k1_ymm_ymmm256,
		// Token: 0x04001BB4 RID: 7092
		EVEX_Vpcmpgtb_kr_k1_zmm_zmmm512,
		// Token: 0x04001BB5 RID: 7093
		Pcmpgtw_mm_mmm64,
		// Token: 0x04001BB6 RID: 7094
		Pcmpgtw_xmm_xmmm128,
		// Token: 0x04001BB7 RID: 7095
		VEX_Vpcmpgtw_xmm_xmm_xmmm128,
		// Token: 0x04001BB8 RID: 7096
		VEX_Vpcmpgtw_ymm_ymm_ymmm256,
		// Token: 0x04001BB9 RID: 7097
		EVEX_Vpcmpgtw_kr_k1_xmm_xmmm128,
		// Token: 0x04001BBA RID: 7098
		EVEX_Vpcmpgtw_kr_k1_ymm_ymmm256,
		// Token: 0x04001BBB RID: 7099
		EVEX_Vpcmpgtw_kr_k1_zmm_zmmm512,
		// Token: 0x04001BBC RID: 7100
		Pcmpgtd_mm_mmm64,
		// Token: 0x04001BBD RID: 7101
		Pcmpgtd_xmm_xmmm128,
		// Token: 0x04001BBE RID: 7102
		VEX_Vpcmpgtd_xmm_xmm_xmmm128,
		// Token: 0x04001BBF RID: 7103
		VEX_Vpcmpgtd_ymm_ymm_ymmm256,
		// Token: 0x04001BC0 RID: 7104
		EVEX_Vpcmpgtd_kr_k1_xmm_xmmm128b32,
		// Token: 0x04001BC1 RID: 7105
		EVEX_Vpcmpgtd_kr_k1_ymm_ymmm256b32,
		// Token: 0x04001BC2 RID: 7106
		EVEX_Vpcmpgtd_kr_k1_zmm_zmmm512b32,
		// Token: 0x04001BC3 RID: 7107
		Packuswb_mm_mmm64,
		// Token: 0x04001BC4 RID: 7108
		Packuswb_xmm_xmmm128,
		// Token: 0x04001BC5 RID: 7109
		VEX_Vpackuswb_xmm_xmm_xmmm128,
		// Token: 0x04001BC6 RID: 7110
		VEX_Vpackuswb_ymm_ymm_ymmm256,
		// Token: 0x04001BC7 RID: 7111
		EVEX_Vpackuswb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001BC8 RID: 7112
		EVEX_Vpackuswb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001BC9 RID: 7113
		EVEX_Vpackuswb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001BCA RID: 7114
		Punpckhbw_mm_mmm64,
		// Token: 0x04001BCB RID: 7115
		Punpckhbw_xmm_xmmm128,
		// Token: 0x04001BCC RID: 7116
		VEX_Vpunpckhbw_xmm_xmm_xmmm128,
		// Token: 0x04001BCD RID: 7117
		VEX_Vpunpckhbw_ymm_ymm_ymmm256,
		// Token: 0x04001BCE RID: 7118
		EVEX_Vpunpckhbw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001BCF RID: 7119
		EVEX_Vpunpckhbw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001BD0 RID: 7120
		EVEX_Vpunpckhbw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001BD1 RID: 7121
		Punpckhwd_mm_mmm64,
		// Token: 0x04001BD2 RID: 7122
		Punpckhwd_xmm_xmmm128,
		// Token: 0x04001BD3 RID: 7123
		VEX_Vpunpckhwd_xmm_xmm_xmmm128,
		// Token: 0x04001BD4 RID: 7124
		VEX_Vpunpckhwd_ymm_ymm_ymmm256,
		// Token: 0x04001BD5 RID: 7125
		EVEX_Vpunpckhwd_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001BD6 RID: 7126
		EVEX_Vpunpckhwd_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001BD7 RID: 7127
		EVEX_Vpunpckhwd_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001BD8 RID: 7128
		Punpckhdq_mm_mmm64,
		// Token: 0x04001BD9 RID: 7129
		Punpckhdq_xmm_xmmm128,
		// Token: 0x04001BDA RID: 7130
		VEX_Vpunpckhdq_xmm_xmm_xmmm128,
		// Token: 0x04001BDB RID: 7131
		VEX_Vpunpckhdq_ymm_ymm_ymmm256,
		// Token: 0x04001BDC RID: 7132
		EVEX_Vpunpckhdq_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001BDD RID: 7133
		EVEX_Vpunpckhdq_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001BDE RID: 7134
		EVEX_Vpunpckhdq_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001BDF RID: 7135
		Packssdw_mm_mmm64,
		// Token: 0x04001BE0 RID: 7136
		Packssdw_xmm_xmmm128,
		// Token: 0x04001BE1 RID: 7137
		VEX_Vpackssdw_xmm_xmm_xmmm128,
		// Token: 0x04001BE2 RID: 7138
		VEX_Vpackssdw_ymm_ymm_ymmm256,
		// Token: 0x04001BE3 RID: 7139
		EVEX_Vpackssdw_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001BE4 RID: 7140
		EVEX_Vpackssdw_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001BE5 RID: 7141
		EVEX_Vpackssdw_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001BE6 RID: 7142
		Punpcklqdq_xmm_xmmm128,
		// Token: 0x04001BE7 RID: 7143
		VEX_Vpunpcklqdq_xmm_xmm_xmmm128,
		// Token: 0x04001BE8 RID: 7144
		VEX_Vpunpcklqdq_ymm_ymm_ymmm256,
		// Token: 0x04001BE9 RID: 7145
		EVEX_Vpunpcklqdq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001BEA RID: 7146
		EVEX_Vpunpcklqdq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001BEB RID: 7147
		EVEX_Vpunpcklqdq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001BEC RID: 7148
		Punpckhqdq_xmm_xmmm128,
		// Token: 0x04001BED RID: 7149
		VEX_Vpunpckhqdq_xmm_xmm_xmmm128,
		// Token: 0x04001BEE RID: 7150
		VEX_Vpunpckhqdq_ymm_ymm_ymmm256,
		// Token: 0x04001BEF RID: 7151
		EVEX_Vpunpckhqdq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001BF0 RID: 7152
		EVEX_Vpunpckhqdq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001BF1 RID: 7153
		EVEX_Vpunpckhqdq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001BF2 RID: 7154
		Movd_mm_rm32,
		// Token: 0x04001BF3 RID: 7155
		Movq_mm_rm64,
		// Token: 0x04001BF4 RID: 7156
		Movd_xmm_rm32,
		// Token: 0x04001BF5 RID: 7157
		Movq_xmm_rm64,
		// Token: 0x04001BF6 RID: 7158
		VEX_Vmovd_xmm_rm32,
		// Token: 0x04001BF7 RID: 7159
		VEX_Vmovq_xmm_rm64,
		// Token: 0x04001BF8 RID: 7160
		EVEX_Vmovd_xmm_rm32,
		// Token: 0x04001BF9 RID: 7161
		EVEX_Vmovq_xmm_rm64,
		// Token: 0x04001BFA RID: 7162
		Movq_mm_mmm64,
		// Token: 0x04001BFB RID: 7163
		Movdqa_xmm_xmmm128,
		// Token: 0x04001BFC RID: 7164
		VEX_Vmovdqa_xmm_xmmm128,
		// Token: 0x04001BFD RID: 7165
		VEX_Vmovdqa_ymm_ymmm256,
		// Token: 0x04001BFE RID: 7166
		EVEX_Vmovdqa32_xmm_k1z_xmmm128,
		// Token: 0x04001BFF RID: 7167
		EVEX_Vmovdqa32_ymm_k1z_ymmm256,
		// Token: 0x04001C00 RID: 7168
		EVEX_Vmovdqa32_zmm_k1z_zmmm512,
		// Token: 0x04001C01 RID: 7169
		EVEX_Vmovdqa64_xmm_k1z_xmmm128,
		// Token: 0x04001C02 RID: 7170
		EVEX_Vmovdqa64_ymm_k1z_ymmm256,
		// Token: 0x04001C03 RID: 7171
		EVEX_Vmovdqa64_zmm_k1z_zmmm512,
		// Token: 0x04001C04 RID: 7172
		Movdqu_xmm_xmmm128,
		// Token: 0x04001C05 RID: 7173
		VEX_Vmovdqu_xmm_xmmm128,
		// Token: 0x04001C06 RID: 7174
		VEX_Vmovdqu_ymm_ymmm256,
		// Token: 0x04001C07 RID: 7175
		EVEX_Vmovdqu32_xmm_k1z_xmmm128,
		// Token: 0x04001C08 RID: 7176
		EVEX_Vmovdqu32_ymm_k1z_ymmm256,
		// Token: 0x04001C09 RID: 7177
		EVEX_Vmovdqu32_zmm_k1z_zmmm512,
		// Token: 0x04001C0A RID: 7178
		EVEX_Vmovdqu64_xmm_k1z_xmmm128,
		// Token: 0x04001C0B RID: 7179
		EVEX_Vmovdqu64_ymm_k1z_ymmm256,
		// Token: 0x04001C0C RID: 7180
		EVEX_Vmovdqu64_zmm_k1z_zmmm512,
		// Token: 0x04001C0D RID: 7181
		EVEX_Vmovdqu8_xmm_k1z_xmmm128,
		// Token: 0x04001C0E RID: 7182
		EVEX_Vmovdqu8_ymm_k1z_ymmm256,
		// Token: 0x04001C0F RID: 7183
		EVEX_Vmovdqu8_zmm_k1z_zmmm512,
		// Token: 0x04001C10 RID: 7184
		EVEX_Vmovdqu16_xmm_k1z_xmmm128,
		// Token: 0x04001C11 RID: 7185
		EVEX_Vmovdqu16_ymm_k1z_ymmm256,
		// Token: 0x04001C12 RID: 7186
		EVEX_Vmovdqu16_zmm_k1z_zmmm512,
		// Token: 0x04001C13 RID: 7187
		Pshufw_mm_mmm64_imm8,
		// Token: 0x04001C14 RID: 7188
		Pshufd_xmm_xmmm128_imm8,
		// Token: 0x04001C15 RID: 7189
		VEX_Vpshufd_xmm_xmmm128_imm8,
		// Token: 0x04001C16 RID: 7190
		VEX_Vpshufd_ymm_ymmm256_imm8,
		// Token: 0x04001C17 RID: 7191
		EVEX_Vpshufd_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x04001C18 RID: 7192
		EVEX_Vpshufd_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x04001C19 RID: 7193
		EVEX_Vpshufd_zmm_k1z_zmmm512b32_imm8,
		// Token: 0x04001C1A RID: 7194
		Pshufhw_xmm_xmmm128_imm8,
		// Token: 0x04001C1B RID: 7195
		VEX_Vpshufhw_xmm_xmmm128_imm8,
		// Token: 0x04001C1C RID: 7196
		VEX_Vpshufhw_ymm_ymmm256_imm8,
		// Token: 0x04001C1D RID: 7197
		EVEX_Vpshufhw_xmm_k1z_xmmm128_imm8,
		// Token: 0x04001C1E RID: 7198
		EVEX_Vpshufhw_ymm_k1z_ymmm256_imm8,
		// Token: 0x04001C1F RID: 7199
		EVEX_Vpshufhw_zmm_k1z_zmmm512_imm8,
		// Token: 0x04001C20 RID: 7200
		Pshuflw_xmm_xmmm128_imm8,
		// Token: 0x04001C21 RID: 7201
		VEX_Vpshuflw_xmm_xmmm128_imm8,
		// Token: 0x04001C22 RID: 7202
		VEX_Vpshuflw_ymm_ymmm256_imm8,
		// Token: 0x04001C23 RID: 7203
		EVEX_Vpshuflw_xmm_k1z_xmmm128_imm8,
		// Token: 0x04001C24 RID: 7204
		EVEX_Vpshuflw_ymm_k1z_ymmm256_imm8,
		// Token: 0x04001C25 RID: 7205
		EVEX_Vpshuflw_zmm_k1z_zmmm512_imm8,
		// Token: 0x04001C26 RID: 7206
		Psrlw_mm_imm8,
		// Token: 0x04001C27 RID: 7207
		Psrlw_xmm_imm8,
		// Token: 0x04001C28 RID: 7208
		VEX_Vpsrlw_xmm_xmm_imm8,
		// Token: 0x04001C29 RID: 7209
		VEX_Vpsrlw_ymm_ymm_imm8,
		// Token: 0x04001C2A RID: 7210
		EVEX_Vpsrlw_xmm_k1z_xmmm128_imm8,
		// Token: 0x04001C2B RID: 7211
		EVEX_Vpsrlw_ymm_k1z_ymmm256_imm8,
		// Token: 0x04001C2C RID: 7212
		EVEX_Vpsrlw_zmm_k1z_zmmm512_imm8,
		// Token: 0x04001C2D RID: 7213
		Psraw_mm_imm8,
		// Token: 0x04001C2E RID: 7214
		Psraw_xmm_imm8,
		// Token: 0x04001C2F RID: 7215
		VEX_Vpsraw_xmm_xmm_imm8,
		// Token: 0x04001C30 RID: 7216
		VEX_Vpsraw_ymm_ymm_imm8,
		// Token: 0x04001C31 RID: 7217
		EVEX_Vpsraw_xmm_k1z_xmmm128_imm8,
		// Token: 0x04001C32 RID: 7218
		EVEX_Vpsraw_ymm_k1z_ymmm256_imm8,
		// Token: 0x04001C33 RID: 7219
		EVEX_Vpsraw_zmm_k1z_zmmm512_imm8,
		// Token: 0x04001C34 RID: 7220
		Psllw_mm_imm8,
		// Token: 0x04001C35 RID: 7221
		Psllw_xmm_imm8,
		// Token: 0x04001C36 RID: 7222
		VEX_Vpsllw_xmm_xmm_imm8,
		// Token: 0x04001C37 RID: 7223
		VEX_Vpsllw_ymm_ymm_imm8,
		// Token: 0x04001C38 RID: 7224
		EVEX_Vpsllw_xmm_k1z_xmmm128_imm8,
		// Token: 0x04001C39 RID: 7225
		EVEX_Vpsllw_ymm_k1z_ymmm256_imm8,
		// Token: 0x04001C3A RID: 7226
		EVEX_Vpsllw_zmm_k1z_zmmm512_imm8,
		// Token: 0x04001C3B RID: 7227
		EVEX_Vprord_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x04001C3C RID: 7228
		EVEX_Vprord_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x04001C3D RID: 7229
		EVEX_Vprord_zmm_k1z_zmmm512b32_imm8,
		// Token: 0x04001C3E RID: 7230
		EVEX_Vprorq_xmm_k1z_xmmm128b64_imm8,
		// Token: 0x04001C3F RID: 7231
		EVEX_Vprorq_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x04001C40 RID: 7232
		EVEX_Vprorq_zmm_k1z_zmmm512b64_imm8,
		// Token: 0x04001C41 RID: 7233
		EVEX_Vprold_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x04001C42 RID: 7234
		EVEX_Vprold_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x04001C43 RID: 7235
		EVEX_Vprold_zmm_k1z_zmmm512b32_imm8,
		// Token: 0x04001C44 RID: 7236
		EVEX_Vprolq_xmm_k1z_xmmm128b64_imm8,
		// Token: 0x04001C45 RID: 7237
		EVEX_Vprolq_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x04001C46 RID: 7238
		EVEX_Vprolq_zmm_k1z_zmmm512b64_imm8,
		// Token: 0x04001C47 RID: 7239
		Psrld_mm_imm8,
		// Token: 0x04001C48 RID: 7240
		Psrld_xmm_imm8,
		// Token: 0x04001C49 RID: 7241
		VEX_Vpsrld_xmm_xmm_imm8,
		// Token: 0x04001C4A RID: 7242
		VEX_Vpsrld_ymm_ymm_imm8,
		// Token: 0x04001C4B RID: 7243
		EVEX_Vpsrld_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x04001C4C RID: 7244
		EVEX_Vpsrld_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x04001C4D RID: 7245
		EVEX_Vpsrld_zmm_k1z_zmmm512b32_imm8,
		// Token: 0x04001C4E RID: 7246
		Psrad_mm_imm8,
		// Token: 0x04001C4F RID: 7247
		Psrad_xmm_imm8,
		// Token: 0x04001C50 RID: 7248
		VEX_Vpsrad_xmm_xmm_imm8,
		// Token: 0x04001C51 RID: 7249
		VEX_Vpsrad_ymm_ymm_imm8,
		// Token: 0x04001C52 RID: 7250
		EVEX_Vpsrad_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x04001C53 RID: 7251
		EVEX_Vpsrad_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x04001C54 RID: 7252
		EVEX_Vpsrad_zmm_k1z_zmmm512b32_imm8,
		// Token: 0x04001C55 RID: 7253
		EVEX_Vpsraq_xmm_k1z_xmmm128b64_imm8,
		// Token: 0x04001C56 RID: 7254
		EVEX_Vpsraq_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x04001C57 RID: 7255
		EVEX_Vpsraq_zmm_k1z_zmmm512b64_imm8,
		// Token: 0x04001C58 RID: 7256
		Pslld_mm_imm8,
		// Token: 0x04001C59 RID: 7257
		Pslld_xmm_imm8,
		// Token: 0x04001C5A RID: 7258
		VEX_Vpslld_xmm_xmm_imm8,
		// Token: 0x04001C5B RID: 7259
		VEX_Vpslld_ymm_ymm_imm8,
		// Token: 0x04001C5C RID: 7260
		EVEX_Vpslld_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x04001C5D RID: 7261
		EVEX_Vpslld_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x04001C5E RID: 7262
		EVEX_Vpslld_zmm_k1z_zmmm512b32_imm8,
		// Token: 0x04001C5F RID: 7263
		Psrlq_mm_imm8,
		// Token: 0x04001C60 RID: 7264
		Psrlq_xmm_imm8,
		// Token: 0x04001C61 RID: 7265
		VEX_Vpsrlq_xmm_xmm_imm8,
		// Token: 0x04001C62 RID: 7266
		VEX_Vpsrlq_ymm_ymm_imm8,
		// Token: 0x04001C63 RID: 7267
		EVEX_Vpsrlq_xmm_k1z_xmmm128b64_imm8,
		// Token: 0x04001C64 RID: 7268
		EVEX_Vpsrlq_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x04001C65 RID: 7269
		EVEX_Vpsrlq_zmm_k1z_zmmm512b64_imm8,
		// Token: 0x04001C66 RID: 7270
		Psrldq_xmm_imm8,
		// Token: 0x04001C67 RID: 7271
		VEX_Vpsrldq_xmm_xmm_imm8,
		// Token: 0x04001C68 RID: 7272
		VEX_Vpsrldq_ymm_ymm_imm8,
		// Token: 0x04001C69 RID: 7273
		EVEX_Vpsrldq_xmm_xmmm128_imm8,
		// Token: 0x04001C6A RID: 7274
		EVEX_Vpsrldq_ymm_ymmm256_imm8,
		// Token: 0x04001C6B RID: 7275
		EVEX_Vpsrldq_zmm_zmmm512_imm8,
		// Token: 0x04001C6C RID: 7276
		Psllq_mm_imm8,
		// Token: 0x04001C6D RID: 7277
		Psllq_xmm_imm8,
		// Token: 0x04001C6E RID: 7278
		VEX_Vpsllq_xmm_xmm_imm8,
		// Token: 0x04001C6F RID: 7279
		VEX_Vpsllq_ymm_ymm_imm8,
		// Token: 0x04001C70 RID: 7280
		EVEX_Vpsllq_xmm_k1z_xmmm128b64_imm8,
		// Token: 0x04001C71 RID: 7281
		EVEX_Vpsllq_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x04001C72 RID: 7282
		EVEX_Vpsllq_zmm_k1z_zmmm512b64_imm8,
		// Token: 0x04001C73 RID: 7283
		Pslldq_xmm_imm8,
		// Token: 0x04001C74 RID: 7284
		VEX_Vpslldq_xmm_xmm_imm8,
		// Token: 0x04001C75 RID: 7285
		VEX_Vpslldq_ymm_ymm_imm8,
		// Token: 0x04001C76 RID: 7286
		EVEX_Vpslldq_xmm_xmmm128_imm8,
		// Token: 0x04001C77 RID: 7287
		EVEX_Vpslldq_ymm_ymmm256_imm8,
		// Token: 0x04001C78 RID: 7288
		EVEX_Vpslldq_zmm_zmmm512_imm8,
		// Token: 0x04001C79 RID: 7289
		Pcmpeqb_mm_mmm64,
		// Token: 0x04001C7A RID: 7290
		Pcmpeqb_xmm_xmmm128,
		// Token: 0x04001C7B RID: 7291
		VEX_Vpcmpeqb_xmm_xmm_xmmm128,
		// Token: 0x04001C7C RID: 7292
		VEX_Vpcmpeqb_ymm_ymm_ymmm256,
		// Token: 0x04001C7D RID: 7293
		EVEX_Vpcmpeqb_kr_k1_xmm_xmmm128,
		// Token: 0x04001C7E RID: 7294
		EVEX_Vpcmpeqb_kr_k1_ymm_ymmm256,
		// Token: 0x04001C7F RID: 7295
		EVEX_Vpcmpeqb_kr_k1_zmm_zmmm512,
		// Token: 0x04001C80 RID: 7296
		Pcmpeqw_mm_mmm64,
		// Token: 0x04001C81 RID: 7297
		Pcmpeqw_xmm_xmmm128,
		// Token: 0x04001C82 RID: 7298
		VEX_Vpcmpeqw_xmm_xmm_xmmm128,
		// Token: 0x04001C83 RID: 7299
		VEX_Vpcmpeqw_ymm_ymm_ymmm256,
		// Token: 0x04001C84 RID: 7300
		EVEX_Vpcmpeqw_kr_k1_xmm_xmmm128,
		// Token: 0x04001C85 RID: 7301
		EVEX_Vpcmpeqw_kr_k1_ymm_ymmm256,
		// Token: 0x04001C86 RID: 7302
		EVEX_Vpcmpeqw_kr_k1_zmm_zmmm512,
		// Token: 0x04001C87 RID: 7303
		Pcmpeqd_mm_mmm64,
		// Token: 0x04001C88 RID: 7304
		Pcmpeqd_xmm_xmmm128,
		// Token: 0x04001C89 RID: 7305
		VEX_Vpcmpeqd_xmm_xmm_xmmm128,
		// Token: 0x04001C8A RID: 7306
		VEX_Vpcmpeqd_ymm_ymm_ymmm256,
		// Token: 0x04001C8B RID: 7307
		EVEX_Vpcmpeqd_kr_k1_xmm_xmmm128b32,
		// Token: 0x04001C8C RID: 7308
		EVEX_Vpcmpeqd_kr_k1_ymm_ymmm256b32,
		// Token: 0x04001C8D RID: 7309
		EVEX_Vpcmpeqd_kr_k1_zmm_zmmm512b32,
		// Token: 0x04001C8E RID: 7310
		Emms,
		// Token: 0x04001C8F RID: 7311
		VEX_Vzeroupper,
		// Token: 0x04001C90 RID: 7312
		VEX_Vzeroall,
		// Token: 0x04001C91 RID: 7313
		Vmread_rm32_r32,
		// Token: 0x04001C92 RID: 7314
		Vmread_rm64_r64,
		// Token: 0x04001C93 RID: 7315
		EVEX_Vcvttps2udq_xmm_k1z_xmmm128b32,
		// Token: 0x04001C94 RID: 7316
		EVEX_Vcvttps2udq_ymm_k1z_ymmm256b32,
		// Token: 0x04001C95 RID: 7317
		EVEX_Vcvttps2udq_zmm_k1z_zmmm512b32_sae,
		// Token: 0x04001C96 RID: 7318
		EVEX_Vcvttpd2udq_xmm_k1z_xmmm128b64,
		// Token: 0x04001C97 RID: 7319
		EVEX_Vcvttpd2udq_xmm_k1z_ymmm256b64,
		// Token: 0x04001C98 RID: 7320
		EVEX_Vcvttpd2udq_ymm_k1z_zmmm512b64_sae,
		// Token: 0x04001C99 RID: 7321
		Extrq_xmm_imm8_imm8,
		// Token: 0x04001C9A RID: 7322
		EVEX_Vcvttps2uqq_xmm_k1z_xmmm64b32,
		// Token: 0x04001C9B RID: 7323
		EVEX_Vcvttps2uqq_ymm_k1z_xmmm128b32,
		// Token: 0x04001C9C RID: 7324
		EVEX_Vcvttps2uqq_zmm_k1z_ymmm256b32_sae,
		// Token: 0x04001C9D RID: 7325
		EVEX_Vcvttpd2uqq_xmm_k1z_xmmm128b64,
		// Token: 0x04001C9E RID: 7326
		EVEX_Vcvttpd2uqq_ymm_k1z_ymmm256b64,
		// Token: 0x04001C9F RID: 7327
		EVEX_Vcvttpd2uqq_zmm_k1z_zmmm512b64_sae,
		// Token: 0x04001CA0 RID: 7328
		EVEX_Vcvttss2usi_r32_xmmm32_sae,
		// Token: 0x04001CA1 RID: 7329
		EVEX_Vcvttss2usi_r64_xmmm32_sae,
		// Token: 0x04001CA2 RID: 7330
		Insertq_xmm_xmm_imm8_imm8,
		// Token: 0x04001CA3 RID: 7331
		EVEX_Vcvttsd2usi_r32_xmmm64_sae,
		// Token: 0x04001CA4 RID: 7332
		EVEX_Vcvttsd2usi_r64_xmmm64_sae,
		// Token: 0x04001CA5 RID: 7333
		Vmwrite_r32_rm32,
		// Token: 0x04001CA6 RID: 7334
		Vmwrite_r64_rm64,
		// Token: 0x04001CA7 RID: 7335
		EVEX_Vcvtps2udq_xmm_k1z_xmmm128b32,
		// Token: 0x04001CA8 RID: 7336
		EVEX_Vcvtps2udq_ymm_k1z_ymmm256b32,
		// Token: 0x04001CA9 RID: 7337
		EVEX_Vcvtps2udq_zmm_k1z_zmmm512b32_er,
		// Token: 0x04001CAA RID: 7338
		EVEX_Vcvtpd2udq_xmm_k1z_xmmm128b64,
		// Token: 0x04001CAB RID: 7339
		EVEX_Vcvtpd2udq_xmm_k1z_ymmm256b64,
		// Token: 0x04001CAC RID: 7340
		EVEX_Vcvtpd2udq_ymm_k1z_zmmm512b64_er,
		// Token: 0x04001CAD RID: 7341
		Extrq_xmm_xmm,
		// Token: 0x04001CAE RID: 7342
		EVEX_Vcvtps2uqq_xmm_k1z_xmmm64b32,
		// Token: 0x04001CAF RID: 7343
		EVEX_Vcvtps2uqq_ymm_k1z_xmmm128b32,
		// Token: 0x04001CB0 RID: 7344
		EVEX_Vcvtps2uqq_zmm_k1z_ymmm256b32_er,
		// Token: 0x04001CB1 RID: 7345
		EVEX_Vcvtpd2uqq_xmm_k1z_xmmm128b64,
		// Token: 0x04001CB2 RID: 7346
		EVEX_Vcvtpd2uqq_ymm_k1z_ymmm256b64,
		// Token: 0x04001CB3 RID: 7347
		EVEX_Vcvtpd2uqq_zmm_k1z_zmmm512b64_er,
		// Token: 0x04001CB4 RID: 7348
		EVEX_Vcvtss2usi_r32_xmmm32_er,
		// Token: 0x04001CB5 RID: 7349
		EVEX_Vcvtss2usi_r64_xmmm32_er,
		// Token: 0x04001CB6 RID: 7350
		Insertq_xmm_xmm,
		// Token: 0x04001CB7 RID: 7351
		EVEX_Vcvtsd2usi_r32_xmmm64_er,
		// Token: 0x04001CB8 RID: 7352
		EVEX_Vcvtsd2usi_r64_xmmm64_er,
		// Token: 0x04001CB9 RID: 7353
		EVEX_Vcvttps2qq_xmm_k1z_xmmm64b32,
		// Token: 0x04001CBA RID: 7354
		EVEX_Vcvttps2qq_ymm_k1z_xmmm128b32,
		// Token: 0x04001CBB RID: 7355
		EVEX_Vcvttps2qq_zmm_k1z_ymmm256b32_sae,
		// Token: 0x04001CBC RID: 7356
		EVEX_Vcvttpd2qq_xmm_k1z_xmmm128b64,
		// Token: 0x04001CBD RID: 7357
		EVEX_Vcvttpd2qq_ymm_k1z_ymmm256b64,
		// Token: 0x04001CBE RID: 7358
		EVEX_Vcvttpd2qq_zmm_k1z_zmmm512b64_sae,
		// Token: 0x04001CBF RID: 7359
		EVEX_Vcvtudq2pd_xmm_k1z_xmmm64b32,
		// Token: 0x04001CC0 RID: 7360
		EVEX_Vcvtudq2pd_ymm_k1z_xmmm128b32,
		// Token: 0x04001CC1 RID: 7361
		EVEX_Vcvtudq2pd_zmm_k1z_ymmm256b32_er,
		// Token: 0x04001CC2 RID: 7362
		EVEX_Vcvtuqq2pd_xmm_k1z_xmmm128b64,
		// Token: 0x04001CC3 RID: 7363
		EVEX_Vcvtuqq2pd_ymm_k1z_ymmm256b64,
		// Token: 0x04001CC4 RID: 7364
		EVEX_Vcvtuqq2pd_zmm_k1z_zmmm512b64_er,
		// Token: 0x04001CC5 RID: 7365
		EVEX_Vcvtudq2ps_xmm_k1z_xmmm128b32,
		// Token: 0x04001CC6 RID: 7366
		EVEX_Vcvtudq2ps_ymm_k1z_ymmm256b32,
		// Token: 0x04001CC7 RID: 7367
		EVEX_Vcvtudq2ps_zmm_k1z_zmmm512b32_er,
		// Token: 0x04001CC8 RID: 7368
		EVEX_Vcvtuqq2ps_xmm_k1z_xmmm128b64,
		// Token: 0x04001CC9 RID: 7369
		EVEX_Vcvtuqq2ps_xmm_k1z_ymmm256b64,
		// Token: 0x04001CCA RID: 7370
		EVEX_Vcvtuqq2ps_ymm_k1z_zmmm512b64_er,
		// Token: 0x04001CCB RID: 7371
		EVEX_Vcvtps2qq_xmm_k1z_xmmm64b32,
		// Token: 0x04001CCC RID: 7372
		EVEX_Vcvtps2qq_ymm_k1z_xmmm128b32,
		// Token: 0x04001CCD RID: 7373
		EVEX_Vcvtps2qq_zmm_k1z_ymmm256b32_er,
		// Token: 0x04001CCE RID: 7374
		EVEX_Vcvtpd2qq_xmm_k1z_xmmm128b64,
		// Token: 0x04001CCF RID: 7375
		EVEX_Vcvtpd2qq_ymm_k1z_ymmm256b64,
		// Token: 0x04001CD0 RID: 7376
		EVEX_Vcvtpd2qq_zmm_k1z_zmmm512b64_er,
		// Token: 0x04001CD1 RID: 7377
		EVEX_Vcvtusi2ss_xmm_xmm_rm32_er,
		// Token: 0x04001CD2 RID: 7378
		EVEX_Vcvtusi2ss_xmm_xmm_rm64_er,
		// Token: 0x04001CD3 RID: 7379
		EVEX_Vcvtusi2sd_xmm_xmm_rm32_er,
		// Token: 0x04001CD4 RID: 7380
		EVEX_Vcvtusi2sd_xmm_xmm_rm64_er,
		// Token: 0x04001CD5 RID: 7381
		Haddpd_xmm_xmmm128,
		// Token: 0x04001CD6 RID: 7382
		VEX_Vhaddpd_xmm_xmm_xmmm128,
		// Token: 0x04001CD7 RID: 7383
		VEX_Vhaddpd_ymm_ymm_ymmm256,
		// Token: 0x04001CD8 RID: 7384
		Haddps_xmm_xmmm128,
		// Token: 0x04001CD9 RID: 7385
		VEX_Vhaddps_xmm_xmm_xmmm128,
		// Token: 0x04001CDA RID: 7386
		VEX_Vhaddps_ymm_ymm_ymmm256,
		// Token: 0x04001CDB RID: 7387
		Hsubpd_xmm_xmmm128,
		// Token: 0x04001CDC RID: 7388
		VEX_Vhsubpd_xmm_xmm_xmmm128,
		// Token: 0x04001CDD RID: 7389
		VEX_Vhsubpd_ymm_ymm_ymmm256,
		// Token: 0x04001CDE RID: 7390
		Hsubps_xmm_xmmm128,
		// Token: 0x04001CDF RID: 7391
		VEX_Vhsubps_xmm_xmm_xmmm128,
		// Token: 0x04001CE0 RID: 7392
		VEX_Vhsubps_ymm_ymm_ymmm256,
		// Token: 0x04001CE1 RID: 7393
		Movd_rm32_mm,
		// Token: 0x04001CE2 RID: 7394
		Movq_rm64_mm,
		// Token: 0x04001CE3 RID: 7395
		Movd_rm32_xmm,
		// Token: 0x04001CE4 RID: 7396
		Movq_rm64_xmm,
		// Token: 0x04001CE5 RID: 7397
		VEX_Vmovd_rm32_xmm,
		// Token: 0x04001CE6 RID: 7398
		VEX_Vmovq_rm64_xmm,
		// Token: 0x04001CE7 RID: 7399
		EVEX_Vmovd_rm32_xmm,
		// Token: 0x04001CE8 RID: 7400
		EVEX_Vmovq_rm64_xmm,
		// Token: 0x04001CE9 RID: 7401
		Movq_xmm_xmmm64,
		// Token: 0x04001CEA RID: 7402
		VEX_Vmovq_xmm_xmmm64,
		// Token: 0x04001CEB RID: 7403
		EVEX_Vmovq_xmm_xmmm64,
		// Token: 0x04001CEC RID: 7404
		Movq_mmm64_mm,
		// Token: 0x04001CED RID: 7405
		Movdqa_xmmm128_xmm,
		// Token: 0x04001CEE RID: 7406
		VEX_Vmovdqa_xmmm128_xmm,
		// Token: 0x04001CEF RID: 7407
		VEX_Vmovdqa_ymmm256_ymm,
		// Token: 0x04001CF0 RID: 7408
		EVEX_Vmovdqa32_xmmm128_k1z_xmm,
		// Token: 0x04001CF1 RID: 7409
		EVEX_Vmovdqa32_ymmm256_k1z_ymm,
		// Token: 0x04001CF2 RID: 7410
		EVEX_Vmovdqa32_zmmm512_k1z_zmm,
		// Token: 0x04001CF3 RID: 7411
		EVEX_Vmovdqa64_xmmm128_k1z_xmm,
		// Token: 0x04001CF4 RID: 7412
		EVEX_Vmovdqa64_ymmm256_k1z_ymm,
		// Token: 0x04001CF5 RID: 7413
		EVEX_Vmovdqa64_zmmm512_k1z_zmm,
		// Token: 0x04001CF6 RID: 7414
		Movdqu_xmmm128_xmm,
		// Token: 0x04001CF7 RID: 7415
		VEX_Vmovdqu_xmmm128_xmm,
		// Token: 0x04001CF8 RID: 7416
		VEX_Vmovdqu_ymmm256_ymm,
		// Token: 0x04001CF9 RID: 7417
		EVEX_Vmovdqu32_xmmm128_k1z_xmm,
		// Token: 0x04001CFA RID: 7418
		EVEX_Vmovdqu32_ymmm256_k1z_ymm,
		// Token: 0x04001CFB RID: 7419
		EVEX_Vmovdqu32_zmmm512_k1z_zmm,
		// Token: 0x04001CFC RID: 7420
		EVEX_Vmovdqu64_xmmm128_k1z_xmm,
		// Token: 0x04001CFD RID: 7421
		EVEX_Vmovdqu64_ymmm256_k1z_ymm,
		// Token: 0x04001CFE RID: 7422
		EVEX_Vmovdqu64_zmmm512_k1z_zmm,
		// Token: 0x04001CFF RID: 7423
		EVEX_Vmovdqu8_xmmm128_k1z_xmm,
		// Token: 0x04001D00 RID: 7424
		EVEX_Vmovdqu8_ymmm256_k1z_ymm,
		// Token: 0x04001D01 RID: 7425
		EVEX_Vmovdqu8_zmmm512_k1z_zmm,
		// Token: 0x04001D02 RID: 7426
		EVEX_Vmovdqu16_xmmm128_k1z_xmm,
		// Token: 0x04001D03 RID: 7427
		EVEX_Vmovdqu16_ymmm256_k1z_ymm,
		// Token: 0x04001D04 RID: 7428
		EVEX_Vmovdqu16_zmmm512_k1z_zmm,
		// Token: 0x04001D05 RID: 7429
		Jo_rel16,
		// Token: 0x04001D06 RID: 7430
		Jo_rel32_32,
		// Token: 0x04001D07 RID: 7431
		Jo_rel32_64,
		// Token: 0x04001D08 RID: 7432
		Jno_rel16,
		// Token: 0x04001D09 RID: 7433
		Jno_rel32_32,
		// Token: 0x04001D0A RID: 7434
		Jno_rel32_64,
		// Token: 0x04001D0B RID: 7435
		Jb_rel16,
		// Token: 0x04001D0C RID: 7436
		Jb_rel32_32,
		// Token: 0x04001D0D RID: 7437
		Jb_rel32_64,
		// Token: 0x04001D0E RID: 7438
		Jae_rel16,
		// Token: 0x04001D0F RID: 7439
		Jae_rel32_32,
		// Token: 0x04001D10 RID: 7440
		Jae_rel32_64,
		// Token: 0x04001D11 RID: 7441
		Je_rel16,
		// Token: 0x04001D12 RID: 7442
		Je_rel32_32,
		// Token: 0x04001D13 RID: 7443
		Je_rel32_64,
		// Token: 0x04001D14 RID: 7444
		Jne_rel16,
		// Token: 0x04001D15 RID: 7445
		Jne_rel32_32,
		// Token: 0x04001D16 RID: 7446
		Jne_rel32_64,
		// Token: 0x04001D17 RID: 7447
		Jbe_rel16,
		// Token: 0x04001D18 RID: 7448
		Jbe_rel32_32,
		// Token: 0x04001D19 RID: 7449
		Jbe_rel32_64,
		// Token: 0x04001D1A RID: 7450
		Ja_rel16,
		// Token: 0x04001D1B RID: 7451
		Ja_rel32_32,
		// Token: 0x04001D1C RID: 7452
		Ja_rel32_64,
		// Token: 0x04001D1D RID: 7453
		Js_rel16,
		// Token: 0x04001D1E RID: 7454
		Js_rel32_32,
		// Token: 0x04001D1F RID: 7455
		Js_rel32_64,
		// Token: 0x04001D20 RID: 7456
		Jns_rel16,
		// Token: 0x04001D21 RID: 7457
		Jns_rel32_32,
		// Token: 0x04001D22 RID: 7458
		Jns_rel32_64,
		// Token: 0x04001D23 RID: 7459
		Jp_rel16,
		// Token: 0x04001D24 RID: 7460
		Jp_rel32_32,
		// Token: 0x04001D25 RID: 7461
		Jp_rel32_64,
		// Token: 0x04001D26 RID: 7462
		Jnp_rel16,
		// Token: 0x04001D27 RID: 7463
		Jnp_rel32_32,
		// Token: 0x04001D28 RID: 7464
		Jnp_rel32_64,
		// Token: 0x04001D29 RID: 7465
		Jl_rel16,
		// Token: 0x04001D2A RID: 7466
		Jl_rel32_32,
		// Token: 0x04001D2B RID: 7467
		Jl_rel32_64,
		// Token: 0x04001D2C RID: 7468
		Jge_rel16,
		// Token: 0x04001D2D RID: 7469
		Jge_rel32_32,
		// Token: 0x04001D2E RID: 7470
		Jge_rel32_64,
		// Token: 0x04001D2F RID: 7471
		Jle_rel16,
		// Token: 0x04001D30 RID: 7472
		Jle_rel32_32,
		// Token: 0x04001D31 RID: 7473
		Jle_rel32_64,
		// Token: 0x04001D32 RID: 7474
		Jg_rel16,
		// Token: 0x04001D33 RID: 7475
		Jg_rel32_32,
		// Token: 0x04001D34 RID: 7476
		Jg_rel32_64,
		// Token: 0x04001D35 RID: 7477
		Seto_rm8,
		// Token: 0x04001D36 RID: 7478
		Setno_rm8,
		// Token: 0x04001D37 RID: 7479
		Setb_rm8,
		// Token: 0x04001D38 RID: 7480
		Setae_rm8,
		// Token: 0x04001D39 RID: 7481
		Sete_rm8,
		// Token: 0x04001D3A RID: 7482
		Setne_rm8,
		// Token: 0x04001D3B RID: 7483
		Setbe_rm8,
		// Token: 0x04001D3C RID: 7484
		Seta_rm8,
		// Token: 0x04001D3D RID: 7485
		Sets_rm8,
		// Token: 0x04001D3E RID: 7486
		Setns_rm8,
		// Token: 0x04001D3F RID: 7487
		Setp_rm8,
		// Token: 0x04001D40 RID: 7488
		Setnp_rm8,
		// Token: 0x04001D41 RID: 7489
		Setl_rm8,
		// Token: 0x04001D42 RID: 7490
		Setge_rm8,
		// Token: 0x04001D43 RID: 7491
		Setle_rm8,
		// Token: 0x04001D44 RID: 7492
		Setg_rm8,
		// Token: 0x04001D45 RID: 7493
		VEX_Kmovw_kr_km16,
		// Token: 0x04001D46 RID: 7494
		VEX_Kmovq_kr_km64,
		// Token: 0x04001D47 RID: 7495
		VEX_Kmovb_kr_km8,
		// Token: 0x04001D48 RID: 7496
		VEX_Kmovd_kr_km32,
		// Token: 0x04001D49 RID: 7497
		VEX_Kmovw_m16_kr,
		// Token: 0x04001D4A RID: 7498
		VEX_Kmovq_m64_kr,
		// Token: 0x04001D4B RID: 7499
		VEX_Kmovb_m8_kr,
		// Token: 0x04001D4C RID: 7500
		VEX_Kmovd_m32_kr,
		// Token: 0x04001D4D RID: 7501
		VEX_Kmovw_kr_r32,
		// Token: 0x04001D4E RID: 7502
		VEX_Kmovb_kr_r32,
		// Token: 0x04001D4F RID: 7503
		VEX_Kmovd_kr_r32,
		// Token: 0x04001D50 RID: 7504
		VEX_Kmovq_kr_r64,
		// Token: 0x04001D51 RID: 7505
		VEX_Kmovw_r32_kr,
		// Token: 0x04001D52 RID: 7506
		VEX_Kmovb_r32_kr,
		// Token: 0x04001D53 RID: 7507
		VEX_Kmovd_r32_kr,
		// Token: 0x04001D54 RID: 7508
		VEX_Kmovq_r64_kr,
		// Token: 0x04001D55 RID: 7509
		VEX_Kortestw_kr_kr,
		// Token: 0x04001D56 RID: 7510
		VEX_Kortestq_kr_kr,
		// Token: 0x04001D57 RID: 7511
		VEX_Kortestb_kr_kr,
		// Token: 0x04001D58 RID: 7512
		VEX_Kortestd_kr_kr,
		// Token: 0x04001D59 RID: 7513
		VEX_Ktestw_kr_kr,
		// Token: 0x04001D5A RID: 7514
		VEX_Ktestq_kr_kr,
		// Token: 0x04001D5B RID: 7515
		VEX_Ktestb_kr_kr,
		// Token: 0x04001D5C RID: 7516
		VEX_Ktestd_kr_kr,
		// Token: 0x04001D5D RID: 7517
		Pushw_FS,
		// Token: 0x04001D5E RID: 7518
		Pushd_FS,
		// Token: 0x04001D5F RID: 7519
		Pushq_FS,
		// Token: 0x04001D60 RID: 7520
		Popw_FS,
		// Token: 0x04001D61 RID: 7521
		Popd_FS,
		// Token: 0x04001D62 RID: 7522
		Popq_FS,
		// Token: 0x04001D63 RID: 7523
		Cpuid,
		// Token: 0x04001D64 RID: 7524
		Bt_rm16_r16,
		// Token: 0x04001D65 RID: 7525
		Bt_rm32_r32,
		// Token: 0x04001D66 RID: 7526
		Bt_rm64_r64,
		// Token: 0x04001D67 RID: 7527
		Shld_rm16_r16_imm8,
		// Token: 0x04001D68 RID: 7528
		Shld_rm32_r32_imm8,
		// Token: 0x04001D69 RID: 7529
		Shld_rm64_r64_imm8,
		// Token: 0x04001D6A RID: 7530
		Shld_rm16_r16_CL,
		// Token: 0x04001D6B RID: 7531
		Shld_rm32_r32_CL,
		// Token: 0x04001D6C RID: 7532
		Shld_rm64_r64_CL,
		// Token: 0x04001D6D RID: 7533
		Montmul_16,
		// Token: 0x04001D6E RID: 7534
		Montmul_32,
		// Token: 0x04001D6F RID: 7535
		Montmul_64,
		// Token: 0x04001D70 RID: 7536
		Xsha1_16,
		// Token: 0x04001D71 RID: 7537
		Xsha1_32,
		// Token: 0x04001D72 RID: 7538
		Xsha1_64,
		// Token: 0x04001D73 RID: 7539
		Xsha256_16,
		// Token: 0x04001D74 RID: 7540
		Xsha256_32,
		// Token: 0x04001D75 RID: 7541
		Xsha256_64,
		// Token: 0x04001D76 RID: 7542
		Xbts_r16_rm16,
		// Token: 0x04001D77 RID: 7543
		Xbts_r32_rm32,
		// Token: 0x04001D78 RID: 7544
		Xstore_16,
		// Token: 0x04001D79 RID: 7545
		Xstore_32,
		// Token: 0x04001D7A RID: 7546
		Xstore_64,
		// Token: 0x04001D7B RID: 7547
		Xcryptecb_16,
		// Token: 0x04001D7C RID: 7548
		Xcryptecb_32,
		// Token: 0x04001D7D RID: 7549
		Xcryptecb_64,
		// Token: 0x04001D7E RID: 7550
		Xcryptcbc_16,
		// Token: 0x04001D7F RID: 7551
		Xcryptcbc_32,
		// Token: 0x04001D80 RID: 7552
		Xcryptcbc_64,
		// Token: 0x04001D81 RID: 7553
		Xcryptctr_16,
		// Token: 0x04001D82 RID: 7554
		Xcryptctr_32,
		// Token: 0x04001D83 RID: 7555
		Xcryptctr_64,
		// Token: 0x04001D84 RID: 7556
		Xcryptcfb_16,
		// Token: 0x04001D85 RID: 7557
		Xcryptcfb_32,
		// Token: 0x04001D86 RID: 7558
		Xcryptcfb_64,
		// Token: 0x04001D87 RID: 7559
		Xcryptofb_16,
		// Token: 0x04001D88 RID: 7560
		Xcryptofb_32,
		// Token: 0x04001D89 RID: 7561
		Xcryptofb_64,
		// Token: 0x04001D8A RID: 7562
		Ibts_rm16_r16,
		// Token: 0x04001D8B RID: 7563
		Ibts_rm32_r32,
		// Token: 0x04001D8C RID: 7564
		Cmpxchg486_rm8_r8,
		// Token: 0x04001D8D RID: 7565
		Cmpxchg486_rm16_r16,
		// Token: 0x04001D8E RID: 7566
		Cmpxchg486_rm32_r32,
		// Token: 0x04001D8F RID: 7567
		Pushw_GS,
		// Token: 0x04001D90 RID: 7568
		Pushd_GS,
		// Token: 0x04001D91 RID: 7569
		Pushq_GS,
		// Token: 0x04001D92 RID: 7570
		Popw_GS,
		// Token: 0x04001D93 RID: 7571
		Popd_GS,
		// Token: 0x04001D94 RID: 7572
		Popq_GS,
		// Token: 0x04001D95 RID: 7573
		Rsm,
		// Token: 0x04001D96 RID: 7574
		Bts_rm16_r16,
		// Token: 0x04001D97 RID: 7575
		Bts_rm32_r32,
		// Token: 0x04001D98 RID: 7576
		Bts_rm64_r64,
		// Token: 0x04001D99 RID: 7577
		Shrd_rm16_r16_imm8,
		// Token: 0x04001D9A RID: 7578
		Shrd_rm32_r32_imm8,
		// Token: 0x04001D9B RID: 7579
		Shrd_rm64_r64_imm8,
		// Token: 0x04001D9C RID: 7580
		Shrd_rm16_r16_CL,
		// Token: 0x04001D9D RID: 7581
		Shrd_rm32_r32_CL,
		// Token: 0x04001D9E RID: 7582
		Shrd_rm64_r64_CL,
		// Token: 0x04001D9F RID: 7583
		Fxsave_m512byte,
		// Token: 0x04001DA0 RID: 7584
		Fxsave64_m512byte,
		// Token: 0x04001DA1 RID: 7585
		Rdfsbase_r32,
		// Token: 0x04001DA2 RID: 7586
		Rdfsbase_r64,
		// Token: 0x04001DA3 RID: 7587
		Fxrstor_m512byte,
		// Token: 0x04001DA4 RID: 7588
		Fxrstor64_m512byte,
		// Token: 0x04001DA5 RID: 7589
		Rdgsbase_r32,
		// Token: 0x04001DA6 RID: 7590
		Rdgsbase_r64,
		// Token: 0x04001DA7 RID: 7591
		Ldmxcsr_m32,
		// Token: 0x04001DA8 RID: 7592
		Wrfsbase_r32,
		// Token: 0x04001DA9 RID: 7593
		Wrfsbase_r64,
		// Token: 0x04001DAA RID: 7594
		VEX_Vldmxcsr_m32,
		// Token: 0x04001DAB RID: 7595
		Stmxcsr_m32,
		// Token: 0x04001DAC RID: 7596
		Wrgsbase_r32,
		// Token: 0x04001DAD RID: 7597
		Wrgsbase_r64,
		// Token: 0x04001DAE RID: 7598
		VEX_Vstmxcsr_m32,
		// Token: 0x04001DAF RID: 7599
		Xsave_mem,
		// Token: 0x04001DB0 RID: 7600
		Xsave64_mem,
		// Token: 0x04001DB1 RID: 7601
		Ptwrite_rm32,
		// Token: 0x04001DB2 RID: 7602
		Ptwrite_rm64,
		// Token: 0x04001DB3 RID: 7603
		Xrstor_mem,
		// Token: 0x04001DB4 RID: 7604
		Xrstor64_mem,
		// Token: 0x04001DB5 RID: 7605
		Incsspd_r32,
		// Token: 0x04001DB6 RID: 7606
		Incsspq_r64,
		// Token: 0x04001DB7 RID: 7607
		Xsaveopt_mem,
		// Token: 0x04001DB8 RID: 7608
		Xsaveopt64_mem,
		// Token: 0x04001DB9 RID: 7609
		Clwb_m8,
		// Token: 0x04001DBA RID: 7610
		Tpause_r32,
		// Token: 0x04001DBB RID: 7611
		Tpause_r64,
		// Token: 0x04001DBC RID: 7612
		Clrssbsy_m64,
		// Token: 0x04001DBD RID: 7613
		Umonitor_r16,
		// Token: 0x04001DBE RID: 7614
		Umonitor_r32,
		// Token: 0x04001DBF RID: 7615
		Umonitor_r64,
		// Token: 0x04001DC0 RID: 7616
		Umwait_r32,
		// Token: 0x04001DC1 RID: 7617
		Umwait_r64,
		// Token: 0x04001DC2 RID: 7618
		Clflush_m8,
		// Token: 0x04001DC3 RID: 7619
		Clflushopt_m8,
		// Token: 0x04001DC4 RID: 7620
		Lfence,
		// Token: 0x04001DC5 RID: 7621
		Lfence_E9,
		// Token: 0x04001DC6 RID: 7622
		Lfence_EA,
		// Token: 0x04001DC7 RID: 7623
		Lfence_EB,
		// Token: 0x04001DC8 RID: 7624
		Lfence_EC,
		// Token: 0x04001DC9 RID: 7625
		Lfence_ED,
		// Token: 0x04001DCA RID: 7626
		Lfence_EE,
		// Token: 0x04001DCB RID: 7627
		Lfence_EF,
		// Token: 0x04001DCC RID: 7628
		Mfence,
		// Token: 0x04001DCD RID: 7629
		Mfence_F1,
		// Token: 0x04001DCE RID: 7630
		Mfence_F2,
		// Token: 0x04001DCF RID: 7631
		Mfence_F3,
		// Token: 0x04001DD0 RID: 7632
		Mfence_F4,
		// Token: 0x04001DD1 RID: 7633
		Mfence_F5,
		// Token: 0x04001DD2 RID: 7634
		Mfence_F6,
		// Token: 0x04001DD3 RID: 7635
		Mfence_F7,
		// Token: 0x04001DD4 RID: 7636
		Sfence,
		// Token: 0x04001DD5 RID: 7637
		Sfence_F9,
		// Token: 0x04001DD6 RID: 7638
		Sfence_FA,
		// Token: 0x04001DD7 RID: 7639
		Sfence_FB,
		// Token: 0x04001DD8 RID: 7640
		Sfence_FC,
		// Token: 0x04001DD9 RID: 7641
		Sfence_FD,
		// Token: 0x04001DDA RID: 7642
		Sfence_FE,
		// Token: 0x04001DDB RID: 7643
		Sfence_FF,
		// Token: 0x04001DDC RID: 7644
		Pcommit,
		// Token: 0x04001DDD RID: 7645
		Imul_r16_rm16,
		// Token: 0x04001DDE RID: 7646
		Imul_r32_rm32,
		// Token: 0x04001DDF RID: 7647
		Imul_r64_rm64,
		// Token: 0x04001DE0 RID: 7648
		Cmpxchg_rm8_r8,
		// Token: 0x04001DE1 RID: 7649
		Cmpxchg_rm16_r16,
		// Token: 0x04001DE2 RID: 7650
		Cmpxchg_rm32_r32,
		// Token: 0x04001DE3 RID: 7651
		Cmpxchg_rm64_r64,
		// Token: 0x04001DE4 RID: 7652
		Lss_r16_m1616,
		// Token: 0x04001DE5 RID: 7653
		Lss_r32_m1632,
		// Token: 0x04001DE6 RID: 7654
		Lss_r64_m1664,
		// Token: 0x04001DE7 RID: 7655
		Btr_rm16_r16,
		// Token: 0x04001DE8 RID: 7656
		Btr_rm32_r32,
		// Token: 0x04001DE9 RID: 7657
		Btr_rm64_r64,
		// Token: 0x04001DEA RID: 7658
		Lfs_r16_m1616,
		// Token: 0x04001DEB RID: 7659
		Lfs_r32_m1632,
		// Token: 0x04001DEC RID: 7660
		Lfs_r64_m1664,
		// Token: 0x04001DED RID: 7661
		Lgs_r16_m1616,
		// Token: 0x04001DEE RID: 7662
		Lgs_r32_m1632,
		// Token: 0x04001DEF RID: 7663
		Lgs_r64_m1664,
		// Token: 0x04001DF0 RID: 7664
		Movzx_r16_rm8,
		// Token: 0x04001DF1 RID: 7665
		Movzx_r32_rm8,
		// Token: 0x04001DF2 RID: 7666
		Movzx_r64_rm8,
		// Token: 0x04001DF3 RID: 7667
		Movzx_r16_rm16,
		// Token: 0x04001DF4 RID: 7668
		Movzx_r32_rm16,
		// Token: 0x04001DF5 RID: 7669
		Movzx_r64_rm16,
		// Token: 0x04001DF6 RID: 7670
		Jmpe_disp16,
		// Token: 0x04001DF7 RID: 7671
		Jmpe_disp32,
		// Token: 0x04001DF8 RID: 7672
		Popcnt_r16_rm16,
		// Token: 0x04001DF9 RID: 7673
		Popcnt_r32_rm32,
		// Token: 0x04001DFA RID: 7674
		Popcnt_r64_rm64,
		// Token: 0x04001DFB RID: 7675
		Ud1_r16_rm16,
		// Token: 0x04001DFC RID: 7676
		Ud1_r32_rm32,
		// Token: 0x04001DFD RID: 7677
		Ud1_r64_rm64,
		// Token: 0x04001DFE RID: 7678
		Bt_rm16_imm8,
		// Token: 0x04001DFF RID: 7679
		Bt_rm32_imm8,
		// Token: 0x04001E00 RID: 7680
		Bt_rm64_imm8,
		// Token: 0x04001E01 RID: 7681
		Bts_rm16_imm8,
		// Token: 0x04001E02 RID: 7682
		Bts_rm32_imm8,
		// Token: 0x04001E03 RID: 7683
		Bts_rm64_imm8,
		// Token: 0x04001E04 RID: 7684
		Btr_rm16_imm8,
		// Token: 0x04001E05 RID: 7685
		Btr_rm32_imm8,
		// Token: 0x04001E06 RID: 7686
		Btr_rm64_imm8,
		// Token: 0x04001E07 RID: 7687
		Btc_rm16_imm8,
		// Token: 0x04001E08 RID: 7688
		Btc_rm32_imm8,
		// Token: 0x04001E09 RID: 7689
		Btc_rm64_imm8,
		// Token: 0x04001E0A RID: 7690
		Btc_rm16_r16,
		// Token: 0x04001E0B RID: 7691
		Btc_rm32_r32,
		// Token: 0x04001E0C RID: 7692
		Btc_rm64_r64,
		// Token: 0x04001E0D RID: 7693
		Bsf_r16_rm16,
		// Token: 0x04001E0E RID: 7694
		Bsf_r32_rm32,
		// Token: 0x04001E0F RID: 7695
		Bsf_r64_rm64,
		// Token: 0x04001E10 RID: 7696
		Tzcnt_r16_rm16,
		// Token: 0x04001E11 RID: 7697
		Tzcnt_r32_rm32,
		// Token: 0x04001E12 RID: 7698
		Tzcnt_r64_rm64,
		// Token: 0x04001E13 RID: 7699
		Bsr_r16_rm16,
		// Token: 0x04001E14 RID: 7700
		Bsr_r32_rm32,
		// Token: 0x04001E15 RID: 7701
		Bsr_r64_rm64,
		// Token: 0x04001E16 RID: 7702
		Lzcnt_r16_rm16,
		// Token: 0x04001E17 RID: 7703
		Lzcnt_r32_rm32,
		// Token: 0x04001E18 RID: 7704
		Lzcnt_r64_rm64,
		// Token: 0x04001E19 RID: 7705
		Movsx_r16_rm8,
		// Token: 0x04001E1A RID: 7706
		Movsx_r32_rm8,
		// Token: 0x04001E1B RID: 7707
		Movsx_r64_rm8,
		// Token: 0x04001E1C RID: 7708
		Movsx_r16_rm16,
		// Token: 0x04001E1D RID: 7709
		Movsx_r32_rm16,
		// Token: 0x04001E1E RID: 7710
		Movsx_r64_rm16,
		// Token: 0x04001E1F RID: 7711
		Xadd_rm8_r8,
		// Token: 0x04001E20 RID: 7712
		Xadd_rm16_r16,
		// Token: 0x04001E21 RID: 7713
		Xadd_rm32_r32,
		// Token: 0x04001E22 RID: 7714
		Xadd_rm64_r64,
		// Token: 0x04001E23 RID: 7715
		Cmpps_xmm_xmmm128_imm8,
		// Token: 0x04001E24 RID: 7716
		VEX_Vcmpps_xmm_xmm_xmmm128_imm8,
		// Token: 0x04001E25 RID: 7717
		VEX_Vcmpps_ymm_ymm_ymmm256_imm8,
		// Token: 0x04001E26 RID: 7718
		EVEX_Vcmpps_kr_k1_xmm_xmmm128b32_imm8,
		// Token: 0x04001E27 RID: 7719
		EVEX_Vcmpps_kr_k1_ymm_ymmm256b32_imm8,
		// Token: 0x04001E28 RID: 7720
		EVEX_Vcmpps_kr_k1_zmm_zmmm512b32_imm8_sae,
		// Token: 0x04001E29 RID: 7721
		Cmppd_xmm_xmmm128_imm8,
		// Token: 0x04001E2A RID: 7722
		VEX_Vcmppd_xmm_xmm_xmmm128_imm8,
		// Token: 0x04001E2B RID: 7723
		VEX_Vcmppd_ymm_ymm_ymmm256_imm8,
		// Token: 0x04001E2C RID: 7724
		EVEX_Vcmppd_kr_k1_xmm_xmmm128b64_imm8,
		// Token: 0x04001E2D RID: 7725
		EVEX_Vcmppd_kr_k1_ymm_ymmm256b64_imm8,
		// Token: 0x04001E2E RID: 7726
		EVEX_Vcmppd_kr_k1_zmm_zmmm512b64_imm8_sae,
		// Token: 0x04001E2F RID: 7727
		Cmpss_xmm_xmmm32_imm8,
		// Token: 0x04001E30 RID: 7728
		VEX_Vcmpss_xmm_xmm_xmmm32_imm8,
		// Token: 0x04001E31 RID: 7729
		EVEX_Vcmpss_kr_k1_xmm_xmmm32_imm8_sae,
		// Token: 0x04001E32 RID: 7730
		Cmpsd_xmm_xmmm64_imm8,
		// Token: 0x04001E33 RID: 7731
		VEX_Vcmpsd_xmm_xmm_xmmm64_imm8,
		// Token: 0x04001E34 RID: 7732
		EVEX_Vcmpsd_kr_k1_xmm_xmmm64_imm8_sae,
		// Token: 0x04001E35 RID: 7733
		Movnti_m32_r32,
		// Token: 0x04001E36 RID: 7734
		Movnti_m64_r64,
		// Token: 0x04001E37 RID: 7735
		Pinsrw_mm_r32m16_imm8,
		// Token: 0x04001E38 RID: 7736
		Pinsrw_mm_r64m16_imm8,
		// Token: 0x04001E39 RID: 7737
		Pinsrw_xmm_r32m16_imm8,
		// Token: 0x04001E3A RID: 7738
		Pinsrw_xmm_r64m16_imm8,
		// Token: 0x04001E3B RID: 7739
		VEX_Vpinsrw_xmm_xmm_r32m16_imm8,
		// Token: 0x04001E3C RID: 7740
		VEX_Vpinsrw_xmm_xmm_r64m16_imm8,
		// Token: 0x04001E3D RID: 7741
		EVEX_Vpinsrw_xmm_xmm_r32m16_imm8,
		// Token: 0x04001E3E RID: 7742
		EVEX_Vpinsrw_xmm_xmm_r64m16_imm8,
		// Token: 0x04001E3F RID: 7743
		Pextrw_r32_mm_imm8,
		// Token: 0x04001E40 RID: 7744
		Pextrw_r64_mm_imm8,
		// Token: 0x04001E41 RID: 7745
		Pextrw_r32_xmm_imm8,
		// Token: 0x04001E42 RID: 7746
		Pextrw_r64_xmm_imm8,
		// Token: 0x04001E43 RID: 7747
		VEX_Vpextrw_r32_xmm_imm8,
		// Token: 0x04001E44 RID: 7748
		VEX_Vpextrw_r64_xmm_imm8,
		// Token: 0x04001E45 RID: 7749
		EVEX_Vpextrw_r32_xmm_imm8,
		// Token: 0x04001E46 RID: 7750
		EVEX_Vpextrw_r64_xmm_imm8,
		// Token: 0x04001E47 RID: 7751
		Shufps_xmm_xmmm128_imm8,
		// Token: 0x04001E48 RID: 7752
		VEX_Vshufps_xmm_xmm_xmmm128_imm8,
		// Token: 0x04001E49 RID: 7753
		VEX_Vshufps_ymm_ymm_ymmm256_imm8,
		// Token: 0x04001E4A RID: 7754
		EVEX_Vshufps_xmm_k1z_xmm_xmmm128b32_imm8,
		// Token: 0x04001E4B RID: 7755
		EVEX_Vshufps_ymm_k1z_ymm_ymmm256b32_imm8,
		// Token: 0x04001E4C RID: 7756
		EVEX_Vshufps_zmm_k1z_zmm_zmmm512b32_imm8,
		// Token: 0x04001E4D RID: 7757
		Shufpd_xmm_xmmm128_imm8,
		// Token: 0x04001E4E RID: 7758
		VEX_Vshufpd_xmm_xmm_xmmm128_imm8,
		// Token: 0x04001E4F RID: 7759
		VEX_Vshufpd_ymm_ymm_ymmm256_imm8,
		// Token: 0x04001E50 RID: 7760
		EVEX_Vshufpd_xmm_k1z_xmm_xmmm128b64_imm8,
		// Token: 0x04001E51 RID: 7761
		EVEX_Vshufpd_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x04001E52 RID: 7762
		EVEX_Vshufpd_zmm_k1z_zmm_zmmm512b64_imm8,
		// Token: 0x04001E53 RID: 7763
		Cmpxchg8b_m64,
		// Token: 0x04001E54 RID: 7764
		Cmpxchg16b_m128,
		// Token: 0x04001E55 RID: 7765
		Xrstors_mem,
		// Token: 0x04001E56 RID: 7766
		Xrstors64_mem,
		// Token: 0x04001E57 RID: 7767
		Xsavec_mem,
		// Token: 0x04001E58 RID: 7768
		Xsavec64_mem,
		// Token: 0x04001E59 RID: 7769
		Xsaves_mem,
		// Token: 0x04001E5A RID: 7770
		Xsaves64_mem,
		// Token: 0x04001E5B RID: 7771
		Vmptrld_m64,
		// Token: 0x04001E5C RID: 7772
		Vmclear_m64,
		// Token: 0x04001E5D RID: 7773
		Vmxon_m64,
		// Token: 0x04001E5E RID: 7774
		Rdrand_r16,
		// Token: 0x04001E5F RID: 7775
		Rdrand_r32,
		// Token: 0x04001E60 RID: 7776
		Rdrand_r64,
		// Token: 0x04001E61 RID: 7777
		Vmptrst_m64,
		// Token: 0x04001E62 RID: 7778
		Rdseed_r16,
		// Token: 0x04001E63 RID: 7779
		Rdseed_r32,
		// Token: 0x04001E64 RID: 7780
		Rdseed_r64,
		// Token: 0x04001E65 RID: 7781
		Rdpid_r32,
		// Token: 0x04001E66 RID: 7782
		Rdpid_r64,
		// Token: 0x04001E67 RID: 7783
		Bswap_r16,
		// Token: 0x04001E68 RID: 7784
		Bswap_r32,
		// Token: 0x04001E69 RID: 7785
		Bswap_r64,
		// Token: 0x04001E6A RID: 7786
		Addsubpd_xmm_xmmm128,
		// Token: 0x04001E6B RID: 7787
		VEX_Vaddsubpd_xmm_xmm_xmmm128,
		// Token: 0x04001E6C RID: 7788
		VEX_Vaddsubpd_ymm_ymm_ymmm256,
		// Token: 0x04001E6D RID: 7789
		Addsubps_xmm_xmmm128,
		// Token: 0x04001E6E RID: 7790
		VEX_Vaddsubps_xmm_xmm_xmmm128,
		// Token: 0x04001E6F RID: 7791
		VEX_Vaddsubps_ymm_ymm_ymmm256,
		// Token: 0x04001E70 RID: 7792
		Psrlw_mm_mmm64,
		// Token: 0x04001E71 RID: 7793
		Psrlw_xmm_xmmm128,
		// Token: 0x04001E72 RID: 7794
		VEX_Vpsrlw_xmm_xmm_xmmm128,
		// Token: 0x04001E73 RID: 7795
		VEX_Vpsrlw_ymm_ymm_xmmm128,
		// Token: 0x04001E74 RID: 7796
		EVEX_Vpsrlw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001E75 RID: 7797
		EVEX_Vpsrlw_ymm_k1z_ymm_xmmm128,
		// Token: 0x04001E76 RID: 7798
		EVEX_Vpsrlw_zmm_k1z_zmm_xmmm128,
		// Token: 0x04001E77 RID: 7799
		Psrld_mm_mmm64,
		// Token: 0x04001E78 RID: 7800
		Psrld_xmm_xmmm128,
		// Token: 0x04001E79 RID: 7801
		VEX_Vpsrld_xmm_xmm_xmmm128,
		// Token: 0x04001E7A RID: 7802
		VEX_Vpsrld_ymm_ymm_xmmm128,
		// Token: 0x04001E7B RID: 7803
		EVEX_Vpsrld_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001E7C RID: 7804
		EVEX_Vpsrld_ymm_k1z_ymm_xmmm128,
		// Token: 0x04001E7D RID: 7805
		EVEX_Vpsrld_zmm_k1z_zmm_xmmm128,
		// Token: 0x04001E7E RID: 7806
		Psrlq_mm_mmm64,
		// Token: 0x04001E7F RID: 7807
		Psrlq_xmm_xmmm128,
		// Token: 0x04001E80 RID: 7808
		VEX_Vpsrlq_xmm_xmm_xmmm128,
		// Token: 0x04001E81 RID: 7809
		VEX_Vpsrlq_ymm_ymm_xmmm128,
		// Token: 0x04001E82 RID: 7810
		EVEX_Vpsrlq_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001E83 RID: 7811
		EVEX_Vpsrlq_ymm_k1z_ymm_xmmm128,
		// Token: 0x04001E84 RID: 7812
		EVEX_Vpsrlq_zmm_k1z_zmm_xmmm128,
		// Token: 0x04001E85 RID: 7813
		Paddq_mm_mmm64,
		// Token: 0x04001E86 RID: 7814
		Paddq_xmm_xmmm128,
		// Token: 0x04001E87 RID: 7815
		VEX_Vpaddq_xmm_xmm_xmmm128,
		// Token: 0x04001E88 RID: 7816
		VEX_Vpaddq_ymm_ymm_ymmm256,
		// Token: 0x04001E89 RID: 7817
		EVEX_Vpaddq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001E8A RID: 7818
		EVEX_Vpaddq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001E8B RID: 7819
		EVEX_Vpaddq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001E8C RID: 7820
		Pmullw_mm_mmm64,
		// Token: 0x04001E8D RID: 7821
		Pmullw_xmm_xmmm128,
		// Token: 0x04001E8E RID: 7822
		VEX_Vpmullw_xmm_xmm_xmmm128,
		// Token: 0x04001E8F RID: 7823
		VEX_Vpmullw_ymm_ymm_ymmm256,
		// Token: 0x04001E90 RID: 7824
		EVEX_Vpmullw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001E91 RID: 7825
		EVEX_Vpmullw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001E92 RID: 7826
		EVEX_Vpmullw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001E93 RID: 7827
		Movq_xmmm64_xmm,
		// Token: 0x04001E94 RID: 7828
		VEX_Vmovq_xmmm64_xmm,
		// Token: 0x04001E95 RID: 7829
		EVEX_Vmovq_xmmm64_xmm,
		// Token: 0x04001E96 RID: 7830
		Movq2dq_xmm_mm,
		// Token: 0x04001E97 RID: 7831
		Movdq2q_mm_xmm,
		// Token: 0x04001E98 RID: 7832
		Pmovmskb_r32_mm,
		// Token: 0x04001E99 RID: 7833
		Pmovmskb_r64_mm,
		// Token: 0x04001E9A RID: 7834
		Pmovmskb_r32_xmm,
		// Token: 0x04001E9B RID: 7835
		Pmovmskb_r64_xmm,
		// Token: 0x04001E9C RID: 7836
		VEX_Vpmovmskb_r32_xmm,
		// Token: 0x04001E9D RID: 7837
		VEX_Vpmovmskb_r64_xmm,
		// Token: 0x04001E9E RID: 7838
		VEX_Vpmovmskb_r32_ymm,
		// Token: 0x04001E9F RID: 7839
		VEX_Vpmovmskb_r64_ymm,
		// Token: 0x04001EA0 RID: 7840
		Psubusb_mm_mmm64,
		// Token: 0x04001EA1 RID: 7841
		Psubusb_xmm_xmmm128,
		// Token: 0x04001EA2 RID: 7842
		VEX_Vpsubusb_xmm_xmm_xmmm128,
		// Token: 0x04001EA3 RID: 7843
		VEX_Vpsubusb_ymm_ymm_ymmm256,
		// Token: 0x04001EA4 RID: 7844
		EVEX_Vpsubusb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001EA5 RID: 7845
		EVEX_Vpsubusb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001EA6 RID: 7846
		EVEX_Vpsubusb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001EA7 RID: 7847
		Psubusw_mm_mmm64,
		// Token: 0x04001EA8 RID: 7848
		Psubusw_xmm_xmmm128,
		// Token: 0x04001EA9 RID: 7849
		VEX_Vpsubusw_xmm_xmm_xmmm128,
		// Token: 0x04001EAA RID: 7850
		VEX_Vpsubusw_ymm_ymm_ymmm256,
		// Token: 0x04001EAB RID: 7851
		EVEX_Vpsubusw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001EAC RID: 7852
		EVEX_Vpsubusw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001EAD RID: 7853
		EVEX_Vpsubusw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001EAE RID: 7854
		Pminub_mm_mmm64,
		// Token: 0x04001EAF RID: 7855
		Pminub_xmm_xmmm128,
		// Token: 0x04001EB0 RID: 7856
		VEX_Vpminub_xmm_xmm_xmmm128,
		// Token: 0x04001EB1 RID: 7857
		VEX_Vpminub_ymm_ymm_ymmm256,
		// Token: 0x04001EB2 RID: 7858
		EVEX_Vpminub_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001EB3 RID: 7859
		EVEX_Vpminub_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001EB4 RID: 7860
		EVEX_Vpminub_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001EB5 RID: 7861
		Pand_mm_mmm64,
		// Token: 0x04001EB6 RID: 7862
		Pand_xmm_xmmm128,
		// Token: 0x04001EB7 RID: 7863
		VEX_Vpand_xmm_xmm_xmmm128,
		// Token: 0x04001EB8 RID: 7864
		VEX_Vpand_ymm_ymm_ymmm256,
		// Token: 0x04001EB9 RID: 7865
		EVEX_Vpandd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001EBA RID: 7866
		EVEX_Vpandd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001EBB RID: 7867
		EVEX_Vpandd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001EBC RID: 7868
		EVEX_Vpandq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001EBD RID: 7869
		EVEX_Vpandq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001EBE RID: 7870
		EVEX_Vpandq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001EBF RID: 7871
		Paddusb_mm_mmm64,
		// Token: 0x04001EC0 RID: 7872
		Paddusb_xmm_xmmm128,
		// Token: 0x04001EC1 RID: 7873
		VEX_Vpaddusb_xmm_xmm_xmmm128,
		// Token: 0x04001EC2 RID: 7874
		VEX_Vpaddusb_ymm_ymm_ymmm256,
		// Token: 0x04001EC3 RID: 7875
		EVEX_Vpaddusb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001EC4 RID: 7876
		EVEX_Vpaddusb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001EC5 RID: 7877
		EVEX_Vpaddusb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001EC6 RID: 7878
		Paddusw_mm_mmm64,
		// Token: 0x04001EC7 RID: 7879
		Paddusw_xmm_xmmm128,
		// Token: 0x04001EC8 RID: 7880
		VEX_Vpaddusw_xmm_xmm_xmmm128,
		// Token: 0x04001EC9 RID: 7881
		VEX_Vpaddusw_ymm_ymm_ymmm256,
		// Token: 0x04001ECA RID: 7882
		EVEX_Vpaddusw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001ECB RID: 7883
		EVEX_Vpaddusw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001ECC RID: 7884
		EVEX_Vpaddusw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001ECD RID: 7885
		Pmaxub_mm_mmm64,
		// Token: 0x04001ECE RID: 7886
		Pmaxub_xmm_xmmm128,
		// Token: 0x04001ECF RID: 7887
		VEX_Vpmaxub_xmm_xmm_xmmm128,
		// Token: 0x04001ED0 RID: 7888
		VEX_Vpmaxub_ymm_ymm_ymmm256,
		// Token: 0x04001ED1 RID: 7889
		EVEX_Vpmaxub_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001ED2 RID: 7890
		EVEX_Vpmaxub_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001ED3 RID: 7891
		EVEX_Vpmaxub_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001ED4 RID: 7892
		Pandn_mm_mmm64,
		// Token: 0x04001ED5 RID: 7893
		Pandn_xmm_xmmm128,
		// Token: 0x04001ED6 RID: 7894
		VEX_Vpandn_xmm_xmm_xmmm128,
		// Token: 0x04001ED7 RID: 7895
		VEX_Vpandn_ymm_ymm_ymmm256,
		// Token: 0x04001ED8 RID: 7896
		EVEX_Vpandnd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001ED9 RID: 7897
		EVEX_Vpandnd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001EDA RID: 7898
		EVEX_Vpandnd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001EDB RID: 7899
		EVEX_Vpandnq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001EDC RID: 7900
		EVEX_Vpandnq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001EDD RID: 7901
		EVEX_Vpandnq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001EDE RID: 7902
		Pavgb_mm_mmm64,
		// Token: 0x04001EDF RID: 7903
		Pavgb_xmm_xmmm128,
		// Token: 0x04001EE0 RID: 7904
		VEX_Vpavgb_xmm_xmm_xmmm128,
		// Token: 0x04001EE1 RID: 7905
		VEX_Vpavgb_ymm_ymm_ymmm256,
		// Token: 0x04001EE2 RID: 7906
		EVEX_Vpavgb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001EE3 RID: 7907
		EVEX_Vpavgb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001EE4 RID: 7908
		EVEX_Vpavgb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001EE5 RID: 7909
		Psraw_mm_mmm64,
		// Token: 0x04001EE6 RID: 7910
		Psraw_xmm_xmmm128,
		// Token: 0x04001EE7 RID: 7911
		VEX_Vpsraw_xmm_xmm_xmmm128,
		// Token: 0x04001EE8 RID: 7912
		VEX_Vpsraw_ymm_ymm_xmmm128,
		// Token: 0x04001EE9 RID: 7913
		EVEX_Vpsraw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001EEA RID: 7914
		EVEX_Vpsraw_ymm_k1z_ymm_xmmm128,
		// Token: 0x04001EEB RID: 7915
		EVEX_Vpsraw_zmm_k1z_zmm_xmmm128,
		// Token: 0x04001EEC RID: 7916
		Psrad_mm_mmm64,
		// Token: 0x04001EED RID: 7917
		Psrad_xmm_xmmm128,
		// Token: 0x04001EEE RID: 7918
		VEX_Vpsrad_xmm_xmm_xmmm128,
		// Token: 0x04001EEF RID: 7919
		VEX_Vpsrad_ymm_ymm_xmmm128,
		// Token: 0x04001EF0 RID: 7920
		EVEX_Vpsrad_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001EF1 RID: 7921
		EVEX_Vpsrad_ymm_k1z_ymm_xmmm128,
		// Token: 0x04001EF2 RID: 7922
		EVEX_Vpsrad_zmm_k1z_zmm_xmmm128,
		// Token: 0x04001EF3 RID: 7923
		EVEX_Vpsraq_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001EF4 RID: 7924
		EVEX_Vpsraq_ymm_k1z_ymm_xmmm128,
		// Token: 0x04001EF5 RID: 7925
		EVEX_Vpsraq_zmm_k1z_zmm_xmmm128,
		// Token: 0x04001EF6 RID: 7926
		Pavgw_mm_mmm64,
		// Token: 0x04001EF7 RID: 7927
		Pavgw_xmm_xmmm128,
		// Token: 0x04001EF8 RID: 7928
		VEX_Vpavgw_xmm_xmm_xmmm128,
		// Token: 0x04001EF9 RID: 7929
		VEX_Vpavgw_ymm_ymm_ymmm256,
		// Token: 0x04001EFA RID: 7930
		EVEX_Vpavgw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001EFB RID: 7931
		EVEX_Vpavgw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001EFC RID: 7932
		EVEX_Vpavgw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001EFD RID: 7933
		Pmulhuw_mm_mmm64,
		// Token: 0x04001EFE RID: 7934
		Pmulhuw_xmm_xmmm128,
		// Token: 0x04001EFF RID: 7935
		VEX_Vpmulhuw_xmm_xmm_xmmm128,
		// Token: 0x04001F00 RID: 7936
		VEX_Vpmulhuw_ymm_ymm_ymmm256,
		// Token: 0x04001F01 RID: 7937
		EVEX_Vpmulhuw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F02 RID: 7938
		EVEX_Vpmulhuw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F03 RID: 7939
		EVEX_Vpmulhuw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F04 RID: 7940
		Pmulhw_mm_mmm64,
		// Token: 0x04001F05 RID: 7941
		Pmulhw_xmm_xmmm128,
		// Token: 0x04001F06 RID: 7942
		VEX_Vpmulhw_xmm_xmm_xmmm128,
		// Token: 0x04001F07 RID: 7943
		VEX_Vpmulhw_ymm_ymm_ymmm256,
		// Token: 0x04001F08 RID: 7944
		EVEX_Vpmulhw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F09 RID: 7945
		EVEX_Vpmulhw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F0A RID: 7946
		EVEX_Vpmulhw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F0B RID: 7947
		Cvttpd2dq_xmm_xmmm128,
		// Token: 0x04001F0C RID: 7948
		VEX_Vcvttpd2dq_xmm_xmmm128,
		// Token: 0x04001F0D RID: 7949
		VEX_Vcvttpd2dq_xmm_ymmm256,
		// Token: 0x04001F0E RID: 7950
		EVEX_Vcvttpd2dq_xmm_k1z_xmmm128b64,
		// Token: 0x04001F0F RID: 7951
		EVEX_Vcvttpd2dq_xmm_k1z_ymmm256b64,
		// Token: 0x04001F10 RID: 7952
		EVEX_Vcvttpd2dq_ymm_k1z_zmmm512b64_sae,
		// Token: 0x04001F11 RID: 7953
		Cvtdq2pd_xmm_xmmm64,
		// Token: 0x04001F12 RID: 7954
		VEX_Vcvtdq2pd_xmm_xmmm64,
		// Token: 0x04001F13 RID: 7955
		VEX_Vcvtdq2pd_ymm_xmmm128,
		// Token: 0x04001F14 RID: 7956
		EVEX_Vcvtdq2pd_xmm_k1z_xmmm64b32,
		// Token: 0x04001F15 RID: 7957
		EVEX_Vcvtdq2pd_ymm_k1z_xmmm128b32,
		// Token: 0x04001F16 RID: 7958
		EVEX_Vcvtdq2pd_zmm_k1z_ymmm256b32_er,
		// Token: 0x04001F17 RID: 7959
		EVEX_Vcvtqq2pd_xmm_k1z_xmmm128b64,
		// Token: 0x04001F18 RID: 7960
		EVEX_Vcvtqq2pd_ymm_k1z_ymmm256b64,
		// Token: 0x04001F19 RID: 7961
		EVEX_Vcvtqq2pd_zmm_k1z_zmmm512b64_er,
		// Token: 0x04001F1A RID: 7962
		Cvtpd2dq_xmm_xmmm128,
		// Token: 0x04001F1B RID: 7963
		VEX_Vcvtpd2dq_xmm_xmmm128,
		// Token: 0x04001F1C RID: 7964
		VEX_Vcvtpd2dq_xmm_ymmm256,
		// Token: 0x04001F1D RID: 7965
		EVEX_Vcvtpd2dq_xmm_k1z_xmmm128b64,
		// Token: 0x04001F1E RID: 7966
		EVEX_Vcvtpd2dq_xmm_k1z_ymmm256b64,
		// Token: 0x04001F1F RID: 7967
		EVEX_Vcvtpd2dq_ymm_k1z_zmmm512b64_er,
		// Token: 0x04001F20 RID: 7968
		Movntq_m64_mm,
		// Token: 0x04001F21 RID: 7969
		Movntdq_m128_xmm,
		// Token: 0x04001F22 RID: 7970
		VEX_Vmovntdq_m128_xmm,
		// Token: 0x04001F23 RID: 7971
		VEX_Vmovntdq_m256_ymm,
		// Token: 0x04001F24 RID: 7972
		EVEX_Vmovntdq_m128_xmm,
		// Token: 0x04001F25 RID: 7973
		EVEX_Vmovntdq_m256_ymm,
		// Token: 0x04001F26 RID: 7974
		EVEX_Vmovntdq_m512_zmm,
		// Token: 0x04001F27 RID: 7975
		Psubsb_mm_mmm64,
		// Token: 0x04001F28 RID: 7976
		Psubsb_xmm_xmmm128,
		// Token: 0x04001F29 RID: 7977
		VEX_Vpsubsb_xmm_xmm_xmmm128,
		// Token: 0x04001F2A RID: 7978
		VEX_Vpsubsb_ymm_ymm_ymmm256,
		// Token: 0x04001F2B RID: 7979
		EVEX_Vpsubsb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F2C RID: 7980
		EVEX_Vpsubsb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F2D RID: 7981
		EVEX_Vpsubsb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F2E RID: 7982
		Psubsw_mm_mmm64,
		// Token: 0x04001F2F RID: 7983
		Psubsw_xmm_xmmm128,
		// Token: 0x04001F30 RID: 7984
		VEX_Vpsubsw_xmm_xmm_xmmm128,
		// Token: 0x04001F31 RID: 7985
		VEX_Vpsubsw_ymm_ymm_ymmm256,
		// Token: 0x04001F32 RID: 7986
		EVEX_Vpsubsw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F33 RID: 7987
		EVEX_Vpsubsw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F34 RID: 7988
		EVEX_Vpsubsw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F35 RID: 7989
		Pminsw_mm_mmm64,
		// Token: 0x04001F36 RID: 7990
		Pminsw_xmm_xmmm128,
		// Token: 0x04001F37 RID: 7991
		VEX_Vpminsw_xmm_xmm_xmmm128,
		// Token: 0x04001F38 RID: 7992
		VEX_Vpminsw_ymm_ymm_ymmm256,
		// Token: 0x04001F39 RID: 7993
		EVEX_Vpminsw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F3A RID: 7994
		EVEX_Vpminsw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F3B RID: 7995
		EVEX_Vpminsw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F3C RID: 7996
		Por_mm_mmm64,
		// Token: 0x04001F3D RID: 7997
		Por_xmm_xmmm128,
		// Token: 0x04001F3E RID: 7998
		VEX_Vpor_xmm_xmm_xmmm128,
		// Token: 0x04001F3F RID: 7999
		VEX_Vpor_ymm_ymm_ymmm256,
		// Token: 0x04001F40 RID: 8000
		EVEX_Vpord_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001F41 RID: 8001
		EVEX_Vpord_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001F42 RID: 8002
		EVEX_Vpord_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001F43 RID: 8003
		EVEX_Vporq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001F44 RID: 8004
		EVEX_Vporq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001F45 RID: 8005
		EVEX_Vporq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001F46 RID: 8006
		Paddsb_mm_mmm64,
		// Token: 0x04001F47 RID: 8007
		Paddsb_xmm_xmmm128,
		// Token: 0x04001F48 RID: 8008
		VEX_Vpaddsb_xmm_xmm_xmmm128,
		// Token: 0x04001F49 RID: 8009
		VEX_Vpaddsb_ymm_ymm_ymmm256,
		// Token: 0x04001F4A RID: 8010
		EVEX_Vpaddsb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F4B RID: 8011
		EVEX_Vpaddsb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F4C RID: 8012
		EVEX_Vpaddsb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F4D RID: 8013
		Paddsw_mm_mmm64,
		// Token: 0x04001F4E RID: 8014
		Paddsw_xmm_xmmm128,
		// Token: 0x04001F4F RID: 8015
		VEX_Vpaddsw_xmm_xmm_xmmm128,
		// Token: 0x04001F50 RID: 8016
		VEX_Vpaddsw_ymm_ymm_ymmm256,
		// Token: 0x04001F51 RID: 8017
		EVEX_Vpaddsw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F52 RID: 8018
		EVEX_Vpaddsw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F53 RID: 8019
		EVEX_Vpaddsw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F54 RID: 8020
		Pmaxsw_mm_mmm64,
		// Token: 0x04001F55 RID: 8021
		Pmaxsw_xmm_xmmm128,
		// Token: 0x04001F56 RID: 8022
		VEX_Vpmaxsw_xmm_xmm_xmmm128,
		// Token: 0x04001F57 RID: 8023
		VEX_Vpmaxsw_ymm_ymm_ymmm256,
		// Token: 0x04001F58 RID: 8024
		EVEX_Vpmaxsw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F59 RID: 8025
		EVEX_Vpmaxsw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F5A RID: 8026
		EVEX_Vpmaxsw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F5B RID: 8027
		Pxor_mm_mmm64,
		// Token: 0x04001F5C RID: 8028
		Pxor_xmm_xmmm128,
		// Token: 0x04001F5D RID: 8029
		VEX_Vpxor_xmm_xmm_xmmm128,
		// Token: 0x04001F5E RID: 8030
		VEX_Vpxor_ymm_ymm_ymmm256,
		// Token: 0x04001F5F RID: 8031
		EVEX_Vpxord_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001F60 RID: 8032
		EVEX_Vpxord_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001F61 RID: 8033
		EVEX_Vpxord_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001F62 RID: 8034
		EVEX_Vpxorq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001F63 RID: 8035
		EVEX_Vpxorq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001F64 RID: 8036
		EVEX_Vpxorq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001F65 RID: 8037
		Lddqu_xmm_m128,
		// Token: 0x04001F66 RID: 8038
		VEX_Vlddqu_xmm_m128,
		// Token: 0x04001F67 RID: 8039
		VEX_Vlddqu_ymm_m256,
		// Token: 0x04001F68 RID: 8040
		Psllw_mm_mmm64,
		// Token: 0x04001F69 RID: 8041
		Psllw_xmm_xmmm128,
		// Token: 0x04001F6A RID: 8042
		VEX_Vpsllw_xmm_xmm_xmmm128,
		// Token: 0x04001F6B RID: 8043
		VEX_Vpsllw_ymm_ymm_xmmm128,
		// Token: 0x04001F6C RID: 8044
		EVEX_Vpsllw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F6D RID: 8045
		EVEX_Vpsllw_ymm_k1z_ymm_xmmm128,
		// Token: 0x04001F6E RID: 8046
		EVEX_Vpsllw_zmm_k1z_zmm_xmmm128,
		// Token: 0x04001F6F RID: 8047
		Pslld_mm_mmm64,
		// Token: 0x04001F70 RID: 8048
		Pslld_xmm_xmmm128,
		// Token: 0x04001F71 RID: 8049
		VEX_Vpslld_xmm_xmm_xmmm128,
		// Token: 0x04001F72 RID: 8050
		VEX_Vpslld_ymm_ymm_xmmm128,
		// Token: 0x04001F73 RID: 8051
		EVEX_Vpslld_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F74 RID: 8052
		EVEX_Vpslld_ymm_k1z_ymm_xmmm128,
		// Token: 0x04001F75 RID: 8053
		EVEX_Vpslld_zmm_k1z_zmm_xmmm128,
		// Token: 0x04001F76 RID: 8054
		Psllq_mm_mmm64,
		// Token: 0x04001F77 RID: 8055
		Psllq_xmm_xmmm128,
		// Token: 0x04001F78 RID: 8056
		VEX_Vpsllq_xmm_xmm_xmmm128,
		// Token: 0x04001F79 RID: 8057
		VEX_Vpsllq_ymm_ymm_xmmm128,
		// Token: 0x04001F7A RID: 8058
		EVEX_Vpsllq_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F7B RID: 8059
		EVEX_Vpsllq_ymm_k1z_ymm_xmmm128,
		// Token: 0x04001F7C RID: 8060
		EVEX_Vpsllq_zmm_k1z_zmm_xmmm128,
		// Token: 0x04001F7D RID: 8061
		Pmuludq_mm_mmm64,
		// Token: 0x04001F7E RID: 8062
		Pmuludq_xmm_xmmm128,
		// Token: 0x04001F7F RID: 8063
		VEX_Vpmuludq_xmm_xmm_xmmm128,
		// Token: 0x04001F80 RID: 8064
		VEX_Vpmuludq_ymm_ymm_ymmm256,
		// Token: 0x04001F81 RID: 8065
		EVEX_Vpmuludq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001F82 RID: 8066
		EVEX_Vpmuludq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001F83 RID: 8067
		EVEX_Vpmuludq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001F84 RID: 8068
		Pmaddwd_mm_mmm64,
		// Token: 0x04001F85 RID: 8069
		Pmaddwd_xmm_xmmm128,
		// Token: 0x04001F86 RID: 8070
		VEX_Vpmaddwd_xmm_xmm_xmmm128,
		// Token: 0x04001F87 RID: 8071
		VEX_Vpmaddwd_ymm_ymm_ymmm256,
		// Token: 0x04001F88 RID: 8072
		EVEX_Vpmaddwd_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F89 RID: 8073
		EVEX_Vpmaddwd_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F8A RID: 8074
		EVEX_Vpmaddwd_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F8B RID: 8075
		Psadbw_mm_mmm64,
		// Token: 0x04001F8C RID: 8076
		Psadbw_xmm_xmmm128,
		// Token: 0x04001F8D RID: 8077
		VEX_Vpsadbw_xmm_xmm_xmmm128,
		// Token: 0x04001F8E RID: 8078
		VEX_Vpsadbw_ymm_ymm_ymmm256,
		// Token: 0x04001F8F RID: 8079
		EVEX_Vpsadbw_xmm_xmm_xmmm128,
		// Token: 0x04001F90 RID: 8080
		EVEX_Vpsadbw_ymm_ymm_ymmm256,
		// Token: 0x04001F91 RID: 8081
		EVEX_Vpsadbw_zmm_zmm_zmmm512,
		// Token: 0x04001F92 RID: 8082
		Maskmovq_rDI_mm_mm,
		// Token: 0x04001F93 RID: 8083
		Maskmovdqu_rDI_xmm_xmm,
		// Token: 0x04001F94 RID: 8084
		VEX_Vmaskmovdqu_rDI_xmm_xmm,
		// Token: 0x04001F95 RID: 8085
		Psubb_mm_mmm64,
		// Token: 0x04001F96 RID: 8086
		Psubb_xmm_xmmm128,
		// Token: 0x04001F97 RID: 8087
		VEX_Vpsubb_xmm_xmm_xmmm128,
		// Token: 0x04001F98 RID: 8088
		VEX_Vpsubb_ymm_ymm_ymmm256,
		// Token: 0x04001F99 RID: 8089
		EVEX_Vpsubb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001F9A RID: 8090
		EVEX_Vpsubb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001F9B RID: 8091
		EVEX_Vpsubb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001F9C RID: 8092
		Psubw_mm_mmm64,
		// Token: 0x04001F9D RID: 8093
		Psubw_xmm_xmmm128,
		// Token: 0x04001F9E RID: 8094
		VEX_Vpsubw_xmm_xmm_xmmm128,
		// Token: 0x04001F9F RID: 8095
		VEX_Vpsubw_ymm_ymm_ymmm256,
		// Token: 0x04001FA0 RID: 8096
		EVEX_Vpsubw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001FA1 RID: 8097
		EVEX_Vpsubw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001FA2 RID: 8098
		EVEX_Vpsubw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001FA3 RID: 8099
		Psubd_mm_mmm64,
		// Token: 0x04001FA4 RID: 8100
		Psubd_xmm_xmmm128,
		// Token: 0x04001FA5 RID: 8101
		VEX_Vpsubd_xmm_xmm_xmmm128,
		// Token: 0x04001FA6 RID: 8102
		VEX_Vpsubd_ymm_ymm_ymmm256,
		// Token: 0x04001FA7 RID: 8103
		EVEX_Vpsubd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001FA8 RID: 8104
		EVEX_Vpsubd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001FA9 RID: 8105
		EVEX_Vpsubd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001FAA RID: 8106
		Psubq_mm_mmm64,
		// Token: 0x04001FAB RID: 8107
		Psubq_xmm_xmmm128,
		// Token: 0x04001FAC RID: 8108
		VEX_Vpsubq_xmm_xmm_xmmm128,
		// Token: 0x04001FAD RID: 8109
		VEX_Vpsubq_ymm_ymm_ymmm256,
		// Token: 0x04001FAE RID: 8110
		EVEX_Vpsubq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04001FAF RID: 8111
		EVEX_Vpsubq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04001FB0 RID: 8112
		EVEX_Vpsubq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04001FB1 RID: 8113
		Paddb_mm_mmm64,
		// Token: 0x04001FB2 RID: 8114
		Paddb_xmm_xmmm128,
		// Token: 0x04001FB3 RID: 8115
		VEX_Vpaddb_xmm_xmm_xmmm128,
		// Token: 0x04001FB4 RID: 8116
		VEX_Vpaddb_ymm_ymm_ymmm256,
		// Token: 0x04001FB5 RID: 8117
		EVEX_Vpaddb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001FB6 RID: 8118
		EVEX_Vpaddb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001FB7 RID: 8119
		EVEX_Vpaddb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001FB8 RID: 8120
		Paddw_mm_mmm64,
		// Token: 0x04001FB9 RID: 8121
		Paddw_xmm_xmmm128,
		// Token: 0x04001FBA RID: 8122
		VEX_Vpaddw_xmm_xmm_xmmm128,
		// Token: 0x04001FBB RID: 8123
		VEX_Vpaddw_ymm_ymm_ymmm256,
		// Token: 0x04001FBC RID: 8124
		EVEX_Vpaddw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001FBD RID: 8125
		EVEX_Vpaddw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001FBE RID: 8126
		EVEX_Vpaddw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001FBF RID: 8127
		Paddd_mm_mmm64,
		// Token: 0x04001FC0 RID: 8128
		Paddd_xmm_xmmm128,
		// Token: 0x04001FC1 RID: 8129
		VEX_Vpaddd_xmm_xmm_xmmm128,
		// Token: 0x04001FC2 RID: 8130
		VEX_Vpaddd_ymm_ymm_ymmm256,
		// Token: 0x04001FC3 RID: 8131
		EVEX_Vpaddd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04001FC4 RID: 8132
		EVEX_Vpaddd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04001FC5 RID: 8133
		EVEX_Vpaddd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04001FC6 RID: 8134
		Ud0_r16_rm16,
		// Token: 0x04001FC7 RID: 8135
		Ud0_r32_rm32,
		// Token: 0x04001FC8 RID: 8136
		Ud0_r64_rm64,
		// Token: 0x04001FC9 RID: 8137
		Pshufb_mm_mmm64,
		// Token: 0x04001FCA RID: 8138
		Pshufb_xmm_xmmm128,
		// Token: 0x04001FCB RID: 8139
		VEX_Vpshufb_xmm_xmm_xmmm128,
		// Token: 0x04001FCC RID: 8140
		VEX_Vpshufb_ymm_ymm_ymmm256,
		// Token: 0x04001FCD RID: 8141
		EVEX_Vpshufb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001FCE RID: 8142
		EVEX_Vpshufb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001FCF RID: 8143
		EVEX_Vpshufb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001FD0 RID: 8144
		Phaddw_mm_mmm64,
		// Token: 0x04001FD1 RID: 8145
		Phaddw_xmm_xmmm128,
		// Token: 0x04001FD2 RID: 8146
		VEX_Vphaddw_xmm_xmm_xmmm128,
		// Token: 0x04001FD3 RID: 8147
		VEX_Vphaddw_ymm_ymm_ymmm256,
		// Token: 0x04001FD4 RID: 8148
		Phaddd_mm_mmm64,
		// Token: 0x04001FD5 RID: 8149
		Phaddd_xmm_xmmm128,
		// Token: 0x04001FD6 RID: 8150
		VEX_Vphaddd_xmm_xmm_xmmm128,
		// Token: 0x04001FD7 RID: 8151
		VEX_Vphaddd_ymm_ymm_ymmm256,
		// Token: 0x04001FD8 RID: 8152
		Phaddsw_mm_mmm64,
		// Token: 0x04001FD9 RID: 8153
		Phaddsw_xmm_xmmm128,
		// Token: 0x04001FDA RID: 8154
		VEX_Vphaddsw_xmm_xmm_xmmm128,
		// Token: 0x04001FDB RID: 8155
		VEX_Vphaddsw_ymm_ymm_ymmm256,
		// Token: 0x04001FDC RID: 8156
		Pmaddubsw_mm_mmm64,
		// Token: 0x04001FDD RID: 8157
		Pmaddubsw_xmm_xmmm128,
		// Token: 0x04001FDE RID: 8158
		VEX_Vpmaddubsw_xmm_xmm_xmmm128,
		// Token: 0x04001FDF RID: 8159
		VEX_Vpmaddubsw_ymm_ymm_ymmm256,
		// Token: 0x04001FE0 RID: 8160
		EVEX_Vpmaddubsw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04001FE1 RID: 8161
		EVEX_Vpmaddubsw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04001FE2 RID: 8162
		EVEX_Vpmaddubsw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04001FE3 RID: 8163
		Phsubw_mm_mmm64,
		// Token: 0x04001FE4 RID: 8164
		Phsubw_xmm_xmmm128,
		// Token: 0x04001FE5 RID: 8165
		VEX_Vphsubw_xmm_xmm_xmmm128,
		// Token: 0x04001FE6 RID: 8166
		VEX_Vphsubw_ymm_ymm_ymmm256,
		// Token: 0x04001FE7 RID: 8167
		Phsubd_mm_mmm64,
		// Token: 0x04001FE8 RID: 8168
		Phsubd_xmm_xmmm128,
		// Token: 0x04001FE9 RID: 8169
		VEX_Vphsubd_xmm_xmm_xmmm128,
		// Token: 0x04001FEA RID: 8170
		VEX_Vphsubd_ymm_ymm_ymmm256,
		// Token: 0x04001FEB RID: 8171
		Phsubsw_mm_mmm64,
		// Token: 0x04001FEC RID: 8172
		Phsubsw_xmm_xmmm128,
		// Token: 0x04001FED RID: 8173
		VEX_Vphsubsw_xmm_xmm_xmmm128,
		// Token: 0x04001FEE RID: 8174
		VEX_Vphsubsw_ymm_ymm_ymmm256,
		// Token: 0x04001FEF RID: 8175
		Psignb_mm_mmm64,
		// Token: 0x04001FF0 RID: 8176
		Psignb_xmm_xmmm128,
		// Token: 0x04001FF1 RID: 8177
		VEX_Vpsignb_xmm_xmm_xmmm128,
		// Token: 0x04001FF2 RID: 8178
		VEX_Vpsignb_ymm_ymm_ymmm256,
		// Token: 0x04001FF3 RID: 8179
		Psignw_mm_mmm64,
		// Token: 0x04001FF4 RID: 8180
		Psignw_xmm_xmmm128,
		// Token: 0x04001FF5 RID: 8181
		VEX_Vpsignw_xmm_xmm_xmmm128,
		// Token: 0x04001FF6 RID: 8182
		VEX_Vpsignw_ymm_ymm_ymmm256,
		// Token: 0x04001FF7 RID: 8183
		Psignd_mm_mmm64,
		// Token: 0x04001FF8 RID: 8184
		Psignd_xmm_xmmm128,
		// Token: 0x04001FF9 RID: 8185
		VEX_Vpsignd_xmm_xmm_xmmm128,
		// Token: 0x04001FFA RID: 8186
		VEX_Vpsignd_ymm_ymm_ymmm256,
		// Token: 0x04001FFB RID: 8187
		Pmulhrsw_mm_mmm64,
		// Token: 0x04001FFC RID: 8188
		Pmulhrsw_xmm_xmmm128,
		// Token: 0x04001FFD RID: 8189
		VEX_Vpmulhrsw_xmm_xmm_xmmm128,
		// Token: 0x04001FFE RID: 8190
		VEX_Vpmulhrsw_ymm_ymm_ymmm256,
		// Token: 0x04001FFF RID: 8191
		EVEX_Vpmulhrsw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002000 RID: 8192
		EVEX_Vpmulhrsw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002001 RID: 8193
		EVEX_Vpmulhrsw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002002 RID: 8194
		VEX_Vpermilps_xmm_xmm_xmmm128,
		// Token: 0x04002003 RID: 8195
		VEX_Vpermilps_ymm_ymm_ymmm256,
		// Token: 0x04002004 RID: 8196
		EVEX_Vpermilps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002005 RID: 8197
		EVEX_Vpermilps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002006 RID: 8198
		EVEX_Vpermilps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002007 RID: 8199
		VEX_Vpermilpd_xmm_xmm_xmmm128,
		// Token: 0x04002008 RID: 8200
		VEX_Vpermilpd_ymm_ymm_ymmm256,
		// Token: 0x04002009 RID: 8201
		EVEX_Vpermilpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400200A RID: 8202
		EVEX_Vpermilpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400200B RID: 8203
		EVEX_Vpermilpd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x0400200C RID: 8204
		VEX_Vtestps_xmm_xmmm128,
		// Token: 0x0400200D RID: 8205
		VEX_Vtestps_ymm_ymmm256,
		// Token: 0x0400200E RID: 8206
		VEX_Vtestpd_xmm_xmmm128,
		// Token: 0x0400200F RID: 8207
		VEX_Vtestpd_ymm_ymmm256,
		// Token: 0x04002010 RID: 8208
		Pblendvb_xmm_xmmm128,
		// Token: 0x04002011 RID: 8209
		EVEX_Vpsrlvw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002012 RID: 8210
		EVEX_Vpsrlvw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002013 RID: 8211
		EVEX_Vpsrlvw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002014 RID: 8212
		EVEX_Vpmovuswb_xmmm64_k1z_xmm,
		// Token: 0x04002015 RID: 8213
		EVEX_Vpmovuswb_xmmm128_k1z_ymm,
		// Token: 0x04002016 RID: 8214
		EVEX_Vpmovuswb_ymmm256_k1z_zmm,
		// Token: 0x04002017 RID: 8215
		EVEX_Vpsravw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002018 RID: 8216
		EVEX_Vpsravw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002019 RID: 8217
		EVEX_Vpsravw_zmm_k1z_zmm_zmmm512,
		// Token: 0x0400201A RID: 8218
		EVEX_Vpmovusdb_xmmm32_k1z_xmm,
		// Token: 0x0400201B RID: 8219
		EVEX_Vpmovusdb_xmmm64_k1z_ymm,
		// Token: 0x0400201C RID: 8220
		EVEX_Vpmovusdb_xmmm128_k1z_zmm,
		// Token: 0x0400201D RID: 8221
		EVEX_Vpsllvw_xmm_k1z_xmm_xmmm128,
		// Token: 0x0400201E RID: 8222
		EVEX_Vpsllvw_ymm_k1z_ymm_ymmm256,
		// Token: 0x0400201F RID: 8223
		EVEX_Vpsllvw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002020 RID: 8224
		EVEX_Vpmovusqb_xmmm16_k1z_xmm,
		// Token: 0x04002021 RID: 8225
		EVEX_Vpmovusqb_xmmm32_k1z_ymm,
		// Token: 0x04002022 RID: 8226
		EVEX_Vpmovusqb_xmmm64_k1z_zmm,
		// Token: 0x04002023 RID: 8227
		VEX_Vcvtph2ps_xmm_xmmm64,
		// Token: 0x04002024 RID: 8228
		VEX_Vcvtph2ps_ymm_xmmm128,
		// Token: 0x04002025 RID: 8229
		EVEX_Vcvtph2ps_xmm_k1z_xmmm64,
		// Token: 0x04002026 RID: 8230
		EVEX_Vcvtph2ps_ymm_k1z_xmmm128,
		// Token: 0x04002027 RID: 8231
		EVEX_Vcvtph2ps_zmm_k1z_ymmm256_sae,
		// Token: 0x04002028 RID: 8232
		EVEX_Vpmovusdw_xmmm64_k1z_xmm,
		// Token: 0x04002029 RID: 8233
		EVEX_Vpmovusdw_xmmm128_k1z_ymm,
		// Token: 0x0400202A RID: 8234
		EVEX_Vpmovusdw_ymmm256_k1z_zmm,
		// Token: 0x0400202B RID: 8235
		Blendvps_xmm_xmmm128,
		// Token: 0x0400202C RID: 8236
		EVEX_Vprorvd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400202D RID: 8237
		EVEX_Vprorvd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400202E RID: 8238
		EVEX_Vprorvd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x0400202F RID: 8239
		EVEX_Vprorvq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002030 RID: 8240
		EVEX_Vprorvq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002031 RID: 8241
		EVEX_Vprorvq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002032 RID: 8242
		EVEX_Vpmovusqw_xmmm32_k1z_xmm,
		// Token: 0x04002033 RID: 8243
		EVEX_Vpmovusqw_xmmm64_k1z_ymm,
		// Token: 0x04002034 RID: 8244
		EVEX_Vpmovusqw_xmmm128_k1z_zmm,
		// Token: 0x04002035 RID: 8245
		Blendvpd_xmm_xmmm128,
		// Token: 0x04002036 RID: 8246
		EVEX_Vprolvd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002037 RID: 8247
		EVEX_Vprolvd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002038 RID: 8248
		EVEX_Vprolvd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002039 RID: 8249
		EVEX_Vprolvq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400203A RID: 8250
		EVEX_Vprolvq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400203B RID: 8251
		EVEX_Vprolvq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x0400203C RID: 8252
		EVEX_Vpmovusqd_xmmm64_k1z_xmm,
		// Token: 0x0400203D RID: 8253
		EVEX_Vpmovusqd_xmmm128_k1z_ymm,
		// Token: 0x0400203E RID: 8254
		EVEX_Vpmovusqd_ymmm256_k1z_zmm,
		// Token: 0x0400203F RID: 8255
		VEX_Vpermps_ymm_ymm_ymmm256,
		// Token: 0x04002040 RID: 8256
		EVEX_Vpermps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002041 RID: 8257
		EVEX_Vpermps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002042 RID: 8258
		EVEX_Vpermpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002043 RID: 8259
		EVEX_Vpermpd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002044 RID: 8260
		Ptest_xmm_xmmm128,
		// Token: 0x04002045 RID: 8261
		VEX_Vptest_xmm_xmmm128,
		// Token: 0x04002046 RID: 8262
		VEX_Vptest_ymm_ymmm256,
		// Token: 0x04002047 RID: 8263
		VEX_Vbroadcastss_xmm_m32,
		// Token: 0x04002048 RID: 8264
		VEX_Vbroadcastss_ymm_m32,
		// Token: 0x04002049 RID: 8265
		EVEX_Vbroadcastss_xmm_k1z_xmmm32,
		// Token: 0x0400204A RID: 8266
		EVEX_Vbroadcastss_ymm_k1z_xmmm32,
		// Token: 0x0400204B RID: 8267
		EVEX_Vbroadcastss_zmm_k1z_xmmm32,
		// Token: 0x0400204C RID: 8268
		VEX_Vbroadcastsd_ymm_m64,
		// Token: 0x0400204D RID: 8269
		EVEX_Vbroadcastf32x2_ymm_k1z_xmmm64,
		// Token: 0x0400204E RID: 8270
		EVEX_Vbroadcastf32x2_zmm_k1z_xmmm64,
		// Token: 0x0400204F RID: 8271
		EVEX_Vbroadcastsd_ymm_k1z_xmmm64,
		// Token: 0x04002050 RID: 8272
		EVEX_Vbroadcastsd_zmm_k1z_xmmm64,
		// Token: 0x04002051 RID: 8273
		VEX_Vbroadcastf128_ymm_m128,
		// Token: 0x04002052 RID: 8274
		EVEX_Vbroadcastf32x4_ymm_k1z_m128,
		// Token: 0x04002053 RID: 8275
		EVEX_Vbroadcastf32x4_zmm_k1z_m128,
		// Token: 0x04002054 RID: 8276
		EVEX_Vbroadcastf64x2_ymm_k1z_m128,
		// Token: 0x04002055 RID: 8277
		EVEX_Vbroadcastf64x2_zmm_k1z_m128,
		// Token: 0x04002056 RID: 8278
		EVEX_Vbroadcastf32x8_zmm_k1z_m256,
		// Token: 0x04002057 RID: 8279
		EVEX_Vbroadcastf64x4_zmm_k1z_m256,
		// Token: 0x04002058 RID: 8280
		Pabsb_mm_mmm64,
		// Token: 0x04002059 RID: 8281
		Pabsb_xmm_xmmm128,
		// Token: 0x0400205A RID: 8282
		VEX_Vpabsb_xmm_xmmm128,
		// Token: 0x0400205B RID: 8283
		VEX_Vpabsb_ymm_ymmm256,
		// Token: 0x0400205C RID: 8284
		EVEX_Vpabsb_xmm_k1z_xmmm128,
		// Token: 0x0400205D RID: 8285
		EVEX_Vpabsb_ymm_k1z_ymmm256,
		// Token: 0x0400205E RID: 8286
		EVEX_Vpabsb_zmm_k1z_zmmm512,
		// Token: 0x0400205F RID: 8287
		Pabsw_mm_mmm64,
		// Token: 0x04002060 RID: 8288
		Pabsw_xmm_xmmm128,
		// Token: 0x04002061 RID: 8289
		VEX_Vpabsw_xmm_xmmm128,
		// Token: 0x04002062 RID: 8290
		VEX_Vpabsw_ymm_ymmm256,
		// Token: 0x04002063 RID: 8291
		EVEX_Vpabsw_xmm_k1z_xmmm128,
		// Token: 0x04002064 RID: 8292
		EVEX_Vpabsw_ymm_k1z_ymmm256,
		// Token: 0x04002065 RID: 8293
		EVEX_Vpabsw_zmm_k1z_zmmm512,
		// Token: 0x04002066 RID: 8294
		Pabsd_mm_mmm64,
		// Token: 0x04002067 RID: 8295
		Pabsd_xmm_xmmm128,
		// Token: 0x04002068 RID: 8296
		VEX_Vpabsd_xmm_xmmm128,
		// Token: 0x04002069 RID: 8297
		VEX_Vpabsd_ymm_ymmm256,
		// Token: 0x0400206A RID: 8298
		EVEX_Vpabsd_xmm_k1z_xmmm128b32,
		// Token: 0x0400206B RID: 8299
		EVEX_Vpabsd_ymm_k1z_ymmm256b32,
		// Token: 0x0400206C RID: 8300
		EVEX_Vpabsd_zmm_k1z_zmmm512b32,
		// Token: 0x0400206D RID: 8301
		EVEX_Vpabsq_xmm_k1z_xmmm128b64,
		// Token: 0x0400206E RID: 8302
		EVEX_Vpabsq_ymm_k1z_ymmm256b64,
		// Token: 0x0400206F RID: 8303
		EVEX_Vpabsq_zmm_k1z_zmmm512b64,
		// Token: 0x04002070 RID: 8304
		Pmovsxbw_xmm_xmmm64,
		// Token: 0x04002071 RID: 8305
		VEX_Vpmovsxbw_xmm_xmmm64,
		// Token: 0x04002072 RID: 8306
		VEX_Vpmovsxbw_ymm_xmmm128,
		// Token: 0x04002073 RID: 8307
		EVEX_Vpmovsxbw_xmm_k1z_xmmm64,
		// Token: 0x04002074 RID: 8308
		EVEX_Vpmovsxbw_ymm_k1z_xmmm128,
		// Token: 0x04002075 RID: 8309
		EVEX_Vpmovsxbw_zmm_k1z_ymmm256,
		// Token: 0x04002076 RID: 8310
		EVEX_Vpmovswb_xmmm64_k1z_xmm,
		// Token: 0x04002077 RID: 8311
		EVEX_Vpmovswb_xmmm128_k1z_ymm,
		// Token: 0x04002078 RID: 8312
		EVEX_Vpmovswb_ymmm256_k1z_zmm,
		// Token: 0x04002079 RID: 8313
		Pmovsxbd_xmm_xmmm32,
		// Token: 0x0400207A RID: 8314
		VEX_Vpmovsxbd_xmm_xmmm32,
		// Token: 0x0400207B RID: 8315
		VEX_Vpmovsxbd_ymm_xmmm64,
		// Token: 0x0400207C RID: 8316
		EVEX_Vpmovsxbd_xmm_k1z_xmmm32,
		// Token: 0x0400207D RID: 8317
		EVEX_Vpmovsxbd_ymm_k1z_xmmm64,
		// Token: 0x0400207E RID: 8318
		EVEX_Vpmovsxbd_zmm_k1z_xmmm128,
		// Token: 0x0400207F RID: 8319
		EVEX_Vpmovsdb_xmmm32_k1z_xmm,
		// Token: 0x04002080 RID: 8320
		EVEX_Vpmovsdb_xmmm64_k1z_ymm,
		// Token: 0x04002081 RID: 8321
		EVEX_Vpmovsdb_xmmm128_k1z_zmm,
		// Token: 0x04002082 RID: 8322
		Pmovsxbq_xmm_xmmm16,
		// Token: 0x04002083 RID: 8323
		VEX_Vpmovsxbq_xmm_xmmm16,
		// Token: 0x04002084 RID: 8324
		VEX_Vpmovsxbq_ymm_xmmm32,
		// Token: 0x04002085 RID: 8325
		EVEX_Vpmovsxbq_xmm_k1z_xmmm16,
		// Token: 0x04002086 RID: 8326
		EVEX_Vpmovsxbq_ymm_k1z_xmmm32,
		// Token: 0x04002087 RID: 8327
		EVEX_Vpmovsxbq_zmm_k1z_xmmm64,
		// Token: 0x04002088 RID: 8328
		EVEX_Vpmovsqb_xmmm16_k1z_xmm,
		// Token: 0x04002089 RID: 8329
		EVEX_Vpmovsqb_xmmm32_k1z_ymm,
		// Token: 0x0400208A RID: 8330
		EVEX_Vpmovsqb_xmmm64_k1z_zmm,
		// Token: 0x0400208B RID: 8331
		Pmovsxwd_xmm_xmmm64,
		// Token: 0x0400208C RID: 8332
		VEX_Vpmovsxwd_xmm_xmmm64,
		// Token: 0x0400208D RID: 8333
		VEX_Vpmovsxwd_ymm_xmmm128,
		// Token: 0x0400208E RID: 8334
		EVEX_Vpmovsxwd_xmm_k1z_xmmm64,
		// Token: 0x0400208F RID: 8335
		EVEX_Vpmovsxwd_ymm_k1z_xmmm128,
		// Token: 0x04002090 RID: 8336
		EVEX_Vpmovsxwd_zmm_k1z_ymmm256,
		// Token: 0x04002091 RID: 8337
		EVEX_Vpmovsdw_xmmm64_k1z_xmm,
		// Token: 0x04002092 RID: 8338
		EVEX_Vpmovsdw_xmmm128_k1z_ymm,
		// Token: 0x04002093 RID: 8339
		EVEX_Vpmovsdw_ymmm256_k1z_zmm,
		// Token: 0x04002094 RID: 8340
		Pmovsxwq_xmm_xmmm32,
		// Token: 0x04002095 RID: 8341
		VEX_Vpmovsxwq_xmm_xmmm32,
		// Token: 0x04002096 RID: 8342
		VEX_Vpmovsxwq_ymm_xmmm64,
		// Token: 0x04002097 RID: 8343
		EVEX_Vpmovsxwq_xmm_k1z_xmmm32,
		// Token: 0x04002098 RID: 8344
		EVEX_Vpmovsxwq_ymm_k1z_xmmm64,
		// Token: 0x04002099 RID: 8345
		EVEX_Vpmovsxwq_zmm_k1z_xmmm128,
		// Token: 0x0400209A RID: 8346
		EVEX_Vpmovsqw_xmmm32_k1z_xmm,
		// Token: 0x0400209B RID: 8347
		EVEX_Vpmovsqw_xmmm64_k1z_ymm,
		// Token: 0x0400209C RID: 8348
		EVEX_Vpmovsqw_xmmm128_k1z_zmm,
		// Token: 0x0400209D RID: 8349
		Pmovsxdq_xmm_xmmm64,
		// Token: 0x0400209E RID: 8350
		VEX_Vpmovsxdq_xmm_xmmm64,
		// Token: 0x0400209F RID: 8351
		VEX_Vpmovsxdq_ymm_xmmm128,
		// Token: 0x040020A0 RID: 8352
		EVEX_Vpmovsxdq_xmm_k1z_xmmm64,
		// Token: 0x040020A1 RID: 8353
		EVEX_Vpmovsxdq_ymm_k1z_xmmm128,
		// Token: 0x040020A2 RID: 8354
		EVEX_Vpmovsxdq_zmm_k1z_ymmm256,
		// Token: 0x040020A3 RID: 8355
		EVEX_Vpmovsqd_xmmm64_k1z_xmm,
		// Token: 0x040020A4 RID: 8356
		EVEX_Vpmovsqd_xmmm128_k1z_ymm,
		// Token: 0x040020A5 RID: 8357
		EVEX_Vpmovsqd_ymmm256_k1z_zmm,
		// Token: 0x040020A6 RID: 8358
		EVEX_Vptestmb_kr_k1_xmm_xmmm128,
		// Token: 0x040020A7 RID: 8359
		EVEX_Vptestmb_kr_k1_ymm_ymmm256,
		// Token: 0x040020A8 RID: 8360
		EVEX_Vptestmb_kr_k1_zmm_zmmm512,
		// Token: 0x040020A9 RID: 8361
		EVEX_Vptestmw_kr_k1_xmm_xmmm128,
		// Token: 0x040020AA RID: 8362
		EVEX_Vptestmw_kr_k1_ymm_ymmm256,
		// Token: 0x040020AB RID: 8363
		EVEX_Vptestmw_kr_k1_zmm_zmmm512,
		// Token: 0x040020AC RID: 8364
		EVEX_Vptestnmb_kr_k1_xmm_xmmm128,
		// Token: 0x040020AD RID: 8365
		EVEX_Vptestnmb_kr_k1_ymm_ymmm256,
		// Token: 0x040020AE RID: 8366
		EVEX_Vptestnmb_kr_k1_zmm_zmmm512,
		// Token: 0x040020AF RID: 8367
		EVEX_Vptestnmw_kr_k1_xmm_xmmm128,
		// Token: 0x040020B0 RID: 8368
		EVEX_Vptestnmw_kr_k1_ymm_ymmm256,
		// Token: 0x040020B1 RID: 8369
		EVEX_Vptestnmw_kr_k1_zmm_zmmm512,
		// Token: 0x040020B2 RID: 8370
		EVEX_Vptestmd_kr_k1_xmm_xmmm128b32,
		// Token: 0x040020B3 RID: 8371
		EVEX_Vptestmd_kr_k1_ymm_ymmm256b32,
		// Token: 0x040020B4 RID: 8372
		EVEX_Vptestmd_kr_k1_zmm_zmmm512b32,
		// Token: 0x040020B5 RID: 8373
		EVEX_Vptestmq_kr_k1_xmm_xmmm128b64,
		// Token: 0x040020B6 RID: 8374
		EVEX_Vptestmq_kr_k1_ymm_ymmm256b64,
		// Token: 0x040020B7 RID: 8375
		EVEX_Vptestmq_kr_k1_zmm_zmmm512b64,
		// Token: 0x040020B8 RID: 8376
		EVEX_Vptestnmd_kr_k1_xmm_xmmm128b32,
		// Token: 0x040020B9 RID: 8377
		EVEX_Vptestnmd_kr_k1_ymm_ymmm256b32,
		// Token: 0x040020BA RID: 8378
		EVEX_Vptestnmd_kr_k1_zmm_zmmm512b32,
		// Token: 0x040020BB RID: 8379
		EVEX_Vptestnmq_kr_k1_xmm_xmmm128b64,
		// Token: 0x040020BC RID: 8380
		EVEX_Vptestnmq_kr_k1_ymm_ymmm256b64,
		// Token: 0x040020BD RID: 8381
		EVEX_Vptestnmq_kr_k1_zmm_zmmm512b64,
		// Token: 0x040020BE RID: 8382
		Pmuldq_xmm_xmmm128,
		// Token: 0x040020BF RID: 8383
		VEX_Vpmuldq_xmm_xmm_xmmm128,
		// Token: 0x040020C0 RID: 8384
		VEX_Vpmuldq_ymm_ymm_ymmm256,
		// Token: 0x040020C1 RID: 8385
		EVEX_Vpmuldq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040020C2 RID: 8386
		EVEX_Vpmuldq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040020C3 RID: 8387
		EVEX_Vpmuldq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x040020C4 RID: 8388
		EVEX_Vpmovm2b_xmm_kr,
		// Token: 0x040020C5 RID: 8389
		EVEX_Vpmovm2b_ymm_kr,
		// Token: 0x040020C6 RID: 8390
		EVEX_Vpmovm2b_zmm_kr,
		// Token: 0x040020C7 RID: 8391
		EVEX_Vpmovm2w_xmm_kr,
		// Token: 0x040020C8 RID: 8392
		EVEX_Vpmovm2w_ymm_kr,
		// Token: 0x040020C9 RID: 8393
		EVEX_Vpmovm2w_zmm_kr,
		// Token: 0x040020CA RID: 8394
		Pcmpeqq_xmm_xmmm128,
		// Token: 0x040020CB RID: 8395
		VEX_Vpcmpeqq_xmm_xmm_xmmm128,
		// Token: 0x040020CC RID: 8396
		VEX_Vpcmpeqq_ymm_ymm_ymmm256,
		// Token: 0x040020CD RID: 8397
		EVEX_Vpcmpeqq_kr_k1_xmm_xmmm128b64,
		// Token: 0x040020CE RID: 8398
		EVEX_Vpcmpeqq_kr_k1_ymm_ymmm256b64,
		// Token: 0x040020CF RID: 8399
		EVEX_Vpcmpeqq_kr_k1_zmm_zmmm512b64,
		// Token: 0x040020D0 RID: 8400
		EVEX_Vpmovb2m_kr_xmm,
		// Token: 0x040020D1 RID: 8401
		EVEX_Vpmovb2m_kr_ymm,
		// Token: 0x040020D2 RID: 8402
		EVEX_Vpmovb2m_kr_zmm,
		// Token: 0x040020D3 RID: 8403
		EVEX_Vpmovw2m_kr_xmm,
		// Token: 0x040020D4 RID: 8404
		EVEX_Vpmovw2m_kr_ymm,
		// Token: 0x040020D5 RID: 8405
		EVEX_Vpmovw2m_kr_zmm,
		// Token: 0x040020D6 RID: 8406
		Movntdqa_xmm_m128,
		// Token: 0x040020D7 RID: 8407
		VEX_Vmovntdqa_xmm_m128,
		// Token: 0x040020D8 RID: 8408
		VEX_Vmovntdqa_ymm_m256,
		// Token: 0x040020D9 RID: 8409
		EVEX_Vmovntdqa_xmm_m128,
		// Token: 0x040020DA RID: 8410
		EVEX_Vmovntdqa_ymm_m256,
		// Token: 0x040020DB RID: 8411
		EVEX_Vmovntdqa_zmm_m512,
		// Token: 0x040020DC RID: 8412
		EVEX_Vpbroadcastmb2q_xmm_kr,
		// Token: 0x040020DD RID: 8413
		EVEX_Vpbroadcastmb2q_ymm_kr,
		// Token: 0x040020DE RID: 8414
		EVEX_Vpbroadcastmb2q_zmm_kr,
		// Token: 0x040020DF RID: 8415
		Packusdw_xmm_xmmm128,
		// Token: 0x040020E0 RID: 8416
		VEX_Vpackusdw_xmm_xmm_xmmm128,
		// Token: 0x040020E1 RID: 8417
		VEX_Vpackusdw_ymm_ymm_ymmm256,
		// Token: 0x040020E2 RID: 8418
		EVEX_Vpackusdw_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040020E3 RID: 8419
		EVEX_Vpackusdw_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040020E4 RID: 8420
		EVEX_Vpackusdw_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x040020E5 RID: 8421
		VEX_Vmaskmovps_xmm_xmm_m128,
		// Token: 0x040020E6 RID: 8422
		VEX_Vmaskmovps_ymm_ymm_m256,
		// Token: 0x040020E7 RID: 8423
		EVEX_Vscalefps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040020E8 RID: 8424
		EVEX_Vscalefps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040020E9 RID: 8425
		EVEX_Vscalefps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x040020EA RID: 8426
		EVEX_Vscalefpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040020EB RID: 8427
		EVEX_Vscalefpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040020EC RID: 8428
		EVEX_Vscalefpd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x040020ED RID: 8429
		VEX_Vmaskmovpd_xmm_xmm_m128,
		// Token: 0x040020EE RID: 8430
		VEX_Vmaskmovpd_ymm_ymm_m256,
		// Token: 0x040020EF RID: 8431
		EVEX_Vscalefss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x040020F0 RID: 8432
		EVEX_Vscalefsd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x040020F1 RID: 8433
		VEX_Vmaskmovps_m128_xmm_xmm,
		// Token: 0x040020F2 RID: 8434
		VEX_Vmaskmovps_m256_ymm_ymm,
		// Token: 0x040020F3 RID: 8435
		VEX_Vmaskmovpd_m128_xmm_xmm,
		// Token: 0x040020F4 RID: 8436
		VEX_Vmaskmovpd_m256_ymm_ymm,
		// Token: 0x040020F5 RID: 8437
		Pmovzxbw_xmm_xmmm64,
		// Token: 0x040020F6 RID: 8438
		VEX_Vpmovzxbw_xmm_xmmm64,
		// Token: 0x040020F7 RID: 8439
		VEX_Vpmovzxbw_ymm_xmmm128,
		// Token: 0x040020F8 RID: 8440
		EVEX_Vpmovzxbw_xmm_k1z_xmmm64,
		// Token: 0x040020F9 RID: 8441
		EVEX_Vpmovzxbw_ymm_k1z_xmmm128,
		// Token: 0x040020FA RID: 8442
		EVEX_Vpmovzxbw_zmm_k1z_ymmm256,
		// Token: 0x040020FB RID: 8443
		EVEX_Vpmovwb_xmmm64_k1z_xmm,
		// Token: 0x040020FC RID: 8444
		EVEX_Vpmovwb_xmmm128_k1z_ymm,
		// Token: 0x040020FD RID: 8445
		EVEX_Vpmovwb_ymmm256_k1z_zmm,
		// Token: 0x040020FE RID: 8446
		Pmovzxbd_xmm_xmmm32,
		// Token: 0x040020FF RID: 8447
		VEX_Vpmovzxbd_xmm_xmmm32,
		// Token: 0x04002100 RID: 8448
		VEX_Vpmovzxbd_ymm_xmmm64,
		// Token: 0x04002101 RID: 8449
		EVEX_Vpmovzxbd_xmm_k1z_xmmm32,
		// Token: 0x04002102 RID: 8450
		EVEX_Vpmovzxbd_ymm_k1z_xmmm64,
		// Token: 0x04002103 RID: 8451
		EVEX_Vpmovzxbd_zmm_k1z_xmmm128,
		// Token: 0x04002104 RID: 8452
		EVEX_Vpmovdb_xmmm32_k1z_xmm,
		// Token: 0x04002105 RID: 8453
		EVEX_Vpmovdb_xmmm64_k1z_ymm,
		// Token: 0x04002106 RID: 8454
		EVEX_Vpmovdb_xmmm128_k1z_zmm,
		// Token: 0x04002107 RID: 8455
		Pmovzxbq_xmm_xmmm16,
		// Token: 0x04002108 RID: 8456
		VEX_Vpmovzxbq_xmm_xmmm16,
		// Token: 0x04002109 RID: 8457
		VEX_Vpmovzxbq_ymm_xmmm32,
		// Token: 0x0400210A RID: 8458
		EVEX_Vpmovzxbq_xmm_k1z_xmmm16,
		// Token: 0x0400210B RID: 8459
		EVEX_Vpmovzxbq_ymm_k1z_xmmm32,
		// Token: 0x0400210C RID: 8460
		EVEX_Vpmovzxbq_zmm_k1z_xmmm64,
		// Token: 0x0400210D RID: 8461
		EVEX_Vpmovqb_xmmm16_k1z_xmm,
		// Token: 0x0400210E RID: 8462
		EVEX_Vpmovqb_xmmm32_k1z_ymm,
		// Token: 0x0400210F RID: 8463
		EVEX_Vpmovqb_xmmm64_k1z_zmm,
		// Token: 0x04002110 RID: 8464
		Pmovzxwd_xmm_xmmm64,
		// Token: 0x04002111 RID: 8465
		VEX_Vpmovzxwd_xmm_xmmm64,
		// Token: 0x04002112 RID: 8466
		VEX_Vpmovzxwd_ymm_xmmm128,
		// Token: 0x04002113 RID: 8467
		EVEX_Vpmovzxwd_xmm_k1z_xmmm64,
		// Token: 0x04002114 RID: 8468
		EVEX_Vpmovzxwd_ymm_k1z_xmmm128,
		// Token: 0x04002115 RID: 8469
		EVEX_Vpmovzxwd_zmm_k1z_ymmm256,
		// Token: 0x04002116 RID: 8470
		EVEX_Vpmovdw_xmmm64_k1z_xmm,
		// Token: 0x04002117 RID: 8471
		EVEX_Vpmovdw_xmmm128_k1z_ymm,
		// Token: 0x04002118 RID: 8472
		EVEX_Vpmovdw_ymmm256_k1z_zmm,
		// Token: 0x04002119 RID: 8473
		Pmovzxwq_xmm_xmmm32,
		// Token: 0x0400211A RID: 8474
		VEX_Vpmovzxwq_xmm_xmmm32,
		// Token: 0x0400211B RID: 8475
		VEX_Vpmovzxwq_ymm_xmmm64,
		// Token: 0x0400211C RID: 8476
		EVEX_Vpmovzxwq_xmm_k1z_xmmm32,
		// Token: 0x0400211D RID: 8477
		EVEX_Vpmovzxwq_ymm_k1z_xmmm64,
		// Token: 0x0400211E RID: 8478
		EVEX_Vpmovzxwq_zmm_k1z_xmmm128,
		// Token: 0x0400211F RID: 8479
		EVEX_Vpmovqw_xmmm32_k1z_xmm,
		// Token: 0x04002120 RID: 8480
		EVEX_Vpmovqw_xmmm64_k1z_ymm,
		// Token: 0x04002121 RID: 8481
		EVEX_Vpmovqw_xmmm128_k1z_zmm,
		// Token: 0x04002122 RID: 8482
		Pmovzxdq_xmm_xmmm64,
		// Token: 0x04002123 RID: 8483
		VEX_Vpmovzxdq_xmm_xmmm64,
		// Token: 0x04002124 RID: 8484
		VEX_Vpmovzxdq_ymm_xmmm128,
		// Token: 0x04002125 RID: 8485
		EVEX_Vpmovzxdq_xmm_k1z_xmmm64,
		// Token: 0x04002126 RID: 8486
		EVEX_Vpmovzxdq_ymm_k1z_xmmm128,
		// Token: 0x04002127 RID: 8487
		EVEX_Vpmovzxdq_zmm_k1z_ymmm256,
		// Token: 0x04002128 RID: 8488
		EVEX_Vpmovqd_xmmm64_k1z_xmm,
		// Token: 0x04002129 RID: 8489
		EVEX_Vpmovqd_xmmm128_k1z_ymm,
		// Token: 0x0400212A RID: 8490
		EVEX_Vpmovqd_ymmm256_k1z_zmm,
		// Token: 0x0400212B RID: 8491
		VEX_Vpermd_ymm_ymm_ymmm256,
		// Token: 0x0400212C RID: 8492
		EVEX_Vpermd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400212D RID: 8493
		EVEX_Vpermd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x0400212E RID: 8494
		EVEX_Vpermq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400212F RID: 8495
		EVEX_Vpermq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002130 RID: 8496
		Pcmpgtq_xmm_xmmm128,
		// Token: 0x04002131 RID: 8497
		VEX_Vpcmpgtq_xmm_xmm_xmmm128,
		// Token: 0x04002132 RID: 8498
		VEX_Vpcmpgtq_ymm_ymm_ymmm256,
		// Token: 0x04002133 RID: 8499
		EVEX_Vpcmpgtq_kr_k1_xmm_xmmm128b64,
		// Token: 0x04002134 RID: 8500
		EVEX_Vpcmpgtq_kr_k1_ymm_ymmm256b64,
		// Token: 0x04002135 RID: 8501
		EVEX_Vpcmpgtq_kr_k1_zmm_zmmm512b64,
		// Token: 0x04002136 RID: 8502
		Pminsb_xmm_xmmm128,
		// Token: 0x04002137 RID: 8503
		VEX_Vpminsb_xmm_xmm_xmmm128,
		// Token: 0x04002138 RID: 8504
		VEX_Vpminsb_ymm_ymm_ymmm256,
		// Token: 0x04002139 RID: 8505
		EVEX_Vpminsb_xmm_k1z_xmm_xmmm128,
		// Token: 0x0400213A RID: 8506
		EVEX_Vpminsb_ymm_k1z_ymm_ymmm256,
		// Token: 0x0400213B RID: 8507
		EVEX_Vpminsb_zmm_k1z_zmm_zmmm512,
		// Token: 0x0400213C RID: 8508
		EVEX_Vpmovm2d_xmm_kr,
		// Token: 0x0400213D RID: 8509
		EVEX_Vpmovm2d_ymm_kr,
		// Token: 0x0400213E RID: 8510
		EVEX_Vpmovm2d_zmm_kr,
		// Token: 0x0400213F RID: 8511
		EVEX_Vpmovm2q_xmm_kr,
		// Token: 0x04002140 RID: 8512
		EVEX_Vpmovm2q_ymm_kr,
		// Token: 0x04002141 RID: 8513
		EVEX_Vpmovm2q_zmm_kr,
		// Token: 0x04002142 RID: 8514
		Pminsd_xmm_xmmm128,
		// Token: 0x04002143 RID: 8515
		VEX_Vpminsd_xmm_xmm_xmmm128,
		// Token: 0x04002144 RID: 8516
		VEX_Vpminsd_ymm_ymm_ymmm256,
		// Token: 0x04002145 RID: 8517
		EVEX_Vpminsd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002146 RID: 8518
		EVEX_Vpminsd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002147 RID: 8519
		EVEX_Vpminsd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002148 RID: 8520
		EVEX_Vpminsq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002149 RID: 8521
		EVEX_Vpminsq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400214A RID: 8522
		EVEX_Vpminsq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x0400214B RID: 8523
		EVEX_Vpmovd2m_kr_xmm,
		// Token: 0x0400214C RID: 8524
		EVEX_Vpmovd2m_kr_ymm,
		// Token: 0x0400214D RID: 8525
		EVEX_Vpmovd2m_kr_zmm,
		// Token: 0x0400214E RID: 8526
		EVEX_Vpmovq2m_kr_xmm,
		// Token: 0x0400214F RID: 8527
		EVEX_Vpmovq2m_kr_ymm,
		// Token: 0x04002150 RID: 8528
		EVEX_Vpmovq2m_kr_zmm,
		// Token: 0x04002151 RID: 8529
		Pminuw_xmm_xmmm128,
		// Token: 0x04002152 RID: 8530
		VEX_Vpminuw_xmm_xmm_xmmm128,
		// Token: 0x04002153 RID: 8531
		VEX_Vpminuw_ymm_ymm_ymmm256,
		// Token: 0x04002154 RID: 8532
		EVEX_Vpminuw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002155 RID: 8533
		EVEX_Vpminuw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002156 RID: 8534
		EVEX_Vpminuw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002157 RID: 8535
		EVEX_Vpbroadcastmw2d_xmm_kr,
		// Token: 0x04002158 RID: 8536
		EVEX_Vpbroadcastmw2d_ymm_kr,
		// Token: 0x04002159 RID: 8537
		EVEX_Vpbroadcastmw2d_zmm_kr,
		// Token: 0x0400215A RID: 8538
		Pminud_xmm_xmmm128,
		// Token: 0x0400215B RID: 8539
		VEX_Vpminud_xmm_xmm_xmmm128,
		// Token: 0x0400215C RID: 8540
		VEX_Vpminud_ymm_ymm_ymmm256,
		// Token: 0x0400215D RID: 8541
		EVEX_Vpminud_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400215E RID: 8542
		EVEX_Vpminud_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400215F RID: 8543
		EVEX_Vpminud_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002160 RID: 8544
		EVEX_Vpminuq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002161 RID: 8545
		EVEX_Vpminuq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002162 RID: 8546
		EVEX_Vpminuq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002163 RID: 8547
		Pmaxsb_xmm_xmmm128,
		// Token: 0x04002164 RID: 8548
		VEX_Vpmaxsb_xmm_xmm_xmmm128,
		// Token: 0x04002165 RID: 8549
		VEX_Vpmaxsb_ymm_ymm_ymmm256,
		// Token: 0x04002166 RID: 8550
		EVEX_Vpmaxsb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002167 RID: 8551
		EVEX_Vpmaxsb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002168 RID: 8552
		EVEX_Vpmaxsb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002169 RID: 8553
		Pmaxsd_xmm_xmmm128,
		// Token: 0x0400216A RID: 8554
		VEX_Vpmaxsd_xmm_xmm_xmmm128,
		// Token: 0x0400216B RID: 8555
		VEX_Vpmaxsd_ymm_ymm_ymmm256,
		// Token: 0x0400216C RID: 8556
		EVEX_Vpmaxsd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400216D RID: 8557
		EVEX_Vpmaxsd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400216E RID: 8558
		EVEX_Vpmaxsd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x0400216F RID: 8559
		EVEX_Vpmaxsq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002170 RID: 8560
		EVEX_Vpmaxsq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002171 RID: 8561
		EVEX_Vpmaxsq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002172 RID: 8562
		Pmaxuw_xmm_xmmm128,
		// Token: 0x04002173 RID: 8563
		VEX_Vpmaxuw_xmm_xmm_xmmm128,
		// Token: 0x04002174 RID: 8564
		VEX_Vpmaxuw_ymm_ymm_ymmm256,
		// Token: 0x04002175 RID: 8565
		EVEX_Vpmaxuw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002176 RID: 8566
		EVEX_Vpmaxuw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002177 RID: 8567
		EVEX_Vpmaxuw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002178 RID: 8568
		Pmaxud_xmm_xmmm128,
		// Token: 0x04002179 RID: 8569
		VEX_Vpmaxud_xmm_xmm_xmmm128,
		// Token: 0x0400217A RID: 8570
		VEX_Vpmaxud_ymm_ymm_ymmm256,
		// Token: 0x0400217B RID: 8571
		EVEX_Vpmaxud_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400217C RID: 8572
		EVEX_Vpmaxud_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400217D RID: 8573
		EVEX_Vpmaxud_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x0400217E RID: 8574
		EVEX_Vpmaxuq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400217F RID: 8575
		EVEX_Vpmaxuq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002180 RID: 8576
		EVEX_Vpmaxuq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002181 RID: 8577
		Pmulld_xmm_xmmm128,
		// Token: 0x04002182 RID: 8578
		VEX_Vpmulld_xmm_xmm_xmmm128,
		// Token: 0x04002183 RID: 8579
		VEX_Vpmulld_ymm_ymm_ymmm256,
		// Token: 0x04002184 RID: 8580
		EVEX_Vpmulld_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002185 RID: 8581
		EVEX_Vpmulld_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002186 RID: 8582
		EVEX_Vpmulld_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002187 RID: 8583
		EVEX_Vpmullq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002188 RID: 8584
		EVEX_Vpmullq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002189 RID: 8585
		EVEX_Vpmullq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x0400218A RID: 8586
		Phminposuw_xmm_xmmm128,
		// Token: 0x0400218B RID: 8587
		VEX_Vphminposuw_xmm_xmmm128,
		// Token: 0x0400218C RID: 8588
		EVEX_Vgetexpps_xmm_k1z_xmmm128b32,
		// Token: 0x0400218D RID: 8589
		EVEX_Vgetexpps_ymm_k1z_ymmm256b32,
		// Token: 0x0400218E RID: 8590
		EVEX_Vgetexpps_zmm_k1z_zmmm512b32_sae,
		// Token: 0x0400218F RID: 8591
		EVEX_Vgetexppd_xmm_k1z_xmmm128b64,
		// Token: 0x04002190 RID: 8592
		EVEX_Vgetexppd_ymm_k1z_ymmm256b64,
		// Token: 0x04002191 RID: 8593
		EVEX_Vgetexppd_zmm_k1z_zmmm512b64_sae,
		// Token: 0x04002192 RID: 8594
		EVEX_Vgetexpss_xmm_k1z_xmm_xmmm32_sae,
		// Token: 0x04002193 RID: 8595
		EVEX_Vgetexpsd_xmm_k1z_xmm_xmmm64_sae,
		// Token: 0x04002194 RID: 8596
		EVEX_Vplzcntd_xmm_k1z_xmmm128b32,
		// Token: 0x04002195 RID: 8597
		EVEX_Vplzcntd_ymm_k1z_ymmm256b32,
		// Token: 0x04002196 RID: 8598
		EVEX_Vplzcntd_zmm_k1z_zmmm512b32,
		// Token: 0x04002197 RID: 8599
		EVEX_Vplzcntq_xmm_k1z_xmmm128b64,
		// Token: 0x04002198 RID: 8600
		EVEX_Vplzcntq_ymm_k1z_ymmm256b64,
		// Token: 0x04002199 RID: 8601
		EVEX_Vplzcntq_zmm_k1z_zmmm512b64,
		// Token: 0x0400219A RID: 8602
		VEX_Vpsrlvd_xmm_xmm_xmmm128,
		// Token: 0x0400219B RID: 8603
		VEX_Vpsrlvd_ymm_ymm_ymmm256,
		// Token: 0x0400219C RID: 8604
		VEX_Vpsrlvq_xmm_xmm_xmmm128,
		// Token: 0x0400219D RID: 8605
		VEX_Vpsrlvq_ymm_ymm_ymmm256,
		// Token: 0x0400219E RID: 8606
		EVEX_Vpsrlvd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400219F RID: 8607
		EVEX_Vpsrlvd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040021A0 RID: 8608
		EVEX_Vpsrlvd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x040021A1 RID: 8609
		EVEX_Vpsrlvq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040021A2 RID: 8610
		EVEX_Vpsrlvq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040021A3 RID: 8611
		EVEX_Vpsrlvq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x040021A4 RID: 8612
		VEX_Vpsravd_xmm_xmm_xmmm128,
		// Token: 0x040021A5 RID: 8613
		VEX_Vpsravd_ymm_ymm_ymmm256,
		// Token: 0x040021A6 RID: 8614
		EVEX_Vpsravd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040021A7 RID: 8615
		EVEX_Vpsravd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040021A8 RID: 8616
		EVEX_Vpsravd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x040021A9 RID: 8617
		EVEX_Vpsravq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040021AA RID: 8618
		EVEX_Vpsravq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040021AB RID: 8619
		EVEX_Vpsravq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x040021AC RID: 8620
		VEX_Vpsllvd_xmm_xmm_xmmm128,
		// Token: 0x040021AD RID: 8621
		VEX_Vpsllvd_ymm_ymm_ymmm256,
		// Token: 0x040021AE RID: 8622
		VEX_Vpsllvq_xmm_xmm_xmmm128,
		// Token: 0x040021AF RID: 8623
		VEX_Vpsllvq_ymm_ymm_ymmm256,
		// Token: 0x040021B0 RID: 8624
		EVEX_Vpsllvd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040021B1 RID: 8625
		EVEX_Vpsllvd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040021B2 RID: 8626
		EVEX_Vpsllvd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x040021B3 RID: 8627
		EVEX_Vpsllvq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040021B4 RID: 8628
		EVEX_Vpsllvq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040021B5 RID: 8629
		EVEX_Vpsllvq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x040021B6 RID: 8630
		EVEX_Vrcp14ps_xmm_k1z_xmmm128b32,
		// Token: 0x040021B7 RID: 8631
		EVEX_Vrcp14ps_ymm_k1z_ymmm256b32,
		// Token: 0x040021B8 RID: 8632
		EVEX_Vrcp14ps_zmm_k1z_zmmm512b32,
		// Token: 0x040021B9 RID: 8633
		EVEX_Vrcp14pd_xmm_k1z_xmmm128b64,
		// Token: 0x040021BA RID: 8634
		EVEX_Vrcp14pd_ymm_k1z_ymmm256b64,
		// Token: 0x040021BB RID: 8635
		EVEX_Vrcp14pd_zmm_k1z_zmmm512b64,
		// Token: 0x040021BC RID: 8636
		EVEX_Vrcp14ss_xmm_k1z_xmm_xmmm32,
		// Token: 0x040021BD RID: 8637
		EVEX_Vrcp14sd_xmm_k1z_xmm_xmmm64,
		// Token: 0x040021BE RID: 8638
		EVEX_Vrsqrt14ps_xmm_k1z_xmmm128b32,
		// Token: 0x040021BF RID: 8639
		EVEX_Vrsqrt14ps_ymm_k1z_ymmm256b32,
		// Token: 0x040021C0 RID: 8640
		EVEX_Vrsqrt14ps_zmm_k1z_zmmm512b32,
		// Token: 0x040021C1 RID: 8641
		EVEX_Vrsqrt14pd_xmm_k1z_xmmm128b64,
		// Token: 0x040021C2 RID: 8642
		EVEX_Vrsqrt14pd_ymm_k1z_ymmm256b64,
		// Token: 0x040021C3 RID: 8643
		EVEX_Vrsqrt14pd_zmm_k1z_zmmm512b64,
		// Token: 0x040021C4 RID: 8644
		EVEX_Vrsqrt14ss_xmm_k1z_xmm_xmmm32,
		// Token: 0x040021C5 RID: 8645
		EVEX_Vrsqrt14sd_xmm_k1z_xmm_xmmm64,
		// Token: 0x040021C6 RID: 8646
		EVEX_Vpdpbusd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040021C7 RID: 8647
		EVEX_Vpdpbusd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040021C8 RID: 8648
		EVEX_Vpdpbusd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x040021C9 RID: 8649
		EVEX_Vpdpbusds_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040021CA RID: 8650
		EVEX_Vpdpbusds_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040021CB RID: 8651
		EVEX_Vpdpbusds_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x040021CC RID: 8652
		EVEX_Vpdpwssd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040021CD RID: 8653
		EVEX_Vpdpwssd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040021CE RID: 8654
		EVEX_Vpdpwssd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x040021CF RID: 8655
		EVEX_Vdpbf16ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040021D0 RID: 8656
		EVEX_Vdpbf16ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040021D1 RID: 8657
		EVEX_Vdpbf16ps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x040021D2 RID: 8658
		EVEX_Vp4dpwssd_zmm_k1z_zmmp3_m128,
		// Token: 0x040021D3 RID: 8659
		EVEX_Vpdpwssds_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040021D4 RID: 8660
		EVEX_Vpdpwssds_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040021D5 RID: 8661
		EVEX_Vpdpwssds_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x040021D6 RID: 8662
		EVEX_Vp4dpwssds_zmm_k1z_zmmp3_m128,
		// Token: 0x040021D7 RID: 8663
		EVEX_Vpopcntb_xmm_k1z_xmmm128,
		// Token: 0x040021D8 RID: 8664
		EVEX_Vpopcntb_ymm_k1z_ymmm256,
		// Token: 0x040021D9 RID: 8665
		EVEX_Vpopcntb_zmm_k1z_zmmm512,
		// Token: 0x040021DA RID: 8666
		EVEX_Vpopcntw_xmm_k1z_xmmm128,
		// Token: 0x040021DB RID: 8667
		EVEX_Vpopcntw_ymm_k1z_ymmm256,
		// Token: 0x040021DC RID: 8668
		EVEX_Vpopcntw_zmm_k1z_zmmm512,
		// Token: 0x040021DD RID: 8669
		EVEX_Vpopcntd_xmm_k1z_xmmm128b32,
		// Token: 0x040021DE RID: 8670
		EVEX_Vpopcntd_ymm_k1z_ymmm256b32,
		// Token: 0x040021DF RID: 8671
		EVEX_Vpopcntd_zmm_k1z_zmmm512b32,
		// Token: 0x040021E0 RID: 8672
		EVEX_Vpopcntq_xmm_k1z_xmmm128b64,
		// Token: 0x040021E1 RID: 8673
		EVEX_Vpopcntq_ymm_k1z_ymmm256b64,
		// Token: 0x040021E2 RID: 8674
		EVEX_Vpopcntq_zmm_k1z_zmmm512b64,
		// Token: 0x040021E3 RID: 8675
		VEX_Vpbroadcastd_xmm_xmmm32,
		// Token: 0x040021E4 RID: 8676
		VEX_Vpbroadcastd_ymm_xmmm32,
		// Token: 0x040021E5 RID: 8677
		EVEX_Vpbroadcastd_xmm_k1z_xmmm32,
		// Token: 0x040021E6 RID: 8678
		EVEX_Vpbroadcastd_ymm_k1z_xmmm32,
		// Token: 0x040021E7 RID: 8679
		EVEX_Vpbroadcastd_zmm_k1z_xmmm32,
		// Token: 0x040021E8 RID: 8680
		VEX_Vpbroadcastq_xmm_xmmm64,
		// Token: 0x040021E9 RID: 8681
		VEX_Vpbroadcastq_ymm_xmmm64,
		// Token: 0x040021EA RID: 8682
		EVEX_Vbroadcasti32x2_xmm_k1z_xmmm64,
		// Token: 0x040021EB RID: 8683
		EVEX_Vbroadcasti32x2_ymm_k1z_xmmm64,
		// Token: 0x040021EC RID: 8684
		EVEX_Vbroadcasti32x2_zmm_k1z_xmmm64,
		// Token: 0x040021ED RID: 8685
		EVEX_Vpbroadcastq_xmm_k1z_xmmm64,
		// Token: 0x040021EE RID: 8686
		EVEX_Vpbroadcastq_ymm_k1z_xmmm64,
		// Token: 0x040021EF RID: 8687
		EVEX_Vpbroadcastq_zmm_k1z_xmmm64,
		// Token: 0x040021F0 RID: 8688
		VEX_Vbroadcasti128_ymm_m128,
		// Token: 0x040021F1 RID: 8689
		EVEX_Vbroadcasti32x4_ymm_k1z_m128,
		// Token: 0x040021F2 RID: 8690
		EVEX_Vbroadcasti32x4_zmm_k1z_m128,
		// Token: 0x040021F3 RID: 8691
		EVEX_Vbroadcasti64x2_ymm_k1z_m128,
		// Token: 0x040021F4 RID: 8692
		EVEX_Vbroadcasti64x2_zmm_k1z_m128,
		// Token: 0x040021F5 RID: 8693
		EVEX_Vbroadcasti32x8_zmm_k1z_m256,
		// Token: 0x040021F6 RID: 8694
		EVEX_Vbroadcasti64x4_zmm_k1z_m256,
		// Token: 0x040021F7 RID: 8695
		EVEX_Vpexpandb_xmm_k1z_xmmm128,
		// Token: 0x040021F8 RID: 8696
		EVEX_Vpexpandb_ymm_k1z_ymmm256,
		// Token: 0x040021F9 RID: 8697
		EVEX_Vpexpandb_zmm_k1z_zmmm512,
		// Token: 0x040021FA RID: 8698
		EVEX_Vpexpandw_xmm_k1z_xmmm128,
		// Token: 0x040021FB RID: 8699
		EVEX_Vpexpandw_ymm_k1z_ymmm256,
		// Token: 0x040021FC RID: 8700
		EVEX_Vpexpandw_zmm_k1z_zmmm512,
		// Token: 0x040021FD RID: 8701
		EVEX_Vpcompressb_xmmm128_k1z_xmm,
		// Token: 0x040021FE RID: 8702
		EVEX_Vpcompressb_ymmm256_k1z_ymm,
		// Token: 0x040021FF RID: 8703
		EVEX_Vpcompressb_zmmm512_k1z_zmm,
		// Token: 0x04002200 RID: 8704
		EVEX_Vpcompressw_xmmm128_k1z_xmm,
		// Token: 0x04002201 RID: 8705
		EVEX_Vpcompressw_ymmm256_k1z_ymm,
		// Token: 0x04002202 RID: 8706
		EVEX_Vpcompressw_zmmm512_k1z_zmm,
		// Token: 0x04002203 RID: 8707
		EVEX_Vpblendmd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002204 RID: 8708
		EVEX_Vpblendmd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002205 RID: 8709
		EVEX_Vpblendmd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002206 RID: 8710
		EVEX_Vpblendmq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002207 RID: 8711
		EVEX_Vpblendmq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002208 RID: 8712
		EVEX_Vpblendmq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002209 RID: 8713
		EVEX_Vblendmps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400220A RID: 8714
		EVEX_Vblendmps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400220B RID: 8715
		EVEX_Vblendmps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x0400220C RID: 8716
		EVEX_Vblendmpd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400220D RID: 8717
		EVEX_Vblendmpd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400220E RID: 8718
		EVEX_Vblendmpd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x0400220F RID: 8719
		EVEX_Vpblendmb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002210 RID: 8720
		EVEX_Vpblendmb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002211 RID: 8721
		EVEX_Vpblendmb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002212 RID: 8722
		EVEX_Vpblendmw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002213 RID: 8723
		EVEX_Vpblendmw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002214 RID: 8724
		EVEX_Vpblendmw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002215 RID: 8725
		EVEX_Vp2intersectd_kp1_xmm_xmmm128b32,
		// Token: 0x04002216 RID: 8726
		EVEX_Vp2intersectd_kp1_ymm_ymmm256b32,
		// Token: 0x04002217 RID: 8727
		EVEX_Vp2intersectd_kp1_zmm_zmmm512b32,
		// Token: 0x04002218 RID: 8728
		EVEX_Vp2intersectq_kp1_xmm_xmmm128b64,
		// Token: 0x04002219 RID: 8729
		EVEX_Vp2intersectq_kp1_ymm_ymmm256b64,
		// Token: 0x0400221A RID: 8730
		EVEX_Vp2intersectq_kp1_zmm_zmmm512b64,
		// Token: 0x0400221B RID: 8731
		EVEX_Vpshldvw_xmm_k1z_xmm_xmmm128,
		// Token: 0x0400221C RID: 8732
		EVEX_Vpshldvw_ymm_k1z_ymm_ymmm256,
		// Token: 0x0400221D RID: 8733
		EVEX_Vpshldvw_zmm_k1z_zmm_zmmm512,
		// Token: 0x0400221E RID: 8734
		EVEX_Vpshldvd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400221F RID: 8735
		EVEX_Vpshldvd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002220 RID: 8736
		EVEX_Vpshldvd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002221 RID: 8737
		EVEX_Vpshldvq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002222 RID: 8738
		EVEX_Vpshldvq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002223 RID: 8739
		EVEX_Vpshldvq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002224 RID: 8740
		EVEX_Vpshrdvw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002225 RID: 8741
		EVEX_Vpshrdvw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002226 RID: 8742
		EVEX_Vpshrdvw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002227 RID: 8743
		EVEX_Vcvtneps2bf16_xmm_k1z_xmmm128b32,
		// Token: 0x04002228 RID: 8744
		EVEX_Vcvtneps2bf16_xmm_k1z_ymmm256b32,
		// Token: 0x04002229 RID: 8745
		EVEX_Vcvtneps2bf16_ymm_k1z_zmmm512b32,
		// Token: 0x0400222A RID: 8746
		EVEX_Vcvtne2ps2bf16_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400222B RID: 8747
		EVEX_Vcvtne2ps2bf16_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400222C RID: 8748
		EVEX_Vcvtne2ps2bf16_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x0400222D RID: 8749
		EVEX_Vpshrdvd_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400222E RID: 8750
		EVEX_Vpshrdvd_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400222F RID: 8751
		EVEX_Vpshrdvd_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002230 RID: 8752
		EVEX_Vpshrdvq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002231 RID: 8753
		EVEX_Vpshrdvq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002232 RID: 8754
		EVEX_Vpshrdvq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002233 RID: 8755
		EVEX_Vpermi2b_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002234 RID: 8756
		EVEX_Vpermi2b_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002235 RID: 8757
		EVEX_Vpermi2b_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002236 RID: 8758
		EVEX_Vpermi2w_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002237 RID: 8759
		EVEX_Vpermi2w_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002238 RID: 8760
		EVEX_Vpermi2w_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002239 RID: 8761
		EVEX_Vpermi2d_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400223A RID: 8762
		EVEX_Vpermi2d_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400223B RID: 8763
		EVEX_Vpermi2d_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x0400223C RID: 8764
		EVEX_Vpermi2q_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400223D RID: 8765
		EVEX_Vpermi2q_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400223E RID: 8766
		EVEX_Vpermi2q_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x0400223F RID: 8767
		EVEX_Vpermi2ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002240 RID: 8768
		EVEX_Vpermi2ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002241 RID: 8769
		EVEX_Vpermi2ps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002242 RID: 8770
		EVEX_Vpermi2pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002243 RID: 8771
		EVEX_Vpermi2pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002244 RID: 8772
		EVEX_Vpermi2pd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002245 RID: 8773
		VEX_Vpbroadcastb_xmm_xmmm8,
		// Token: 0x04002246 RID: 8774
		VEX_Vpbroadcastb_ymm_xmmm8,
		// Token: 0x04002247 RID: 8775
		EVEX_Vpbroadcastb_xmm_k1z_xmmm8,
		// Token: 0x04002248 RID: 8776
		EVEX_Vpbroadcastb_ymm_k1z_xmmm8,
		// Token: 0x04002249 RID: 8777
		EVEX_Vpbroadcastb_zmm_k1z_xmmm8,
		// Token: 0x0400224A RID: 8778
		VEX_Vpbroadcastw_xmm_xmmm16,
		// Token: 0x0400224B RID: 8779
		VEX_Vpbroadcastw_ymm_xmmm16,
		// Token: 0x0400224C RID: 8780
		EVEX_Vpbroadcastw_xmm_k1z_xmmm16,
		// Token: 0x0400224D RID: 8781
		EVEX_Vpbroadcastw_ymm_k1z_xmmm16,
		// Token: 0x0400224E RID: 8782
		EVEX_Vpbroadcastw_zmm_k1z_xmmm16,
		// Token: 0x0400224F RID: 8783
		EVEX_Vpbroadcastb_xmm_k1z_r32,
		// Token: 0x04002250 RID: 8784
		EVEX_Vpbroadcastb_ymm_k1z_r32,
		// Token: 0x04002251 RID: 8785
		EVEX_Vpbroadcastb_zmm_k1z_r32,
		// Token: 0x04002252 RID: 8786
		EVEX_Vpbroadcastw_xmm_k1z_r32,
		// Token: 0x04002253 RID: 8787
		EVEX_Vpbroadcastw_ymm_k1z_r32,
		// Token: 0x04002254 RID: 8788
		EVEX_Vpbroadcastw_zmm_k1z_r32,
		// Token: 0x04002255 RID: 8789
		EVEX_Vpbroadcastd_xmm_k1z_r32,
		// Token: 0x04002256 RID: 8790
		EVEX_Vpbroadcastd_ymm_k1z_r32,
		// Token: 0x04002257 RID: 8791
		EVEX_Vpbroadcastd_zmm_k1z_r32,
		// Token: 0x04002258 RID: 8792
		EVEX_Vpbroadcastq_xmm_k1z_r64,
		// Token: 0x04002259 RID: 8793
		EVEX_Vpbroadcastq_ymm_k1z_r64,
		// Token: 0x0400225A RID: 8794
		EVEX_Vpbroadcastq_zmm_k1z_r64,
		// Token: 0x0400225B RID: 8795
		EVEX_Vpermt2b_xmm_k1z_xmm_xmmm128,
		// Token: 0x0400225C RID: 8796
		EVEX_Vpermt2b_ymm_k1z_ymm_ymmm256,
		// Token: 0x0400225D RID: 8797
		EVEX_Vpermt2b_zmm_k1z_zmm_zmmm512,
		// Token: 0x0400225E RID: 8798
		EVEX_Vpermt2w_xmm_k1z_xmm_xmmm128,
		// Token: 0x0400225F RID: 8799
		EVEX_Vpermt2w_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002260 RID: 8800
		EVEX_Vpermt2w_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002261 RID: 8801
		EVEX_Vpermt2d_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002262 RID: 8802
		EVEX_Vpermt2d_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002263 RID: 8803
		EVEX_Vpermt2d_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x04002264 RID: 8804
		EVEX_Vpermt2q_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002265 RID: 8805
		EVEX_Vpermt2q_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002266 RID: 8806
		EVEX_Vpermt2q_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002267 RID: 8807
		EVEX_Vpermt2ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002268 RID: 8808
		EVEX_Vpermt2ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002269 RID: 8809
		EVEX_Vpermt2ps_zmm_k1z_zmm_zmmm512b32,
		// Token: 0x0400226A RID: 8810
		EVEX_Vpermt2pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400226B RID: 8811
		EVEX_Vpermt2pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400226C RID: 8812
		EVEX_Vpermt2pd_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x0400226D RID: 8813
		Invept_r32_m128,
		// Token: 0x0400226E RID: 8814
		Invept_r64_m128,
		// Token: 0x0400226F RID: 8815
		Invvpid_r32_m128,
		// Token: 0x04002270 RID: 8816
		Invvpid_r64_m128,
		// Token: 0x04002271 RID: 8817
		Invpcid_r32_m128,
		// Token: 0x04002272 RID: 8818
		Invpcid_r64_m128,
		// Token: 0x04002273 RID: 8819
		EVEX_Vpmultishiftqb_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002274 RID: 8820
		EVEX_Vpmultishiftqb_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002275 RID: 8821
		EVEX_Vpmultishiftqb_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002276 RID: 8822
		EVEX_Vexpandps_xmm_k1z_xmmm128,
		// Token: 0x04002277 RID: 8823
		EVEX_Vexpandps_ymm_k1z_ymmm256,
		// Token: 0x04002278 RID: 8824
		EVEX_Vexpandps_zmm_k1z_zmmm512,
		// Token: 0x04002279 RID: 8825
		EVEX_Vexpandpd_xmm_k1z_xmmm128,
		// Token: 0x0400227A RID: 8826
		EVEX_Vexpandpd_ymm_k1z_ymmm256,
		// Token: 0x0400227B RID: 8827
		EVEX_Vexpandpd_zmm_k1z_zmmm512,
		// Token: 0x0400227C RID: 8828
		EVEX_Vpexpandd_xmm_k1z_xmmm128,
		// Token: 0x0400227D RID: 8829
		EVEX_Vpexpandd_ymm_k1z_ymmm256,
		// Token: 0x0400227E RID: 8830
		EVEX_Vpexpandd_zmm_k1z_zmmm512,
		// Token: 0x0400227F RID: 8831
		EVEX_Vpexpandq_xmm_k1z_xmmm128,
		// Token: 0x04002280 RID: 8832
		EVEX_Vpexpandq_ymm_k1z_ymmm256,
		// Token: 0x04002281 RID: 8833
		EVEX_Vpexpandq_zmm_k1z_zmmm512,
		// Token: 0x04002282 RID: 8834
		EVEX_Vcompressps_xmmm128_k1z_xmm,
		// Token: 0x04002283 RID: 8835
		EVEX_Vcompressps_ymmm256_k1z_ymm,
		// Token: 0x04002284 RID: 8836
		EVEX_Vcompressps_zmmm512_k1z_zmm,
		// Token: 0x04002285 RID: 8837
		EVEX_Vcompresspd_xmmm128_k1z_xmm,
		// Token: 0x04002286 RID: 8838
		EVEX_Vcompresspd_ymmm256_k1z_ymm,
		// Token: 0x04002287 RID: 8839
		EVEX_Vcompresspd_zmmm512_k1z_zmm,
		// Token: 0x04002288 RID: 8840
		EVEX_Vpcompressd_xmmm128_k1z_xmm,
		// Token: 0x04002289 RID: 8841
		EVEX_Vpcompressd_ymmm256_k1z_ymm,
		// Token: 0x0400228A RID: 8842
		EVEX_Vpcompressd_zmmm512_k1z_zmm,
		// Token: 0x0400228B RID: 8843
		EVEX_Vpcompressq_xmmm128_k1z_xmm,
		// Token: 0x0400228C RID: 8844
		EVEX_Vpcompressq_ymmm256_k1z_ymm,
		// Token: 0x0400228D RID: 8845
		EVEX_Vpcompressq_zmmm512_k1z_zmm,
		// Token: 0x0400228E RID: 8846
		VEX_Vpmaskmovd_xmm_xmm_m128,
		// Token: 0x0400228F RID: 8847
		VEX_Vpmaskmovd_ymm_ymm_m256,
		// Token: 0x04002290 RID: 8848
		VEX_Vpmaskmovq_xmm_xmm_m128,
		// Token: 0x04002291 RID: 8849
		VEX_Vpmaskmovq_ymm_ymm_m256,
		// Token: 0x04002292 RID: 8850
		EVEX_Vpermb_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002293 RID: 8851
		EVEX_Vpermb_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002294 RID: 8852
		EVEX_Vpermb_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002295 RID: 8853
		EVEX_Vpermw_xmm_k1z_xmm_xmmm128,
		// Token: 0x04002296 RID: 8854
		EVEX_Vpermw_ymm_k1z_ymm_ymmm256,
		// Token: 0x04002297 RID: 8855
		EVEX_Vpermw_zmm_k1z_zmm_zmmm512,
		// Token: 0x04002298 RID: 8856
		VEX_Vpmaskmovd_m128_xmm_xmm,
		// Token: 0x04002299 RID: 8857
		VEX_Vpmaskmovd_m256_ymm_ymm,
		// Token: 0x0400229A RID: 8858
		VEX_Vpmaskmovq_m128_xmm_xmm,
		// Token: 0x0400229B RID: 8859
		VEX_Vpmaskmovq_m256_ymm_ymm,
		// Token: 0x0400229C RID: 8860
		EVEX_Vpshufbitqmb_kr_k1_xmm_xmmm128,
		// Token: 0x0400229D RID: 8861
		EVEX_Vpshufbitqmb_kr_k1_ymm_ymmm256,
		// Token: 0x0400229E RID: 8862
		EVEX_Vpshufbitqmb_kr_k1_zmm_zmmm512,
		// Token: 0x0400229F RID: 8863
		VEX_Vpgatherdd_xmm_vm32x_xmm,
		// Token: 0x040022A0 RID: 8864
		VEX_Vpgatherdd_ymm_vm32y_ymm,
		// Token: 0x040022A1 RID: 8865
		VEX_Vpgatherdq_xmm_vm32x_xmm,
		// Token: 0x040022A2 RID: 8866
		VEX_Vpgatherdq_ymm_vm32x_ymm,
		// Token: 0x040022A3 RID: 8867
		EVEX_Vpgatherdd_xmm_k1_vm32x,
		// Token: 0x040022A4 RID: 8868
		EVEX_Vpgatherdd_ymm_k1_vm32y,
		// Token: 0x040022A5 RID: 8869
		EVEX_Vpgatherdd_zmm_k1_vm32z,
		// Token: 0x040022A6 RID: 8870
		EVEX_Vpgatherdq_xmm_k1_vm32x,
		// Token: 0x040022A7 RID: 8871
		EVEX_Vpgatherdq_ymm_k1_vm32x,
		// Token: 0x040022A8 RID: 8872
		EVEX_Vpgatherdq_zmm_k1_vm32y,
		// Token: 0x040022A9 RID: 8873
		VEX_Vpgatherqd_xmm_vm64x_xmm,
		// Token: 0x040022AA RID: 8874
		VEX_Vpgatherqd_xmm_vm64y_xmm,
		// Token: 0x040022AB RID: 8875
		VEX_Vpgatherqq_xmm_vm64x_xmm,
		// Token: 0x040022AC RID: 8876
		VEX_Vpgatherqq_ymm_vm64y_ymm,
		// Token: 0x040022AD RID: 8877
		EVEX_Vpgatherqd_xmm_k1_vm64x,
		// Token: 0x040022AE RID: 8878
		EVEX_Vpgatherqd_xmm_k1_vm64y,
		// Token: 0x040022AF RID: 8879
		EVEX_Vpgatherqd_ymm_k1_vm64z,
		// Token: 0x040022B0 RID: 8880
		EVEX_Vpgatherqq_xmm_k1_vm64x,
		// Token: 0x040022B1 RID: 8881
		EVEX_Vpgatherqq_ymm_k1_vm64y,
		// Token: 0x040022B2 RID: 8882
		EVEX_Vpgatherqq_zmm_k1_vm64z,
		// Token: 0x040022B3 RID: 8883
		VEX_Vgatherdps_xmm_vm32x_xmm,
		// Token: 0x040022B4 RID: 8884
		VEX_Vgatherdps_ymm_vm32y_ymm,
		// Token: 0x040022B5 RID: 8885
		VEX_Vgatherdpd_xmm_vm32x_xmm,
		// Token: 0x040022B6 RID: 8886
		VEX_Vgatherdpd_ymm_vm32x_ymm,
		// Token: 0x040022B7 RID: 8887
		EVEX_Vgatherdps_xmm_k1_vm32x,
		// Token: 0x040022B8 RID: 8888
		EVEX_Vgatherdps_ymm_k1_vm32y,
		// Token: 0x040022B9 RID: 8889
		EVEX_Vgatherdps_zmm_k1_vm32z,
		// Token: 0x040022BA RID: 8890
		EVEX_Vgatherdpd_xmm_k1_vm32x,
		// Token: 0x040022BB RID: 8891
		EVEX_Vgatherdpd_ymm_k1_vm32x,
		// Token: 0x040022BC RID: 8892
		EVEX_Vgatherdpd_zmm_k1_vm32y,
		// Token: 0x040022BD RID: 8893
		VEX_Vgatherqps_xmm_vm64x_xmm,
		// Token: 0x040022BE RID: 8894
		VEX_Vgatherqps_xmm_vm64y_xmm,
		// Token: 0x040022BF RID: 8895
		VEX_Vgatherqpd_xmm_vm64x_xmm,
		// Token: 0x040022C0 RID: 8896
		VEX_Vgatherqpd_ymm_vm64y_ymm,
		// Token: 0x040022C1 RID: 8897
		EVEX_Vgatherqps_xmm_k1_vm64x,
		// Token: 0x040022C2 RID: 8898
		EVEX_Vgatherqps_xmm_k1_vm64y,
		// Token: 0x040022C3 RID: 8899
		EVEX_Vgatherqps_ymm_k1_vm64z,
		// Token: 0x040022C4 RID: 8900
		EVEX_Vgatherqpd_xmm_k1_vm64x,
		// Token: 0x040022C5 RID: 8901
		EVEX_Vgatherqpd_ymm_k1_vm64y,
		// Token: 0x040022C6 RID: 8902
		EVEX_Vgatherqpd_zmm_k1_vm64z,
		// Token: 0x040022C7 RID: 8903
		VEX_Vfmaddsub132ps_xmm_xmm_xmmm128,
		// Token: 0x040022C8 RID: 8904
		VEX_Vfmaddsub132ps_ymm_ymm_ymmm256,
		// Token: 0x040022C9 RID: 8905
		VEX_Vfmaddsub132pd_xmm_xmm_xmmm128,
		// Token: 0x040022CA RID: 8906
		VEX_Vfmaddsub132pd_ymm_ymm_ymmm256,
		// Token: 0x040022CB RID: 8907
		EVEX_Vfmaddsub132ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040022CC RID: 8908
		EVEX_Vfmaddsub132ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040022CD RID: 8909
		EVEX_Vfmaddsub132ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x040022CE RID: 8910
		EVEX_Vfmaddsub132pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040022CF RID: 8911
		EVEX_Vfmaddsub132pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040022D0 RID: 8912
		EVEX_Vfmaddsub132pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x040022D1 RID: 8913
		VEX_Vfmsubadd132ps_xmm_xmm_xmmm128,
		// Token: 0x040022D2 RID: 8914
		VEX_Vfmsubadd132ps_ymm_ymm_ymmm256,
		// Token: 0x040022D3 RID: 8915
		VEX_Vfmsubadd132pd_xmm_xmm_xmmm128,
		// Token: 0x040022D4 RID: 8916
		VEX_Vfmsubadd132pd_ymm_ymm_ymmm256,
		// Token: 0x040022D5 RID: 8917
		EVEX_Vfmsubadd132ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040022D6 RID: 8918
		EVEX_Vfmsubadd132ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040022D7 RID: 8919
		EVEX_Vfmsubadd132ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x040022D8 RID: 8920
		EVEX_Vfmsubadd132pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040022D9 RID: 8921
		EVEX_Vfmsubadd132pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040022DA RID: 8922
		EVEX_Vfmsubadd132pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x040022DB RID: 8923
		VEX_Vfmadd132ps_xmm_xmm_xmmm128,
		// Token: 0x040022DC RID: 8924
		VEX_Vfmadd132ps_ymm_ymm_ymmm256,
		// Token: 0x040022DD RID: 8925
		VEX_Vfmadd132pd_xmm_xmm_xmmm128,
		// Token: 0x040022DE RID: 8926
		VEX_Vfmadd132pd_ymm_ymm_ymmm256,
		// Token: 0x040022DF RID: 8927
		EVEX_Vfmadd132ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040022E0 RID: 8928
		EVEX_Vfmadd132ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040022E1 RID: 8929
		EVEX_Vfmadd132ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x040022E2 RID: 8930
		EVEX_Vfmadd132pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040022E3 RID: 8931
		EVEX_Vfmadd132pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040022E4 RID: 8932
		EVEX_Vfmadd132pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x040022E5 RID: 8933
		VEX_Vfmadd132ss_xmm_xmm_xmmm32,
		// Token: 0x040022E6 RID: 8934
		VEX_Vfmadd132sd_xmm_xmm_xmmm64,
		// Token: 0x040022E7 RID: 8935
		EVEX_Vfmadd132ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x040022E8 RID: 8936
		EVEX_Vfmadd132sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x040022E9 RID: 8937
		VEX_Vfmsub132ps_xmm_xmm_xmmm128,
		// Token: 0x040022EA RID: 8938
		VEX_Vfmsub132ps_ymm_ymm_ymmm256,
		// Token: 0x040022EB RID: 8939
		VEX_Vfmsub132pd_xmm_xmm_xmmm128,
		// Token: 0x040022EC RID: 8940
		VEX_Vfmsub132pd_ymm_ymm_ymmm256,
		// Token: 0x040022ED RID: 8941
		EVEX_Vfmsub132ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040022EE RID: 8942
		EVEX_Vfmsub132ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040022EF RID: 8943
		EVEX_Vfmsub132ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x040022F0 RID: 8944
		EVEX_Vfmsub132pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040022F1 RID: 8945
		EVEX_Vfmsub132pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040022F2 RID: 8946
		EVEX_Vfmsub132pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x040022F3 RID: 8947
		EVEX_V4fmaddps_zmm_k1z_zmmp3_m128,
		// Token: 0x040022F4 RID: 8948
		VEX_Vfmsub132ss_xmm_xmm_xmmm32,
		// Token: 0x040022F5 RID: 8949
		VEX_Vfmsub132sd_xmm_xmm_xmmm64,
		// Token: 0x040022F6 RID: 8950
		EVEX_Vfmsub132ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x040022F7 RID: 8951
		EVEX_Vfmsub132sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x040022F8 RID: 8952
		EVEX_V4fmaddss_xmm_k1z_xmmp3_m128,
		// Token: 0x040022F9 RID: 8953
		VEX_Vfnmadd132ps_xmm_xmm_xmmm128,
		// Token: 0x040022FA RID: 8954
		VEX_Vfnmadd132ps_ymm_ymm_ymmm256,
		// Token: 0x040022FB RID: 8955
		VEX_Vfnmadd132pd_xmm_xmm_xmmm128,
		// Token: 0x040022FC RID: 8956
		VEX_Vfnmadd132pd_ymm_ymm_ymmm256,
		// Token: 0x040022FD RID: 8957
		EVEX_Vfnmadd132ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040022FE RID: 8958
		EVEX_Vfnmadd132ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040022FF RID: 8959
		EVEX_Vfnmadd132ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002300 RID: 8960
		EVEX_Vfnmadd132pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002301 RID: 8961
		EVEX_Vfnmadd132pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002302 RID: 8962
		EVEX_Vfnmadd132pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04002303 RID: 8963
		VEX_Vfnmadd132ss_xmm_xmm_xmmm32,
		// Token: 0x04002304 RID: 8964
		VEX_Vfnmadd132sd_xmm_xmm_xmmm64,
		// Token: 0x04002305 RID: 8965
		EVEX_Vfnmadd132ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04002306 RID: 8966
		EVEX_Vfnmadd132sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x04002307 RID: 8967
		VEX_Vfnmsub132ps_xmm_xmm_xmmm128,
		// Token: 0x04002308 RID: 8968
		VEX_Vfnmsub132ps_ymm_ymm_ymmm256,
		// Token: 0x04002309 RID: 8969
		VEX_Vfnmsub132pd_xmm_xmm_xmmm128,
		// Token: 0x0400230A RID: 8970
		VEX_Vfnmsub132pd_ymm_ymm_ymmm256,
		// Token: 0x0400230B RID: 8971
		EVEX_Vfnmsub132ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400230C RID: 8972
		EVEX_Vfnmsub132ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400230D RID: 8973
		EVEX_Vfnmsub132ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x0400230E RID: 8974
		EVEX_Vfnmsub132pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400230F RID: 8975
		EVEX_Vfnmsub132pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002310 RID: 8976
		EVEX_Vfnmsub132pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04002311 RID: 8977
		VEX_Vfnmsub132ss_xmm_xmm_xmmm32,
		// Token: 0x04002312 RID: 8978
		VEX_Vfnmsub132sd_xmm_xmm_xmmm64,
		// Token: 0x04002313 RID: 8979
		EVEX_Vfnmsub132ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04002314 RID: 8980
		EVEX_Vfnmsub132sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x04002315 RID: 8981
		EVEX_Vpscatterdd_vm32x_k1_xmm,
		// Token: 0x04002316 RID: 8982
		EVEX_Vpscatterdd_vm32y_k1_ymm,
		// Token: 0x04002317 RID: 8983
		EVEX_Vpscatterdd_vm32z_k1_zmm,
		// Token: 0x04002318 RID: 8984
		EVEX_Vpscatterdq_vm32x_k1_xmm,
		// Token: 0x04002319 RID: 8985
		EVEX_Vpscatterdq_vm32x_k1_ymm,
		// Token: 0x0400231A RID: 8986
		EVEX_Vpscatterdq_vm32y_k1_zmm,
		// Token: 0x0400231B RID: 8987
		EVEX_Vpscatterqd_vm64x_k1_xmm,
		// Token: 0x0400231C RID: 8988
		EVEX_Vpscatterqd_vm64y_k1_xmm,
		// Token: 0x0400231D RID: 8989
		EVEX_Vpscatterqd_vm64z_k1_ymm,
		// Token: 0x0400231E RID: 8990
		EVEX_Vpscatterqq_vm64x_k1_xmm,
		// Token: 0x0400231F RID: 8991
		EVEX_Vpscatterqq_vm64y_k1_ymm,
		// Token: 0x04002320 RID: 8992
		EVEX_Vpscatterqq_vm64z_k1_zmm,
		// Token: 0x04002321 RID: 8993
		EVEX_Vscatterdps_vm32x_k1_xmm,
		// Token: 0x04002322 RID: 8994
		EVEX_Vscatterdps_vm32y_k1_ymm,
		// Token: 0x04002323 RID: 8995
		EVEX_Vscatterdps_vm32z_k1_zmm,
		// Token: 0x04002324 RID: 8996
		EVEX_Vscatterdpd_vm32x_k1_xmm,
		// Token: 0x04002325 RID: 8997
		EVEX_Vscatterdpd_vm32x_k1_ymm,
		// Token: 0x04002326 RID: 8998
		EVEX_Vscatterdpd_vm32y_k1_zmm,
		// Token: 0x04002327 RID: 8999
		EVEX_Vscatterqps_vm64x_k1_xmm,
		// Token: 0x04002328 RID: 9000
		EVEX_Vscatterqps_vm64y_k1_xmm,
		// Token: 0x04002329 RID: 9001
		EVEX_Vscatterqps_vm64z_k1_ymm,
		// Token: 0x0400232A RID: 9002
		EVEX_Vscatterqpd_vm64x_k1_xmm,
		// Token: 0x0400232B RID: 9003
		EVEX_Vscatterqpd_vm64y_k1_ymm,
		// Token: 0x0400232C RID: 9004
		EVEX_Vscatterqpd_vm64z_k1_zmm,
		// Token: 0x0400232D RID: 9005
		VEX_Vfmaddsub213ps_xmm_xmm_xmmm128,
		// Token: 0x0400232E RID: 9006
		VEX_Vfmaddsub213ps_ymm_ymm_ymmm256,
		// Token: 0x0400232F RID: 9007
		VEX_Vfmaddsub213pd_xmm_xmm_xmmm128,
		// Token: 0x04002330 RID: 9008
		VEX_Vfmaddsub213pd_ymm_ymm_ymmm256,
		// Token: 0x04002331 RID: 9009
		EVEX_Vfmaddsub213ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002332 RID: 9010
		EVEX_Vfmaddsub213ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002333 RID: 9011
		EVEX_Vfmaddsub213ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002334 RID: 9012
		EVEX_Vfmaddsub213pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002335 RID: 9013
		EVEX_Vfmaddsub213pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002336 RID: 9014
		EVEX_Vfmaddsub213pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04002337 RID: 9015
		VEX_Vfmsubadd213ps_xmm_xmm_xmmm128,
		// Token: 0x04002338 RID: 9016
		VEX_Vfmsubadd213ps_ymm_ymm_ymmm256,
		// Token: 0x04002339 RID: 9017
		VEX_Vfmsubadd213pd_xmm_xmm_xmmm128,
		// Token: 0x0400233A RID: 9018
		VEX_Vfmsubadd213pd_ymm_ymm_ymmm256,
		// Token: 0x0400233B RID: 9019
		EVEX_Vfmsubadd213ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400233C RID: 9020
		EVEX_Vfmsubadd213ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400233D RID: 9021
		EVEX_Vfmsubadd213ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x0400233E RID: 9022
		EVEX_Vfmsubadd213pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400233F RID: 9023
		EVEX_Vfmsubadd213pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002340 RID: 9024
		EVEX_Vfmsubadd213pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04002341 RID: 9025
		VEX_Vfmadd213ps_xmm_xmm_xmmm128,
		// Token: 0x04002342 RID: 9026
		VEX_Vfmadd213ps_ymm_ymm_ymmm256,
		// Token: 0x04002343 RID: 9027
		VEX_Vfmadd213pd_xmm_xmm_xmmm128,
		// Token: 0x04002344 RID: 9028
		VEX_Vfmadd213pd_ymm_ymm_ymmm256,
		// Token: 0x04002345 RID: 9029
		EVEX_Vfmadd213ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002346 RID: 9030
		EVEX_Vfmadd213ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002347 RID: 9031
		EVEX_Vfmadd213ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002348 RID: 9032
		EVEX_Vfmadd213pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002349 RID: 9033
		EVEX_Vfmadd213pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400234A RID: 9034
		EVEX_Vfmadd213pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x0400234B RID: 9035
		VEX_Vfmadd213ss_xmm_xmm_xmmm32,
		// Token: 0x0400234C RID: 9036
		VEX_Vfmadd213sd_xmm_xmm_xmmm64,
		// Token: 0x0400234D RID: 9037
		EVEX_Vfmadd213ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x0400234E RID: 9038
		EVEX_Vfmadd213sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x0400234F RID: 9039
		VEX_Vfmsub213ps_xmm_xmm_xmmm128,
		// Token: 0x04002350 RID: 9040
		VEX_Vfmsub213ps_ymm_ymm_ymmm256,
		// Token: 0x04002351 RID: 9041
		VEX_Vfmsub213pd_xmm_xmm_xmmm128,
		// Token: 0x04002352 RID: 9042
		VEX_Vfmsub213pd_ymm_ymm_ymmm256,
		// Token: 0x04002353 RID: 9043
		EVEX_Vfmsub213ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002354 RID: 9044
		EVEX_Vfmsub213ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002355 RID: 9045
		EVEX_Vfmsub213ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002356 RID: 9046
		EVEX_Vfmsub213pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002357 RID: 9047
		EVEX_Vfmsub213pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002358 RID: 9048
		EVEX_Vfmsub213pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04002359 RID: 9049
		EVEX_V4fnmaddps_zmm_k1z_zmmp3_m128,
		// Token: 0x0400235A RID: 9050
		VEX_Vfmsub213ss_xmm_xmm_xmmm32,
		// Token: 0x0400235B RID: 9051
		VEX_Vfmsub213sd_xmm_xmm_xmmm64,
		// Token: 0x0400235C RID: 9052
		EVEX_Vfmsub213ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x0400235D RID: 9053
		EVEX_Vfmsub213sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x0400235E RID: 9054
		EVEX_V4fnmaddss_xmm_k1z_xmmp3_m128,
		// Token: 0x0400235F RID: 9055
		VEX_Vfnmadd213ps_xmm_xmm_xmmm128,
		// Token: 0x04002360 RID: 9056
		VEX_Vfnmadd213ps_ymm_ymm_ymmm256,
		// Token: 0x04002361 RID: 9057
		VEX_Vfnmadd213pd_xmm_xmm_xmmm128,
		// Token: 0x04002362 RID: 9058
		VEX_Vfnmadd213pd_ymm_ymm_ymmm256,
		// Token: 0x04002363 RID: 9059
		EVEX_Vfnmadd213ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002364 RID: 9060
		EVEX_Vfnmadd213ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002365 RID: 9061
		EVEX_Vfnmadd213ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002366 RID: 9062
		EVEX_Vfnmadd213pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002367 RID: 9063
		EVEX_Vfnmadd213pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002368 RID: 9064
		EVEX_Vfnmadd213pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04002369 RID: 9065
		VEX_Vfnmadd213ss_xmm_xmm_xmmm32,
		// Token: 0x0400236A RID: 9066
		VEX_Vfnmadd213sd_xmm_xmm_xmmm64,
		// Token: 0x0400236B RID: 9067
		EVEX_Vfnmadd213ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x0400236C RID: 9068
		EVEX_Vfnmadd213sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x0400236D RID: 9069
		VEX_Vfnmsub213ps_xmm_xmm_xmmm128,
		// Token: 0x0400236E RID: 9070
		VEX_Vfnmsub213ps_ymm_ymm_ymmm256,
		// Token: 0x0400236F RID: 9071
		VEX_Vfnmsub213pd_xmm_xmm_xmmm128,
		// Token: 0x04002370 RID: 9072
		VEX_Vfnmsub213pd_ymm_ymm_ymmm256,
		// Token: 0x04002371 RID: 9073
		EVEX_Vfnmsub213ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002372 RID: 9074
		EVEX_Vfnmsub213ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002373 RID: 9075
		EVEX_Vfnmsub213ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002374 RID: 9076
		EVEX_Vfnmsub213pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002375 RID: 9077
		EVEX_Vfnmsub213pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002376 RID: 9078
		EVEX_Vfnmsub213pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04002377 RID: 9079
		VEX_Vfnmsub213ss_xmm_xmm_xmmm32,
		// Token: 0x04002378 RID: 9080
		VEX_Vfnmsub213sd_xmm_xmm_xmmm64,
		// Token: 0x04002379 RID: 9081
		EVEX_Vfnmsub213ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x0400237A RID: 9082
		EVEX_Vfnmsub213sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x0400237B RID: 9083
		EVEX_Vpmadd52luq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400237C RID: 9084
		EVEX_Vpmadd52luq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400237D RID: 9085
		EVEX_Vpmadd52luq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x0400237E RID: 9086
		EVEX_Vpmadd52huq_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400237F RID: 9087
		EVEX_Vpmadd52huq_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002380 RID: 9088
		EVEX_Vpmadd52huq_zmm_k1z_zmm_zmmm512b64,
		// Token: 0x04002381 RID: 9089
		VEX_Vfmaddsub231ps_xmm_xmm_xmmm128,
		// Token: 0x04002382 RID: 9090
		VEX_Vfmaddsub231ps_ymm_ymm_ymmm256,
		// Token: 0x04002383 RID: 9091
		VEX_Vfmaddsub231pd_xmm_xmm_xmmm128,
		// Token: 0x04002384 RID: 9092
		VEX_Vfmaddsub231pd_ymm_ymm_ymmm256,
		// Token: 0x04002385 RID: 9093
		EVEX_Vfmaddsub231ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002386 RID: 9094
		EVEX_Vfmaddsub231ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002387 RID: 9095
		EVEX_Vfmaddsub231ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002388 RID: 9096
		EVEX_Vfmaddsub231pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002389 RID: 9097
		EVEX_Vfmaddsub231pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400238A RID: 9098
		EVEX_Vfmaddsub231pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x0400238B RID: 9099
		VEX_Vfmsubadd231ps_xmm_xmm_xmmm128,
		// Token: 0x0400238C RID: 9100
		VEX_Vfmsubadd231ps_ymm_ymm_ymmm256,
		// Token: 0x0400238D RID: 9101
		VEX_Vfmsubadd231pd_xmm_xmm_xmmm128,
		// Token: 0x0400238E RID: 9102
		VEX_Vfmsubadd231pd_ymm_ymm_ymmm256,
		// Token: 0x0400238F RID: 9103
		EVEX_Vfmsubadd231ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002390 RID: 9104
		EVEX_Vfmsubadd231ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002391 RID: 9105
		EVEX_Vfmsubadd231ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002392 RID: 9106
		EVEX_Vfmsubadd231pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x04002393 RID: 9107
		EVEX_Vfmsubadd231pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x04002394 RID: 9108
		EVEX_Vfmsubadd231pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x04002395 RID: 9109
		VEX_Vfmadd231ps_xmm_xmm_xmmm128,
		// Token: 0x04002396 RID: 9110
		VEX_Vfmadd231ps_ymm_ymm_ymmm256,
		// Token: 0x04002397 RID: 9111
		VEX_Vfmadd231pd_xmm_xmm_xmmm128,
		// Token: 0x04002398 RID: 9112
		VEX_Vfmadd231pd_ymm_ymm_ymmm256,
		// Token: 0x04002399 RID: 9113
		EVEX_Vfmadd231ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400239A RID: 9114
		EVEX_Vfmadd231ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400239B RID: 9115
		EVEX_Vfmadd231ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x0400239C RID: 9116
		EVEX_Vfmadd231pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x0400239D RID: 9117
		EVEX_Vfmadd231pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x0400239E RID: 9118
		EVEX_Vfmadd231pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x0400239F RID: 9119
		VEX_Vfmadd231ss_xmm_xmm_xmmm32,
		// Token: 0x040023A0 RID: 9120
		VEX_Vfmadd231sd_xmm_xmm_xmmm64,
		// Token: 0x040023A1 RID: 9121
		EVEX_Vfmadd231ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x040023A2 RID: 9122
		EVEX_Vfmadd231sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x040023A3 RID: 9123
		VEX_Vfmsub231ps_xmm_xmm_xmmm128,
		// Token: 0x040023A4 RID: 9124
		VEX_Vfmsub231ps_ymm_ymm_ymmm256,
		// Token: 0x040023A5 RID: 9125
		VEX_Vfmsub231pd_xmm_xmm_xmmm128,
		// Token: 0x040023A6 RID: 9126
		VEX_Vfmsub231pd_ymm_ymm_ymmm256,
		// Token: 0x040023A7 RID: 9127
		EVEX_Vfmsub231ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040023A8 RID: 9128
		EVEX_Vfmsub231ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040023A9 RID: 9129
		EVEX_Vfmsub231ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x040023AA RID: 9130
		EVEX_Vfmsub231pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040023AB RID: 9131
		EVEX_Vfmsub231pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040023AC RID: 9132
		EVEX_Vfmsub231pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x040023AD RID: 9133
		VEX_Vfmsub231ss_xmm_xmm_xmmm32,
		// Token: 0x040023AE RID: 9134
		VEX_Vfmsub231sd_xmm_xmm_xmmm64,
		// Token: 0x040023AF RID: 9135
		EVEX_Vfmsub231ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x040023B0 RID: 9136
		EVEX_Vfmsub231sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x040023B1 RID: 9137
		VEX_Vfnmadd231ps_xmm_xmm_xmmm128,
		// Token: 0x040023B2 RID: 9138
		VEX_Vfnmadd231ps_ymm_ymm_ymmm256,
		// Token: 0x040023B3 RID: 9139
		VEX_Vfnmadd231pd_xmm_xmm_xmmm128,
		// Token: 0x040023B4 RID: 9140
		VEX_Vfnmadd231pd_ymm_ymm_ymmm256,
		// Token: 0x040023B5 RID: 9141
		EVEX_Vfnmadd231ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040023B6 RID: 9142
		EVEX_Vfnmadd231ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040023B7 RID: 9143
		EVEX_Vfnmadd231ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x040023B8 RID: 9144
		EVEX_Vfnmadd231pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040023B9 RID: 9145
		EVEX_Vfnmadd231pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040023BA RID: 9146
		EVEX_Vfnmadd231pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x040023BB RID: 9147
		VEX_Vfnmadd231ss_xmm_xmm_xmmm32,
		// Token: 0x040023BC RID: 9148
		VEX_Vfnmadd231sd_xmm_xmm_xmmm64,
		// Token: 0x040023BD RID: 9149
		EVEX_Vfnmadd231ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x040023BE RID: 9150
		EVEX_Vfnmadd231sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x040023BF RID: 9151
		VEX_Vfnmsub231ps_xmm_xmm_xmmm128,
		// Token: 0x040023C0 RID: 9152
		VEX_Vfnmsub231ps_ymm_ymm_ymmm256,
		// Token: 0x040023C1 RID: 9153
		VEX_Vfnmsub231pd_xmm_xmm_xmmm128,
		// Token: 0x040023C2 RID: 9154
		VEX_Vfnmsub231pd_ymm_ymm_ymmm256,
		// Token: 0x040023C3 RID: 9155
		EVEX_Vfnmsub231ps_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x040023C4 RID: 9156
		EVEX_Vfnmsub231ps_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x040023C5 RID: 9157
		EVEX_Vfnmsub231ps_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x040023C6 RID: 9158
		EVEX_Vfnmsub231pd_xmm_k1z_xmm_xmmm128b64,
		// Token: 0x040023C7 RID: 9159
		EVEX_Vfnmsub231pd_ymm_k1z_ymm_ymmm256b64,
		// Token: 0x040023C8 RID: 9160
		EVEX_Vfnmsub231pd_zmm_k1z_zmm_zmmm512b64_er,
		// Token: 0x040023C9 RID: 9161
		VEX_Vfnmsub231ss_xmm_xmm_xmmm32,
		// Token: 0x040023CA RID: 9162
		VEX_Vfnmsub231sd_xmm_xmm_xmmm64,
		// Token: 0x040023CB RID: 9163
		EVEX_Vfnmsub231ss_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x040023CC RID: 9164
		EVEX_Vfnmsub231sd_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x040023CD RID: 9165
		EVEX_Vpconflictd_xmm_k1z_xmmm128b32,
		// Token: 0x040023CE RID: 9166
		EVEX_Vpconflictd_ymm_k1z_ymmm256b32,
		// Token: 0x040023CF RID: 9167
		EVEX_Vpconflictd_zmm_k1z_zmmm512b32,
		// Token: 0x040023D0 RID: 9168
		EVEX_Vpconflictq_xmm_k1z_xmmm128b64,
		// Token: 0x040023D1 RID: 9169
		EVEX_Vpconflictq_ymm_k1z_ymmm256b64,
		// Token: 0x040023D2 RID: 9170
		EVEX_Vpconflictq_zmm_k1z_zmmm512b64,
		// Token: 0x040023D3 RID: 9171
		EVEX_Vgatherpf0dps_vm32z_k1,
		// Token: 0x040023D4 RID: 9172
		EVEX_Vgatherpf0dpd_vm32y_k1,
		// Token: 0x040023D5 RID: 9173
		EVEX_Vgatherpf1dps_vm32z_k1,
		// Token: 0x040023D6 RID: 9174
		EVEX_Vgatherpf1dpd_vm32y_k1,
		// Token: 0x040023D7 RID: 9175
		EVEX_Vscatterpf0dps_vm32z_k1,
		// Token: 0x040023D8 RID: 9176
		EVEX_Vscatterpf0dpd_vm32y_k1,
		// Token: 0x040023D9 RID: 9177
		EVEX_Vscatterpf1dps_vm32z_k1,
		// Token: 0x040023DA RID: 9178
		EVEX_Vscatterpf1dpd_vm32y_k1,
		// Token: 0x040023DB RID: 9179
		EVEX_Vgatherpf0qps_vm64z_k1,
		// Token: 0x040023DC RID: 9180
		EVEX_Vgatherpf0qpd_vm64z_k1,
		// Token: 0x040023DD RID: 9181
		EVEX_Vgatherpf1qps_vm64z_k1,
		// Token: 0x040023DE RID: 9182
		EVEX_Vgatherpf1qpd_vm64z_k1,
		// Token: 0x040023DF RID: 9183
		EVEX_Vscatterpf0qps_vm64z_k1,
		// Token: 0x040023E0 RID: 9184
		EVEX_Vscatterpf0qpd_vm64z_k1,
		// Token: 0x040023E1 RID: 9185
		EVEX_Vscatterpf1qps_vm64z_k1,
		// Token: 0x040023E2 RID: 9186
		EVEX_Vscatterpf1qpd_vm64z_k1,
		// Token: 0x040023E3 RID: 9187
		Sha1nexte_xmm_xmmm128,
		// Token: 0x040023E4 RID: 9188
		EVEX_Vexp2ps_zmm_k1z_zmmm512b32_sae,
		// Token: 0x040023E5 RID: 9189
		EVEX_Vexp2pd_zmm_k1z_zmmm512b64_sae,
		// Token: 0x040023E6 RID: 9190
		Sha1msg1_xmm_xmmm128,
		// Token: 0x040023E7 RID: 9191
		Sha1msg2_xmm_xmmm128,
		// Token: 0x040023E8 RID: 9192
		EVEX_Vrcp28ps_zmm_k1z_zmmm512b32_sae,
		// Token: 0x040023E9 RID: 9193
		EVEX_Vrcp28pd_zmm_k1z_zmmm512b64_sae,
		// Token: 0x040023EA RID: 9194
		Sha256rnds2_xmm_xmmm128,
		// Token: 0x040023EB RID: 9195
		EVEX_Vrcp28ss_xmm_k1z_xmm_xmmm32_sae,
		// Token: 0x040023EC RID: 9196
		EVEX_Vrcp28sd_xmm_k1z_xmm_xmmm64_sae,
		// Token: 0x040023ED RID: 9197
		Sha256msg1_xmm_xmmm128,
		// Token: 0x040023EE RID: 9198
		EVEX_Vrsqrt28ps_zmm_k1z_zmmm512b32_sae,
		// Token: 0x040023EF RID: 9199
		EVEX_Vrsqrt28pd_zmm_k1z_zmmm512b64_sae,
		// Token: 0x040023F0 RID: 9200
		Sha256msg2_xmm_xmmm128,
		// Token: 0x040023F1 RID: 9201
		EVEX_Vrsqrt28ss_xmm_k1z_xmm_xmmm32_sae,
		// Token: 0x040023F2 RID: 9202
		EVEX_Vrsqrt28sd_xmm_k1z_xmm_xmmm64_sae,
		// Token: 0x040023F3 RID: 9203
		Gf2p8mulb_xmm_xmmm128,
		// Token: 0x040023F4 RID: 9204
		VEX_Vgf2p8mulb_xmm_xmm_xmmm128,
		// Token: 0x040023F5 RID: 9205
		VEX_Vgf2p8mulb_ymm_ymm_ymmm256,
		// Token: 0x040023F6 RID: 9206
		EVEX_Vgf2p8mulb_xmm_k1z_xmm_xmmm128,
		// Token: 0x040023F7 RID: 9207
		EVEX_Vgf2p8mulb_ymm_k1z_ymm_ymmm256,
		// Token: 0x040023F8 RID: 9208
		EVEX_Vgf2p8mulb_zmm_k1z_zmm_zmmm512,
		// Token: 0x040023F9 RID: 9209
		Aesimc_xmm_xmmm128,
		// Token: 0x040023FA RID: 9210
		VEX_Vaesimc_xmm_xmmm128,
		// Token: 0x040023FB RID: 9211
		Aesenc_xmm_xmmm128,
		// Token: 0x040023FC RID: 9212
		VEX_Vaesenc_xmm_xmm_xmmm128,
		// Token: 0x040023FD RID: 9213
		VEX_Vaesenc_ymm_ymm_ymmm256,
		// Token: 0x040023FE RID: 9214
		EVEX_Vaesenc_xmm_xmm_xmmm128,
		// Token: 0x040023FF RID: 9215
		EVEX_Vaesenc_ymm_ymm_ymmm256,
		// Token: 0x04002400 RID: 9216
		EVEX_Vaesenc_zmm_zmm_zmmm512,
		// Token: 0x04002401 RID: 9217
		Aesenclast_xmm_xmmm128,
		// Token: 0x04002402 RID: 9218
		VEX_Vaesenclast_xmm_xmm_xmmm128,
		// Token: 0x04002403 RID: 9219
		VEX_Vaesenclast_ymm_ymm_ymmm256,
		// Token: 0x04002404 RID: 9220
		EVEX_Vaesenclast_xmm_xmm_xmmm128,
		// Token: 0x04002405 RID: 9221
		EVEX_Vaesenclast_ymm_ymm_ymmm256,
		// Token: 0x04002406 RID: 9222
		EVEX_Vaesenclast_zmm_zmm_zmmm512,
		// Token: 0x04002407 RID: 9223
		Aesdec_xmm_xmmm128,
		// Token: 0x04002408 RID: 9224
		VEX_Vaesdec_xmm_xmm_xmmm128,
		// Token: 0x04002409 RID: 9225
		VEX_Vaesdec_ymm_ymm_ymmm256,
		// Token: 0x0400240A RID: 9226
		EVEX_Vaesdec_xmm_xmm_xmmm128,
		// Token: 0x0400240B RID: 9227
		EVEX_Vaesdec_ymm_ymm_ymmm256,
		// Token: 0x0400240C RID: 9228
		EVEX_Vaesdec_zmm_zmm_zmmm512,
		// Token: 0x0400240D RID: 9229
		Aesdeclast_xmm_xmmm128,
		// Token: 0x0400240E RID: 9230
		VEX_Vaesdeclast_xmm_xmm_xmmm128,
		// Token: 0x0400240F RID: 9231
		VEX_Vaesdeclast_ymm_ymm_ymmm256,
		// Token: 0x04002410 RID: 9232
		EVEX_Vaesdeclast_xmm_xmm_xmmm128,
		// Token: 0x04002411 RID: 9233
		EVEX_Vaesdeclast_ymm_ymm_ymmm256,
		// Token: 0x04002412 RID: 9234
		EVEX_Vaesdeclast_zmm_zmm_zmmm512,
		// Token: 0x04002413 RID: 9235
		Movbe_r16_m16,
		// Token: 0x04002414 RID: 9236
		Movbe_r32_m32,
		// Token: 0x04002415 RID: 9237
		Movbe_r64_m64,
		// Token: 0x04002416 RID: 9238
		Crc32_r32_rm8,
		// Token: 0x04002417 RID: 9239
		Crc32_r64_rm8,
		// Token: 0x04002418 RID: 9240
		Movbe_m16_r16,
		// Token: 0x04002419 RID: 9241
		Movbe_m32_r32,
		// Token: 0x0400241A RID: 9242
		Movbe_m64_r64,
		// Token: 0x0400241B RID: 9243
		Crc32_r32_rm16,
		// Token: 0x0400241C RID: 9244
		Crc32_r32_rm32,
		// Token: 0x0400241D RID: 9245
		Crc32_r64_rm64,
		// Token: 0x0400241E RID: 9246
		VEX_Andn_r32_r32_rm32,
		// Token: 0x0400241F RID: 9247
		VEX_Andn_r64_r64_rm64,
		// Token: 0x04002420 RID: 9248
		VEX_Blsr_r32_rm32,
		// Token: 0x04002421 RID: 9249
		VEX_Blsr_r64_rm64,
		// Token: 0x04002422 RID: 9250
		VEX_Blsmsk_r32_rm32,
		// Token: 0x04002423 RID: 9251
		VEX_Blsmsk_r64_rm64,
		// Token: 0x04002424 RID: 9252
		VEX_Blsi_r32_rm32,
		// Token: 0x04002425 RID: 9253
		VEX_Blsi_r64_rm64,
		// Token: 0x04002426 RID: 9254
		VEX_Bzhi_r32_rm32_r32,
		// Token: 0x04002427 RID: 9255
		VEX_Bzhi_r64_rm64_r64,
		// Token: 0x04002428 RID: 9256
		Wrussd_m32_r32,
		// Token: 0x04002429 RID: 9257
		Wrussq_m64_r64,
		// Token: 0x0400242A RID: 9258
		VEX_Pext_r32_r32_rm32,
		// Token: 0x0400242B RID: 9259
		VEX_Pext_r64_r64_rm64,
		// Token: 0x0400242C RID: 9260
		VEX_Pdep_r32_r32_rm32,
		// Token: 0x0400242D RID: 9261
		VEX_Pdep_r64_r64_rm64,
		// Token: 0x0400242E RID: 9262
		Wrssd_m32_r32,
		// Token: 0x0400242F RID: 9263
		Wrssq_m64_r64,
		// Token: 0x04002430 RID: 9264
		Adcx_r32_rm32,
		// Token: 0x04002431 RID: 9265
		Adcx_r64_rm64,
		// Token: 0x04002432 RID: 9266
		Adox_r32_rm32,
		// Token: 0x04002433 RID: 9267
		Adox_r64_rm64,
		// Token: 0x04002434 RID: 9268
		VEX_Mulx_r32_r32_rm32,
		// Token: 0x04002435 RID: 9269
		VEX_Mulx_r64_r64_rm64,
		// Token: 0x04002436 RID: 9270
		VEX_Bextr_r32_rm32_r32,
		// Token: 0x04002437 RID: 9271
		VEX_Bextr_r64_rm64_r64,
		// Token: 0x04002438 RID: 9272
		VEX_Shlx_r32_rm32_r32,
		// Token: 0x04002439 RID: 9273
		VEX_Shlx_r64_rm64_r64,
		// Token: 0x0400243A RID: 9274
		VEX_Sarx_r32_rm32_r32,
		// Token: 0x0400243B RID: 9275
		VEX_Sarx_r64_rm64_r64,
		// Token: 0x0400243C RID: 9276
		VEX_Shrx_r32_rm32_r32,
		// Token: 0x0400243D RID: 9277
		VEX_Shrx_r64_rm64_r64,
		// Token: 0x0400243E RID: 9278
		Movdir64b_r16_m512,
		// Token: 0x0400243F RID: 9279
		Movdir64b_r32_m512,
		// Token: 0x04002440 RID: 9280
		Movdir64b_r64_m512,
		// Token: 0x04002441 RID: 9281
		Enqcmds_r16_m512,
		// Token: 0x04002442 RID: 9282
		Enqcmds_r32_m512,
		// Token: 0x04002443 RID: 9283
		Enqcmds_r64_m512,
		// Token: 0x04002444 RID: 9284
		Enqcmd_r16_m512,
		// Token: 0x04002445 RID: 9285
		Enqcmd_r32_m512,
		// Token: 0x04002446 RID: 9286
		Enqcmd_r64_m512,
		// Token: 0x04002447 RID: 9287
		Movdiri_m32_r32,
		// Token: 0x04002448 RID: 9288
		Movdiri_m64_r64,
		// Token: 0x04002449 RID: 9289
		VEX_Vpermq_ymm_ymmm256_imm8,
		// Token: 0x0400244A RID: 9290
		EVEX_Vpermq_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x0400244B RID: 9291
		EVEX_Vpermq_zmm_k1z_zmmm512b64_imm8,
		// Token: 0x0400244C RID: 9292
		VEX_Vpermpd_ymm_ymmm256_imm8,
		// Token: 0x0400244D RID: 9293
		EVEX_Vpermpd_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x0400244E RID: 9294
		EVEX_Vpermpd_zmm_k1z_zmmm512b64_imm8,
		// Token: 0x0400244F RID: 9295
		VEX_Vpblendd_xmm_xmm_xmmm128_imm8,
		// Token: 0x04002450 RID: 9296
		VEX_Vpblendd_ymm_ymm_ymmm256_imm8,
		// Token: 0x04002451 RID: 9297
		EVEX_Valignd_xmm_k1z_xmm_xmmm128b32_imm8,
		// Token: 0x04002452 RID: 9298
		EVEX_Valignd_ymm_k1z_ymm_ymmm256b32_imm8,
		// Token: 0x04002453 RID: 9299
		EVEX_Valignd_zmm_k1z_zmm_zmmm512b32_imm8,
		// Token: 0x04002454 RID: 9300
		EVEX_Valignq_xmm_k1z_xmm_xmmm128b64_imm8,
		// Token: 0x04002455 RID: 9301
		EVEX_Valignq_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x04002456 RID: 9302
		EVEX_Valignq_zmm_k1z_zmm_zmmm512b64_imm8,
		// Token: 0x04002457 RID: 9303
		VEX_Vpermilps_xmm_xmmm128_imm8,
		// Token: 0x04002458 RID: 9304
		VEX_Vpermilps_ymm_ymmm256_imm8,
		// Token: 0x04002459 RID: 9305
		EVEX_Vpermilps_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x0400245A RID: 9306
		EVEX_Vpermilps_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x0400245B RID: 9307
		EVEX_Vpermilps_zmm_k1z_zmmm512b32_imm8,
		// Token: 0x0400245C RID: 9308
		VEX_Vpermilpd_xmm_xmmm128_imm8,
		// Token: 0x0400245D RID: 9309
		VEX_Vpermilpd_ymm_ymmm256_imm8,
		// Token: 0x0400245E RID: 9310
		EVEX_Vpermilpd_xmm_k1z_xmmm128b64_imm8,
		// Token: 0x0400245F RID: 9311
		EVEX_Vpermilpd_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x04002460 RID: 9312
		EVEX_Vpermilpd_zmm_k1z_zmmm512b64_imm8,
		// Token: 0x04002461 RID: 9313
		VEX_Vperm2f128_ymm_ymm_ymmm256_imm8,
		// Token: 0x04002462 RID: 9314
		Roundps_xmm_xmmm128_imm8,
		// Token: 0x04002463 RID: 9315
		VEX_Vroundps_xmm_xmmm128_imm8,
		// Token: 0x04002464 RID: 9316
		VEX_Vroundps_ymm_ymmm256_imm8,
		// Token: 0x04002465 RID: 9317
		EVEX_Vrndscaleps_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x04002466 RID: 9318
		EVEX_Vrndscaleps_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x04002467 RID: 9319
		EVEX_Vrndscaleps_zmm_k1z_zmmm512b32_imm8_sae,
		// Token: 0x04002468 RID: 9320
		Roundpd_xmm_xmmm128_imm8,
		// Token: 0x04002469 RID: 9321
		VEX_Vroundpd_xmm_xmmm128_imm8,
		// Token: 0x0400246A RID: 9322
		VEX_Vroundpd_ymm_ymmm256_imm8,
		// Token: 0x0400246B RID: 9323
		EVEX_Vrndscalepd_xmm_k1z_xmmm128b64_imm8,
		// Token: 0x0400246C RID: 9324
		EVEX_Vrndscalepd_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x0400246D RID: 9325
		EVEX_Vrndscalepd_zmm_k1z_zmmm512b64_imm8_sae,
		// Token: 0x0400246E RID: 9326
		Roundss_xmm_xmmm32_imm8,
		// Token: 0x0400246F RID: 9327
		VEX_Vroundss_xmm_xmm_xmmm32_imm8,
		// Token: 0x04002470 RID: 9328
		EVEX_Vrndscaless_xmm_k1z_xmm_xmmm32_imm8_sae,
		// Token: 0x04002471 RID: 9329
		Roundsd_xmm_xmmm64_imm8,
		// Token: 0x04002472 RID: 9330
		VEX_Vroundsd_xmm_xmm_xmmm64_imm8,
		// Token: 0x04002473 RID: 9331
		EVEX_Vrndscalesd_xmm_k1z_xmm_xmmm64_imm8_sae,
		// Token: 0x04002474 RID: 9332
		Blendps_xmm_xmmm128_imm8,
		// Token: 0x04002475 RID: 9333
		VEX_Vblendps_xmm_xmm_xmmm128_imm8,
		// Token: 0x04002476 RID: 9334
		VEX_Vblendps_ymm_ymm_ymmm256_imm8,
		// Token: 0x04002477 RID: 9335
		Blendpd_xmm_xmmm128_imm8,
		// Token: 0x04002478 RID: 9336
		VEX_Vblendpd_xmm_xmm_xmmm128_imm8,
		// Token: 0x04002479 RID: 9337
		VEX_Vblendpd_ymm_ymm_ymmm256_imm8,
		// Token: 0x0400247A RID: 9338
		Pblendw_xmm_xmmm128_imm8,
		// Token: 0x0400247B RID: 9339
		VEX_Vpblendw_xmm_xmm_xmmm128_imm8,
		// Token: 0x0400247C RID: 9340
		VEX_Vpblendw_ymm_ymm_ymmm256_imm8,
		// Token: 0x0400247D RID: 9341
		Palignr_mm_mmm64_imm8,
		// Token: 0x0400247E RID: 9342
		Palignr_xmm_xmmm128_imm8,
		// Token: 0x0400247F RID: 9343
		VEX_Vpalignr_xmm_xmm_xmmm128_imm8,
		// Token: 0x04002480 RID: 9344
		VEX_Vpalignr_ymm_ymm_ymmm256_imm8,
		// Token: 0x04002481 RID: 9345
		EVEX_Vpalignr_xmm_k1z_xmm_xmmm128_imm8,
		// Token: 0x04002482 RID: 9346
		EVEX_Vpalignr_ymm_k1z_ymm_ymmm256_imm8,
		// Token: 0x04002483 RID: 9347
		EVEX_Vpalignr_zmm_k1z_zmm_zmmm512_imm8,
		// Token: 0x04002484 RID: 9348
		Pextrb_r32m8_xmm_imm8,
		// Token: 0x04002485 RID: 9349
		Pextrb_r64m8_xmm_imm8,
		// Token: 0x04002486 RID: 9350
		VEX_Vpextrb_r32m8_xmm_imm8,
		// Token: 0x04002487 RID: 9351
		VEX_Vpextrb_r64m8_xmm_imm8,
		// Token: 0x04002488 RID: 9352
		EVEX_Vpextrb_r32m8_xmm_imm8,
		// Token: 0x04002489 RID: 9353
		EVEX_Vpextrb_r64m8_xmm_imm8,
		// Token: 0x0400248A RID: 9354
		Pextrw_r32m16_xmm_imm8,
		// Token: 0x0400248B RID: 9355
		Pextrw_r64m16_xmm_imm8,
		// Token: 0x0400248C RID: 9356
		VEX_Vpextrw_r32m16_xmm_imm8,
		// Token: 0x0400248D RID: 9357
		VEX_Vpextrw_r64m16_xmm_imm8,
		// Token: 0x0400248E RID: 9358
		EVEX_Vpextrw_r32m16_xmm_imm8,
		// Token: 0x0400248F RID: 9359
		EVEX_Vpextrw_r64m16_xmm_imm8,
		// Token: 0x04002490 RID: 9360
		Pextrd_rm32_xmm_imm8,
		// Token: 0x04002491 RID: 9361
		Pextrq_rm64_xmm_imm8,
		// Token: 0x04002492 RID: 9362
		VEX_Vpextrd_rm32_xmm_imm8,
		// Token: 0x04002493 RID: 9363
		VEX_Vpextrq_rm64_xmm_imm8,
		// Token: 0x04002494 RID: 9364
		EVEX_Vpextrd_rm32_xmm_imm8,
		// Token: 0x04002495 RID: 9365
		EVEX_Vpextrq_rm64_xmm_imm8,
		// Token: 0x04002496 RID: 9366
		Extractps_rm32_xmm_imm8,
		// Token: 0x04002497 RID: 9367
		Extractps_r64m32_xmm_imm8,
		// Token: 0x04002498 RID: 9368
		VEX_Vextractps_rm32_xmm_imm8,
		// Token: 0x04002499 RID: 9369
		VEX_Vextractps_r64m32_xmm_imm8,
		// Token: 0x0400249A RID: 9370
		EVEX_Vextractps_rm32_xmm_imm8,
		// Token: 0x0400249B RID: 9371
		EVEX_Vextractps_r64m32_xmm_imm8,
		// Token: 0x0400249C RID: 9372
		VEX_Vinsertf128_ymm_ymm_xmmm128_imm8,
		// Token: 0x0400249D RID: 9373
		EVEX_Vinsertf32x4_ymm_k1z_ymm_xmmm128_imm8,
		// Token: 0x0400249E RID: 9374
		EVEX_Vinsertf32x4_zmm_k1z_zmm_xmmm128_imm8,
		// Token: 0x0400249F RID: 9375
		EVEX_Vinsertf64x2_ymm_k1z_ymm_xmmm128_imm8,
		// Token: 0x040024A0 RID: 9376
		EVEX_Vinsertf64x2_zmm_k1z_zmm_xmmm128_imm8,
		// Token: 0x040024A1 RID: 9377
		VEX_Vextractf128_xmmm128_ymm_imm8,
		// Token: 0x040024A2 RID: 9378
		EVEX_Vextractf32x4_xmmm128_k1z_ymm_imm8,
		// Token: 0x040024A3 RID: 9379
		EVEX_Vextractf32x4_xmmm128_k1z_zmm_imm8,
		// Token: 0x040024A4 RID: 9380
		EVEX_Vextractf64x2_xmmm128_k1z_ymm_imm8,
		// Token: 0x040024A5 RID: 9381
		EVEX_Vextractf64x2_xmmm128_k1z_zmm_imm8,
		// Token: 0x040024A6 RID: 9382
		EVEX_Vinsertf32x8_zmm_k1z_zmm_ymmm256_imm8,
		// Token: 0x040024A7 RID: 9383
		EVEX_Vinsertf64x4_zmm_k1z_zmm_ymmm256_imm8,
		// Token: 0x040024A8 RID: 9384
		EVEX_Vextractf32x8_ymmm256_k1z_zmm_imm8,
		// Token: 0x040024A9 RID: 9385
		EVEX_Vextractf64x4_ymmm256_k1z_zmm_imm8,
		// Token: 0x040024AA RID: 9386
		VEX_Vcvtps2ph_xmmm64_xmm_imm8,
		// Token: 0x040024AB RID: 9387
		VEX_Vcvtps2ph_xmmm128_ymm_imm8,
		// Token: 0x040024AC RID: 9388
		EVEX_Vcvtps2ph_xmmm64_k1z_xmm_imm8,
		// Token: 0x040024AD RID: 9389
		EVEX_Vcvtps2ph_xmmm128_k1z_ymm_imm8,
		// Token: 0x040024AE RID: 9390
		EVEX_Vcvtps2ph_ymmm256_k1z_zmm_imm8_sae,
		// Token: 0x040024AF RID: 9391
		EVEX_Vpcmpud_kr_k1_xmm_xmmm128b32_imm8,
		// Token: 0x040024B0 RID: 9392
		EVEX_Vpcmpud_kr_k1_ymm_ymmm256b32_imm8,
		// Token: 0x040024B1 RID: 9393
		EVEX_Vpcmpud_kr_k1_zmm_zmmm512b32_imm8,
		// Token: 0x040024B2 RID: 9394
		EVEX_Vpcmpuq_kr_k1_xmm_xmmm128b64_imm8,
		// Token: 0x040024B3 RID: 9395
		EVEX_Vpcmpuq_kr_k1_ymm_ymmm256b64_imm8,
		// Token: 0x040024B4 RID: 9396
		EVEX_Vpcmpuq_kr_k1_zmm_zmmm512b64_imm8,
		// Token: 0x040024B5 RID: 9397
		EVEX_Vpcmpd_kr_k1_xmm_xmmm128b32_imm8,
		// Token: 0x040024B6 RID: 9398
		EVEX_Vpcmpd_kr_k1_ymm_ymmm256b32_imm8,
		// Token: 0x040024B7 RID: 9399
		EVEX_Vpcmpd_kr_k1_zmm_zmmm512b32_imm8,
		// Token: 0x040024B8 RID: 9400
		EVEX_Vpcmpq_kr_k1_xmm_xmmm128b64_imm8,
		// Token: 0x040024B9 RID: 9401
		EVEX_Vpcmpq_kr_k1_ymm_ymmm256b64_imm8,
		// Token: 0x040024BA RID: 9402
		EVEX_Vpcmpq_kr_k1_zmm_zmmm512b64_imm8,
		// Token: 0x040024BB RID: 9403
		Pinsrb_xmm_r32m8_imm8,
		// Token: 0x040024BC RID: 9404
		Pinsrb_xmm_r64m8_imm8,
		// Token: 0x040024BD RID: 9405
		VEX_Vpinsrb_xmm_xmm_r32m8_imm8,
		// Token: 0x040024BE RID: 9406
		VEX_Vpinsrb_xmm_xmm_r64m8_imm8,
		// Token: 0x040024BF RID: 9407
		EVEX_Vpinsrb_xmm_xmm_r32m8_imm8,
		// Token: 0x040024C0 RID: 9408
		EVEX_Vpinsrb_xmm_xmm_r64m8_imm8,
		// Token: 0x040024C1 RID: 9409
		Insertps_xmm_xmmm32_imm8,
		// Token: 0x040024C2 RID: 9410
		VEX_Vinsertps_xmm_xmm_xmmm32_imm8,
		// Token: 0x040024C3 RID: 9411
		EVEX_Vinsertps_xmm_xmm_xmmm32_imm8,
		// Token: 0x040024C4 RID: 9412
		Pinsrd_xmm_rm32_imm8,
		// Token: 0x040024C5 RID: 9413
		Pinsrq_xmm_rm64_imm8,
		// Token: 0x040024C6 RID: 9414
		VEX_Vpinsrd_xmm_xmm_rm32_imm8,
		// Token: 0x040024C7 RID: 9415
		VEX_Vpinsrq_xmm_xmm_rm64_imm8,
		// Token: 0x040024C8 RID: 9416
		EVEX_Vpinsrd_xmm_xmm_rm32_imm8,
		// Token: 0x040024C9 RID: 9417
		EVEX_Vpinsrq_xmm_xmm_rm64_imm8,
		// Token: 0x040024CA RID: 9418
		EVEX_Vshuff32x4_ymm_k1z_ymm_ymmm256b32_imm8,
		// Token: 0x040024CB RID: 9419
		EVEX_Vshuff32x4_zmm_k1z_zmm_zmmm512b32_imm8,
		// Token: 0x040024CC RID: 9420
		EVEX_Vshuff64x2_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x040024CD RID: 9421
		EVEX_Vshuff64x2_zmm_k1z_zmm_zmmm512b64_imm8,
		// Token: 0x040024CE RID: 9422
		EVEX_Vpternlogd_xmm_k1z_xmm_xmmm128b32_imm8,
		// Token: 0x040024CF RID: 9423
		EVEX_Vpternlogd_ymm_k1z_ymm_ymmm256b32_imm8,
		// Token: 0x040024D0 RID: 9424
		EVEX_Vpternlogd_zmm_k1z_zmm_zmmm512b32_imm8,
		// Token: 0x040024D1 RID: 9425
		EVEX_Vpternlogq_xmm_k1z_xmm_xmmm128b64_imm8,
		// Token: 0x040024D2 RID: 9426
		EVEX_Vpternlogq_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x040024D3 RID: 9427
		EVEX_Vpternlogq_zmm_k1z_zmm_zmmm512b64_imm8,
		// Token: 0x040024D4 RID: 9428
		EVEX_Vgetmantps_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x040024D5 RID: 9429
		EVEX_Vgetmantps_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x040024D6 RID: 9430
		EVEX_Vgetmantps_zmm_k1z_zmmm512b32_imm8_sae,
		// Token: 0x040024D7 RID: 9431
		EVEX_Vgetmantpd_xmm_k1z_xmmm128b64_imm8,
		// Token: 0x040024D8 RID: 9432
		EVEX_Vgetmantpd_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x040024D9 RID: 9433
		EVEX_Vgetmantpd_zmm_k1z_zmmm512b64_imm8_sae,
		// Token: 0x040024DA RID: 9434
		EVEX_Vgetmantss_xmm_k1z_xmm_xmmm32_imm8_sae,
		// Token: 0x040024DB RID: 9435
		EVEX_Vgetmantsd_xmm_k1z_xmm_xmmm64_imm8_sae,
		// Token: 0x040024DC RID: 9436
		VEX_Kshiftrb_kr_kr_imm8,
		// Token: 0x040024DD RID: 9437
		VEX_Kshiftrw_kr_kr_imm8,
		// Token: 0x040024DE RID: 9438
		VEX_Kshiftrd_kr_kr_imm8,
		// Token: 0x040024DF RID: 9439
		VEX_Kshiftrq_kr_kr_imm8,
		// Token: 0x040024E0 RID: 9440
		VEX_Kshiftlb_kr_kr_imm8,
		// Token: 0x040024E1 RID: 9441
		VEX_Kshiftlw_kr_kr_imm8,
		// Token: 0x040024E2 RID: 9442
		VEX_Kshiftld_kr_kr_imm8,
		// Token: 0x040024E3 RID: 9443
		VEX_Kshiftlq_kr_kr_imm8,
		// Token: 0x040024E4 RID: 9444
		VEX_Vinserti128_ymm_ymm_xmmm128_imm8,
		// Token: 0x040024E5 RID: 9445
		EVEX_Vinserti32x4_ymm_k1z_ymm_xmmm128_imm8,
		// Token: 0x040024E6 RID: 9446
		EVEX_Vinserti32x4_zmm_k1z_zmm_xmmm128_imm8,
		// Token: 0x040024E7 RID: 9447
		EVEX_Vinserti64x2_ymm_k1z_ymm_xmmm128_imm8,
		// Token: 0x040024E8 RID: 9448
		EVEX_Vinserti64x2_zmm_k1z_zmm_xmmm128_imm8,
		// Token: 0x040024E9 RID: 9449
		VEX_Vextracti128_xmmm128_ymm_imm8,
		// Token: 0x040024EA RID: 9450
		EVEX_Vextracti32x4_xmmm128_k1z_ymm_imm8,
		// Token: 0x040024EB RID: 9451
		EVEX_Vextracti32x4_xmmm128_k1z_zmm_imm8,
		// Token: 0x040024EC RID: 9452
		EVEX_Vextracti64x2_xmmm128_k1z_ymm_imm8,
		// Token: 0x040024ED RID: 9453
		EVEX_Vextracti64x2_xmmm128_k1z_zmm_imm8,
		// Token: 0x040024EE RID: 9454
		EVEX_Vinserti32x8_zmm_k1z_zmm_ymmm256_imm8,
		// Token: 0x040024EF RID: 9455
		EVEX_Vinserti64x4_zmm_k1z_zmm_ymmm256_imm8,
		// Token: 0x040024F0 RID: 9456
		EVEX_Vextracti32x8_ymmm256_k1z_zmm_imm8,
		// Token: 0x040024F1 RID: 9457
		EVEX_Vextracti64x4_ymmm256_k1z_zmm_imm8,
		// Token: 0x040024F2 RID: 9458
		EVEX_Vpcmpub_kr_k1_xmm_xmmm128_imm8,
		// Token: 0x040024F3 RID: 9459
		EVEX_Vpcmpub_kr_k1_ymm_ymmm256_imm8,
		// Token: 0x040024F4 RID: 9460
		EVEX_Vpcmpub_kr_k1_zmm_zmmm512_imm8,
		// Token: 0x040024F5 RID: 9461
		EVEX_Vpcmpuw_kr_k1_xmm_xmmm128_imm8,
		// Token: 0x040024F6 RID: 9462
		EVEX_Vpcmpuw_kr_k1_ymm_ymmm256_imm8,
		// Token: 0x040024F7 RID: 9463
		EVEX_Vpcmpuw_kr_k1_zmm_zmmm512_imm8,
		// Token: 0x040024F8 RID: 9464
		EVEX_Vpcmpb_kr_k1_xmm_xmmm128_imm8,
		// Token: 0x040024F9 RID: 9465
		EVEX_Vpcmpb_kr_k1_ymm_ymmm256_imm8,
		// Token: 0x040024FA RID: 9466
		EVEX_Vpcmpb_kr_k1_zmm_zmmm512_imm8,
		// Token: 0x040024FB RID: 9467
		EVEX_Vpcmpw_kr_k1_xmm_xmmm128_imm8,
		// Token: 0x040024FC RID: 9468
		EVEX_Vpcmpw_kr_k1_ymm_ymmm256_imm8,
		// Token: 0x040024FD RID: 9469
		EVEX_Vpcmpw_kr_k1_zmm_zmmm512_imm8,
		// Token: 0x040024FE RID: 9470
		Dpps_xmm_xmmm128_imm8,
		// Token: 0x040024FF RID: 9471
		VEX_Vdpps_xmm_xmm_xmmm128_imm8,
		// Token: 0x04002500 RID: 9472
		VEX_Vdpps_ymm_ymm_ymmm256_imm8,
		// Token: 0x04002501 RID: 9473
		Dppd_xmm_xmmm128_imm8,
		// Token: 0x04002502 RID: 9474
		VEX_Vdppd_xmm_xmm_xmmm128_imm8,
		// Token: 0x04002503 RID: 9475
		Mpsadbw_xmm_xmmm128_imm8,
		// Token: 0x04002504 RID: 9476
		VEX_Vmpsadbw_xmm_xmm_xmmm128_imm8,
		// Token: 0x04002505 RID: 9477
		VEX_Vmpsadbw_ymm_ymm_ymmm256_imm8,
		// Token: 0x04002506 RID: 9478
		EVEX_Vdbpsadbw_xmm_k1z_xmm_xmmm128_imm8,
		// Token: 0x04002507 RID: 9479
		EVEX_Vdbpsadbw_ymm_k1z_ymm_ymmm256_imm8,
		// Token: 0x04002508 RID: 9480
		EVEX_Vdbpsadbw_zmm_k1z_zmm_zmmm512_imm8,
		// Token: 0x04002509 RID: 9481
		EVEX_Vshufi32x4_ymm_k1z_ymm_ymmm256b32_imm8,
		// Token: 0x0400250A RID: 9482
		EVEX_Vshufi32x4_zmm_k1z_zmm_zmmm512b32_imm8,
		// Token: 0x0400250B RID: 9483
		EVEX_Vshufi64x2_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x0400250C RID: 9484
		EVEX_Vshufi64x2_zmm_k1z_zmm_zmmm512b64_imm8,
		// Token: 0x0400250D RID: 9485
		Pclmulqdq_xmm_xmmm128_imm8,
		// Token: 0x0400250E RID: 9486
		VEX_Vpclmulqdq_xmm_xmm_xmmm128_imm8,
		// Token: 0x0400250F RID: 9487
		VEX_Vpclmulqdq_ymm_ymm_ymmm256_imm8,
		// Token: 0x04002510 RID: 9488
		EVEX_Vpclmulqdq_xmm_xmm_xmmm128_imm8,
		// Token: 0x04002511 RID: 9489
		EVEX_Vpclmulqdq_ymm_ymm_ymmm256_imm8,
		// Token: 0x04002512 RID: 9490
		EVEX_Vpclmulqdq_zmm_zmm_zmmm512_imm8,
		// Token: 0x04002513 RID: 9491
		VEX_Vperm2i128_ymm_ymm_ymmm256_imm8,
		// Token: 0x04002514 RID: 9492
		VEX_Vpermil2ps_xmm_xmm_xmmm128_xmm_imm4,
		// Token: 0x04002515 RID: 9493
		VEX_Vpermil2ps_ymm_ymm_ymmm256_ymm_imm4,
		// Token: 0x04002516 RID: 9494
		VEX_Vpermil2ps_xmm_xmm_xmm_xmmm128_imm4,
		// Token: 0x04002517 RID: 9495
		VEX_Vpermil2ps_ymm_ymm_ymm_ymmm256_imm4,
		// Token: 0x04002518 RID: 9496
		VEX_Vpermil2pd_xmm_xmm_xmmm128_xmm_imm4,
		// Token: 0x04002519 RID: 9497
		VEX_Vpermil2pd_ymm_ymm_ymmm256_ymm_imm4,
		// Token: 0x0400251A RID: 9498
		VEX_Vpermil2pd_xmm_xmm_xmm_xmmm128_imm4,
		// Token: 0x0400251B RID: 9499
		VEX_Vpermil2pd_ymm_ymm_ymm_ymmm256_imm4,
		// Token: 0x0400251C RID: 9500
		VEX_Vblendvps_xmm_xmm_xmmm128_xmm,
		// Token: 0x0400251D RID: 9501
		VEX_Vblendvps_ymm_ymm_ymmm256_ymm,
		// Token: 0x0400251E RID: 9502
		VEX_Vblendvpd_xmm_xmm_xmmm128_xmm,
		// Token: 0x0400251F RID: 9503
		VEX_Vblendvpd_ymm_ymm_ymmm256_ymm,
		// Token: 0x04002520 RID: 9504
		VEX_Vpblendvb_xmm_xmm_xmmm128_xmm,
		// Token: 0x04002521 RID: 9505
		VEX_Vpblendvb_ymm_ymm_ymmm256_ymm,
		// Token: 0x04002522 RID: 9506
		EVEX_Vrangeps_xmm_k1z_xmm_xmmm128b32_imm8,
		// Token: 0x04002523 RID: 9507
		EVEX_Vrangeps_ymm_k1z_ymm_ymmm256b32_imm8,
		// Token: 0x04002524 RID: 9508
		EVEX_Vrangeps_zmm_k1z_zmm_zmmm512b32_imm8_sae,
		// Token: 0x04002525 RID: 9509
		EVEX_Vrangepd_xmm_k1z_xmm_xmmm128b64_imm8,
		// Token: 0x04002526 RID: 9510
		EVEX_Vrangepd_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x04002527 RID: 9511
		EVEX_Vrangepd_zmm_k1z_zmm_zmmm512b64_imm8_sae,
		// Token: 0x04002528 RID: 9512
		EVEX_Vrangess_xmm_k1z_xmm_xmmm32_imm8_sae,
		// Token: 0x04002529 RID: 9513
		EVEX_Vrangesd_xmm_k1z_xmm_xmmm64_imm8_sae,
		// Token: 0x0400252A RID: 9514
		EVEX_Vfixupimmps_xmm_k1z_xmm_xmmm128b32_imm8,
		// Token: 0x0400252B RID: 9515
		EVEX_Vfixupimmps_ymm_k1z_ymm_ymmm256b32_imm8,
		// Token: 0x0400252C RID: 9516
		EVEX_Vfixupimmps_zmm_k1z_zmm_zmmm512b32_imm8_sae,
		// Token: 0x0400252D RID: 9517
		EVEX_Vfixupimmpd_xmm_k1z_xmm_xmmm128b64_imm8,
		// Token: 0x0400252E RID: 9518
		EVEX_Vfixupimmpd_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x0400252F RID: 9519
		EVEX_Vfixupimmpd_zmm_k1z_zmm_zmmm512b64_imm8_sae,
		// Token: 0x04002530 RID: 9520
		EVEX_Vfixupimmss_xmm_k1z_xmm_xmmm32_imm8_sae,
		// Token: 0x04002531 RID: 9521
		EVEX_Vfixupimmsd_xmm_k1z_xmm_xmmm64_imm8_sae,
		// Token: 0x04002532 RID: 9522
		EVEX_Vreduceps_xmm_k1z_xmmm128b32_imm8,
		// Token: 0x04002533 RID: 9523
		EVEX_Vreduceps_ymm_k1z_ymmm256b32_imm8,
		// Token: 0x04002534 RID: 9524
		EVEX_Vreduceps_zmm_k1z_zmmm512b32_imm8_sae,
		// Token: 0x04002535 RID: 9525
		EVEX_Vreducepd_xmm_k1z_xmmm128b64_imm8,
		// Token: 0x04002536 RID: 9526
		EVEX_Vreducepd_ymm_k1z_ymmm256b64_imm8,
		// Token: 0x04002537 RID: 9527
		EVEX_Vreducepd_zmm_k1z_zmmm512b64_imm8_sae,
		// Token: 0x04002538 RID: 9528
		EVEX_Vreducess_xmm_k1z_xmm_xmmm32_imm8_sae,
		// Token: 0x04002539 RID: 9529
		EVEX_Vreducesd_xmm_k1z_xmm_xmmm64_imm8_sae,
		// Token: 0x0400253A RID: 9530
		VEX_Vfmaddsubps_xmm_xmm_xmmm128_xmm,
		// Token: 0x0400253B RID: 9531
		VEX_Vfmaddsubps_ymm_ymm_ymmm256_ymm,
		// Token: 0x0400253C RID: 9532
		VEX_Vfmaddsubps_xmm_xmm_xmm_xmmm128,
		// Token: 0x0400253D RID: 9533
		VEX_Vfmaddsubps_ymm_ymm_ymm_ymmm256,
		// Token: 0x0400253E RID: 9534
		VEX_Vfmaddsubpd_xmm_xmm_xmmm128_xmm,
		// Token: 0x0400253F RID: 9535
		VEX_Vfmaddsubpd_ymm_ymm_ymmm256_ymm,
		// Token: 0x04002540 RID: 9536
		VEX_Vfmaddsubpd_xmm_xmm_xmm_xmmm128,
		// Token: 0x04002541 RID: 9537
		VEX_Vfmaddsubpd_ymm_ymm_ymm_ymmm256,
		// Token: 0x04002542 RID: 9538
		VEX_Vfmsubaddps_xmm_xmm_xmmm128_xmm,
		// Token: 0x04002543 RID: 9539
		VEX_Vfmsubaddps_ymm_ymm_ymmm256_ymm,
		// Token: 0x04002544 RID: 9540
		VEX_Vfmsubaddps_xmm_xmm_xmm_xmmm128,
		// Token: 0x04002545 RID: 9541
		VEX_Vfmsubaddps_ymm_ymm_ymm_ymmm256,
		// Token: 0x04002546 RID: 9542
		VEX_Vfmsubaddpd_xmm_xmm_xmmm128_xmm,
		// Token: 0x04002547 RID: 9543
		VEX_Vfmsubaddpd_ymm_ymm_ymmm256_ymm,
		// Token: 0x04002548 RID: 9544
		VEX_Vfmsubaddpd_xmm_xmm_xmm_xmmm128,
		// Token: 0x04002549 RID: 9545
		VEX_Vfmsubaddpd_ymm_ymm_ymm_ymmm256,
		// Token: 0x0400254A RID: 9546
		Pcmpestrm_xmm_xmmm128_imm8,
		// Token: 0x0400254B RID: 9547
		Pcmpestrm64_xmm_xmmm128_imm8,
		// Token: 0x0400254C RID: 9548
		VEX_Vpcmpestrm_xmm_xmmm128_imm8,
		// Token: 0x0400254D RID: 9549
		VEX_Vpcmpestrm64_xmm_xmmm128_imm8,
		// Token: 0x0400254E RID: 9550
		Pcmpestri_xmm_xmmm128_imm8,
		// Token: 0x0400254F RID: 9551
		Pcmpestri64_xmm_xmmm128_imm8,
		// Token: 0x04002550 RID: 9552
		VEX_Vpcmpestri_xmm_xmmm128_imm8,
		// Token: 0x04002551 RID: 9553
		VEX_Vpcmpestri64_xmm_xmmm128_imm8,
		// Token: 0x04002552 RID: 9554
		Pcmpistrm_xmm_xmmm128_imm8,
		// Token: 0x04002553 RID: 9555
		VEX_Vpcmpistrm_xmm_xmmm128_imm8,
		// Token: 0x04002554 RID: 9556
		Pcmpistri_xmm_xmmm128_imm8,
		// Token: 0x04002555 RID: 9557
		VEX_Vpcmpistri_xmm_xmmm128_imm8,
		// Token: 0x04002556 RID: 9558
		EVEX_Vfpclassps_kr_k1_xmmm128b32_imm8,
		// Token: 0x04002557 RID: 9559
		EVEX_Vfpclassps_kr_k1_ymmm256b32_imm8,
		// Token: 0x04002558 RID: 9560
		EVEX_Vfpclassps_kr_k1_zmmm512b32_imm8,
		// Token: 0x04002559 RID: 9561
		EVEX_Vfpclasspd_kr_k1_xmmm128b64_imm8,
		// Token: 0x0400255A RID: 9562
		EVEX_Vfpclasspd_kr_k1_ymmm256b64_imm8,
		// Token: 0x0400255B RID: 9563
		EVEX_Vfpclasspd_kr_k1_zmmm512b64_imm8,
		// Token: 0x0400255C RID: 9564
		EVEX_Vfpclassss_kr_k1_xmmm32_imm8,
		// Token: 0x0400255D RID: 9565
		EVEX_Vfpclasssd_kr_k1_xmmm64_imm8,
		// Token: 0x0400255E RID: 9566
		VEX_Vfmaddps_xmm_xmm_xmmm128_xmm,
		// Token: 0x0400255F RID: 9567
		VEX_Vfmaddps_ymm_ymm_ymmm256_ymm,
		// Token: 0x04002560 RID: 9568
		VEX_Vfmaddps_xmm_xmm_xmm_xmmm128,
		// Token: 0x04002561 RID: 9569
		VEX_Vfmaddps_ymm_ymm_ymm_ymmm256,
		// Token: 0x04002562 RID: 9570
		VEX_Vfmaddpd_xmm_xmm_xmmm128_xmm,
		// Token: 0x04002563 RID: 9571
		VEX_Vfmaddpd_ymm_ymm_ymmm256_ymm,
		// Token: 0x04002564 RID: 9572
		VEX_Vfmaddpd_xmm_xmm_xmm_xmmm128,
		// Token: 0x04002565 RID: 9573
		VEX_Vfmaddpd_ymm_ymm_ymm_ymmm256,
		// Token: 0x04002566 RID: 9574
		VEX_Vfmaddss_xmm_xmm_xmmm32_xmm,
		// Token: 0x04002567 RID: 9575
		VEX_Vfmaddss_xmm_xmm_xmm_xmmm32,
		// Token: 0x04002568 RID: 9576
		VEX_Vfmaddsd_xmm_xmm_xmmm64_xmm,
		// Token: 0x04002569 RID: 9577
		VEX_Vfmaddsd_xmm_xmm_xmm_xmmm64,
		// Token: 0x0400256A RID: 9578
		VEX_Vfmsubps_xmm_xmm_xmmm128_xmm,
		// Token: 0x0400256B RID: 9579
		VEX_Vfmsubps_ymm_ymm_ymmm256_ymm,
		// Token: 0x0400256C RID: 9580
		VEX_Vfmsubps_xmm_xmm_xmm_xmmm128,
		// Token: 0x0400256D RID: 9581
		VEX_Vfmsubps_ymm_ymm_ymm_ymmm256,
		// Token: 0x0400256E RID: 9582
		VEX_Vfmsubpd_xmm_xmm_xmmm128_xmm,
		// Token: 0x0400256F RID: 9583
		VEX_Vfmsubpd_ymm_ymm_ymmm256_ymm,
		// Token: 0x04002570 RID: 9584
		VEX_Vfmsubpd_xmm_xmm_xmm_xmmm128,
		// Token: 0x04002571 RID: 9585
		VEX_Vfmsubpd_ymm_ymm_ymm_ymmm256,
		// Token: 0x04002572 RID: 9586
		VEX_Vfmsubss_xmm_xmm_xmmm32_xmm,
		// Token: 0x04002573 RID: 9587
		VEX_Vfmsubss_xmm_xmm_xmm_xmmm32,
		// Token: 0x04002574 RID: 9588
		VEX_Vfmsubsd_xmm_xmm_xmmm64_xmm,
		// Token: 0x04002575 RID: 9589
		VEX_Vfmsubsd_xmm_xmm_xmm_xmmm64,
		// Token: 0x04002576 RID: 9590
		EVEX_Vpshldw_xmm_k1z_xmm_xmmm128_imm8,
		// Token: 0x04002577 RID: 9591
		EVEX_Vpshldw_ymm_k1z_ymm_ymmm256_imm8,
		// Token: 0x04002578 RID: 9592
		EVEX_Vpshldw_zmm_k1z_zmm_zmmm512_imm8,
		// Token: 0x04002579 RID: 9593
		EVEX_Vpshldd_xmm_k1z_xmm_xmmm128b32_imm8,
		// Token: 0x0400257A RID: 9594
		EVEX_Vpshldd_ymm_k1z_ymm_ymmm256b32_imm8,
		// Token: 0x0400257B RID: 9595
		EVEX_Vpshldd_zmm_k1z_zmm_zmmm512b32_imm8,
		// Token: 0x0400257C RID: 9596
		EVEX_Vpshldq_xmm_k1z_xmm_xmmm128b64_imm8,
		// Token: 0x0400257D RID: 9597
		EVEX_Vpshldq_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x0400257E RID: 9598
		EVEX_Vpshldq_zmm_k1z_zmm_zmmm512b64_imm8,
		// Token: 0x0400257F RID: 9599
		EVEX_Vpshrdw_xmm_k1z_xmm_xmmm128_imm8,
		// Token: 0x04002580 RID: 9600
		EVEX_Vpshrdw_ymm_k1z_ymm_ymmm256_imm8,
		// Token: 0x04002581 RID: 9601
		EVEX_Vpshrdw_zmm_k1z_zmm_zmmm512_imm8,
		// Token: 0x04002582 RID: 9602
		EVEX_Vpshrdd_xmm_k1z_xmm_xmmm128b32_imm8,
		// Token: 0x04002583 RID: 9603
		EVEX_Vpshrdd_ymm_k1z_ymm_ymmm256b32_imm8,
		// Token: 0x04002584 RID: 9604
		EVEX_Vpshrdd_zmm_k1z_zmm_zmmm512b32_imm8,
		// Token: 0x04002585 RID: 9605
		EVEX_Vpshrdq_xmm_k1z_xmm_xmmm128b64_imm8,
		// Token: 0x04002586 RID: 9606
		EVEX_Vpshrdq_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x04002587 RID: 9607
		EVEX_Vpshrdq_zmm_k1z_zmm_zmmm512b64_imm8,
		// Token: 0x04002588 RID: 9608
		VEX_Vfnmaddps_xmm_xmm_xmmm128_xmm,
		// Token: 0x04002589 RID: 9609
		VEX_Vfnmaddps_ymm_ymm_ymmm256_ymm,
		// Token: 0x0400258A RID: 9610
		VEX_Vfnmaddps_xmm_xmm_xmm_xmmm128,
		// Token: 0x0400258B RID: 9611
		VEX_Vfnmaddps_ymm_ymm_ymm_ymmm256,
		// Token: 0x0400258C RID: 9612
		VEX_Vfnmaddpd_xmm_xmm_xmmm128_xmm,
		// Token: 0x0400258D RID: 9613
		VEX_Vfnmaddpd_ymm_ymm_ymmm256_ymm,
		// Token: 0x0400258E RID: 9614
		VEX_Vfnmaddpd_xmm_xmm_xmm_xmmm128,
		// Token: 0x0400258F RID: 9615
		VEX_Vfnmaddpd_ymm_ymm_ymm_ymmm256,
		// Token: 0x04002590 RID: 9616
		VEX_Vfnmaddss_xmm_xmm_xmmm32_xmm,
		// Token: 0x04002591 RID: 9617
		VEX_Vfnmaddss_xmm_xmm_xmm_xmmm32,
		// Token: 0x04002592 RID: 9618
		VEX_Vfnmaddsd_xmm_xmm_xmmm64_xmm,
		// Token: 0x04002593 RID: 9619
		VEX_Vfnmaddsd_xmm_xmm_xmm_xmmm64,
		// Token: 0x04002594 RID: 9620
		VEX_Vfnmsubps_xmm_xmm_xmmm128_xmm,
		// Token: 0x04002595 RID: 9621
		VEX_Vfnmsubps_ymm_ymm_ymmm256_ymm,
		// Token: 0x04002596 RID: 9622
		VEX_Vfnmsubps_xmm_xmm_xmm_xmmm128,
		// Token: 0x04002597 RID: 9623
		VEX_Vfnmsubps_ymm_ymm_ymm_ymmm256,
		// Token: 0x04002598 RID: 9624
		VEX_Vfnmsubpd_xmm_xmm_xmmm128_xmm,
		// Token: 0x04002599 RID: 9625
		VEX_Vfnmsubpd_ymm_ymm_ymmm256_ymm,
		// Token: 0x0400259A RID: 9626
		VEX_Vfnmsubpd_xmm_xmm_xmm_xmmm128,
		// Token: 0x0400259B RID: 9627
		VEX_Vfnmsubpd_ymm_ymm_ymm_ymmm256,
		// Token: 0x0400259C RID: 9628
		VEX_Vfnmsubss_xmm_xmm_xmmm32_xmm,
		// Token: 0x0400259D RID: 9629
		VEX_Vfnmsubss_xmm_xmm_xmm_xmmm32,
		// Token: 0x0400259E RID: 9630
		VEX_Vfnmsubsd_xmm_xmm_xmmm64_xmm,
		// Token: 0x0400259F RID: 9631
		VEX_Vfnmsubsd_xmm_xmm_xmm_xmmm64,
		// Token: 0x040025A0 RID: 9632
		Sha1rnds4_xmm_xmmm128_imm8,
		// Token: 0x040025A1 RID: 9633
		Gf2p8affineqb_xmm_xmmm128_imm8,
		// Token: 0x040025A2 RID: 9634
		VEX_Vgf2p8affineqb_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025A3 RID: 9635
		VEX_Vgf2p8affineqb_ymm_ymm_ymmm256_imm8,
		// Token: 0x040025A4 RID: 9636
		EVEX_Vgf2p8affineqb_xmm_k1z_xmm_xmmm128b64_imm8,
		// Token: 0x040025A5 RID: 9637
		EVEX_Vgf2p8affineqb_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x040025A6 RID: 9638
		EVEX_Vgf2p8affineqb_zmm_k1z_zmm_zmmm512b64_imm8,
		// Token: 0x040025A7 RID: 9639
		Gf2p8affineinvqb_xmm_xmmm128_imm8,
		// Token: 0x040025A8 RID: 9640
		VEX_Vgf2p8affineinvqb_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025A9 RID: 9641
		VEX_Vgf2p8affineinvqb_ymm_ymm_ymmm256_imm8,
		// Token: 0x040025AA RID: 9642
		EVEX_Vgf2p8affineinvqb_xmm_k1z_xmm_xmmm128b64_imm8,
		// Token: 0x040025AB RID: 9643
		EVEX_Vgf2p8affineinvqb_ymm_k1z_ymm_ymmm256b64_imm8,
		// Token: 0x040025AC RID: 9644
		EVEX_Vgf2p8affineinvqb_zmm_k1z_zmm_zmmm512b64_imm8,
		// Token: 0x040025AD RID: 9645
		Aeskeygenassist_xmm_xmmm128_imm8,
		// Token: 0x040025AE RID: 9646
		VEX_Vaeskeygenassist_xmm_xmmm128_imm8,
		// Token: 0x040025AF RID: 9647
		VEX_Rorx_r32_rm32_imm8,
		// Token: 0x040025B0 RID: 9648
		VEX_Rorx_r64_rm64_imm8,
		// Token: 0x040025B1 RID: 9649
		XOP_Vpmacssww_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025B2 RID: 9650
		XOP_Vpmacsswd_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025B3 RID: 9651
		XOP_Vpmacssdql_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025B4 RID: 9652
		XOP_Vpmacssdd_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025B5 RID: 9653
		XOP_Vpmacssdqh_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025B6 RID: 9654
		XOP_Vpmacsww_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025B7 RID: 9655
		XOP_Vpmacswd_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025B8 RID: 9656
		XOP_Vpmacsdql_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025B9 RID: 9657
		XOP_Vpmacsdd_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025BA RID: 9658
		XOP_Vpmacsdqh_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025BB RID: 9659
		XOP_Vpcmov_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025BC RID: 9660
		XOP_Vpcmov_ymm_ymm_ymmm256_ymm,
		// Token: 0x040025BD RID: 9661
		XOP_Vpcmov_xmm_xmm_xmm_xmmm128,
		// Token: 0x040025BE RID: 9662
		XOP_Vpcmov_ymm_ymm_ymm_ymmm256,
		// Token: 0x040025BF RID: 9663
		XOP_Vpperm_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025C0 RID: 9664
		XOP_Vpperm_xmm_xmm_xmm_xmmm128,
		// Token: 0x040025C1 RID: 9665
		XOP_Vpmadcsswd_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025C2 RID: 9666
		XOP_Vpmadcswd_xmm_xmm_xmmm128_xmm,
		// Token: 0x040025C3 RID: 9667
		XOP_Vprotb_xmm_xmmm128_imm8,
		// Token: 0x040025C4 RID: 9668
		XOP_Vprotw_xmm_xmmm128_imm8,
		// Token: 0x040025C5 RID: 9669
		XOP_Vprotd_xmm_xmmm128_imm8,
		// Token: 0x040025C6 RID: 9670
		XOP_Vprotq_xmm_xmmm128_imm8,
		// Token: 0x040025C7 RID: 9671
		XOP_Vpcomb_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025C8 RID: 9672
		XOP_Vpcomw_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025C9 RID: 9673
		XOP_Vpcomd_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025CA RID: 9674
		XOP_Vpcomq_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025CB RID: 9675
		XOP_Vpcomub_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025CC RID: 9676
		XOP_Vpcomuw_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025CD RID: 9677
		XOP_Vpcomud_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025CE RID: 9678
		XOP_Vpcomuq_xmm_xmm_xmmm128_imm8,
		// Token: 0x040025CF RID: 9679
		XOP_Blcfill_r32_rm32,
		// Token: 0x040025D0 RID: 9680
		XOP_Blcfill_r64_rm64,
		// Token: 0x040025D1 RID: 9681
		XOP_Blsfill_r32_rm32,
		// Token: 0x040025D2 RID: 9682
		XOP_Blsfill_r64_rm64,
		// Token: 0x040025D3 RID: 9683
		XOP_Blcs_r32_rm32,
		// Token: 0x040025D4 RID: 9684
		XOP_Blcs_r64_rm64,
		// Token: 0x040025D5 RID: 9685
		XOP_Tzmsk_r32_rm32,
		// Token: 0x040025D6 RID: 9686
		XOP_Tzmsk_r64_rm64,
		// Token: 0x040025D7 RID: 9687
		XOP_Blcic_r32_rm32,
		// Token: 0x040025D8 RID: 9688
		XOP_Blcic_r64_rm64,
		// Token: 0x040025D9 RID: 9689
		XOP_Blsic_r32_rm32,
		// Token: 0x040025DA RID: 9690
		XOP_Blsic_r64_rm64,
		// Token: 0x040025DB RID: 9691
		XOP_T1mskc_r32_rm32,
		// Token: 0x040025DC RID: 9692
		XOP_T1mskc_r64_rm64,
		// Token: 0x040025DD RID: 9693
		XOP_Blcmsk_r32_rm32,
		// Token: 0x040025DE RID: 9694
		XOP_Blcmsk_r64_rm64,
		// Token: 0x040025DF RID: 9695
		XOP_Blci_r32_rm32,
		// Token: 0x040025E0 RID: 9696
		XOP_Blci_r64_rm64,
		// Token: 0x040025E1 RID: 9697
		XOP_Llwpcb_r32,
		// Token: 0x040025E2 RID: 9698
		XOP_Llwpcb_r64,
		// Token: 0x040025E3 RID: 9699
		XOP_Slwpcb_r32,
		// Token: 0x040025E4 RID: 9700
		XOP_Slwpcb_r64,
		// Token: 0x040025E5 RID: 9701
		XOP_Vfrczps_xmm_xmmm128,
		// Token: 0x040025E6 RID: 9702
		XOP_Vfrczps_ymm_ymmm256,
		// Token: 0x040025E7 RID: 9703
		XOP_Vfrczpd_xmm_xmmm128,
		// Token: 0x040025E8 RID: 9704
		XOP_Vfrczpd_ymm_ymmm256,
		// Token: 0x040025E9 RID: 9705
		XOP_Vfrczss_xmm_xmmm32,
		// Token: 0x040025EA RID: 9706
		XOP_Vfrczsd_xmm_xmmm64,
		// Token: 0x040025EB RID: 9707
		XOP_Vprotb_xmm_xmmm128_xmm,
		// Token: 0x040025EC RID: 9708
		XOP_Vprotb_xmm_xmm_xmmm128,
		// Token: 0x040025ED RID: 9709
		XOP_Vprotw_xmm_xmmm128_xmm,
		// Token: 0x040025EE RID: 9710
		XOP_Vprotw_xmm_xmm_xmmm128,
		// Token: 0x040025EF RID: 9711
		XOP_Vprotd_xmm_xmmm128_xmm,
		// Token: 0x040025F0 RID: 9712
		XOP_Vprotd_xmm_xmm_xmmm128,
		// Token: 0x040025F1 RID: 9713
		XOP_Vprotq_xmm_xmmm128_xmm,
		// Token: 0x040025F2 RID: 9714
		XOP_Vprotq_xmm_xmm_xmmm128,
		// Token: 0x040025F3 RID: 9715
		XOP_Vpshlb_xmm_xmmm128_xmm,
		// Token: 0x040025F4 RID: 9716
		XOP_Vpshlb_xmm_xmm_xmmm128,
		// Token: 0x040025F5 RID: 9717
		XOP_Vpshlw_xmm_xmmm128_xmm,
		// Token: 0x040025F6 RID: 9718
		XOP_Vpshlw_xmm_xmm_xmmm128,
		// Token: 0x040025F7 RID: 9719
		XOP_Vpshld_xmm_xmmm128_xmm,
		// Token: 0x040025F8 RID: 9720
		XOP_Vpshld_xmm_xmm_xmmm128,
		// Token: 0x040025F9 RID: 9721
		XOP_Vpshlq_xmm_xmmm128_xmm,
		// Token: 0x040025FA RID: 9722
		XOP_Vpshlq_xmm_xmm_xmmm128,
		// Token: 0x040025FB RID: 9723
		XOP_Vpshab_xmm_xmmm128_xmm,
		// Token: 0x040025FC RID: 9724
		XOP_Vpshab_xmm_xmm_xmmm128,
		// Token: 0x040025FD RID: 9725
		XOP_Vpshaw_xmm_xmmm128_xmm,
		// Token: 0x040025FE RID: 9726
		XOP_Vpshaw_xmm_xmm_xmmm128,
		// Token: 0x040025FF RID: 9727
		XOP_Vpshad_xmm_xmmm128_xmm,
		// Token: 0x04002600 RID: 9728
		XOP_Vpshad_xmm_xmm_xmmm128,
		// Token: 0x04002601 RID: 9729
		XOP_Vpshaq_xmm_xmmm128_xmm,
		// Token: 0x04002602 RID: 9730
		XOP_Vpshaq_xmm_xmm_xmmm128,
		// Token: 0x04002603 RID: 9731
		XOP_Vphaddbw_xmm_xmmm128,
		// Token: 0x04002604 RID: 9732
		XOP_Vphaddbd_xmm_xmmm128,
		// Token: 0x04002605 RID: 9733
		XOP_Vphaddbq_xmm_xmmm128,
		// Token: 0x04002606 RID: 9734
		XOP_Vphaddwd_xmm_xmmm128,
		// Token: 0x04002607 RID: 9735
		XOP_Vphaddwq_xmm_xmmm128,
		// Token: 0x04002608 RID: 9736
		XOP_Vphadddq_xmm_xmmm128,
		// Token: 0x04002609 RID: 9737
		XOP_Vphaddubw_xmm_xmmm128,
		// Token: 0x0400260A RID: 9738
		XOP_Vphaddubd_xmm_xmmm128,
		// Token: 0x0400260B RID: 9739
		XOP_Vphaddubq_xmm_xmmm128,
		// Token: 0x0400260C RID: 9740
		XOP_Vphadduwd_xmm_xmmm128,
		// Token: 0x0400260D RID: 9741
		XOP_Vphadduwq_xmm_xmmm128,
		// Token: 0x0400260E RID: 9742
		XOP_Vphaddudq_xmm_xmmm128,
		// Token: 0x0400260F RID: 9743
		XOP_Vphsubbw_xmm_xmmm128,
		// Token: 0x04002610 RID: 9744
		XOP_Vphsubwd_xmm_xmmm128,
		// Token: 0x04002611 RID: 9745
		XOP_Vphsubdq_xmm_xmmm128,
		// Token: 0x04002612 RID: 9746
		XOP_Bextr_r32_rm32_imm32,
		// Token: 0x04002613 RID: 9747
		XOP_Bextr_r64_rm64_imm32,
		// Token: 0x04002614 RID: 9748
		XOP_Lwpins_r32_rm32_imm32,
		// Token: 0x04002615 RID: 9749
		XOP_Lwpins_r64_rm32_imm32,
		// Token: 0x04002616 RID: 9750
		XOP_Lwpval_r32_rm32_imm32,
		// Token: 0x04002617 RID: 9751
		XOP_Lwpval_r64_rm32_imm32,
		// Token: 0x04002618 RID: 9752
		D3NOW_Pi2fw_mm_mmm64,
		// Token: 0x04002619 RID: 9753
		D3NOW_Pi2fd_mm_mmm64,
		// Token: 0x0400261A RID: 9754
		D3NOW_Pf2iw_mm_mmm64,
		// Token: 0x0400261B RID: 9755
		D3NOW_Pf2id_mm_mmm64,
		// Token: 0x0400261C RID: 9756
		D3NOW_Pfrcpv_mm_mmm64,
		// Token: 0x0400261D RID: 9757
		D3NOW_Pfrsqrtv_mm_mmm64,
		// Token: 0x0400261E RID: 9758
		D3NOW_Pfnacc_mm_mmm64,
		// Token: 0x0400261F RID: 9759
		D3NOW_Pfpnacc_mm_mmm64,
		// Token: 0x04002620 RID: 9760
		D3NOW_Pfcmpge_mm_mmm64,
		// Token: 0x04002621 RID: 9761
		D3NOW_Pfmin_mm_mmm64,
		// Token: 0x04002622 RID: 9762
		D3NOW_Pfrcp_mm_mmm64,
		// Token: 0x04002623 RID: 9763
		D3NOW_Pfrsqrt_mm_mmm64,
		// Token: 0x04002624 RID: 9764
		D3NOW_Pfsub_mm_mmm64,
		// Token: 0x04002625 RID: 9765
		D3NOW_Pfadd_mm_mmm64,
		// Token: 0x04002626 RID: 9766
		D3NOW_Pfcmpgt_mm_mmm64,
		// Token: 0x04002627 RID: 9767
		D3NOW_Pfmax_mm_mmm64,
		// Token: 0x04002628 RID: 9768
		D3NOW_Pfrcpit1_mm_mmm64,
		// Token: 0x04002629 RID: 9769
		D3NOW_Pfrsqit1_mm_mmm64,
		// Token: 0x0400262A RID: 9770
		D3NOW_Pfsubr_mm_mmm64,
		// Token: 0x0400262B RID: 9771
		D3NOW_Pfacc_mm_mmm64,
		// Token: 0x0400262C RID: 9772
		D3NOW_Pfcmpeq_mm_mmm64,
		// Token: 0x0400262D RID: 9773
		D3NOW_Pfmul_mm_mmm64,
		// Token: 0x0400262E RID: 9774
		D3NOW_Pfrcpit2_mm_mmm64,
		// Token: 0x0400262F RID: 9775
		D3NOW_Pmulhrw_mm_mmm64,
		// Token: 0x04002630 RID: 9776
		D3NOW_Pswapd_mm_mmm64,
		// Token: 0x04002631 RID: 9777
		D3NOW_Pavgusb_mm_mmm64,
		// Token: 0x04002632 RID: 9778
		Rmpadjust,
		// Token: 0x04002633 RID: 9779
		Rmpupdate,
		// Token: 0x04002634 RID: 9780
		Psmash,
		// Token: 0x04002635 RID: 9781
		Pvalidatew,
		// Token: 0x04002636 RID: 9782
		Pvalidated,
		// Token: 0x04002637 RID: 9783
		Pvalidateq,
		// Token: 0x04002638 RID: 9784
		Serialize,
		// Token: 0x04002639 RID: 9785
		Xsusldtrk,
		// Token: 0x0400263A RID: 9786
		Xresldtrk,
		// Token: 0x0400263B RID: 9787
		Invlpgbw,
		// Token: 0x0400263C RID: 9788
		Invlpgbd,
		// Token: 0x0400263D RID: 9789
		Invlpgbq,
		// Token: 0x0400263E RID: 9790
		Tlbsync,
		// Token: 0x0400263F RID: 9791
		Prefetchreserved3_m8,
		// Token: 0x04002640 RID: 9792
		Prefetchreserved4_m8,
		// Token: 0x04002641 RID: 9793
		Prefetchreserved5_m8,
		// Token: 0x04002642 RID: 9794
		Prefetchreserved6_m8,
		// Token: 0x04002643 RID: 9795
		Prefetchreserved7_m8,
		// Token: 0x04002644 RID: 9796
		Ud0,
		// Token: 0x04002645 RID: 9797
		Vmgexit,
		// Token: 0x04002646 RID: 9798
		Getsecq,
		// Token: 0x04002647 RID: 9799
		VEX_Ldtilecfg_m512,
		// Token: 0x04002648 RID: 9800
		VEX_Tilerelease,
		// Token: 0x04002649 RID: 9801
		VEX_Sttilecfg_m512,
		// Token: 0x0400264A RID: 9802
		VEX_Tilezero_tmm,
		// Token: 0x0400264B RID: 9803
		VEX_Tileloaddt1_tmm_sibmem,
		// Token: 0x0400264C RID: 9804
		VEX_Tilestored_sibmem_tmm,
		// Token: 0x0400264D RID: 9805
		VEX_Tileloadd_tmm_sibmem,
		// Token: 0x0400264E RID: 9806
		VEX_Tdpbf16ps_tmm_tmm_tmm,
		// Token: 0x0400264F RID: 9807
		VEX_Tdpbuud_tmm_tmm_tmm,
		// Token: 0x04002650 RID: 9808
		VEX_Tdpbusd_tmm_tmm_tmm,
		// Token: 0x04002651 RID: 9809
		VEX_Tdpbsud_tmm_tmm_tmm,
		// Token: 0x04002652 RID: 9810
		VEX_Tdpbssd_tmm_tmm_tmm,
		// Token: 0x04002653 RID: 9811
		Fnstdw_AX,
		// Token: 0x04002654 RID: 9812
		Fnstsg_AX,
		// Token: 0x04002655 RID: 9813
		Rdshr_rm32,
		// Token: 0x04002656 RID: 9814
		Wrshr_rm32,
		// Token: 0x04002657 RID: 9815
		Smint,
		// Token: 0x04002658 RID: 9816
		Dmint,
		// Token: 0x04002659 RID: 9817
		Rdm,
		// Token: 0x0400265A RID: 9818
		Svdc_m80_Sreg,
		// Token: 0x0400265B RID: 9819
		Rsdc_Sreg_m80,
		// Token: 0x0400265C RID: 9820
		Svldt_m80,
		// Token: 0x0400265D RID: 9821
		Rsldt_m80,
		// Token: 0x0400265E RID: 9822
		Svts_m80,
		// Token: 0x0400265F RID: 9823
		Rsts_m80,
		// Token: 0x04002660 RID: 9824
		Smint_0F7E,
		// Token: 0x04002661 RID: 9825
		Bb0_reset,
		// Token: 0x04002662 RID: 9826
		Bb1_reset,
		// Token: 0x04002663 RID: 9827
		Cpu_write,
		// Token: 0x04002664 RID: 9828
		Cpu_read,
		// Token: 0x04002665 RID: 9829
		Altinst,
		// Token: 0x04002666 RID: 9830
		Paveb_mm_mmm64,
		// Token: 0x04002667 RID: 9831
		Paddsiw_mm_mmm64,
		// Token: 0x04002668 RID: 9832
		Pmagw_mm_mmm64,
		// Token: 0x04002669 RID: 9833
		Pdistib_mm_m64,
		// Token: 0x0400266A RID: 9834
		Psubsiw_mm_mmm64,
		// Token: 0x0400266B RID: 9835
		Pmvzb_mm_m64,
		// Token: 0x0400266C RID: 9836
		Pmulhrw_mm_mmm64,
		// Token: 0x0400266D RID: 9837
		Pmvnzb_mm_m64,
		// Token: 0x0400266E RID: 9838
		Pmvlzb_mm_m64,
		// Token: 0x0400266F RID: 9839
		Pmvgezb_mm_m64,
		// Token: 0x04002670 RID: 9840
		Pmulhriw_mm_mmm64,
		// Token: 0x04002671 RID: 9841
		Pmachriw_mm_m64,
		// Token: 0x04002672 RID: 9842
		Cyrix_D9D7,
		// Token: 0x04002673 RID: 9843
		Cyrix_D9E2,
		// Token: 0x04002674 RID: 9844
		Ftstp,
		// Token: 0x04002675 RID: 9845
		Cyrix_D9E7,
		// Token: 0x04002676 RID: 9846
		Frint2,
		// Token: 0x04002677 RID: 9847
		Frichop,
		// Token: 0x04002678 RID: 9848
		Cyrix_DED8,
		// Token: 0x04002679 RID: 9849
		Cyrix_DEDA,
		// Token: 0x0400267A RID: 9850
		Cyrix_DEDC,
		// Token: 0x0400267B RID: 9851
		Cyrix_DEDD,
		// Token: 0x0400267C RID: 9852
		Cyrix_DEDE,
		// Token: 0x0400267D RID: 9853
		Frinear,
		// Token: 0x0400267E RID: 9854
		Tdcall,
		// Token: 0x0400267F RID: 9855
		Seamret,
		// Token: 0x04002680 RID: 9856
		Seamops,
		// Token: 0x04002681 RID: 9857
		Seamcall,
		// Token: 0x04002682 RID: 9858
		Aesencwide128kl_m384,
		// Token: 0x04002683 RID: 9859
		Aesdecwide128kl_m384,
		// Token: 0x04002684 RID: 9860
		Aesencwide256kl_m512,
		// Token: 0x04002685 RID: 9861
		Aesdecwide256kl_m512,
		// Token: 0x04002686 RID: 9862
		Loadiwkey_xmm_xmm,
		// Token: 0x04002687 RID: 9863
		Aesenc128kl_xmm_m384,
		// Token: 0x04002688 RID: 9864
		Aesdec128kl_xmm_m384,
		// Token: 0x04002689 RID: 9865
		Aesenc256kl_xmm_m512,
		// Token: 0x0400268A RID: 9866
		Aesdec256kl_xmm_m512,
		// Token: 0x0400268B RID: 9867
		Encodekey128_r32_r32,
		// Token: 0x0400268C RID: 9868
		Encodekey256_r32_r32,
		// Token: 0x0400268D RID: 9869
		VEX_Vbroadcastss_xmm_xmm,
		// Token: 0x0400268E RID: 9870
		VEX_Vbroadcastss_ymm_xmm,
		// Token: 0x0400268F RID: 9871
		VEX_Vbroadcastsd_ymm_xmm,
		// Token: 0x04002690 RID: 9872
		Vmgexit_F2,
		// Token: 0x04002691 RID: 9873
		Uiret,
		// Token: 0x04002692 RID: 9874
		Testui,
		// Token: 0x04002693 RID: 9875
		Clui,
		// Token: 0x04002694 RID: 9876
		Stui,
		// Token: 0x04002695 RID: 9877
		Senduipi_r64,
		// Token: 0x04002696 RID: 9878
		Hreset_imm8,
		// Token: 0x04002697 RID: 9879
		VEX_Vpdpbusd_xmm_xmm_xmmm128,
		// Token: 0x04002698 RID: 9880
		VEX_Vpdpbusd_ymm_ymm_ymmm256,
		// Token: 0x04002699 RID: 9881
		VEX_Vpdpbusds_xmm_xmm_xmmm128,
		// Token: 0x0400269A RID: 9882
		VEX_Vpdpbusds_ymm_ymm_ymmm256,
		// Token: 0x0400269B RID: 9883
		VEX_Vpdpwssd_xmm_xmm_xmmm128,
		// Token: 0x0400269C RID: 9884
		VEX_Vpdpwssd_ymm_ymm_ymmm256,
		// Token: 0x0400269D RID: 9885
		VEX_Vpdpwssds_xmm_xmm_xmmm128,
		// Token: 0x0400269E RID: 9886
		VEX_Vpdpwssds_ymm_ymm_ymmm256,
		// Token: 0x0400269F RID: 9887
		Ccs_hash_16,
		// Token: 0x040026A0 RID: 9888
		Ccs_hash_32,
		// Token: 0x040026A1 RID: 9889
		Ccs_hash_64,
		// Token: 0x040026A2 RID: 9890
		Ccs_encrypt_16,
		// Token: 0x040026A3 RID: 9891
		Ccs_encrypt_32,
		// Token: 0x040026A4 RID: 9892
		Ccs_encrypt_64,
		// Token: 0x040026A5 RID: 9893
		Lkgs_rm16,
		// Token: 0x040026A6 RID: 9894
		Lkgs_r32m16,
		// Token: 0x040026A7 RID: 9895
		Lkgs_r64m16,
		// Token: 0x040026A8 RID: 9896
		Eretu,
		// Token: 0x040026A9 RID: 9897
		Erets,
		// Token: 0x040026AA RID: 9898
		EVEX_Vaddph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x040026AB RID: 9899
		EVEX_Vaddph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x040026AC RID: 9900
		EVEX_Vaddph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x040026AD RID: 9901
		EVEX_Vaddsh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x040026AE RID: 9902
		EVEX_Vcmpph_kr_k1_xmm_xmmm128b16_imm8,
		// Token: 0x040026AF RID: 9903
		EVEX_Vcmpph_kr_k1_ymm_ymmm256b16_imm8,
		// Token: 0x040026B0 RID: 9904
		EVEX_Vcmpph_kr_k1_zmm_zmmm512b16_imm8_sae,
		// Token: 0x040026B1 RID: 9905
		EVEX_Vcmpsh_kr_k1_xmm_xmmm16_imm8_sae,
		// Token: 0x040026B2 RID: 9906
		EVEX_Vcomish_xmm_xmmm16_sae,
		// Token: 0x040026B3 RID: 9907
		EVEX_Vcvtdq2ph_xmm_k1z_xmmm128b32,
		// Token: 0x040026B4 RID: 9908
		EVEX_Vcvtdq2ph_xmm_k1z_ymmm256b32,
		// Token: 0x040026B5 RID: 9909
		EVEX_Vcvtdq2ph_ymm_k1z_zmmm512b32_er,
		// Token: 0x040026B6 RID: 9910
		EVEX_Vcvtpd2ph_xmm_k1z_xmmm128b64,
		// Token: 0x040026B7 RID: 9911
		EVEX_Vcvtpd2ph_xmm_k1z_ymmm256b64,
		// Token: 0x040026B8 RID: 9912
		EVEX_Vcvtpd2ph_xmm_k1z_zmmm512b64_er,
		// Token: 0x040026B9 RID: 9913
		EVEX_Vcvtph2dq_xmm_k1z_xmmm64b16,
		// Token: 0x040026BA RID: 9914
		EVEX_Vcvtph2dq_ymm_k1z_xmmm128b16,
		// Token: 0x040026BB RID: 9915
		EVEX_Vcvtph2dq_zmm_k1z_ymmm256b16_er,
		// Token: 0x040026BC RID: 9916
		EVEX_Vcvtph2pd_xmm_k1z_xmmm32b16,
		// Token: 0x040026BD RID: 9917
		EVEX_Vcvtph2pd_ymm_k1z_xmmm64b16,
		// Token: 0x040026BE RID: 9918
		EVEX_Vcvtph2pd_zmm_k1z_xmmm128b16_sae,
		// Token: 0x040026BF RID: 9919
		EVEX_Vcvtph2psx_xmm_k1z_xmmm64b16,
		// Token: 0x040026C0 RID: 9920
		EVEX_Vcvtph2psx_ymm_k1z_xmmm128b16,
		// Token: 0x040026C1 RID: 9921
		EVEX_Vcvtph2psx_zmm_k1z_ymmm256b16_sae,
		// Token: 0x040026C2 RID: 9922
		EVEX_Vcvtph2qq_xmm_k1z_xmmm32b16,
		// Token: 0x040026C3 RID: 9923
		EVEX_Vcvtph2qq_ymm_k1z_xmmm64b16,
		// Token: 0x040026C4 RID: 9924
		EVEX_Vcvtph2qq_zmm_k1z_xmmm128b16_er,
		// Token: 0x040026C5 RID: 9925
		EVEX_Vcvtph2udq_xmm_k1z_xmmm64b16,
		// Token: 0x040026C6 RID: 9926
		EVEX_Vcvtph2udq_ymm_k1z_xmmm128b16,
		// Token: 0x040026C7 RID: 9927
		EVEX_Vcvtph2udq_zmm_k1z_ymmm256b16_er,
		// Token: 0x040026C8 RID: 9928
		EVEX_Vcvtph2uqq_xmm_k1z_xmmm32b16,
		// Token: 0x040026C9 RID: 9929
		EVEX_Vcvtph2uqq_ymm_k1z_xmmm64b16,
		// Token: 0x040026CA RID: 9930
		EVEX_Vcvtph2uqq_zmm_k1z_xmmm128b16_er,
		// Token: 0x040026CB RID: 9931
		EVEX_Vcvtph2uw_xmm_k1z_xmmm128b16,
		// Token: 0x040026CC RID: 9932
		EVEX_Vcvtph2uw_ymm_k1z_ymmm256b16,
		// Token: 0x040026CD RID: 9933
		EVEX_Vcvtph2uw_zmm_k1z_zmmm512b16_er,
		// Token: 0x040026CE RID: 9934
		EVEX_Vcvtph2w_xmm_k1z_xmmm128b16,
		// Token: 0x040026CF RID: 9935
		EVEX_Vcvtph2w_ymm_k1z_ymmm256b16,
		// Token: 0x040026D0 RID: 9936
		EVEX_Vcvtph2w_zmm_k1z_zmmm512b16_er,
		// Token: 0x040026D1 RID: 9937
		EVEX_Vcvtps2phx_xmm_k1z_xmmm128b32,
		// Token: 0x040026D2 RID: 9938
		EVEX_Vcvtps2phx_xmm_k1z_ymmm256b32,
		// Token: 0x040026D3 RID: 9939
		EVEX_Vcvtps2phx_ymm_k1z_zmmm512b32_er,
		// Token: 0x040026D4 RID: 9940
		EVEX_Vcvtqq2ph_xmm_k1z_xmmm128b64,
		// Token: 0x040026D5 RID: 9941
		EVEX_Vcvtqq2ph_xmm_k1z_ymmm256b64,
		// Token: 0x040026D6 RID: 9942
		EVEX_Vcvtqq2ph_xmm_k1z_zmmm512b64_er,
		// Token: 0x040026D7 RID: 9943
		EVEX_Vcvtsd2sh_xmm_k1z_xmm_xmmm64_er,
		// Token: 0x040026D8 RID: 9944
		EVEX_Vcvtsh2sd_xmm_k1z_xmm_xmmm16_sae,
		// Token: 0x040026D9 RID: 9945
		EVEX_Vcvtsh2si_r32_xmmm16_er,
		// Token: 0x040026DA RID: 9946
		EVEX_Vcvtsh2si_r64_xmmm16_er,
		// Token: 0x040026DB RID: 9947
		EVEX_Vcvtsh2ss_xmm_k1z_xmm_xmmm16_sae,
		// Token: 0x040026DC RID: 9948
		EVEX_Vcvtsh2usi_r32_xmmm16_er,
		// Token: 0x040026DD RID: 9949
		EVEX_Vcvtsh2usi_r64_xmmm16_er,
		// Token: 0x040026DE RID: 9950
		EVEX_Vcvtsi2sh_xmm_xmm_rm32_er,
		// Token: 0x040026DF RID: 9951
		EVEX_Vcvtsi2sh_xmm_xmm_rm64_er,
		// Token: 0x040026E0 RID: 9952
		EVEX_Vcvtss2sh_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x040026E1 RID: 9953
		EVEX_Vcvttph2dq_xmm_k1z_xmmm64b16,
		// Token: 0x040026E2 RID: 9954
		EVEX_Vcvttph2dq_ymm_k1z_xmmm128b16,
		// Token: 0x040026E3 RID: 9955
		EVEX_Vcvttph2dq_zmm_k1z_ymmm256b16_sae,
		// Token: 0x040026E4 RID: 9956
		EVEX_Vcvttph2qq_xmm_k1z_xmmm32b16,
		// Token: 0x040026E5 RID: 9957
		EVEX_Vcvttph2qq_ymm_k1z_xmmm64b16,
		// Token: 0x040026E6 RID: 9958
		EVEX_Vcvttph2qq_zmm_k1z_xmmm128b16_sae,
		// Token: 0x040026E7 RID: 9959
		EVEX_Vcvttph2udq_xmm_k1z_xmmm64b16,
		// Token: 0x040026E8 RID: 9960
		EVEX_Vcvttph2udq_ymm_k1z_xmmm128b16,
		// Token: 0x040026E9 RID: 9961
		EVEX_Vcvttph2udq_zmm_k1z_ymmm256b16_sae,
		// Token: 0x040026EA RID: 9962
		EVEX_Vcvttph2uqq_xmm_k1z_xmmm32b16,
		// Token: 0x040026EB RID: 9963
		EVEX_Vcvttph2uqq_ymm_k1z_xmmm64b16,
		// Token: 0x040026EC RID: 9964
		EVEX_Vcvttph2uqq_zmm_k1z_xmmm128b16_sae,
		// Token: 0x040026ED RID: 9965
		EVEX_Vcvttph2uw_xmm_k1z_xmmm128b16,
		// Token: 0x040026EE RID: 9966
		EVEX_Vcvttph2uw_ymm_k1z_ymmm256b16,
		// Token: 0x040026EF RID: 9967
		EVEX_Vcvttph2uw_zmm_k1z_zmmm512b16_sae,
		// Token: 0x040026F0 RID: 9968
		EVEX_Vcvttph2w_xmm_k1z_xmmm128b16,
		// Token: 0x040026F1 RID: 9969
		EVEX_Vcvttph2w_ymm_k1z_ymmm256b16,
		// Token: 0x040026F2 RID: 9970
		EVEX_Vcvttph2w_zmm_k1z_zmmm512b16_sae,
		// Token: 0x040026F3 RID: 9971
		EVEX_Vcvttsh2si_r32_xmmm16_sae,
		// Token: 0x040026F4 RID: 9972
		EVEX_Vcvttsh2si_r64_xmmm16_sae,
		// Token: 0x040026F5 RID: 9973
		EVEX_Vcvttsh2usi_r32_xmmm16_sae,
		// Token: 0x040026F6 RID: 9974
		EVEX_Vcvttsh2usi_r64_xmmm16_sae,
		// Token: 0x040026F7 RID: 9975
		EVEX_Vcvtudq2ph_xmm_k1z_xmmm128b32,
		// Token: 0x040026F8 RID: 9976
		EVEX_Vcvtudq2ph_xmm_k1z_ymmm256b32,
		// Token: 0x040026F9 RID: 9977
		EVEX_Vcvtudq2ph_ymm_k1z_zmmm512b32_er,
		// Token: 0x040026FA RID: 9978
		EVEX_Vcvtuqq2ph_xmm_k1z_xmmm128b64,
		// Token: 0x040026FB RID: 9979
		EVEX_Vcvtuqq2ph_xmm_k1z_ymmm256b64,
		// Token: 0x040026FC RID: 9980
		EVEX_Vcvtuqq2ph_xmm_k1z_zmmm512b64_er,
		// Token: 0x040026FD RID: 9981
		EVEX_Vcvtusi2sh_xmm_xmm_rm32_er,
		// Token: 0x040026FE RID: 9982
		EVEX_Vcvtusi2sh_xmm_xmm_rm64_er,
		// Token: 0x040026FF RID: 9983
		EVEX_Vcvtuw2ph_xmm_k1z_xmmm128b16,
		// Token: 0x04002700 RID: 9984
		EVEX_Vcvtuw2ph_ymm_k1z_ymmm256b16,
		// Token: 0x04002701 RID: 9985
		EVEX_Vcvtuw2ph_zmm_k1z_zmmm512b16_er,
		// Token: 0x04002702 RID: 9986
		EVEX_Vcvtw2ph_xmm_k1z_xmmm128b16,
		// Token: 0x04002703 RID: 9987
		EVEX_Vcvtw2ph_ymm_k1z_ymmm256b16,
		// Token: 0x04002704 RID: 9988
		EVEX_Vcvtw2ph_zmm_k1z_zmmm512b16_er,
		// Token: 0x04002705 RID: 9989
		EVEX_Vdivph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002706 RID: 9990
		EVEX_Vdivph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002707 RID: 9991
		EVEX_Vdivph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002708 RID: 9992
		EVEX_Vdivsh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002709 RID: 9993
		EVEX_Vfcmaddcph_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400270A RID: 9994
		EVEX_Vfcmaddcph_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400270B RID: 9995
		EVEX_Vfcmaddcph_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x0400270C RID: 9996
		EVEX_Vfmaddcph_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x0400270D RID: 9997
		EVEX_Vfmaddcph_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x0400270E RID: 9998
		EVEX_Vfmaddcph_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x0400270F RID: 9999
		EVEX_Vfcmaddcsh_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04002710 RID: 10000
		EVEX_Vfmaddcsh_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04002711 RID: 10001
		EVEX_Vfcmulcph_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002712 RID: 10002
		EVEX_Vfcmulcph_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002713 RID: 10003
		EVEX_Vfcmulcph_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002714 RID: 10004
		EVEX_Vfmulcph_xmm_k1z_xmm_xmmm128b32,
		// Token: 0x04002715 RID: 10005
		EVEX_Vfmulcph_ymm_k1z_ymm_ymmm256b32,
		// Token: 0x04002716 RID: 10006
		EVEX_Vfmulcph_zmm_k1z_zmm_zmmm512b32_er,
		// Token: 0x04002717 RID: 10007
		EVEX_Vfcmulcsh_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04002718 RID: 10008
		EVEX_Vfmulcsh_xmm_k1z_xmm_xmmm32_er,
		// Token: 0x04002719 RID: 10009
		EVEX_Vfmaddsub132ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x0400271A RID: 10010
		EVEX_Vfmaddsub132ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x0400271B RID: 10011
		EVEX_Vfmaddsub132ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400271C RID: 10012
		EVEX_Vfmaddsub213ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x0400271D RID: 10013
		EVEX_Vfmaddsub213ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x0400271E RID: 10014
		EVEX_Vfmaddsub213ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400271F RID: 10015
		EVEX_Vfmaddsub231ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002720 RID: 10016
		EVEX_Vfmaddsub231ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002721 RID: 10017
		EVEX_Vfmaddsub231ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002722 RID: 10018
		EVEX_Vfmsubadd132ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002723 RID: 10019
		EVEX_Vfmsubadd132ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002724 RID: 10020
		EVEX_Vfmsubadd132ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002725 RID: 10021
		EVEX_Vfmsubadd213ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002726 RID: 10022
		EVEX_Vfmsubadd213ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002727 RID: 10023
		EVEX_Vfmsubadd213ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002728 RID: 10024
		EVEX_Vfmsubadd231ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002729 RID: 10025
		EVEX_Vfmsubadd231ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x0400272A RID: 10026
		EVEX_Vfmsubadd231ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400272B RID: 10027
		EVEX_Vfmadd132ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x0400272C RID: 10028
		EVEX_Vfmadd132ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x0400272D RID: 10029
		EVEX_Vfmadd132ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400272E RID: 10030
		EVEX_Vfmadd213ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x0400272F RID: 10031
		EVEX_Vfmadd213ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002730 RID: 10032
		EVEX_Vfmadd213ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002731 RID: 10033
		EVEX_Vfmadd231ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002732 RID: 10034
		EVEX_Vfmadd231ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002733 RID: 10035
		EVEX_Vfmadd231ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002734 RID: 10036
		EVEX_Vfnmadd132ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002735 RID: 10037
		EVEX_Vfnmadd132ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002736 RID: 10038
		EVEX_Vfnmadd132ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002737 RID: 10039
		EVEX_Vfnmadd213ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002738 RID: 10040
		EVEX_Vfnmadd213ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002739 RID: 10041
		EVEX_Vfnmadd213ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400273A RID: 10042
		EVEX_Vfnmadd231ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x0400273B RID: 10043
		EVEX_Vfnmadd231ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x0400273C RID: 10044
		EVEX_Vfnmadd231ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400273D RID: 10045
		EVEX_Vfmadd132sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x0400273E RID: 10046
		EVEX_Vfmadd213sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x0400273F RID: 10047
		EVEX_Vfmadd231sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002740 RID: 10048
		EVEX_Vfnmadd132sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002741 RID: 10049
		EVEX_Vfnmadd213sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002742 RID: 10050
		EVEX_Vfnmadd231sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002743 RID: 10051
		EVEX_Vfmsub132ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002744 RID: 10052
		EVEX_Vfmsub132ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002745 RID: 10053
		EVEX_Vfmsub132ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002746 RID: 10054
		EVEX_Vfmsub213ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002747 RID: 10055
		EVEX_Vfmsub213ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002748 RID: 10056
		EVEX_Vfmsub213ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002749 RID: 10057
		EVEX_Vfmsub231ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x0400274A RID: 10058
		EVEX_Vfmsub231ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x0400274B RID: 10059
		EVEX_Vfmsub231ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400274C RID: 10060
		EVEX_Vfnmsub132ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x0400274D RID: 10061
		EVEX_Vfnmsub132ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x0400274E RID: 10062
		EVEX_Vfnmsub132ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400274F RID: 10063
		EVEX_Vfnmsub213ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002750 RID: 10064
		EVEX_Vfnmsub213ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002751 RID: 10065
		EVEX_Vfnmsub213ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002752 RID: 10066
		EVEX_Vfnmsub231ph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002753 RID: 10067
		EVEX_Vfnmsub231ph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002754 RID: 10068
		EVEX_Vfnmsub231ph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002755 RID: 10069
		EVEX_Vfmsub132sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002756 RID: 10070
		EVEX_Vfmsub213sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002757 RID: 10071
		EVEX_Vfmsub231sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002758 RID: 10072
		EVEX_Vfnmsub132sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002759 RID: 10073
		EVEX_Vfnmsub213sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x0400275A RID: 10074
		EVEX_Vfnmsub231sh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x0400275B RID: 10075
		EVEX_Vfpclassph_kr_k1_xmmm128b16_imm8,
		// Token: 0x0400275C RID: 10076
		EVEX_Vfpclassph_kr_k1_ymmm256b16_imm8,
		// Token: 0x0400275D RID: 10077
		EVEX_Vfpclassph_kr_k1_zmmm512b16_imm8,
		// Token: 0x0400275E RID: 10078
		EVEX_Vfpclasssh_kr_k1_xmmm16_imm8,
		// Token: 0x0400275F RID: 10079
		EVEX_Vgetexpph_xmm_k1z_xmmm128b16,
		// Token: 0x04002760 RID: 10080
		EVEX_Vgetexpph_ymm_k1z_ymmm256b16,
		// Token: 0x04002761 RID: 10081
		EVEX_Vgetexpph_zmm_k1z_zmmm512b16_sae,
		// Token: 0x04002762 RID: 10082
		EVEX_Vgetexpsh_xmm_k1z_xmm_xmmm16_sae,
		// Token: 0x04002763 RID: 10083
		EVEX_Vgetmantph_xmm_k1z_xmmm128b16_imm8,
		// Token: 0x04002764 RID: 10084
		EVEX_Vgetmantph_ymm_k1z_ymmm256b16_imm8,
		// Token: 0x04002765 RID: 10085
		EVEX_Vgetmantph_zmm_k1z_zmmm512b16_imm8_sae,
		// Token: 0x04002766 RID: 10086
		EVEX_Vgetmantsh_xmm_k1z_xmm_xmmm16_imm8_sae,
		// Token: 0x04002767 RID: 10087
		EVEX_Vmaxph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002768 RID: 10088
		EVEX_Vmaxph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002769 RID: 10089
		EVEX_Vmaxph_zmm_k1z_zmm_zmmm512b16_sae,
		// Token: 0x0400276A RID: 10090
		EVEX_Vmaxsh_xmm_k1z_xmm_xmmm16_sae,
		// Token: 0x0400276B RID: 10091
		EVEX_Vminph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x0400276C RID: 10092
		EVEX_Vminph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x0400276D RID: 10093
		EVEX_Vminph_zmm_k1z_zmm_zmmm512b16_sae,
		// Token: 0x0400276E RID: 10094
		EVEX_Vminsh_xmm_k1z_xmm_xmmm16_sae,
		// Token: 0x0400276F RID: 10095
		EVEX_Vmovsh_xmm_k1z_m16,
		// Token: 0x04002770 RID: 10096
		EVEX_Vmovsh_m16_k1_xmm,
		// Token: 0x04002771 RID: 10097
		EVEX_Vmovsh_xmm_k1z_xmm_xmm,
		// Token: 0x04002772 RID: 10098
		EVEX_Vmovsh_xmm_k1z_xmm_xmm_MAP5_11,
		// Token: 0x04002773 RID: 10099
		EVEX_Vmovw_xmm_r32m16,
		// Token: 0x04002774 RID: 10100
		EVEX_Vmovw_xmm_r64m16,
		// Token: 0x04002775 RID: 10101
		EVEX_Vmovw_r32m16_xmm,
		// Token: 0x04002776 RID: 10102
		EVEX_Vmovw_r64m16_xmm,
		// Token: 0x04002777 RID: 10103
		EVEX_Vmulph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002778 RID: 10104
		EVEX_Vmulph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002779 RID: 10105
		EVEX_Vmulph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400277A RID: 10106
		EVEX_Vmulsh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x0400277B RID: 10107
		EVEX_Vrcpph_xmm_k1z_xmmm128b16,
		// Token: 0x0400277C RID: 10108
		EVEX_Vrcpph_ymm_k1z_ymmm256b16,
		// Token: 0x0400277D RID: 10109
		EVEX_Vrcpph_zmm_k1z_zmmm512b16,
		// Token: 0x0400277E RID: 10110
		EVEX_Vrcpsh_xmm_k1z_xmm_xmmm16,
		// Token: 0x0400277F RID: 10111
		EVEX_Vreduceph_xmm_k1z_xmmm128b16_imm8,
		// Token: 0x04002780 RID: 10112
		EVEX_Vreduceph_ymm_k1z_ymmm256b16_imm8,
		// Token: 0x04002781 RID: 10113
		EVEX_Vreduceph_zmm_k1z_zmmm512b16_imm8_sae,
		// Token: 0x04002782 RID: 10114
		EVEX_Vreducesh_xmm_k1z_xmm_xmmm16_imm8_sae,
		// Token: 0x04002783 RID: 10115
		EVEX_Vrndscaleph_xmm_k1z_xmmm128b16_imm8,
		// Token: 0x04002784 RID: 10116
		EVEX_Vrndscaleph_ymm_k1z_ymmm256b16_imm8,
		// Token: 0x04002785 RID: 10117
		EVEX_Vrndscaleph_zmm_k1z_zmmm512b16_imm8_sae,
		// Token: 0x04002786 RID: 10118
		EVEX_Vrndscalesh_xmm_k1z_xmm_xmmm16_imm8_sae,
		// Token: 0x04002787 RID: 10119
		EVEX_Vrsqrtph_xmm_k1z_xmmm128b16,
		// Token: 0x04002788 RID: 10120
		EVEX_Vrsqrtph_ymm_k1z_ymmm256b16,
		// Token: 0x04002789 RID: 10121
		EVEX_Vrsqrtph_zmm_k1z_zmmm512b16,
		// Token: 0x0400278A RID: 10122
		EVEX_Vrsqrtsh_xmm_k1z_xmm_xmmm16,
		// Token: 0x0400278B RID: 10123
		EVEX_Vscalefph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x0400278C RID: 10124
		EVEX_Vscalefph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x0400278D RID: 10125
		EVEX_Vscalefph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x0400278E RID: 10126
		EVEX_Vscalefsh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x0400278F RID: 10127
		EVEX_Vsqrtph_xmm_k1z_xmmm128b16,
		// Token: 0x04002790 RID: 10128
		EVEX_Vsqrtph_ymm_k1z_ymmm256b16,
		// Token: 0x04002791 RID: 10129
		EVEX_Vsqrtph_zmm_k1z_zmmm512b16_er,
		// Token: 0x04002792 RID: 10130
		EVEX_Vsqrtsh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002793 RID: 10131
		EVEX_Vsubph_xmm_k1z_xmm_xmmm128b16,
		// Token: 0x04002794 RID: 10132
		EVEX_Vsubph_ymm_k1z_ymm_ymmm256b16,
		// Token: 0x04002795 RID: 10133
		EVEX_Vsubph_zmm_k1z_zmm_zmmm512b16_er,
		// Token: 0x04002796 RID: 10134
		EVEX_Vsubsh_xmm_k1z_xmm_xmmm16_er,
		// Token: 0x04002797 RID: 10135
		EVEX_Vucomish_xmm_xmmm16_sae,
		// Token: 0x04002798 RID: 10136
		Rdudbg,
		// Token: 0x04002799 RID: 10137
		Wrudbg,
		// Token: 0x0400279A RID: 10138
		VEX_KNC_Jkzd_kr_rel8_64,
		// Token: 0x0400279B RID: 10139
		VEX_KNC_Jknzd_kr_rel8_64,
		// Token: 0x0400279C RID: 10140
		VEX_KNC_Vprefetchnta_m8,
		// Token: 0x0400279D RID: 10141
		VEX_KNC_Vprefetch0_m8,
		// Token: 0x0400279E RID: 10142
		VEX_KNC_Vprefetch1_m8,
		// Token: 0x0400279F RID: 10143
		VEX_KNC_Vprefetch2_m8,
		// Token: 0x040027A0 RID: 10144
		VEX_KNC_Vprefetchenta_m8,
		// Token: 0x040027A1 RID: 10145
		VEX_KNC_Vprefetche0_m8,
		// Token: 0x040027A2 RID: 10146
		VEX_KNC_Vprefetche1_m8,
		// Token: 0x040027A3 RID: 10147
		VEX_KNC_Vprefetche2_m8,
		// Token: 0x040027A4 RID: 10148
		VEX_KNC_Kand_kr_kr,
		// Token: 0x040027A5 RID: 10149
		VEX_KNC_Kandn_kr_kr,
		// Token: 0x040027A6 RID: 10150
		VEX_KNC_Kandnr_kr_kr,
		// Token: 0x040027A7 RID: 10151
		VEX_KNC_Knot_kr_kr,
		// Token: 0x040027A8 RID: 10152
		VEX_KNC_Kor_kr_kr,
		// Token: 0x040027A9 RID: 10153
		VEX_KNC_Kxnor_kr_kr,
		// Token: 0x040027AA RID: 10154
		VEX_KNC_Kxor_kr_kr,
		// Token: 0x040027AB RID: 10155
		VEX_KNC_Kmerge2l1h_kr_kr,
		// Token: 0x040027AC RID: 10156
		VEX_KNC_Kmerge2l1l_kr_kr,
		// Token: 0x040027AD RID: 10157
		VEX_KNC_Jkzd_kr_rel32_64,
		// Token: 0x040027AE RID: 10158
		VEX_KNC_Jknzd_kr_rel32_64,
		// Token: 0x040027AF RID: 10159
		VEX_KNC_Kmov_kr_kr,
		// Token: 0x040027B0 RID: 10160
		VEX_KNC_Kmov_kr_r32,
		// Token: 0x040027B1 RID: 10161
		VEX_KNC_Kmov_r32_kr,
		// Token: 0x040027B2 RID: 10162
		VEX_KNC_Kconcath_r64_kr_kr,
		// Token: 0x040027B3 RID: 10163
		VEX_KNC_Kconcatl_r64_kr_kr,
		// Token: 0x040027B4 RID: 10164
		VEX_KNC_Kortest_kr_kr,
		// Token: 0x040027B5 RID: 10165
		VEX_KNC_Delay_r32,
		// Token: 0x040027B6 RID: 10166
		VEX_KNC_Delay_r64,
		// Token: 0x040027B7 RID: 10167
		VEX_KNC_Spflt_r32,
		// Token: 0x040027B8 RID: 10168
		VEX_KNC_Spflt_r64,
		// Token: 0x040027B9 RID: 10169
		VEX_KNC_Clevict1_m8,
		// Token: 0x040027BA RID: 10170
		VEX_KNC_Clevict0_m8,
		// Token: 0x040027BB RID: 10171
		VEX_KNC_Popcnt_r32_r32,
		// Token: 0x040027BC RID: 10172
		VEX_KNC_Popcnt_r64_r64,
		// Token: 0x040027BD RID: 10173
		VEX_KNC_Tzcnt_r32_r32,
		// Token: 0x040027BE RID: 10174
		VEX_KNC_Tzcnt_r64_r64,
		// Token: 0x040027BF RID: 10175
		VEX_KNC_Tzcnti_r32_r32,
		// Token: 0x040027C0 RID: 10176
		VEX_KNC_Tzcnti_r64_r64,
		// Token: 0x040027C1 RID: 10177
		VEX_KNC_Lzcnt_r32_r32,
		// Token: 0x040027C2 RID: 10178
		VEX_KNC_Lzcnt_r64_r64,
		// Token: 0x040027C3 RID: 10179
		VEX_KNC_Undoc_r32_rm32_128_F3_0F38_W0_F0,
		// Token: 0x040027C4 RID: 10180
		VEX_KNC_Undoc_r64_rm64_128_F3_0F38_W1_F0,
		// Token: 0x040027C5 RID: 10181
		VEX_KNC_Undoc_r32_rm32_128_F2_0F38_W0_F0,
		// Token: 0x040027C6 RID: 10182
		VEX_KNC_Undoc_r64_rm64_128_F2_0F38_W1_F0,
		// Token: 0x040027C7 RID: 10183
		VEX_KNC_Undoc_r32_rm32_128_F2_0F38_W0_F1,
		// Token: 0x040027C8 RID: 10184
		VEX_KNC_Undoc_r64_rm64_128_F2_0F38_W1_F1,
		// Token: 0x040027C9 RID: 10185
		VEX_KNC_Kextract_kr_r64_imm8,
		// Token: 0x040027CA RID: 10186
		MVEX_Vprefetchnta_m,
		// Token: 0x040027CB RID: 10187
		MVEX_Vprefetch0_m,
		// Token: 0x040027CC RID: 10188
		MVEX_Vprefetch1_m,
		// Token: 0x040027CD RID: 10189
		MVEX_Vprefetch2_m,
		// Token: 0x040027CE RID: 10190
		MVEX_Vprefetchenta_m,
		// Token: 0x040027CF RID: 10191
		MVEX_Vprefetche0_m,
		// Token: 0x040027D0 RID: 10192
		MVEX_Vprefetche1_m,
		// Token: 0x040027D1 RID: 10193
		MVEX_Vprefetche2_m,
		// Token: 0x040027D2 RID: 10194
		MVEX_Vmovaps_zmm_k1_zmmmt,
		// Token: 0x040027D3 RID: 10195
		MVEX_Vmovapd_zmm_k1_zmmmt,
		// Token: 0x040027D4 RID: 10196
		MVEX_Vmovaps_mt_k1_zmm,
		// Token: 0x040027D5 RID: 10197
		MVEX_Vmovapd_mt_k1_zmm,
		// Token: 0x040027D6 RID: 10198
		MVEX_Vmovnrapd_m_k1_zmm,
		// Token: 0x040027D7 RID: 10199
		MVEX_Vmovnrngoapd_m_k1_zmm,
		// Token: 0x040027D8 RID: 10200
		MVEX_Vmovnraps_m_k1_zmm,
		// Token: 0x040027D9 RID: 10201
		MVEX_Vmovnrngoaps_m_k1_zmm,
		// Token: 0x040027DA RID: 10202
		MVEX_Vaddps_zmm_k1_zmm_zmmmt,
		// Token: 0x040027DB RID: 10203
		MVEX_Vaddpd_zmm_k1_zmm_zmmmt,
		// Token: 0x040027DC RID: 10204
		MVEX_Vmulps_zmm_k1_zmm_zmmmt,
		// Token: 0x040027DD RID: 10205
		MVEX_Vmulpd_zmm_k1_zmm_zmmmt,
		// Token: 0x040027DE RID: 10206
		MVEX_Vcvtps2pd_zmm_k1_zmmmt,
		// Token: 0x040027DF RID: 10207
		MVEX_Vcvtpd2ps_zmm_k1_zmmmt,
		// Token: 0x040027E0 RID: 10208
		MVEX_Vsubps_zmm_k1_zmm_zmmmt,
		// Token: 0x040027E1 RID: 10209
		MVEX_Vsubpd_zmm_k1_zmm_zmmmt,
		// Token: 0x040027E2 RID: 10210
		MVEX_Vpcmpgtd_kr_k1_zmm_zmmmt,
		// Token: 0x040027E3 RID: 10211
		MVEX_Vmovdqa32_zmm_k1_zmmmt,
		// Token: 0x040027E4 RID: 10212
		MVEX_Vmovdqa64_zmm_k1_zmmmt,
		// Token: 0x040027E5 RID: 10213
		MVEX_Vpshufd_zmm_k1_zmmmt_imm8,
		// Token: 0x040027E6 RID: 10214
		MVEX_Vpsrld_zmm_k1_zmmmt_imm8,
		// Token: 0x040027E7 RID: 10215
		MVEX_Vpsrad_zmm_k1_zmmmt_imm8,
		// Token: 0x040027E8 RID: 10216
		MVEX_Vpslld_zmm_k1_zmmmt_imm8,
		// Token: 0x040027E9 RID: 10217
		MVEX_Vpcmpeqd_kr_k1_zmm_zmmmt,
		// Token: 0x040027EA RID: 10218
		MVEX_Vcvtudq2pd_zmm_k1_zmmmt,
		// Token: 0x040027EB RID: 10219
		MVEX_Vmovdqa32_mt_k1_zmm,
		// Token: 0x040027EC RID: 10220
		MVEX_Vmovdqa64_mt_k1_zmm,
		// Token: 0x040027ED RID: 10221
		MVEX_Clevict1_m,
		// Token: 0x040027EE RID: 10222
		MVEX_Clevict0_m,
		// Token: 0x040027EF RID: 10223
		MVEX_Vcmpps_kr_k1_zmm_zmmmt_imm8,
		// Token: 0x040027F0 RID: 10224
		MVEX_Vcmppd_kr_k1_zmm_zmmmt_imm8,
		// Token: 0x040027F1 RID: 10225
		MVEX_Vpandd_zmm_k1_zmm_zmmmt,
		// Token: 0x040027F2 RID: 10226
		MVEX_Vpandq_zmm_k1_zmm_zmmmt,
		// Token: 0x040027F3 RID: 10227
		MVEX_Vpandnd_zmm_k1_zmm_zmmmt,
		// Token: 0x040027F4 RID: 10228
		MVEX_Vpandnq_zmm_k1_zmm_zmmmt,
		// Token: 0x040027F5 RID: 10229
		MVEX_Vcvtdq2pd_zmm_k1_zmmmt,
		// Token: 0x040027F6 RID: 10230
		MVEX_Vpord_zmm_k1_zmm_zmmmt,
		// Token: 0x040027F7 RID: 10231
		MVEX_Vporq_zmm_k1_zmm_zmmmt,
		// Token: 0x040027F8 RID: 10232
		MVEX_Vpxord_zmm_k1_zmm_zmmmt,
		// Token: 0x040027F9 RID: 10233
		MVEX_Vpxorq_zmm_k1_zmm_zmmmt,
		// Token: 0x040027FA RID: 10234
		MVEX_Vpsubd_zmm_k1_zmm_zmmmt,
		// Token: 0x040027FB RID: 10235
		MVEX_Vpaddd_zmm_k1_zmm_zmmmt,
		// Token: 0x040027FC RID: 10236
		MVEX_Vbroadcastss_zmm_k1_mt,
		// Token: 0x040027FD RID: 10237
		MVEX_Vbroadcastsd_zmm_k1_mt,
		// Token: 0x040027FE RID: 10238
		MVEX_Vbroadcastf32x4_zmm_k1_mt,
		// Token: 0x040027FF RID: 10239
		MVEX_Vbroadcastf64x4_zmm_k1_mt,
		// Token: 0x04002800 RID: 10240
		MVEX_Vptestmd_kr_k1_zmm_zmmmt,
		// Token: 0x04002801 RID: 10241
		MVEX_Vpermd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002802 RID: 10242
		MVEX_Vpminsd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002803 RID: 10243
		MVEX_Vpminud_zmm_k1_zmm_zmmmt,
		// Token: 0x04002804 RID: 10244
		MVEX_Vpmaxsd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002805 RID: 10245
		MVEX_Vpmaxud_zmm_k1_zmm_zmmmt,
		// Token: 0x04002806 RID: 10246
		MVEX_Vpmulld_zmm_k1_zmm_zmmmt,
		// Token: 0x04002807 RID: 10247
		MVEX_Vgetexpps_zmm_k1_zmmmt,
		// Token: 0x04002808 RID: 10248
		MVEX_Vgetexppd_zmm_k1_zmmmt,
		// Token: 0x04002809 RID: 10249
		MVEX_Vpsrlvd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400280A RID: 10250
		MVEX_Vpsravd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400280B RID: 10251
		MVEX_Vpsllvd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400280C RID: 10252
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_48,
		// Token: 0x0400280D RID: 10253
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_49,
		// Token: 0x0400280E RID: 10254
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_4A,
		// Token: 0x0400280F RID: 10255
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_4B,
		// Token: 0x04002810 RID: 10256
		MVEX_Vaddnps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002811 RID: 10257
		MVEX_Vaddnpd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002812 RID: 10258
		MVEX_Vgmaxabsps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002813 RID: 10259
		MVEX_Vgminps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002814 RID: 10260
		MVEX_Vgminpd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002815 RID: 10261
		MVEX_Vgmaxps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002816 RID: 10262
		MVEX_Vgmaxpd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002817 RID: 10263
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_54,
		// Token: 0x04002818 RID: 10264
		MVEX_Vfixupnanps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002819 RID: 10265
		MVEX_Vfixupnanpd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400281A RID: 10266
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_56,
		// Token: 0x0400281B RID: 10267
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_57,
		// Token: 0x0400281C RID: 10268
		MVEX_Vpbroadcastd_zmm_k1_mt,
		// Token: 0x0400281D RID: 10269
		MVEX_Vpbroadcastq_zmm_k1_mt,
		// Token: 0x0400281E RID: 10270
		MVEX_Vbroadcasti32x4_zmm_k1_mt,
		// Token: 0x0400281F RID: 10271
		MVEX_Vbroadcasti64x4_zmm_k1_mt,
		// Token: 0x04002820 RID: 10272
		MVEX_Vpadcd_zmm_k1_kr_zmmmt,
		// Token: 0x04002821 RID: 10273
		MVEX_Vpaddsetcd_zmm_k1_kr_zmmmt,
		// Token: 0x04002822 RID: 10274
		MVEX_Vpsbbd_zmm_k1_kr_zmmmt,
		// Token: 0x04002823 RID: 10275
		MVEX_Vpsubsetbd_zmm_k1_kr_zmmmt,
		// Token: 0x04002824 RID: 10276
		MVEX_Vpblendmd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002825 RID: 10277
		MVEX_Vpblendmq_zmm_k1_zmm_zmmmt,
		// Token: 0x04002826 RID: 10278
		MVEX_Vblendmps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002827 RID: 10279
		MVEX_Vblendmpd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002828 RID: 10280
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_67,
		// Token: 0x04002829 RID: 10281
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_68,
		// Token: 0x0400282A RID: 10282
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_69,
		// Token: 0x0400282B RID: 10283
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_6A,
		// Token: 0x0400282C RID: 10284
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_6B,
		// Token: 0x0400282D RID: 10285
		MVEX_Vpsubrd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400282E RID: 10286
		MVEX_Vsubrps_zmm_k1_zmm_zmmmt,
		// Token: 0x0400282F RID: 10287
		MVEX_Vsubrpd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002830 RID: 10288
		MVEX_Vpsbbrd_zmm_k1_kr_zmmmt,
		// Token: 0x04002831 RID: 10289
		MVEX_Vpsubrsetbd_zmm_k1_kr_zmmmt,
		// Token: 0x04002832 RID: 10290
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_70,
		// Token: 0x04002833 RID: 10291
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_71,
		// Token: 0x04002834 RID: 10292
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_72,
		// Token: 0x04002835 RID: 10293
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_73,
		// Token: 0x04002836 RID: 10294
		MVEX_Vpcmpltd_kr_k1_zmm_zmmmt,
		// Token: 0x04002837 RID: 10295
		MVEX_Vscaleps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002838 RID: 10296
		MVEX_Vpmulhud_zmm_k1_zmm_zmmmt,
		// Token: 0x04002839 RID: 10297
		MVEX_Vpmulhd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400283A RID: 10298
		MVEX_Vpgatherdd_zmm_k1_mvt,
		// Token: 0x0400283B RID: 10299
		MVEX_Vpgatherdq_zmm_k1_mvt,
		// Token: 0x0400283C RID: 10300
		MVEX_Vgatherdps_zmm_k1_mvt,
		// Token: 0x0400283D RID: 10301
		MVEX_Vgatherdpd_zmm_k1_mvt,
		// Token: 0x0400283E RID: 10302
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_94,
		// Token: 0x0400283F RID: 10303
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W1_94,
		// Token: 0x04002840 RID: 10304
		MVEX_Vfmadd132ps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002841 RID: 10305
		MVEX_Vfmadd132pd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002842 RID: 10306
		MVEX_Vfmsub132ps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002843 RID: 10307
		MVEX_Vfmsub132pd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002844 RID: 10308
		MVEX_Vfnmadd132ps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002845 RID: 10309
		MVEX_Vfnmadd132pd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002846 RID: 10310
		MVEX_Vfnmsub132ps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002847 RID: 10311
		MVEX_Vfnmsub132pd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002848 RID: 10312
		MVEX_Vpscatterdd_mvt_k1_zmm,
		// Token: 0x04002849 RID: 10313
		MVEX_Vpscatterdq_mvt_k1_zmm,
		// Token: 0x0400284A RID: 10314
		MVEX_Vscatterdps_mvt_k1_zmm,
		// Token: 0x0400284B RID: 10315
		MVEX_Vscatterdpd_mvt_k1_zmm,
		// Token: 0x0400284C RID: 10316
		MVEX_Vfmadd233ps_zmm_k1_zmm_zmmmt,
		// Token: 0x0400284D RID: 10317
		MVEX_Vfmadd213ps_zmm_k1_zmm_zmmmt,
		// Token: 0x0400284E RID: 10318
		MVEX_Vfmadd213pd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400284F RID: 10319
		MVEX_Vfmsub213ps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002850 RID: 10320
		MVEX_Vfmsub213pd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002851 RID: 10321
		MVEX_Vfnmadd213ps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002852 RID: 10322
		MVEX_Vfnmadd213pd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002853 RID: 10323
		MVEX_Vfnmsub213ps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002854 RID: 10324
		MVEX_Vfnmsub213pd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002855 RID: 10325
		MVEX_Undoc_zmm_k1_mvt_512_66_0F38_W0_B0,
		// Token: 0x04002856 RID: 10326
		MVEX_Undoc_zmm_k1_mvt_512_66_0F38_W0_B2,
		// Token: 0x04002857 RID: 10327
		MVEX_Vpmadd233d_zmm_k1_zmm_zmmmt,
		// Token: 0x04002858 RID: 10328
		MVEX_Vpmadd231d_zmm_k1_zmm_zmmmt,
		// Token: 0x04002859 RID: 10329
		MVEX_Vfmadd231ps_zmm_k1_zmm_zmmmt,
		// Token: 0x0400285A RID: 10330
		MVEX_Vfmadd231pd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400285B RID: 10331
		MVEX_Vfmsub231ps_zmm_k1_zmm_zmmmt,
		// Token: 0x0400285C RID: 10332
		MVEX_Vfmsub231pd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400285D RID: 10333
		MVEX_Vfnmadd231ps_zmm_k1_zmm_zmmmt,
		// Token: 0x0400285E RID: 10334
		MVEX_Vfnmadd231pd_zmm_k1_zmm_zmmmt,
		// Token: 0x0400285F RID: 10335
		MVEX_Vfnmsub231ps_zmm_k1_zmm_zmmmt,
		// Token: 0x04002860 RID: 10336
		MVEX_Vfnmsub231pd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002861 RID: 10337
		MVEX_Undoc_zmm_k1_mvt_512_66_0F38_W0_C0,
		// Token: 0x04002862 RID: 10338
		MVEX_Vgatherpf0hintdps_mvt_k1,
		// Token: 0x04002863 RID: 10339
		MVEX_Vgatherpf0hintdpd_mvt_k1,
		// Token: 0x04002864 RID: 10340
		MVEX_Vgatherpf0dps_mvt_k1,
		// Token: 0x04002865 RID: 10341
		MVEX_Vgatherpf1dps_mvt_k1,
		// Token: 0x04002866 RID: 10342
		MVEX_Vscatterpf0hintdps_mvt_k1,
		// Token: 0x04002867 RID: 10343
		MVEX_Vscatterpf0hintdpd_mvt_k1,
		// Token: 0x04002868 RID: 10344
		MVEX_Vscatterpf0dps_mvt_k1,
		// Token: 0x04002869 RID: 10345
		MVEX_Vscatterpf1dps_mvt_k1,
		// Token: 0x0400286A RID: 10346
		MVEX_Vexp223ps_zmm_k1_zmmmt,
		// Token: 0x0400286B RID: 10347
		MVEX_Vlog2ps_zmm_k1_zmmmt,
		// Token: 0x0400286C RID: 10348
		MVEX_Vrcp23ps_zmm_k1_zmmmt,
		// Token: 0x0400286D RID: 10349
		MVEX_Vrsqrt23ps_zmm_k1_zmmmt,
		// Token: 0x0400286E RID: 10350
		MVEX_Vaddsetsps_zmm_k1_zmm_zmmmt,
		// Token: 0x0400286F RID: 10351
		MVEX_Vpaddsetsd_zmm_k1_zmm_zmmmt,
		// Token: 0x04002870 RID: 10352
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_CE,
		// Token: 0x04002871 RID: 10353
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W1_CE,
		// Token: 0x04002872 RID: 10354
		MVEX_Undoc_zmm_k1_zmm_zmmmt_512_66_0F38_W0_CF,
		// Token: 0x04002873 RID: 10355
		MVEX_Vloadunpackld_zmm_k1_mt,
		// Token: 0x04002874 RID: 10356
		MVEX_Vloadunpacklq_zmm_k1_mt,
		// Token: 0x04002875 RID: 10357
		MVEX_Vpackstoreld_mt_k1_zmm,
		// Token: 0x04002876 RID: 10358
		MVEX_Vpackstorelq_mt_k1_zmm,
		// Token: 0x04002877 RID: 10359
		MVEX_Vloadunpacklps_zmm_k1_mt,
		// Token: 0x04002878 RID: 10360
		MVEX_Vloadunpacklpd_zmm_k1_mt,
		// Token: 0x04002879 RID: 10361
		MVEX_Vpackstorelps_mt_k1_zmm,
		// Token: 0x0400287A RID: 10362
		MVEX_Vpackstorelpd_mt_k1_zmm,
		// Token: 0x0400287B RID: 10363
		MVEX_Undoc_zmm_k1_zmmmt_512_0F38_W0_D2,
		// Token: 0x0400287C RID: 10364
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_D2,
		// Token: 0x0400287D RID: 10365
		MVEX_Undoc_zmm_k1_zmmmt_512_0F38_W0_D3,
		// Token: 0x0400287E RID: 10366
		MVEX_Vloadunpackhd_zmm_k1_mt,
		// Token: 0x0400287F RID: 10367
		MVEX_Vloadunpackhq_zmm_k1_mt,
		// Token: 0x04002880 RID: 10368
		MVEX_Vpackstorehd_mt_k1_zmm,
		// Token: 0x04002881 RID: 10369
		MVEX_Vpackstorehq_mt_k1_zmm,
		// Token: 0x04002882 RID: 10370
		MVEX_Vloadunpackhps_zmm_k1_mt,
		// Token: 0x04002883 RID: 10371
		MVEX_Vloadunpackhpd_zmm_k1_mt,
		// Token: 0x04002884 RID: 10372
		MVEX_Vpackstorehps_mt_k1_zmm,
		// Token: 0x04002885 RID: 10373
		MVEX_Vpackstorehpd_mt_k1_zmm,
		// Token: 0x04002886 RID: 10374
		MVEX_Undoc_zmm_k1_zmmmt_512_0F38_W0_D6,
		// Token: 0x04002887 RID: 10375
		MVEX_Undoc_zmm_k1_zmmmt_512_66_0F38_W0_D6,
		// Token: 0x04002888 RID: 10376
		MVEX_Undoc_zmm_k1_zmmmt_512_0F38_W0_D7,
		// Token: 0x04002889 RID: 10377
		MVEX_Valignd_zmm_k1_zmm_zmmmt_imm8,
		// Token: 0x0400288A RID: 10378
		MVEX_Vpermf32x4_zmm_k1_zmmmt_imm8,
		// Token: 0x0400288B RID: 10379
		MVEX_Vpcmpud_kr_k1_zmm_zmmmt_imm8,
		// Token: 0x0400288C RID: 10380
		MVEX_Vpcmpd_kr_k1_zmm_zmmmt_imm8,
		// Token: 0x0400288D RID: 10381
		MVEX_Vgetmantps_zmm_k1_zmmmt_imm8,
		// Token: 0x0400288E RID: 10382
		MVEX_Vgetmantpd_zmm_k1_zmmmt_imm8,
		// Token: 0x0400288F RID: 10383
		MVEX_Vrndfxpntps_zmm_k1_zmmmt_imm8,
		// Token: 0x04002890 RID: 10384
		MVEX_Vrndfxpntpd_zmm_k1_zmmmt_imm8,
		// Token: 0x04002891 RID: 10385
		MVEX_Vcvtfxpntudq2ps_zmm_k1_zmmmt_imm8,
		// Token: 0x04002892 RID: 10386
		MVEX_Vcvtfxpntps2udq_zmm_k1_zmmmt_imm8,
		// Token: 0x04002893 RID: 10387
		MVEX_Vcvtfxpntpd2udq_zmm_k1_zmmmt_imm8,
		// Token: 0x04002894 RID: 10388
		MVEX_Vcvtfxpntdq2ps_zmm_k1_zmmmt_imm8,
		// Token: 0x04002895 RID: 10389
		MVEX_Vcvtfxpntps2dq_zmm_k1_zmmmt_imm8,
		// Token: 0x04002896 RID: 10390
		MVEX_Undoc_zmm_k1_zmmmt_imm8_512_66_0F3A_W0_D0,
		// Token: 0x04002897 RID: 10391
		MVEX_Undoc_zmm_k1_zmmmt_imm8_512_66_0F3A_W0_D1,
		// Token: 0x04002898 RID: 10392
		MVEX_Vcvtfxpntpd2dq_zmm_k1_zmmmt_imm8,
		// Token: 0x04002899 RID: 10393
		Via_undoc_F30FA6F0_16,
		// Token: 0x0400289A RID: 10394
		Via_undoc_F30FA6F0_32,
		// Token: 0x0400289B RID: 10395
		Via_undoc_F30FA6F0_64,
		// Token: 0x0400289C RID: 10396
		Via_undoc_F30FA6F8_16,
		// Token: 0x0400289D RID: 10397
		Via_undoc_F30FA6F8_32,
		// Token: 0x0400289E RID: 10398
		Via_undoc_F30FA6F8_64,
		// Token: 0x0400289F RID: 10399
		Xsha512_16,
		// Token: 0x040028A0 RID: 10400
		Xsha512_32,
		// Token: 0x040028A1 RID: 10401
		Xsha512_64,
		// Token: 0x040028A2 RID: 10402
		Xstore_alt_16,
		// Token: 0x040028A3 RID: 10403
		Xstore_alt_32,
		// Token: 0x040028A4 RID: 10404
		Xstore_alt_64,
		// Token: 0x040028A5 RID: 10405
		Xsha512_alt_16,
		// Token: 0x040028A6 RID: 10406
		Xsha512_alt_32,
		// Token: 0x040028A7 RID: 10407
		Xsha512_alt_64,
		// Token: 0x040028A8 RID: 10408
		Zero_bytes,
		// Token: 0x040028A9 RID: 10409
		Wrmsrns,
		// Token: 0x040028AA RID: 10410
		Wrmsrlist,
		// Token: 0x040028AB RID: 10411
		Rdmsrlist,
		// Token: 0x040028AC RID: 10412
		Rmpquery,
		// Token: 0x040028AD RID: 10413
		Prefetchit1_m8,
		// Token: 0x040028AE RID: 10414
		Prefetchit0_m8,
		// Token: 0x040028AF RID: 10415
		Aadd_m32_r32,
		// Token: 0x040028B0 RID: 10416
		Aadd_m64_r64,
		// Token: 0x040028B1 RID: 10417
		Aand_m32_r32,
		// Token: 0x040028B2 RID: 10418
		Aand_m64_r64,
		// Token: 0x040028B3 RID: 10419
		Axor_m32_r32,
		// Token: 0x040028B4 RID: 10420
		Axor_m64_r64,
		// Token: 0x040028B5 RID: 10421
		Aor_m32_r32,
		// Token: 0x040028B6 RID: 10422
		Aor_m64_r64,
		// Token: 0x040028B7 RID: 10423
		VEX_Vpdpbuud_xmm_xmm_xmmm128,
		// Token: 0x040028B8 RID: 10424
		VEX_Vpdpbuud_ymm_ymm_ymmm256,
		// Token: 0x040028B9 RID: 10425
		VEX_Vpdpbsud_xmm_xmm_xmmm128,
		// Token: 0x040028BA RID: 10426
		VEX_Vpdpbsud_ymm_ymm_ymmm256,
		// Token: 0x040028BB RID: 10427
		VEX_Vpdpbssd_xmm_xmm_xmmm128,
		// Token: 0x040028BC RID: 10428
		VEX_Vpdpbssd_ymm_ymm_ymmm256,
		// Token: 0x040028BD RID: 10429
		VEX_Vpdpbuuds_xmm_xmm_xmmm128,
		// Token: 0x040028BE RID: 10430
		VEX_Vpdpbuuds_ymm_ymm_ymmm256,
		// Token: 0x040028BF RID: 10431
		VEX_Vpdpbsuds_xmm_xmm_xmmm128,
		// Token: 0x040028C0 RID: 10432
		VEX_Vpdpbsuds_ymm_ymm_ymmm256,
		// Token: 0x040028C1 RID: 10433
		VEX_Vpdpbssds_xmm_xmm_xmmm128,
		// Token: 0x040028C2 RID: 10434
		VEX_Vpdpbssds_ymm_ymm_ymmm256,
		// Token: 0x040028C3 RID: 10435
		VEX_Tdpfp16ps_tmm_tmm_tmm,
		// Token: 0x040028C4 RID: 10436
		VEX_Vcvtneps2bf16_xmm_xmmm128,
		// Token: 0x040028C5 RID: 10437
		VEX_Vcvtneps2bf16_xmm_ymmm256,
		// Token: 0x040028C6 RID: 10438
		VEX_Vcvtneoph2ps_xmm_m128,
		// Token: 0x040028C7 RID: 10439
		VEX_Vcvtneoph2ps_ymm_m256,
		// Token: 0x040028C8 RID: 10440
		VEX_Vcvtneeph2ps_xmm_m128,
		// Token: 0x040028C9 RID: 10441
		VEX_Vcvtneeph2ps_ymm_m256,
		// Token: 0x040028CA RID: 10442
		VEX_Vcvtneebf162ps_xmm_m128,
		// Token: 0x040028CB RID: 10443
		VEX_Vcvtneebf162ps_ymm_m256,
		// Token: 0x040028CC RID: 10444
		VEX_Vcvtneobf162ps_xmm_m128,
		// Token: 0x040028CD RID: 10445
		VEX_Vcvtneobf162ps_ymm_m256,
		// Token: 0x040028CE RID: 10446
		VEX_Vbcstnesh2ps_xmm_m16,
		// Token: 0x040028CF RID: 10447
		VEX_Vbcstnesh2ps_ymm_m16,
		// Token: 0x040028D0 RID: 10448
		VEX_Vbcstnebf162ps_xmm_m16,
		// Token: 0x040028D1 RID: 10449
		VEX_Vbcstnebf162ps_ymm_m16,
		// Token: 0x040028D2 RID: 10450
		VEX_Vpmadd52luq_xmm_xmm_xmmm128,
		// Token: 0x040028D3 RID: 10451
		VEX_Vpmadd52luq_ymm_ymm_ymmm256,
		// Token: 0x040028D4 RID: 10452
		VEX_Vpmadd52huq_xmm_xmm_xmmm128,
		// Token: 0x040028D5 RID: 10453
		VEX_Vpmadd52huq_ymm_ymm_ymmm256,
		// Token: 0x040028D6 RID: 10454
		VEX_Cmpoxadd_m32_r32_r32,
		// Token: 0x040028D7 RID: 10455
		VEX_Cmpoxadd_m64_r64_r64,
		// Token: 0x040028D8 RID: 10456
		VEX_Cmpnoxadd_m32_r32_r32,
		// Token: 0x040028D9 RID: 10457
		VEX_Cmpnoxadd_m64_r64_r64,
		// Token: 0x040028DA RID: 10458
		VEX_Cmpbxadd_m32_r32_r32,
		// Token: 0x040028DB RID: 10459
		VEX_Cmpbxadd_m64_r64_r64,
		// Token: 0x040028DC RID: 10460
		VEX_Cmpnbxadd_m32_r32_r32,
		// Token: 0x040028DD RID: 10461
		VEX_Cmpnbxadd_m64_r64_r64,
		// Token: 0x040028DE RID: 10462
		VEX_Cmpzxadd_m32_r32_r32,
		// Token: 0x040028DF RID: 10463
		VEX_Cmpzxadd_m64_r64_r64,
		// Token: 0x040028E0 RID: 10464
		VEX_Cmpnzxadd_m32_r32_r32,
		// Token: 0x040028E1 RID: 10465
		VEX_Cmpnzxadd_m64_r64_r64,
		// Token: 0x040028E2 RID: 10466
		VEX_Cmpbexadd_m32_r32_r32,
		// Token: 0x040028E3 RID: 10467
		VEX_Cmpbexadd_m64_r64_r64,
		// Token: 0x040028E4 RID: 10468
		VEX_Cmpnbexadd_m32_r32_r32,
		// Token: 0x040028E5 RID: 10469
		VEX_Cmpnbexadd_m64_r64_r64,
		// Token: 0x040028E6 RID: 10470
		VEX_Cmpsxadd_m32_r32_r32,
		// Token: 0x040028E7 RID: 10471
		VEX_Cmpsxadd_m64_r64_r64,
		// Token: 0x040028E8 RID: 10472
		VEX_Cmpnsxadd_m32_r32_r32,
		// Token: 0x040028E9 RID: 10473
		VEX_Cmpnsxadd_m64_r64_r64,
		// Token: 0x040028EA RID: 10474
		VEX_Cmppxadd_m32_r32_r32,
		// Token: 0x040028EB RID: 10475
		VEX_Cmppxadd_m64_r64_r64,
		// Token: 0x040028EC RID: 10476
		VEX_Cmpnpxadd_m32_r32_r32,
		// Token: 0x040028ED RID: 10477
		VEX_Cmpnpxadd_m64_r64_r64,
		// Token: 0x040028EE RID: 10478
		VEX_Cmplxadd_m32_r32_r32,
		// Token: 0x040028EF RID: 10479
		VEX_Cmplxadd_m64_r64_r64,
		// Token: 0x040028F0 RID: 10480
		VEX_Cmpnlxadd_m32_r32_r32,
		// Token: 0x040028F1 RID: 10481
		VEX_Cmpnlxadd_m64_r64_r64,
		// Token: 0x040028F2 RID: 10482
		VEX_Cmplexadd_m32_r32_r32,
		// Token: 0x040028F3 RID: 10483
		VEX_Cmplexadd_m64_r64_r64,
		// Token: 0x040028F4 RID: 10484
		VEX_Cmpnlexadd_m32_r32_r32,
		// Token: 0x040028F5 RID: 10485
		VEX_Cmpnlexadd_m64_r64_r64,
		// Token: 0x040028F6 RID: 10486
		VEX_Tcmmrlfp16ps_tmm_tmm_tmm,
		// Token: 0x040028F7 RID: 10487
		VEX_Tcmmimfp16ps_tmm_tmm_tmm,
		// Token: 0x040028F8 RID: 10488
		Pbndkb,
		// Token: 0x040028F9 RID: 10489
		VEX_Vsha512rnds2_ymm_ymm_xmm,
		// Token: 0x040028FA RID: 10490
		VEX_Vsha512msg1_ymm_xmm,
		// Token: 0x040028FB RID: 10491
		VEX_Vsha512msg2_ymm_ymm,
		// Token: 0x040028FC RID: 10492
		VEX_Vpdpwuud_xmm_xmm_xmmm128,
		// Token: 0x040028FD RID: 10493
		VEX_Vpdpwuud_ymm_ymm_ymmm256,
		// Token: 0x040028FE RID: 10494
		VEX_Vpdpwusd_xmm_xmm_xmmm128,
		// Token: 0x040028FF RID: 10495
		VEX_Vpdpwusd_ymm_ymm_ymmm256,
		// Token: 0x04002900 RID: 10496
		VEX_Vpdpwsud_xmm_xmm_xmmm128,
		// Token: 0x04002901 RID: 10497
		VEX_Vpdpwsud_ymm_ymm_ymmm256,
		// Token: 0x04002902 RID: 10498
		VEX_Vpdpwuuds_xmm_xmm_xmmm128,
		// Token: 0x04002903 RID: 10499
		VEX_Vpdpwuuds_ymm_ymm_ymmm256,
		// Token: 0x04002904 RID: 10500
		VEX_Vpdpwusds_xmm_xmm_xmmm128,
		// Token: 0x04002905 RID: 10501
		VEX_Vpdpwusds_ymm_ymm_ymmm256,
		// Token: 0x04002906 RID: 10502
		VEX_Vpdpwsuds_xmm_xmm_xmmm128,
		// Token: 0x04002907 RID: 10503
		VEX_Vpdpwsuds_ymm_ymm_ymmm256,
		// Token: 0x04002908 RID: 10504
		VEX_Vsm3msg1_xmm_xmm_xmmm128,
		// Token: 0x04002909 RID: 10505
		VEX_Vsm3msg2_xmm_xmm_xmmm128,
		// Token: 0x0400290A RID: 10506
		VEX_Vsm4key4_xmm_xmm_xmmm128,
		// Token: 0x0400290B RID: 10507
		VEX_Vsm4key4_ymm_ymm_ymmm256,
		// Token: 0x0400290C RID: 10508
		VEX_Vsm4rnds4_xmm_xmm_xmmm128,
		// Token: 0x0400290D RID: 10509
		VEX_Vsm4rnds4_ymm_ymm_ymmm256,
		// Token: 0x0400290E RID: 10510
		VEX_Vsm3rnds2_xmm_xmm_xmmm128_imm8
	}
}
