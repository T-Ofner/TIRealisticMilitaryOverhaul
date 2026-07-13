using System;
using System.ComponentModel;

namespace Iced.Intel
{
	// Token: 0x0200062F RID: 1583
	internal enum Register
	{
		// Token: 0x0400325B RID: 12891
		None,
		// Token: 0x0400325C RID: 12892
		AL,
		// Token: 0x0400325D RID: 12893
		CL,
		// Token: 0x0400325E RID: 12894
		DL,
		// Token: 0x0400325F RID: 12895
		BL,
		// Token: 0x04003260 RID: 12896
		AH,
		// Token: 0x04003261 RID: 12897
		CH,
		// Token: 0x04003262 RID: 12898
		DH,
		// Token: 0x04003263 RID: 12899
		BH,
		// Token: 0x04003264 RID: 12900
		SPL,
		// Token: 0x04003265 RID: 12901
		BPL,
		// Token: 0x04003266 RID: 12902
		SIL,
		// Token: 0x04003267 RID: 12903
		DIL,
		// Token: 0x04003268 RID: 12904
		R8L,
		// Token: 0x04003269 RID: 12905
		R9L,
		// Token: 0x0400326A RID: 12906
		R10L,
		// Token: 0x0400326B RID: 12907
		R11L,
		// Token: 0x0400326C RID: 12908
		R12L,
		// Token: 0x0400326D RID: 12909
		R13L,
		// Token: 0x0400326E RID: 12910
		R14L,
		// Token: 0x0400326F RID: 12911
		R15L,
		// Token: 0x04003270 RID: 12912
		AX,
		// Token: 0x04003271 RID: 12913
		CX,
		// Token: 0x04003272 RID: 12914
		DX,
		// Token: 0x04003273 RID: 12915
		BX,
		// Token: 0x04003274 RID: 12916
		SP,
		// Token: 0x04003275 RID: 12917
		BP,
		// Token: 0x04003276 RID: 12918
		SI,
		// Token: 0x04003277 RID: 12919
		DI,
		// Token: 0x04003278 RID: 12920
		R8W,
		// Token: 0x04003279 RID: 12921
		R9W,
		// Token: 0x0400327A RID: 12922
		R10W,
		// Token: 0x0400327B RID: 12923
		R11W,
		// Token: 0x0400327C RID: 12924
		R12W,
		// Token: 0x0400327D RID: 12925
		R13W,
		// Token: 0x0400327E RID: 12926
		R14W,
		// Token: 0x0400327F RID: 12927
		R15W,
		// Token: 0x04003280 RID: 12928
		EAX,
		// Token: 0x04003281 RID: 12929
		ECX,
		// Token: 0x04003282 RID: 12930
		EDX,
		// Token: 0x04003283 RID: 12931
		EBX,
		// Token: 0x04003284 RID: 12932
		ESP,
		// Token: 0x04003285 RID: 12933
		EBP,
		// Token: 0x04003286 RID: 12934
		ESI,
		// Token: 0x04003287 RID: 12935
		EDI,
		// Token: 0x04003288 RID: 12936
		R8D,
		// Token: 0x04003289 RID: 12937
		R9D,
		// Token: 0x0400328A RID: 12938
		R10D,
		// Token: 0x0400328B RID: 12939
		R11D,
		// Token: 0x0400328C RID: 12940
		R12D,
		// Token: 0x0400328D RID: 12941
		R13D,
		// Token: 0x0400328E RID: 12942
		R14D,
		// Token: 0x0400328F RID: 12943
		R15D,
		// Token: 0x04003290 RID: 12944
		RAX,
		// Token: 0x04003291 RID: 12945
		RCX,
		// Token: 0x04003292 RID: 12946
		RDX,
		// Token: 0x04003293 RID: 12947
		RBX,
		// Token: 0x04003294 RID: 12948
		RSP,
		// Token: 0x04003295 RID: 12949
		RBP,
		// Token: 0x04003296 RID: 12950
		RSI,
		// Token: 0x04003297 RID: 12951
		RDI,
		// Token: 0x04003298 RID: 12952
		R8,
		// Token: 0x04003299 RID: 12953
		R9,
		// Token: 0x0400329A RID: 12954
		R10,
		// Token: 0x0400329B RID: 12955
		R11,
		// Token: 0x0400329C RID: 12956
		R12,
		// Token: 0x0400329D RID: 12957
		R13,
		// Token: 0x0400329E RID: 12958
		R14,
		// Token: 0x0400329F RID: 12959
		R15,
		// Token: 0x040032A0 RID: 12960
		EIP,
		// Token: 0x040032A1 RID: 12961
		RIP,
		// Token: 0x040032A2 RID: 12962
		ES,
		// Token: 0x040032A3 RID: 12963
		CS,
		// Token: 0x040032A4 RID: 12964
		SS,
		// Token: 0x040032A5 RID: 12965
		DS,
		// Token: 0x040032A6 RID: 12966
		FS,
		// Token: 0x040032A7 RID: 12967
		GS,
		// Token: 0x040032A8 RID: 12968
		XMM0,
		// Token: 0x040032A9 RID: 12969
		XMM1,
		// Token: 0x040032AA RID: 12970
		XMM2,
		// Token: 0x040032AB RID: 12971
		XMM3,
		// Token: 0x040032AC RID: 12972
		XMM4,
		// Token: 0x040032AD RID: 12973
		XMM5,
		// Token: 0x040032AE RID: 12974
		XMM6,
		// Token: 0x040032AF RID: 12975
		XMM7,
		// Token: 0x040032B0 RID: 12976
		XMM8,
		// Token: 0x040032B1 RID: 12977
		XMM9,
		// Token: 0x040032B2 RID: 12978
		XMM10,
		// Token: 0x040032B3 RID: 12979
		XMM11,
		// Token: 0x040032B4 RID: 12980
		XMM12,
		// Token: 0x040032B5 RID: 12981
		XMM13,
		// Token: 0x040032B6 RID: 12982
		XMM14,
		// Token: 0x040032B7 RID: 12983
		XMM15,
		// Token: 0x040032B8 RID: 12984
		XMM16,
		// Token: 0x040032B9 RID: 12985
		XMM17,
		// Token: 0x040032BA RID: 12986
		XMM18,
		// Token: 0x040032BB RID: 12987
		XMM19,
		// Token: 0x040032BC RID: 12988
		XMM20,
		// Token: 0x040032BD RID: 12989
		XMM21,
		// Token: 0x040032BE RID: 12990
		XMM22,
		// Token: 0x040032BF RID: 12991
		XMM23,
		// Token: 0x040032C0 RID: 12992
		XMM24,
		// Token: 0x040032C1 RID: 12993
		XMM25,
		// Token: 0x040032C2 RID: 12994
		XMM26,
		// Token: 0x040032C3 RID: 12995
		XMM27,
		// Token: 0x040032C4 RID: 12996
		XMM28,
		// Token: 0x040032C5 RID: 12997
		XMM29,
		// Token: 0x040032C6 RID: 12998
		XMM30,
		// Token: 0x040032C7 RID: 12999
		XMM31,
		// Token: 0x040032C8 RID: 13000
		YMM0,
		// Token: 0x040032C9 RID: 13001
		YMM1,
		// Token: 0x040032CA RID: 13002
		YMM2,
		// Token: 0x040032CB RID: 13003
		YMM3,
		// Token: 0x040032CC RID: 13004
		YMM4,
		// Token: 0x040032CD RID: 13005
		YMM5,
		// Token: 0x040032CE RID: 13006
		YMM6,
		// Token: 0x040032CF RID: 13007
		YMM7,
		// Token: 0x040032D0 RID: 13008
		YMM8,
		// Token: 0x040032D1 RID: 13009
		YMM9,
		// Token: 0x040032D2 RID: 13010
		YMM10,
		// Token: 0x040032D3 RID: 13011
		YMM11,
		// Token: 0x040032D4 RID: 13012
		YMM12,
		// Token: 0x040032D5 RID: 13013
		YMM13,
		// Token: 0x040032D6 RID: 13014
		YMM14,
		// Token: 0x040032D7 RID: 13015
		YMM15,
		// Token: 0x040032D8 RID: 13016
		YMM16,
		// Token: 0x040032D9 RID: 13017
		YMM17,
		// Token: 0x040032DA RID: 13018
		YMM18,
		// Token: 0x040032DB RID: 13019
		YMM19,
		// Token: 0x040032DC RID: 13020
		YMM20,
		// Token: 0x040032DD RID: 13021
		YMM21,
		// Token: 0x040032DE RID: 13022
		YMM22,
		// Token: 0x040032DF RID: 13023
		YMM23,
		// Token: 0x040032E0 RID: 13024
		YMM24,
		// Token: 0x040032E1 RID: 13025
		YMM25,
		// Token: 0x040032E2 RID: 13026
		YMM26,
		// Token: 0x040032E3 RID: 13027
		YMM27,
		// Token: 0x040032E4 RID: 13028
		YMM28,
		// Token: 0x040032E5 RID: 13029
		YMM29,
		// Token: 0x040032E6 RID: 13030
		YMM30,
		// Token: 0x040032E7 RID: 13031
		YMM31,
		// Token: 0x040032E8 RID: 13032
		ZMM0,
		// Token: 0x040032E9 RID: 13033
		ZMM1,
		// Token: 0x040032EA RID: 13034
		ZMM2,
		// Token: 0x040032EB RID: 13035
		ZMM3,
		// Token: 0x040032EC RID: 13036
		ZMM4,
		// Token: 0x040032ED RID: 13037
		ZMM5,
		// Token: 0x040032EE RID: 13038
		ZMM6,
		// Token: 0x040032EF RID: 13039
		ZMM7,
		// Token: 0x040032F0 RID: 13040
		ZMM8,
		// Token: 0x040032F1 RID: 13041
		ZMM9,
		// Token: 0x040032F2 RID: 13042
		ZMM10,
		// Token: 0x040032F3 RID: 13043
		ZMM11,
		// Token: 0x040032F4 RID: 13044
		ZMM12,
		// Token: 0x040032F5 RID: 13045
		ZMM13,
		// Token: 0x040032F6 RID: 13046
		ZMM14,
		// Token: 0x040032F7 RID: 13047
		ZMM15,
		// Token: 0x040032F8 RID: 13048
		ZMM16,
		// Token: 0x040032F9 RID: 13049
		ZMM17,
		// Token: 0x040032FA RID: 13050
		ZMM18,
		// Token: 0x040032FB RID: 13051
		ZMM19,
		// Token: 0x040032FC RID: 13052
		ZMM20,
		// Token: 0x040032FD RID: 13053
		ZMM21,
		// Token: 0x040032FE RID: 13054
		ZMM22,
		// Token: 0x040032FF RID: 13055
		ZMM23,
		// Token: 0x04003300 RID: 13056
		ZMM24,
		// Token: 0x04003301 RID: 13057
		ZMM25,
		// Token: 0x04003302 RID: 13058
		ZMM26,
		// Token: 0x04003303 RID: 13059
		ZMM27,
		// Token: 0x04003304 RID: 13060
		ZMM28,
		// Token: 0x04003305 RID: 13061
		ZMM29,
		// Token: 0x04003306 RID: 13062
		ZMM30,
		// Token: 0x04003307 RID: 13063
		ZMM31,
		// Token: 0x04003308 RID: 13064
		K0,
		// Token: 0x04003309 RID: 13065
		K1,
		// Token: 0x0400330A RID: 13066
		K2,
		// Token: 0x0400330B RID: 13067
		K3,
		// Token: 0x0400330C RID: 13068
		K4,
		// Token: 0x0400330D RID: 13069
		K5,
		// Token: 0x0400330E RID: 13070
		K6,
		// Token: 0x0400330F RID: 13071
		K7,
		// Token: 0x04003310 RID: 13072
		BND0,
		// Token: 0x04003311 RID: 13073
		BND1,
		// Token: 0x04003312 RID: 13074
		BND2,
		// Token: 0x04003313 RID: 13075
		BND3,
		// Token: 0x04003314 RID: 13076
		CR0,
		// Token: 0x04003315 RID: 13077
		CR1,
		// Token: 0x04003316 RID: 13078
		CR2,
		// Token: 0x04003317 RID: 13079
		CR3,
		// Token: 0x04003318 RID: 13080
		CR4,
		// Token: 0x04003319 RID: 13081
		CR5,
		// Token: 0x0400331A RID: 13082
		CR6,
		// Token: 0x0400331B RID: 13083
		CR7,
		// Token: 0x0400331C RID: 13084
		CR8,
		// Token: 0x0400331D RID: 13085
		CR9,
		// Token: 0x0400331E RID: 13086
		CR10,
		// Token: 0x0400331F RID: 13087
		CR11,
		// Token: 0x04003320 RID: 13088
		CR12,
		// Token: 0x04003321 RID: 13089
		CR13,
		// Token: 0x04003322 RID: 13090
		CR14,
		// Token: 0x04003323 RID: 13091
		CR15,
		// Token: 0x04003324 RID: 13092
		DR0,
		// Token: 0x04003325 RID: 13093
		DR1,
		// Token: 0x04003326 RID: 13094
		DR2,
		// Token: 0x04003327 RID: 13095
		DR3,
		// Token: 0x04003328 RID: 13096
		DR4,
		// Token: 0x04003329 RID: 13097
		DR5,
		// Token: 0x0400332A RID: 13098
		DR6,
		// Token: 0x0400332B RID: 13099
		DR7,
		// Token: 0x0400332C RID: 13100
		DR8,
		// Token: 0x0400332D RID: 13101
		DR9,
		// Token: 0x0400332E RID: 13102
		DR10,
		// Token: 0x0400332F RID: 13103
		DR11,
		// Token: 0x04003330 RID: 13104
		DR12,
		// Token: 0x04003331 RID: 13105
		DR13,
		// Token: 0x04003332 RID: 13106
		DR14,
		// Token: 0x04003333 RID: 13107
		DR15,
		// Token: 0x04003334 RID: 13108
		ST0,
		// Token: 0x04003335 RID: 13109
		ST1,
		// Token: 0x04003336 RID: 13110
		ST2,
		// Token: 0x04003337 RID: 13111
		ST3,
		// Token: 0x04003338 RID: 13112
		ST4,
		// Token: 0x04003339 RID: 13113
		ST5,
		// Token: 0x0400333A RID: 13114
		ST6,
		// Token: 0x0400333B RID: 13115
		ST7,
		// Token: 0x0400333C RID: 13116
		MM0,
		// Token: 0x0400333D RID: 13117
		MM1,
		// Token: 0x0400333E RID: 13118
		MM2,
		// Token: 0x0400333F RID: 13119
		MM3,
		// Token: 0x04003340 RID: 13120
		MM4,
		// Token: 0x04003341 RID: 13121
		MM5,
		// Token: 0x04003342 RID: 13122
		MM6,
		// Token: 0x04003343 RID: 13123
		MM7,
		// Token: 0x04003344 RID: 13124
		TR0,
		// Token: 0x04003345 RID: 13125
		TR1,
		// Token: 0x04003346 RID: 13126
		TR2,
		// Token: 0x04003347 RID: 13127
		TR3,
		// Token: 0x04003348 RID: 13128
		TR4,
		// Token: 0x04003349 RID: 13129
		TR5,
		// Token: 0x0400334A RID: 13130
		TR6,
		// Token: 0x0400334B RID: 13131
		TR7,
		// Token: 0x0400334C RID: 13132
		TMM0,
		// Token: 0x0400334D RID: 13133
		TMM1,
		// Token: 0x0400334E RID: 13134
		TMM2,
		// Token: 0x0400334F RID: 13135
		TMM3,
		// Token: 0x04003350 RID: 13136
		TMM4,
		// Token: 0x04003351 RID: 13137
		TMM5,
		// Token: 0x04003352 RID: 13138
		TMM6,
		// Token: 0x04003353 RID: 13139
		TMM7,
		// Token: 0x04003354 RID: 13140
		[Obsolete("Not part of the public API", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		DontUse0,
		// Token: 0x04003355 RID: 13141
		[Obsolete("Not part of the public API", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		DontUseFA,
		// Token: 0x04003356 RID: 13142
		[Obsolete("Not part of the public API", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		DontUseFB,
		// Token: 0x04003357 RID: 13143
		[Obsolete("Not part of the public API", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		DontUseFC,
		// Token: 0x04003358 RID: 13144
		[Obsolete("Not part of the public API", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		DontUseFD,
		// Token: 0x04003359 RID: 13145
		[Obsolete("Not part of the public API", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		DontUseFE,
		// Token: 0x0400335A RID: 13146
		[Obsolete("Not part of the public API", false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		DontUseFF
	}
}
