using System;

namespace Iced.Intel
{
	// Token: 0x02000628 RID: 1576
	internal enum MemorySize
	{
		// Token: 0x04002A2F RID: 10799
		Unknown,
		// Token: 0x04002A30 RID: 10800
		UInt8,
		// Token: 0x04002A31 RID: 10801
		UInt16,
		// Token: 0x04002A32 RID: 10802
		UInt32,
		// Token: 0x04002A33 RID: 10803
		UInt52,
		// Token: 0x04002A34 RID: 10804
		UInt64,
		// Token: 0x04002A35 RID: 10805
		UInt128,
		// Token: 0x04002A36 RID: 10806
		UInt256,
		// Token: 0x04002A37 RID: 10807
		UInt512,
		// Token: 0x04002A38 RID: 10808
		Int8,
		// Token: 0x04002A39 RID: 10809
		Int16,
		// Token: 0x04002A3A RID: 10810
		Int32,
		// Token: 0x04002A3B RID: 10811
		Int64,
		// Token: 0x04002A3C RID: 10812
		Int128,
		// Token: 0x04002A3D RID: 10813
		Int256,
		// Token: 0x04002A3E RID: 10814
		Int512,
		// Token: 0x04002A3F RID: 10815
		SegPtr16,
		// Token: 0x04002A40 RID: 10816
		SegPtr32,
		// Token: 0x04002A41 RID: 10817
		SegPtr64,
		// Token: 0x04002A42 RID: 10818
		WordOffset,
		// Token: 0x04002A43 RID: 10819
		DwordOffset,
		// Token: 0x04002A44 RID: 10820
		QwordOffset,
		// Token: 0x04002A45 RID: 10821
		Bound16_WordWord,
		// Token: 0x04002A46 RID: 10822
		Bound32_DwordDword,
		// Token: 0x04002A47 RID: 10823
		Bnd32,
		// Token: 0x04002A48 RID: 10824
		Bnd64,
		// Token: 0x04002A49 RID: 10825
		Fword6,
		// Token: 0x04002A4A RID: 10826
		Fword10,
		// Token: 0x04002A4B RID: 10827
		Float16,
		// Token: 0x04002A4C RID: 10828
		Float32,
		// Token: 0x04002A4D RID: 10829
		Float64,
		// Token: 0x04002A4E RID: 10830
		Float80,
		// Token: 0x04002A4F RID: 10831
		Float128,
		// Token: 0x04002A50 RID: 10832
		BFloat16,
		// Token: 0x04002A51 RID: 10833
		FpuEnv14,
		// Token: 0x04002A52 RID: 10834
		FpuEnv28,
		// Token: 0x04002A53 RID: 10835
		FpuState94,
		// Token: 0x04002A54 RID: 10836
		FpuState108,
		// Token: 0x04002A55 RID: 10837
		Fxsave_512Byte,
		// Token: 0x04002A56 RID: 10838
		Fxsave64_512Byte,
		// Token: 0x04002A57 RID: 10839
		Xsave,
		// Token: 0x04002A58 RID: 10840
		Xsave64,
		// Token: 0x04002A59 RID: 10841
		Bcd,
		// Token: 0x04002A5A RID: 10842
		Tilecfg,
		// Token: 0x04002A5B RID: 10843
		Tile,
		// Token: 0x04002A5C RID: 10844
		SegmentDescSelector,
		// Token: 0x04002A5D RID: 10845
		KLHandleAes128,
		// Token: 0x04002A5E RID: 10846
		KLHandleAes256,
		// Token: 0x04002A5F RID: 10847
		Packed16_UInt8,
		// Token: 0x04002A60 RID: 10848
		Packed16_Int8,
		// Token: 0x04002A61 RID: 10849
		Packed32_UInt8,
		// Token: 0x04002A62 RID: 10850
		Packed32_Int8,
		// Token: 0x04002A63 RID: 10851
		Packed32_UInt16,
		// Token: 0x04002A64 RID: 10852
		Packed32_Int16,
		// Token: 0x04002A65 RID: 10853
		Packed32_Float16,
		// Token: 0x04002A66 RID: 10854
		Packed32_BFloat16,
		// Token: 0x04002A67 RID: 10855
		Packed64_UInt8,
		// Token: 0x04002A68 RID: 10856
		Packed64_Int8,
		// Token: 0x04002A69 RID: 10857
		Packed64_UInt16,
		// Token: 0x04002A6A RID: 10858
		Packed64_Int16,
		// Token: 0x04002A6B RID: 10859
		Packed64_UInt32,
		// Token: 0x04002A6C RID: 10860
		Packed64_Int32,
		// Token: 0x04002A6D RID: 10861
		Packed64_Float16,
		// Token: 0x04002A6E RID: 10862
		Packed64_Float32,
		// Token: 0x04002A6F RID: 10863
		Packed128_UInt8,
		// Token: 0x04002A70 RID: 10864
		Packed128_Int8,
		// Token: 0x04002A71 RID: 10865
		Packed128_UInt16,
		// Token: 0x04002A72 RID: 10866
		Packed128_Int16,
		// Token: 0x04002A73 RID: 10867
		Packed128_UInt32,
		// Token: 0x04002A74 RID: 10868
		Packed128_Int32,
		// Token: 0x04002A75 RID: 10869
		Packed128_UInt52,
		// Token: 0x04002A76 RID: 10870
		Packed128_UInt64,
		// Token: 0x04002A77 RID: 10871
		Packed128_Int64,
		// Token: 0x04002A78 RID: 10872
		Packed128_Float16,
		// Token: 0x04002A79 RID: 10873
		Packed128_Float32,
		// Token: 0x04002A7A RID: 10874
		Packed128_Float64,
		// Token: 0x04002A7B RID: 10875
		Packed128_BFloat16,
		// Token: 0x04002A7C RID: 10876
		Packed128_2xFloat16,
		// Token: 0x04002A7D RID: 10877
		Packed128_2xBFloat16,
		// Token: 0x04002A7E RID: 10878
		Packed256_UInt8,
		// Token: 0x04002A7F RID: 10879
		Packed256_Int8,
		// Token: 0x04002A80 RID: 10880
		Packed256_UInt16,
		// Token: 0x04002A81 RID: 10881
		Packed256_Int16,
		// Token: 0x04002A82 RID: 10882
		Packed256_UInt32,
		// Token: 0x04002A83 RID: 10883
		Packed256_Int32,
		// Token: 0x04002A84 RID: 10884
		Packed256_UInt52,
		// Token: 0x04002A85 RID: 10885
		Packed256_UInt64,
		// Token: 0x04002A86 RID: 10886
		Packed256_Int64,
		// Token: 0x04002A87 RID: 10887
		Packed256_UInt128,
		// Token: 0x04002A88 RID: 10888
		Packed256_Int128,
		// Token: 0x04002A89 RID: 10889
		Packed256_Float16,
		// Token: 0x04002A8A RID: 10890
		Packed256_Float32,
		// Token: 0x04002A8B RID: 10891
		Packed256_Float64,
		// Token: 0x04002A8C RID: 10892
		Packed256_Float128,
		// Token: 0x04002A8D RID: 10893
		Packed256_BFloat16,
		// Token: 0x04002A8E RID: 10894
		Packed256_2xFloat16,
		// Token: 0x04002A8F RID: 10895
		Packed256_2xBFloat16,
		// Token: 0x04002A90 RID: 10896
		Packed512_UInt8,
		// Token: 0x04002A91 RID: 10897
		Packed512_Int8,
		// Token: 0x04002A92 RID: 10898
		Packed512_UInt16,
		// Token: 0x04002A93 RID: 10899
		Packed512_Int16,
		// Token: 0x04002A94 RID: 10900
		Packed512_UInt32,
		// Token: 0x04002A95 RID: 10901
		Packed512_Int32,
		// Token: 0x04002A96 RID: 10902
		Packed512_UInt52,
		// Token: 0x04002A97 RID: 10903
		Packed512_UInt64,
		// Token: 0x04002A98 RID: 10904
		Packed512_Int64,
		// Token: 0x04002A99 RID: 10905
		Packed512_UInt128,
		// Token: 0x04002A9A RID: 10906
		Packed512_Float16,
		// Token: 0x04002A9B RID: 10907
		Packed512_Float32,
		// Token: 0x04002A9C RID: 10908
		Packed512_Float64,
		// Token: 0x04002A9D RID: 10909
		Packed512_2xFloat16,
		// Token: 0x04002A9E RID: 10910
		Packed512_2xBFloat16,
		// Token: 0x04002A9F RID: 10911
		Broadcast32_Float16,
		// Token: 0x04002AA0 RID: 10912
		Broadcast64_UInt32,
		// Token: 0x04002AA1 RID: 10913
		Broadcast64_Int32,
		// Token: 0x04002AA2 RID: 10914
		Broadcast64_Float16,
		// Token: 0x04002AA3 RID: 10915
		Broadcast64_Float32,
		// Token: 0x04002AA4 RID: 10916
		Broadcast128_Int16,
		// Token: 0x04002AA5 RID: 10917
		Broadcast128_UInt16,
		// Token: 0x04002AA6 RID: 10918
		Broadcast128_UInt32,
		// Token: 0x04002AA7 RID: 10919
		Broadcast128_Int32,
		// Token: 0x04002AA8 RID: 10920
		Broadcast128_UInt52,
		// Token: 0x04002AA9 RID: 10921
		Broadcast128_UInt64,
		// Token: 0x04002AAA RID: 10922
		Broadcast128_Int64,
		// Token: 0x04002AAB RID: 10923
		Broadcast128_Float16,
		// Token: 0x04002AAC RID: 10924
		Broadcast128_Float32,
		// Token: 0x04002AAD RID: 10925
		Broadcast128_Float64,
		// Token: 0x04002AAE RID: 10926
		Broadcast128_2xInt16,
		// Token: 0x04002AAF RID: 10927
		Broadcast128_2xInt32,
		// Token: 0x04002AB0 RID: 10928
		Broadcast128_2xUInt32,
		// Token: 0x04002AB1 RID: 10929
		Broadcast128_2xFloat16,
		// Token: 0x04002AB2 RID: 10930
		Broadcast128_2xBFloat16,
		// Token: 0x04002AB3 RID: 10931
		Broadcast256_Int16,
		// Token: 0x04002AB4 RID: 10932
		Broadcast256_UInt16,
		// Token: 0x04002AB5 RID: 10933
		Broadcast256_UInt32,
		// Token: 0x04002AB6 RID: 10934
		Broadcast256_Int32,
		// Token: 0x04002AB7 RID: 10935
		Broadcast256_UInt52,
		// Token: 0x04002AB8 RID: 10936
		Broadcast256_UInt64,
		// Token: 0x04002AB9 RID: 10937
		Broadcast256_Int64,
		// Token: 0x04002ABA RID: 10938
		Broadcast256_Float16,
		// Token: 0x04002ABB RID: 10939
		Broadcast256_Float32,
		// Token: 0x04002ABC RID: 10940
		Broadcast256_Float64,
		// Token: 0x04002ABD RID: 10941
		Broadcast256_2xInt16,
		// Token: 0x04002ABE RID: 10942
		Broadcast256_2xInt32,
		// Token: 0x04002ABF RID: 10943
		Broadcast256_2xUInt32,
		// Token: 0x04002AC0 RID: 10944
		Broadcast256_2xFloat16,
		// Token: 0x04002AC1 RID: 10945
		Broadcast256_2xBFloat16,
		// Token: 0x04002AC2 RID: 10946
		Broadcast512_Int16,
		// Token: 0x04002AC3 RID: 10947
		Broadcast512_UInt16,
		// Token: 0x04002AC4 RID: 10948
		Broadcast512_UInt32,
		// Token: 0x04002AC5 RID: 10949
		Broadcast512_Int32,
		// Token: 0x04002AC6 RID: 10950
		Broadcast512_UInt52,
		// Token: 0x04002AC7 RID: 10951
		Broadcast512_UInt64,
		// Token: 0x04002AC8 RID: 10952
		Broadcast512_Int64,
		// Token: 0x04002AC9 RID: 10953
		Broadcast512_Float16,
		// Token: 0x04002ACA RID: 10954
		Broadcast512_Float32,
		// Token: 0x04002ACB RID: 10955
		Broadcast512_Float64,
		// Token: 0x04002ACC RID: 10956
		Broadcast512_2xFloat16,
		// Token: 0x04002ACD RID: 10957
		Broadcast512_2xInt16,
		// Token: 0x04002ACE RID: 10958
		Broadcast512_2xUInt32,
		// Token: 0x04002ACF RID: 10959
		Broadcast512_2xInt32,
		// Token: 0x04002AD0 RID: 10960
		Broadcast512_2xBFloat16
	}
}
