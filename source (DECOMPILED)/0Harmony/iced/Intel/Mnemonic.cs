using System;

namespace Iced.Intel
{
	// Token: 0x0200062B RID: 1579
	internal enum Mnemonic
	{
		// Token: 0x04002AD9 RID: 10969
		INVALID,
		// Token: 0x04002ADA RID: 10970
		Aaa,
		// Token: 0x04002ADB RID: 10971
		Aad,
		// Token: 0x04002ADC RID: 10972
		Aam,
		// Token: 0x04002ADD RID: 10973
		Aas,
		// Token: 0x04002ADE RID: 10974
		Adc,
		// Token: 0x04002ADF RID: 10975
		Adcx,
		// Token: 0x04002AE0 RID: 10976
		Add,
		// Token: 0x04002AE1 RID: 10977
		Addpd,
		// Token: 0x04002AE2 RID: 10978
		Addps,
		// Token: 0x04002AE3 RID: 10979
		Addsd,
		// Token: 0x04002AE4 RID: 10980
		Addss,
		// Token: 0x04002AE5 RID: 10981
		Addsubpd,
		// Token: 0x04002AE6 RID: 10982
		Addsubps,
		// Token: 0x04002AE7 RID: 10983
		Adox,
		// Token: 0x04002AE8 RID: 10984
		Aesdec,
		// Token: 0x04002AE9 RID: 10985
		Aesdeclast,
		// Token: 0x04002AEA RID: 10986
		Aesenc,
		// Token: 0x04002AEB RID: 10987
		Aesenclast,
		// Token: 0x04002AEC RID: 10988
		Aesimc,
		// Token: 0x04002AED RID: 10989
		Aeskeygenassist,
		// Token: 0x04002AEE RID: 10990
		And,
		// Token: 0x04002AEF RID: 10991
		Andn,
		// Token: 0x04002AF0 RID: 10992
		Andnpd,
		// Token: 0x04002AF1 RID: 10993
		Andnps,
		// Token: 0x04002AF2 RID: 10994
		Andpd,
		// Token: 0x04002AF3 RID: 10995
		Andps,
		// Token: 0x04002AF4 RID: 10996
		Arpl,
		// Token: 0x04002AF5 RID: 10997
		Bextr,
		// Token: 0x04002AF6 RID: 10998
		Blcfill,
		// Token: 0x04002AF7 RID: 10999
		Blci,
		// Token: 0x04002AF8 RID: 11000
		Blcic,
		// Token: 0x04002AF9 RID: 11001
		Blcmsk,
		// Token: 0x04002AFA RID: 11002
		Blcs,
		// Token: 0x04002AFB RID: 11003
		Blendpd,
		// Token: 0x04002AFC RID: 11004
		Blendps,
		// Token: 0x04002AFD RID: 11005
		Blendvpd,
		// Token: 0x04002AFE RID: 11006
		Blendvps,
		// Token: 0x04002AFF RID: 11007
		Blsfill,
		// Token: 0x04002B00 RID: 11008
		Blsi,
		// Token: 0x04002B01 RID: 11009
		Blsic,
		// Token: 0x04002B02 RID: 11010
		Blsmsk,
		// Token: 0x04002B03 RID: 11011
		Blsr,
		// Token: 0x04002B04 RID: 11012
		Bndcl,
		// Token: 0x04002B05 RID: 11013
		Bndcn,
		// Token: 0x04002B06 RID: 11014
		Bndcu,
		// Token: 0x04002B07 RID: 11015
		Bndldx,
		// Token: 0x04002B08 RID: 11016
		Bndmk,
		// Token: 0x04002B09 RID: 11017
		Bndmov,
		// Token: 0x04002B0A RID: 11018
		Bndstx,
		// Token: 0x04002B0B RID: 11019
		Bound,
		// Token: 0x04002B0C RID: 11020
		Bsf,
		// Token: 0x04002B0D RID: 11021
		Bsr,
		// Token: 0x04002B0E RID: 11022
		Bswap,
		// Token: 0x04002B0F RID: 11023
		Bt,
		// Token: 0x04002B10 RID: 11024
		Btc,
		// Token: 0x04002B11 RID: 11025
		Btr,
		// Token: 0x04002B12 RID: 11026
		Bts,
		// Token: 0x04002B13 RID: 11027
		Bzhi,
		// Token: 0x04002B14 RID: 11028
		Call,
		// Token: 0x04002B15 RID: 11029
		Cbw,
		// Token: 0x04002B16 RID: 11030
		Cdq,
		// Token: 0x04002B17 RID: 11031
		Cdqe,
		// Token: 0x04002B18 RID: 11032
		Cl1invmb,
		// Token: 0x04002B19 RID: 11033
		Clac,
		// Token: 0x04002B1A RID: 11034
		Clc,
		// Token: 0x04002B1B RID: 11035
		Cld,
		// Token: 0x04002B1C RID: 11036
		Cldemote,
		// Token: 0x04002B1D RID: 11037
		Clflush,
		// Token: 0x04002B1E RID: 11038
		Clflushopt,
		// Token: 0x04002B1F RID: 11039
		Clgi,
		// Token: 0x04002B20 RID: 11040
		Cli,
		// Token: 0x04002B21 RID: 11041
		Clrssbsy,
		// Token: 0x04002B22 RID: 11042
		Clts,
		// Token: 0x04002B23 RID: 11043
		Clwb,
		// Token: 0x04002B24 RID: 11044
		Clzero,
		// Token: 0x04002B25 RID: 11045
		Cmc,
		// Token: 0x04002B26 RID: 11046
		Cmova,
		// Token: 0x04002B27 RID: 11047
		Cmovae,
		// Token: 0x04002B28 RID: 11048
		Cmovb,
		// Token: 0x04002B29 RID: 11049
		Cmovbe,
		// Token: 0x04002B2A RID: 11050
		Cmove,
		// Token: 0x04002B2B RID: 11051
		Cmovg,
		// Token: 0x04002B2C RID: 11052
		Cmovge,
		// Token: 0x04002B2D RID: 11053
		Cmovl,
		// Token: 0x04002B2E RID: 11054
		Cmovle,
		// Token: 0x04002B2F RID: 11055
		Cmovne,
		// Token: 0x04002B30 RID: 11056
		Cmovno,
		// Token: 0x04002B31 RID: 11057
		Cmovnp,
		// Token: 0x04002B32 RID: 11058
		Cmovns,
		// Token: 0x04002B33 RID: 11059
		Cmovo,
		// Token: 0x04002B34 RID: 11060
		Cmovp,
		// Token: 0x04002B35 RID: 11061
		Cmovs,
		// Token: 0x04002B36 RID: 11062
		Cmp,
		// Token: 0x04002B37 RID: 11063
		Cmppd,
		// Token: 0x04002B38 RID: 11064
		Cmpps,
		// Token: 0x04002B39 RID: 11065
		Cmpsb,
		// Token: 0x04002B3A RID: 11066
		Cmpsd,
		// Token: 0x04002B3B RID: 11067
		Cmpsq,
		// Token: 0x04002B3C RID: 11068
		Cmpss,
		// Token: 0x04002B3D RID: 11069
		Cmpsw,
		// Token: 0x04002B3E RID: 11070
		Cmpxchg,
		// Token: 0x04002B3F RID: 11071
		Cmpxchg16b,
		// Token: 0x04002B40 RID: 11072
		Cmpxchg8b,
		// Token: 0x04002B41 RID: 11073
		Comisd,
		// Token: 0x04002B42 RID: 11074
		Comiss,
		// Token: 0x04002B43 RID: 11075
		Cpuid,
		// Token: 0x04002B44 RID: 11076
		Cqo,
		// Token: 0x04002B45 RID: 11077
		Crc32,
		// Token: 0x04002B46 RID: 11078
		Cvtdq2pd,
		// Token: 0x04002B47 RID: 11079
		Cvtdq2ps,
		// Token: 0x04002B48 RID: 11080
		Cvtpd2dq,
		// Token: 0x04002B49 RID: 11081
		Cvtpd2pi,
		// Token: 0x04002B4A RID: 11082
		Cvtpd2ps,
		// Token: 0x04002B4B RID: 11083
		Cvtpi2pd,
		// Token: 0x04002B4C RID: 11084
		Cvtpi2ps,
		// Token: 0x04002B4D RID: 11085
		Cvtps2dq,
		// Token: 0x04002B4E RID: 11086
		Cvtps2pd,
		// Token: 0x04002B4F RID: 11087
		Cvtps2pi,
		// Token: 0x04002B50 RID: 11088
		Cvtsd2si,
		// Token: 0x04002B51 RID: 11089
		Cvtsd2ss,
		// Token: 0x04002B52 RID: 11090
		Cvtsi2sd,
		// Token: 0x04002B53 RID: 11091
		Cvtsi2ss,
		// Token: 0x04002B54 RID: 11092
		Cvtss2sd,
		// Token: 0x04002B55 RID: 11093
		Cvtss2si,
		// Token: 0x04002B56 RID: 11094
		Cvttpd2dq,
		// Token: 0x04002B57 RID: 11095
		Cvttpd2pi,
		// Token: 0x04002B58 RID: 11096
		Cvttps2dq,
		// Token: 0x04002B59 RID: 11097
		Cvttps2pi,
		// Token: 0x04002B5A RID: 11098
		Cvttsd2si,
		// Token: 0x04002B5B RID: 11099
		Cvttss2si,
		// Token: 0x04002B5C RID: 11100
		Cwd,
		// Token: 0x04002B5D RID: 11101
		Cwde,
		// Token: 0x04002B5E RID: 11102
		Daa,
		// Token: 0x04002B5F RID: 11103
		Das,
		// Token: 0x04002B60 RID: 11104
		Db,
		// Token: 0x04002B61 RID: 11105
		Dd,
		// Token: 0x04002B62 RID: 11106
		Dec,
		// Token: 0x04002B63 RID: 11107
		Div,
		// Token: 0x04002B64 RID: 11108
		Divpd,
		// Token: 0x04002B65 RID: 11109
		Divps,
		// Token: 0x04002B66 RID: 11110
		Divsd,
		// Token: 0x04002B67 RID: 11111
		Divss,
		// Token: 0x04002B68 RID: 11112
		Dppd,
		// Token: 0x04002B69 RID: 11113
		Dpps,
		// Token: 0x04002B6A RID: 11114
		Dq,
		// Token: 0x04002B6B RID: 11115
		Dw,
		// Token: 0x04002B6C RID: 11116
		Emms,
		// Token: 0x04002B6D RID: 11117
		Encls,
		// Token: 0x04002B6E RID: 11118
		Enclu,
		// Token: 0x04002B6F RID: 11119
		Enclv,
		// Token: 0x04002B70 RID: 11120
		Endbr32,
		// Token: 0x04002B71 RID: 11121
		Endbr64,
		// Token: 0x04002B72 RID: 11122
		Enqcmd,
		// Token: 0x04002B73 RID: 11123
		Enqcmds,
		// Token: 0x04002B74 RID: 11124
		Enter,
		// Token: 0x04002B75 RID: 11125
		Extractps,
		// Token: 0x04002B76 RID: 11126
		Extrq,
		// Token: 0x04002B77 RID: 11127
		F2xm1,
		// Token: 0x04002B78 RID: 11128
		Fabs,
		// Token: 0x04002B79 RID: 11129
		Fadd,
		// Token: 0x04002B7A RID: 11130
		Faddp,
		// Token: 0x04002B7B RID: 11131
		Fbld,
		// Token: 0x04002B7C RID: 11132
		Fbstp,
		// Token: 0x04002B7D RID: 11133
		Fchs,
		// Token: 0x04002B7E RID: 11134
		Fclex,
		// Token: 0x04002B7F RID: 11135
		Fcmovb,
		// Token: 0x04002B80 RID: 11136
		Fcmovbe,
		// Token: 0x04002B81 RID: 11137
		Fcmove,
		// Token: 0x04002B82 RID: 11138
		Fcmovnb,
		// Token: 0x04002B83 RID: 11139
		Fcmovnbe,
		// Token: 0x04002B84 RID: 11140
		Fcmovne,
		// Token: 0x04002B85 RID: 11141
		Fcmovnu,
		// Token: 0x04002B86 RID: 11142
		Fcmovu,
		// Token: 0x04002B87 RID: 11143
		Fcom,
		// Token: 0x04002B88 RID: 11144
		Fcomi,
		// Token: 0x04002B89 RID: 11145
		Fcomip,
		// Token: 0x04002B8A RID: 11146
		Fcomp,
		// Token: 0x04002B8B RID: 11147
		Fcompp,
		// Token: 0x04002B8C RID: 11148
		Fcos,
		// Token: 0x04002B8D RID: 11149
		Fdecstp,
		// Token: 0x04002B8E RID: 11150
		Fdisi,
		// Token: 0x04002B8F RID: 11151
		Fdiv,
		// Token: 0x04002B90 RID: 11152
		Fdivp,
		// Token: 0x04002B91 RID: 11153
		Fdivr,
		// Token: 0x04002B92 RID: 11154
		Fdivrp,
		// Token: 0x04002B93 RID: 11155
		Femms,
		// Token: 0x04002B94 RID: 11156
		Feni,
		// Token: 0x04002B95 RID: 11157
		Ffree,
		// Token: 0x04002B96 RID: 11158
		Ffreep,
		// Token: 0x04002B97 RID: 11159
		Fiadd,
		// Token: 0x04002B98 RID: 11160
		Ficom,
		// Token: 0x04002B99 RID: 11161
		Ficomp,
		// Token: 0x04002B9A RID: 11162
		Fidiv,
		// Token: 0x04002B9B RID: 11163
		Fidivr,
		// Token: 0x04002B9C RID: 11164
		Fild,
		// Token: 0x04002B9D RID: 11165
		Fimul,
		// Token: 0x04002B9E RID: 11166
		Fincstp,
		// Token: 0x04002B9F RID: 11167
		Finit,
		// Token: 0x04002BA0 RID: 11168
		Fist,
		// Token: 0x04002BA1 RID: 11169
		Fistp,
		// Token: 0x04002BA2 RID: 11170
		Fisttp,
		// Token: 0x04002BA3 RID: 11171
		Fisub,
		// Token: 0x04002BA4 RID: 11172
		Fisubr,
		// Token: 0x04002BA5 RID: 11173
		Fld,
		// Token: 0x04002BA6 RID: 11174
		Fld1,
		// Token: 0x04002BA7 RID: 11175
		Fldcw,
		// Token: 0x04002BA8 RID: 11176
		Fldenv,
		// Token: 0x04002BA9 RID: 11177
		Fldl2e,
		// Token: 0x04002BAA RID: 11178
		Fldl2t,
		// Token: 0x04002BAB RID: 11179
		Fldlg2,
		// Token: 0x04002BAC RID: 11180
		Fldln2,
		// Token: 0x04002BAD RID: 11181
		Fldpi,
		// Token: 0x04002BAE RID: 11182
		Fldz,
		// Token: 0x04002BAF RID: 11183
		Fmul,
		// Token: 0x04002BB0 RID: 11184
		Fmulp,
		// Token: 0x04002BB1 RID: 11185
		Fnclex,
		// Token: 0x04002BB2 RID: 11186
		Fndisi,
		// Token: 0x04002BB3 RID: 11187
		Fneni,
		// Token: 0x04002BB4 RID: 11188
		Fninit,
		// Token: 0x04002BB5 RID: 11189
		Fnop,
		// Token: 0x04002BB6 RID: 11190
		Fnsave,
		// Token: 0x04002BB7 RID: 11191
		Fnsetpm,
		// Token: 0x04002BB8 RID: 11192
		Fnstcw,
		// Token: 0x04002BB9 RID: 11193
		Fnstenv,
		// Token: 0x04002BBA RID: 11194
		Fnstsw,
		// Token: 0x04002BBB RID: 11195
		Fpatan,
		// Token: 0x04002BBC RID: 11196
		Fprem,
		// Token: 0x04002BBD RID: 11197
		Fprem1,
		// Token: 0x04002BBE RID: 11198
		Fptan,
		// Token: 0x04002BBF RID: 11199
		Frndint,
		// Token: 0x04002BC0 RID: 11200
		Frstor,
		// Token: 0x04002BC1 RID: 11201
		Frstpm,
		// Token: 0x04002BC2 RID: 11202
		Fsave,
		// Token: 0x04002BC3 RID: 11203
		Fscale,
		// Token: 0x04002BC4 RID: 11204
		Fsetpm,
		// Token: 0x04002BC5 RID: 11205
		Fsin,
		// Token: 0x04002BC6 RID: 11206
		Fsincos,
		// Token: 0x04002BC7 RID: 11207
		Fsqrt,
		// Token: 0x04002BC8 RID: 11208
		Fst,
		// Token: 0x04002BC9 RID: 11209
		Fstcw,
		// Token: 0x04002BCA RID: 11210
		Fstdw,
		// Token: 0x04002BCB RID: 11211
		Fstenv,
		// Token: 0x04002BCC RID: 11212
		Fstp,
		// Token: 0x04002BCD RID: 11213
		Fstpnce,
		// Token: 0x04002BCE RID: 11214
		Fstsg,
		// Token: 0x04002BCF RID: 11215
		Fstsw,
		// Token: 0x04002BD0 RID: 11216
		Fsub,
		// Token: 0x04002BD1 RID: 11217
		Fsubp,
		// Token: 0x04002BD2 RID: 11218
		Fsubr,
		// Token: 0x04002BD3 RID: 11219
		Fsubrp,
		// Token: 0x04002BD4 RID: 11220
		Ftst,
		// Token: 0x04002BD5 RID: 11221
		Fucom,
		// Token: 0x04002BD6 RID: 11222
		Fucomi,
		// Token: 0x04002BD7 RID: 11223
		Fucomip,
		// Token: 0x04002BD8 RID: 11224
		Fucomp,
		// Token: 0x04002BD9 RID: 11225
		Fucompp,
		// Token: 0x04002BDA RID: 11226
		Fxam,
		// Token: 0x04002BDB RID: 11227
		Fxch,
		// Token: 0x04002BDC RID: 11228
		Fxrstor,
		// Token: 0x04002BDD RID: 11229
		Fxrstor64,
		// Token: 0x04002BDE RID: 11230
		Fxsave,
		// Token: 0x04002BDF RID: 11231
		Fxsave64,
		// Token: 0x04002BE0 RID: 11232
		Fxtract,
		// Token: 0x04002BE1 RID: 11233
		Fyl2x,
		// Token: 0x04002BE2 RID: 11234
		Fyl2xp1,
		// Token: 0x04002BE3 RID: 11235
		Getsec,
		// Token: 0x04002BE4 RID: 11236
		Gf2p8affineinvqb,
		// Token: 0x04002BE5 RID: 11237
		Gf2p8affineqb,
		// Token: 0x04002BE6 RID: 11238
		Gf2p8mulb,
		// Token: 0x04002BE7 RID: 11239
		Haddpd,
		// Token: 0x04002BE8 RID: 11240
		Haddps,
		// Token: 0x04002BE9 RID: 11241
		Hlt,
		// Token: 0x04002BEA RID: 11242
		Hsubpd,
		// Token: 0x04002BEB RID: 11243
		Hsubps,
		// Token: 0x04002BEC RID: 11244
		Ibts,
		// Token: 0x04002BED RID: 11245
		Idiv,
		// Token: 0x04002BEE RID: 11246
		Imul,
		// Token: 0x04002BEF RID: 11247
		In,
		// Token: 0x04002BF0 RID: 11248
		Inc,
		// Token: 0x04002BF1 RID: 11249
		Incsspd,
		// Token: 0x04002BF2 RID: 11250
		Incsspq,
		// Token: 0x04002BF3 RID: 11251
		Insb,
		// Token: 0x04002BF4 RID: 11252
		Insd,
		// Token: 0x04002BF5 RID: 11253
		Insertps,
		// Token: 0x04002BF6 RID: 11254
		Insertq,
		// Token: 0x04002BF7 RID: 11255
		Insw,
		// Token: 0x04002BF8 RID: 11256
		Int,
		// Token: 0x04002BF9 RID: 11257
		Int1,
		// Token: 0x04002BFA RID: 11258
		Into,
		// Token: 0x04002BFB RID: 11259
		Invd,
		// Token: 0x04002BFC RID: 11260
		Invept,
		// Token: 0x04002BFD RID: 11261
		Invlpg,
		// Token: 0x04002BFE RID: 11262
		Invlpga,
		// Token: 0x04002BFF RID: 11263
		Invpcid,
		// Token: 0x04002C00 RID: 11264
		Invvpid,
		// Token: 0x04002C01 RID: 11265
		Iret,
		// Token: 0x04002C02 RID: 11266
		Ja,
		// Token: 0x04002C03 RID: 11267
		Jae,
		// Token: 0x04002C04 RID: 11268
		Jb,
		// Token: 0x04002C05 RID: 11269
		Jbe,
		// Token: 0x04002C06 RID: 11270
		Jcxz,
		// Token: 0x04002C07 RID: 11271
		Je,
		// Token: 0x04002C08 RID: 11272
		Jecxz,
		// Token: 0x04002C09 RID: 11273
		Jg,
		// Token: 0x04002C0A RID: 11274
		Jge,
		// Token: 0x04002C0B RID: 11275
		Jl,
		// Token: 0x04002C0C RID: 11276
		Jle,
		// Token: 0x04002C0D RID: 11277
		Jmp,
		// Token: 0x04002C0E RID: 11278
		Jmpe,
		// Token: 0x04002C0F RID: 11279
		Jne,
		// Token: 0x04002C10 RID: 11280
		Jno,
		// Token: 0x04002C11 RID: 11281
		Jnp,
		// Token: 0x04002C12 RID: 11282
		Jns,
		// Token: 0x04002C13 RID: 11283
		Jo,
		// Token: 0x04002C14 RID: 11284
		Jp,
		// Token: 0x04002C15 RID: 11285
		Jrcxz,
		// Token: 0x04002C16 RID: 11286
		Js,
		// Token: 0x04002C17 RID: 11287
		Kaddb,
		// Token: 0x04002C18 RID: 11288
		Kaddd,
		// Token: 0x04002C19 RID: 11289
		Kaddq,
		// Token: 0x04002C1A RID: 11290
		Kaddw,
		// Token: 0x04002C1B RID: 11291
		Kandb,
		// Token: 0x04002C1C RID: 11292
		Kandd,
		// Token: 0x04002C1D RID: 11293
		Kandnb,
		// Token: 0x04002C1E RID: 11294
		Kandnd,
		// Token: 0x04002C1F RID: 11295
		Kandnq,
		// Token: 0x04002C20 RID: 11296
		Kandnw,
		// Token: 0x04002C21 RID: 11297
		Kandq,
		// Token: 0x04002C22 RID: 11298
		Kandw,
		// Token: 0x04002C23 RID: 11299
		Kmovb,
		// Token: 0x04002C24 RID: 11300
		Kmovd,
		// Token: 0x04002C25 RID: 11301
		Kmovq,
		// Token: 0x04002C26 RID: 11302
		Kmovw,
		// Token: 0x04002C27 RID: 11303
		Knotb,
		// Token: 0x04002C28 RID: 11304
		Knotd,
		// Token: 0x04002C29 RID: 11305
		Knotq,
		// Token: 0x04002C2A RID: 11306
		Knotw,
		// Token: 0x04002C2B RID: 11307
		Korb,
		// Token: 0x04002C2C RID: 11308
		Kord,
		// Token: 0x04002C2D RID: 11309
		Korq,
		// Token: 0x04002C2E RID: 11310
		Kortestb,
		// Token: 0x04002C2F RID: 11311
		Kortestd,
		// Token: 0x04002C30 RID: 11312
		Kortestq,
		// Token: 0x04002C31 RID: 11313
		Kortestw,
		// Token: 0x04002C32 RID: 11314
		Korw,
		// Token: 0x04002C33 RID: 11315
		Kshiftlb,
		// Token: 0x04002C34 RID: 11316
		Kshiftld,
		// Token: 0x04002C35 RID: 11317
		Kshiftlq,
		// Token: 0x04002C36 RID: 11318
		Kshiftlw,
		// Token: 0x04002C37 RID: 11319
		Kshiftrb,
		// Token: 0x04002C38 RID: 11320
		Kshiftrd,
		// Token: 0x04002C39 RID: 11321
		Kshiftrq,
		// Token: 0x04002C3A RID: 11322
		Kshiftrw,
		// Token: 0x04002C3B RID: 11323
		Ktestb,
		// Token: 0x04002C3C RID: 11324
		Ktestd,
		// Token: 0x04002C3D RID: 11325
		Ktestq,
		// Token: 0x04002C3E RID: 11326
		Ktestw,
		// Token: 0x04002C3F RID: 11327
		Kunpckbw,
		// Token: 0x04002C40 RID: 11328
		Kunpckdq,
		// Token: 0x04002C41 RID: 11329
		Kunpckwd,
		// Token: 0x04002C42 RID: 11330
		Kxnorb,
		// Token: 0x04002C43 RID: 11331
		Kxnord,
		// Token: 0x04002C44 RID: 11332
		Kxnorq,
		// Token: 0x04002C45 RID: 11333
		Kxnorw,
		// Token: 0x04002C46 RID: 11334
		Kxorb,
		// Token: 0x04002C47 RID: 11335
		Kxord,
		// Token: 0x04002C48 RID: 11336
		Kxorq,
		// Token: 0x04002C49 RID: 11337
		Kxorw,
		// Token: 0x04002C4A RID: 11338
		Lahf,
		// Token: 0x04002C4B RID: 11339
		Lar,
		// Token: 0x04002C4C RID: 11340
		Lddqu,
		// Token: 0x04002C4D RID: 11341
		Ldmxcsr,
		// Token: 0x04002C4E RID: 11342
		Lds,
		// Token: 0x04002C4F RID: 11343
		Lea,
		// Token: 0x04002C50 RID: 11344
		Leave,
		// Token: 0x04002C51 RID: 11345
		Les,
		// Token: 0x04002C52 RID: 11346
		Lfence,
		// Token: 0x04002C53 RID: 11347
		Lfs,
		// Token: 0x04002C54 RID: 11348
		Lgdt,
		// Token: 0x04002C55 RID: 11349
		Lgs,
		// Token: 0x04002C56 RID: 11350
		Lidt,
		// Token: 0x04002C57 RID: 11351
		Lldt,
		// Token: 0x04002C58 RID: 11352
		Llwpcb,
		// Token: 0x04002C59 RID: 11353
		Lmsw,
		// Token: 0x04002C5A RID: 11354
		Loadall,
		// Token: 0x04002C5B RID: 11355
		Lodsb,
		// Token: 0x04002C5C RID: 11356
		Lodsd,
		// Token: 0x04002C5D RID: 11357
		Lodsq,
		// Token: 0x04002C5E RID: 11358
		Lodsw,
		// Token: 0x04002C5F RID: 11359
		Loop,
		// Token: 0x04002C60 RID: 11360
		Loope,
		// Token: 0x04002C61 RID: 11361
		Loopne,
		// Token: 0x04002C62 RID: 11362
		Lsl,
		// Token: 0x04002C63 RID: 11363
		Lss,
		// Token: 0x04002C64 RID: 11364
		Ltr,
		// Token: 0x04002C65 RID: 11365
		Lwpins,
		// Token: 0x04002C66 RID: 11366
		Lwpval,
		// Token: 0x04002C67 RID: 11367
		Lzcnt,
		// Token: 0x04002C68 RID: 11368
		Maskmovdqu,
		// Token: 0x04002C69 RID: 11369
		Maskmovq,
		// Token: 0x04002C6A RID: 11370
		Maxpd,
		// Token: 0x04002C6B RID: 11371
		Maxps,
		// Token: 0x04002C6C RID: 11372
		Maxsd,
		// Token: 0x04002C6D RID: 11373
		Maxss,
		// Token: 0x04002C6E RID: 11374
		Mcommit,
		// Token: 0x04002C6F RID: 11375
		Mfence,
		// Token: 0x04002C70 RID: 11376
		Minpd,
		// Token: 0x04002C71 RID: 11377
		Minps,
		// Token: 0x04002C72 RID: 11378
		Minsd,
		// Token: 0x04002C73 RID: 11379
		Minss,
		// Token: 0x04002C74 RID: 11380
		Monitor,
		// Token: 0x04002C75 RID: 11381
		Monitorx,
		// Token: 0x04002C76 RID: 11382
		Montmul,
		// Token: 0x04002C77 RID: 11383
		Mov,
		// Token: 0x04002C78 RID: 11384
		Movapd,
		// Token: 0x04002C79 RID: 11385
		Movaps,
		// Token: 0x04002C7A RID: 11386
		Movbe,
		// Token: 0x04002C7B RID: 11387
		Movd,
		// Token: 0x04002C7C RID: 11388
		Movddup,
		// Token: 0x04002C7D RID: 11389
		Movdir64b,
		// Token: 0x04002C7E RID: 11390
		Movdiri,
		// Token: 0x04002C7F RID: 11391
		Movdq2q,
		// Token: 0x04002C80 RID: 11392
		Movdqa,
		// Token: 0x04002C81 RID: 11393
		Movdqu,
		// Token: 0x04002C82 RID: 11394
		Movhlps,
		// Token: 0x04002C83 RID: 11395
		Movhpd,
		// Token: 0x04002C84 RID: 11396
		Movhps,
		// Token: 0x04002C85 RID: 11397
		Movlhps,
		// Token: 0x04002C86 RID: 11398
		Movlpd,
		// Token: 0x04002C87 RID: 11399
		Movlps,
		// Token: 0x04002C88 RID: 11400
		Movmskpd,
		// Token: 0x04002C89 RID: 11401
		Movmskps,
		// Token: 0x04002C8A RID: 11402
		Movntdq,
		// Token: 0x04002C8B RID: 11403
		Movntdqa,
		// Token: 0x04002C8C RID: 11404
		Movnti,
		// Token: 0x04002C8D RID: 11405
		Movntpd,
		// Token: 0x04002C8E RID: 11406
		Movntps,
		// Token: 0x04002C8F RID: 11407
		Movntq,
		// Token: 0x04002C90 RID: 11408
		Movntsd,
		// Token: 0x04002C91 RID: 11409
		Movntss,
		// Token: 0x04002C92 RID: 11410
		Movq,
		// Token: 0x04002C93 RID: 11411
		Movq2dq,
		// Token: 0x04002C94 RID: 11412
		Movsb,
		// Token: 0x04002C95 RID: 11413
		Movsd,
		// Token: 0x04002C96 RID: 11414
		Movshdup,
		// Token: 0x04002C97 RID: 11415
		Movsldup,
		// Token: 0x04002C98 RID: 11416
		Movsq,
		// Token: 0x04002C99 RID: 11417
		Movss,
		// Token: 0x04002C9A RID: 11418
		Movsw,
		// Token: 0x04002C9B RID: 11419
		Movsx,
		// Token: 0x04002C9C RID: 11420
		Movsxd,
		// Token: 0x04002C9D RID: 11421
		Movupd,
		// Token: 0x04002C9E RID: 11422
		Movups,
		// Token: 0x04002C9F RID: 11423
		Movzx,
		// Token: 0x04002CA0 RID: 11424
		Mpsadbw,
		// Token: 0x04002CA1 RID: 11425
		Mul,
		// Token: 0x04002CA2 RID: 11426
		Mulpd,
		// Token: 0x04002CA3 RID: 11427
		Mulps,
		// Token: 0x04002CA4 RID: 11428
		Mulsd,
		// Token: 0x04002CA5 RID: 11429
		Mulss,
		// Token: 0x04002CA6 RID: 11430
		Mulx,
		// Token: 0x04002CA7 RID: 11431
		Mwait,
		// Token: 0x04002CA8 RID: 11432
		Mwaitx,
		// Token: 0x04002CA9 RID: 11433
		Neg,
		// Token: 0x04002CAA RID: 11434
		Nop,
		// Token: 0x04002CAB RID: 11435
		Not,
		// Token: 0x04002CAC RID: 11436
		Or,
		// Token: 0x04002CAD RID: 11437
		Orpd,
		// Token: 0x04002CAE RID: 11438
		Orps,
		// Token: 0x04002CAF RID: 11439
		Out,
		// Token: 0x04002CB0 RID: 11440
		Outsb,
		// Token: 0x04002CB1 RID: 11441
		Outsd,
		// Token: 0x04002CB2 RID: 11442
		Outsw,
		// Token: 0x04002CB3 RID: 11443
		Pabsb,
		// Token: 0x04002CB4 RID: 11444
		Pabsd,
		// Token: 0x04002CB5 RID: 11445
		Pabsw,
		// Token: 0x04002CB6 RID: 11446
		Packssdw,
		// Token: 0x04002CB7 RID: 11447
		Packsswb,
		// Token: 0x04002CB8 RID: 11448
		Packusdw,
		// Token: 0x04002CB9 RID: 11449
		Packuswb,
		// Token: 0x04002CBA RID: 11450
		Paddb,
		// Token: 0x04002CBB RID: 11451
		Paddd,
		// Token: 0x04002CBC RID: 11452
		Paddq,
		// Token: 0x04002CBD RID: 11453
		Paddsb,
		// Token: 0x04002CBE RID: 11454
		Paddsw,
		// Token: 0x04002CBF RID: 11455
		Paddusb,
		// Token: 0x04002CC0 RID: 11456
		Paddusw,
		// Token: 0x04002CC1 RID: 11457
		Paddw,
		// Token: 0x04002CC2 RID: 11458
		Palignr,
		// Token: 0x04002CC3 RID: 11459
		Pand,
		// Token: 0x04002CC4 RID: 11460
		Pandn,
		// Token: 0x04002CC5 RID: 11461
		Pause,
		// Token: 0x04002CC6 RID: 11462
		Pavgb,
		// Token: 0x04002CC7 RID: 11463
		Pavgusb,
		// Token: 0x04002CC8 RID: 11464
		Pavgw,
		// Token: 0x04002CC9 RID: 11465
		Pblendvb,
		// Token: 0x04002CCA RID: 11466
		Pblendw,
		// Token: 0x04002CCB RID: 11467
		Pclmulqdq,
		// Token: 0x04002CCC RID: 11468
		Pcmpeqb,
		// Token: 0x04002CCD RID: 11469
		Pcmpeqd,
		// Token: 0x04002CCE RID: 11470
		Pcmpeqq,
		// Token: 0x04002CCF RID: 11471
		Pcmpeqw,
		// Token: 0x04002CD0 RID: 11472
		Pcmpestri,
		// Token: 0x04002CD1 RID: 11473
		Pcmpestri64,
		// Token: 0x04002CD2 RID: 11474
		Pcmpestrm,
		// Token: 0x04002CD3 RID: 11475
		Pcmpestrm64,
		// Token: 0x04002CD4 RID: 11476
		Pcmpgtb,
		// Token: 0x04002CD5 RID: 11477
		Pcmpgtd,
		// Token: 0x04002CD6 RID: 11478
		Pcmpgtq,
		// Token: 0x04002CD7 RID: 11479
		Pcmpgtw,
		// Token: 0x04002CD8 RID: 11480
		Pcmpistri,
		// Token: 0x04002CD9 RID: 11481
		Pcmpistrm,
		// Token: 0x04002CDA RID: 11482
		Pcommit,
		// Token: 0x04002CDB RID: 11483
		Pconfig,
		// Token: 0x04002CDC RID: 11484
		Pdep,
		// Token: 0x04002CDD RID: 11485
		Pext,
		// Token: 0x04002CDE RID: 11486
		Pextrb,
		// Token: 0x04002CDF RID: 11487
		Pextrd,
		// Token: 0x04002CE0 RID: 11488
		Pextrq,
		// Token: 0x04002CE1 RID: 11489
		Pextrw,
		// Token: 0x04002CE2 RID: 11490
		Pf2id,
		// Token: 0x04002CE3 RID: 11491
		Pf2iw,
		// Token: 0x04002CE4 RID: 11492
		Pfacc,
		// Token: 0x04002CE5 RID: 11493
		Pfadd,
		// Token: 0x04002CE6 RID: 11494
		Pfcmpeq,
		// Token: 0x04002CE7 RID: 11495
		Pfcmpge,
		// Token: 0x04002CE8 RID: 11496
		Pfcmpgt,
		// Token: 0x04002CE9 RID: 11497
		Pfmax,
		// Token: 0x04002CEA RID: 11498
		Pfmin,
		// Token: 0x04002CEB RID: 11499
		Pfmul,
		// Token: 0x04002CEC RID: 11500
		Pfnacc,
		// Token: 0x04002CED RID: 11501
		Pfpnacc,
		// Token: 0x04002CEE RID: 11502
		Pfrcp,
		// Token: 0x04002CEF RID: 11503
		Pfrcpit1,
		// Token: 0x04002CF0 RID: 11504
		Pfrcpit2,
		// Token: 0x04002CF1 RID: 11505
		Pfrcpv,
		// Token: 0x04002CF2 RID: 11506
		Pfrsqit1,
		// Token: 0x04002CF3 RID: 11507
		Pfrsqrt,
		// Token: 0x04002CF4 RID: 11508
		Pfrsqrtv,
		// Token: 0x04002CF5 RID: 11509
		Pfsub,
		// Token: 0x04002CF6 RID: 11510
		Pfsubr,
		// Token: 0x04002CF7 RID: 11511
		Phaddd,
		// Token: 0x04002CF8 RID: 11512
		Phaddsw,
		// Token: 0x04002CF9 RID: 11513
		Phaddw,
		// Token: 0x04002CFA RID: 11514
		Phminposuw,
		// Token: 0x04002CFB RID: 11515
		Phsubd,
		// Token: 0x04002CFC RID: 11516
		Phsubsw,
		// Token: 0x04002CFD RID: 11517
		Phsubw,
		// Token: 0x04002CFE RID: 11518
		Pi2fd,
		// Token: 0x04002CFF RID: 11519
		Pi2fw,
		// Token: 0x04002D00 RID: 11520
		Pinsrb,
		// Token: 0x04002D01 RID: 11521
		Pinsrd,
		// Token: 0x04002D02 RID: 11522
		Pinsrq,
		// Token: 0x04002D03 RID: 11523
		Pinsrw,
		// Token: 0x04002D04 RID: 11524
		Pmaddubsw,
		// Token: 0x04002D05 RID: 11525
		Pmaddwd,
		// Token: 0x04002D06 RID: 11526
		Pmaxsb,
		// Token: 0x04002D07 RID: 11527
		Pmaxsd,
		// Token: 0x04002D08 RID: 11528
		Pmaxsw,
		// Token: 0x04002D09 RID: 11529
		Pmaxub,
		// Token: 0x04002D0A RID: 11530
		Pmaxud,
		// Token: 0x04002D0B RID: 11531
		Pmaxuw,
		// Token: 0x04002D0C RID: 11532
		Pminsb,
		// Token: 0x04002D0D RID: 11533
		Pminsd,
		// Token: 0x04002D0E RID: 11534
		Pminsw,
		// Token: 0x04002D0F RID: 11535
		Pminub,
		// Token: 0x04002D10 RID: 11536
		Pminud,
		// Token: 0x04002D11 RID: 11537
		Pminuw,
		// Token: 0x04002D12 RID: 11538
		Pmovmskb,
		// Token: 0x04002D13 RID: 11539
		Pmovsxbd,
		// Token: 0x04002D14 RID: 11540
		Pmovsxbq,
		// Token: 0x04002D15 RID: 11541
		Pmovsxbw,
		// Token: 0x04002D16 RID: 11542
		Pmovsxdq,
		// Token: 0x04002D17 RID: 11543
		Pmovsxwd,
		// Token: 0x04002D18 RID: 11544
		Pmovsxwq,
		// Token: 0x04002D19 RID: 11545
		Pmovzxbd,
		// Token: 0x04002D1A RID: 11546
		Pmovzxbq,
		// Token: 0x04002D1B RID: 11547
		Pmovzxbw,
		// Token: 0x04002D1C RID: 11548
		Pmovzxdq,
		// Token: 0x04002D1D RID: 11549
		Pmovzxwd,
		// Token: 0x04002D1E RID: 11550
		Pmovzxwq,
		// Token: 0x04002D1F RID: 11551
		Pmuldq,
		// Token: 0x04002D20 RID: 11552
		Pmulhrsw,
		// Token: 0x04002D21 RID: 11553
		Pmulhrw,
		// Token: 0x04002D22 RID: 11554
		Pmulhuw,
		// Token: 0x04002D23 RID: 11555
		Pmulhw,
		// Token: 0x04002D24 RID: 11556
		Pmulld,
		// Token: 0x04002D25 RID: 11557
		Pmullw,
		// Token: 0x04002D26 RID: 11558
		Pmuludq,
		// Token: 0x04002D27 RID: 11559
		Pop,
		// Token: 0x04002D28 RID: 11560
		Popa,
		// Token: 0x04002D29 RID: 11561
		Popcnt,
		// Token: 0x04002D2A RID: 11562
		Popf,
		// Token: 0x04002D2B RID: 11563
		Por,
		// Token: 0x04002D2C RID: 11564
		Prefetch,
		// Token: 0x04002D2D RID: 11565
		Prefetchnta,
		// Token: 0x04002D2E RID: 11566
		Prefetcht0,
		// Token: 0x04002D2F RID: 11567
		Prefetcht1,
		// Token: 0x04002D30 RID: 11568
		Prefetcht2,
		// Token: 0x04002D31 RID: 11569
		Prefetchw,
		// Token: 0x04002D32 RID: 11570
		Prefetchwt1,
		// Token: 0x04002D33 RID: 11571
		Psadbw,
		// Token: 0x04002D34 RID: 11572
		Pshufb,
		// Token: 0x04002D35 RID: 11573
		Pshufd,
		// Token: 0x04002D36 RID: 11574
		Pshufhw,
		// Token: 0x04002D37 RID: 11575
		Pshuflw,
		// Token: 0x04002D38 RID: 11576
		Pshufw,
		// Token: 0x04002D39 RID: 11577
		Psignb,
		// Token: 0x04002D3A RID: 11578
		Psignd,
		// Token: 0x04002D3B RID: 11579
		Psignw,
		// Token: 0x04002D3C RID: 11580
		Pslld,
		// Token: 0x04002D3D RID: 11581
		Pslldq,
		// Token: 0x04002D3E RID: 11582
		Psllq,
		// Token: 0x04002D3F RID: 11583
		Psllw,
		// Token: 0x04002D40 RID: 11584
		Psrad,
		// Token: 0x04002D41 RID: 11585
		Psraw,
		// Token: 0x04002D42 RID: 11586
		Psrld,
		// Token: 0x04002D43 RID: 11587
		Psrldq,
		// Token: 0x04002D44 RID: 11588
		Psrlq,
		// Token: 0x04002D45 RID: 11589
		Psrlw,
		// Token: 0x04002D46 RID: 11590
		Psubb,
		// Token: 0x04002D47 RID: 11591
		Psubd,
		// Token: 0x04002D48 RID: 11592
		Psubq,
		// Token: 0x04002D49 RID: 11593
		Psubsb,
		// Token: 0x04002D4A RID: 11594
		Psubsw,
		// Token: 0x04002D4B RID: 11595
		Psubusb,
		// Token: 0x04002D4C RID: 11596
		Psubusw,
		// Token: 0x04002D4D RID: 11597
		Psubw,
		// Token: 0x04002D4E RID: 11598
		Pswapd,
		// Token: 0x04002D4F RID: 11599
		Ptest,
		// Token: 0x04002D50 RID: 11600
		Ptwrite,
		// Token: 0x04002D51 RID: 11601
		Punpckhbw,
		// Token: 0x04002D52 RID: 11602
		Punpckhdq,
		// Token: 0x04002D53 RID: 11603
		Punpckhqdq,
		// Token: 0x04002D54 RID: 11604
		Punpckhwd,
		// Token: 0x04002D55 RID: 11605
		Punpcklbw,
		// Token: 0x04002D56 RID: 11606
		Punpckldq,
		// Token: 0x04002D57 RID: 11607
		Punpcklqdq,
		// Token: 0x04002D58 RID: 11608
		Punpcklwd,
		// Token: 0x04002D59 RID: 11609
		Push,
		// Token: 0x04002D5A RID: 11610
		Pusha,
		// Token: 0x04002D5B RID: 11611
		Pushf,
		// Token: 0x04002D5C RID: 11612
		Pxor,
		// Token: 0x04002D5D RID: 11613
		Rcl,
		// Token: 0x04002D5E RID: 11614
		Rcpps,
		// Token: 0x04002D5F RID: 11615
		Rcpss,
		// Token: 0x04002D60 RID: 11616
		Rcr,
		// Token: 0x04002D61 RID: 11617
		Rdfsbase,
		// Token: 0x04002D62 RID: 11618
		Rdgsbase,
		// Token: 0x04002D63 RID: 11619
		Rdmsr,
		// Token: 0x04002D64 RID: 11620
		Rdpid,
		// Token: 0x04002D65 RID: 11621
		Rdpkru,
		// Token: 0x04002D66 RID: 11622
		Rdpmc,
		// Token: 0x04002D67 RID: 11623
		Rdpru,
		// Token: 0x04002D68 RID: 11624
		Rdrand,
		// Token: 0x04002D69 RID: 11625
		Rdseed,
		// Token: 0x04002D6A RID: 11626
		Rdsspd,
		// Token: 0x04002D6B RID: 11627
		Rdsspq,
		// Token: 0x04002D6C RID: 11628
		Rdtsc,
		// Token: 0x04002D6D RID: 11629
		Rdtscp,
		// Token: 0x04002D6E RID: 11630
		Reservednop,
		// Token: 0x04002D6F RID: 11631
		Ret,
		// Token: 0x04002D70 RID: 11632
		Retf,
		// Token: 0x04002D71 RID: 11633
		Rol,
		// Token: 0x04002D72 RID: 11634
		Ror,
		// Token: 0x04002D73 RID: 11635
		Rorx,
		// Token: 0x04002D74 RID: 11636
		Roundpd,
		// Token: 0x04002D75 RID: 11637
		Roundps,
		// Token: 0x04002D76 RID: 11638
		Roundsd,
		// Token: 0x04002D77 RID: 11639
		Roundss,
		// Token: 0x04002D78 RID: 11640
		Rsm,
		// Token: 0x04002D79 RID: 11641
		Rsqrtps,
		// Token: 0x04002D7A RID: 11642
		Rsqrtss,
		// Token: 0x04002D7B RID: 11643
		Rstorssp,
		// Token: 0x04002D7C RID: 11644
		Sahf,
		// Token: 0x04002D7D RID: 11645
		Sal,
		// Token: 0x04002D7E RID: 11646
		Salc,
		// Token: 0x04002D7F RID: 11647
		Sar,
		// Token: 0x04002D80 RID: 11648
		Sarx,
		// Token: 0x04002D81 RID: 11649
		Saveprevssp,
		// Token: 0x04002D82 RID: 11650
		Sbb,
		// Token: 0x04002D83 RID: 11651
		Scasb,
		// Token: 0x04002D84 RID: 11652
		Scasd,
		// Token: 0x04002D85 RID: 11653
		Scasq,
		// Token: 0x04002D86 RID: 11654
		Scasw,
		// Token: 0x04002D87 RID: 11655
		Seta,
		// Token: 0x04002D88 RID: 11656
		Setae,
		// Token: 0x04002D89 RID: 11657
		Setb,
		// Token: 0x04002D8A RID: 11658
		Setbe,
		// Token: 0x04002D8B RID: 11659
		Sete,
		// Token: 0x04002D8C RID: 11660
		Setg,
		// Token: 0x04002D8D RID: 11661
		Setge,
		// Token: 0x04002D8E RID: 11662
		Setl,
		// Token: 0x04002D8F RID: 11663
		Setle,
		// Token: 0x04002D90 RID: 11664
		Setne,
		// Token: 0x04002D91 RID: 11665
		Setno,
		// Token: 0x04002D92 RID: 11666
		Setnp,
		// Token: 0x04002D93 RID: 11667
		Setns,
		// Token: 0x04002D94 RID: 11668
		Seto,
		// Token: 0x04002D95 RID: 11669
		Setp,
		// Token: 0x04002D96 RID: 11670
		Sets,
		// Token: 0x04002D97 RID: 11671
		Setssbsy,
		// Token: 0x04002D98 RID: 11672
		Sfence,
		// Token: 0x04002D99 RID: 11673
		Sgdt,
		// Token: 0x04002D9A RID: 11674
		Sha1msg1,
		// Token: 0x04002D9B RID: 11675
		Sha1msg2,
		// Token: 0x04002D9C RID: 11676
		Sha1nexte,
		// Token: 0x04002D9D RID: 11677
		Sha1rnds4,
		// Token: 0x04002D9E RID: 11678
		Sha256msg1,
		// Token: 0x04002D9F RID: 11679
		Sha256msg2,
		// Token: 0x04002DA0 RID: 11680
		Sha256rnds2,
		// Token: 0x04002DA1 RID: 11681
		Shl,
		// Token: 0x04002DA2 RID: 11682
		Shld,
		// Token: 0x04002DA3 RID: 11683
		Shlx,
		// Token: 0x04002DA4 RID: 11684
		Shr,
		// Token: 0x04002DA5 RID: 11685
		Shrd,
		// Token: 0x04002DA6 RID: 11686
		Shrx,
		// Token: 0x04002DA7 RID: 11687
		Shufpd,
		// Token: 0x04002DA8 RID: 11688
		Shufps,
		// Token: 0x04002DA9 RID: 11689
		Sidt,
		// Token: 0x04002DAA RID: 11690
		Skinit,
		// Token: 0x04002DAB RID: 11691
		Sldt,
		// Token: 0x04002DAC RID: 11692
		Slwpcb,
		// Token: 0x04002DAD RID: 11693
		Smsw,
		// Token: 0x04002DAE RID: 11694
		Sqrtpd,
		// Token: 0x04002DAF RID: 11695
		Sqrtps,
		// Token: 0x04002DB0 RID: 11696
		Sqrtsd,
		// Token: 0x04002DB1 RID: 11697
		Sqrtss,
		// Token: 0x04002DB2 RID: 11698
		Stac,
		// Token: 0x04002DB3 RID: 11699
		Stc,
		// Token: 0x04002DB4 RID: 11700
		Std,
		// Token: 0x04002DB5 RID: 11701
		Stgi,
		// Token: 0x04002DB6 RID: 11702
		Sti,
		// Token: 0x04002DB7 RID: 11703
		Stmxcsr,
		// Token: 0x04002DB8 RID: 11704
		Stosb,
		// Token: 0x04002DB9 RID: 11705
		Stosd,
		// Token: 0x04002DBA RID: 11706
		Stosq,
		// Token: 0x04002DBB RID: 11707
		Stosw,
		// Token: 0x04002DBC RID: 11708
		Str,
		// Token: 0x04002DBD RID: 11709
		Sub,
		// Token: 0x04002DBE RID: 11710
		Subpd,
		// Token: 0x04002DBF RID: 11711
		Subps,
		// Token: 0x04002DC0 RID: 11712
		Subsd,
		// Token: 0x04002DC1 RID: 11713
		Subss,
		// Token: 0x04002DC2 RID: 11714
		Swapgs,
		// Token: 0x04002DC3 RID: 11715
		Syscall,
		// Token: 0x04002DC4 RID: 11716
		Sysenter,
		// Token: 0x04002DC5 RID: 11717
		Sysexit,
		// Token: 0x04002DC6 RID: 11718
		Sysret,
		// Token: 0x04002DC7 RID: 11719
		T1mskc,
		// Token: 0x04002DC8 RID: 11720
		Test,
		// Token: 0x04002DC9 RID: 11721
		Tpause,
		// Token: 0x04002DCA RID: 11722
		Tzcnt,
		// Token: 0x04002DCB RID: 11723
		Tzmsk,
		// Token: 0x04002DCC RID: 11724
		Ucomisd,
		// Token: 0x04002DCD RID: 11725
		Ucomiss,
		// Token: 0x04002DCE RID: 11726
		Ud0,
		// Token: 0x04002DCF RID: 11727
		Ud1,
		// Token: 0x04002DD0 RID: 11728
		Ud2,
		// Token: 0x04002DD1 RID: 11729
		Umonitor,
		// Token: 0x04002DD2 RID: 11730
		Umov,
		// Token: 0x04002DD3 RID: 11731
		Umwait,
		// Token: 0x04002DD4 RID: 11732
		Unpckhpd,
		// Token: 0x04002DD5 RID: 11733
		Unpckhps,
		// Token: 0x04002DD6 RID: 11734
		Unpcklpd,
		// Token: 0x04002DD7 RID: 11735
		Unpcklps,
		// Token: 0x04002DD8 RID: 11736
		V4fmaddps,
		// Token: 0x04002DD9 RID: 11737
		V4fmaddss,
		// Token: 0x04002DDA RID: 11738
		V4fnmaddps,
		// Token: 0x04002DDB RID: 11739
		V4fnmaddss,
		// Token: 0x04002DDC RID: 11740
		Vaddpd,
		// Token: 0x04002DDD RID: 11741
		Vaddps,
		// Token: 0x04002DDE RID: 11742
		Vaddsd,
		// Token: 0x04002DDF RID: 11743
		Vaddss,
		// Token: 0x04002DE0 RID: 11744
		Vaddsubpd,
		// Token: 0x04002DE1 RID: 11745
		Vaddsubps,
		// Token: 0x04002DE2 RID: 11746
		Vaesdec,
		// Token: 0x04002DE3 RID: 11747
		Vaesdeclast,
		// Token: 0x04002DE4 RID: 11748
		Vaesenc,
		// Token: 0x04002DE5 RID: 11749
		Vaesenclast,
		// Token: 0x04002DE6 RID: 11750
		Vaesimc,
		// Token: 0x04002DE7 RID: 11751
		Vaeskeygenassist,
		// Token: 0x04002DE8 RID: 11752
		Valignd,
		// Token: 0x04002DE9 RID: 11753
		Valignq,
		// Token: 0x04002DEA RID: 11754
		Vandnpd,
		// Token: 0x04002DEB RID: 11755
		Vandnps,
		// Token: 0x04002DEC RID: 11756
		Vandpd,
		// Token: 0x04002DED RID: 11757
		Vandps,
		// Token: 0x04002DEE RID: 11758
		Vblendmpd,
		// Token: 0x04002DEF RID: 11759
		Vblendmps,
		// Token: 0x04002DF0 RID: 11760
		Vblendpd,
		// Token: 0x04002DF1 RID: 11761
		Vblendps,
		// Token: 0x04002DF2 RID: 11762
		Vblendvpd,
		// Token: 0x04002DF3 RID: 11763
		Vblendvps,
		// Token: 0x04002DF4 RID: 11764
		Vbroadcastf128,
		// Token: 0x04002DF5 RID: 11765
		Vbroadcastf32x2,
		// Token: 0x04002DF6 RID: 11766
		Vbroadcastf32x4,
		// Token: 0x04002DF7 RID: 11767
		Vbroadcastf32x8,
		// Token: 0x04002DF8 RID: 11768
		Vbroadcastf64x2,
		// Token: 0x04002DF9 RID: 11769
		Vbroadcastf64x4,
		// Token: 0x04002DFA RID: 11770
		Vbroadcasti128,
		// Token: 0x04002DFB RID: 11771
		Vbroadcasti32x2,
		// Token: 0x04002DFC RID: 11772
		Vbroadcasti32x4,
		// Token: 0x04002DFD RID: 11773
		Vbroadcasti32x8,
		// Token: 0x04002DFE RID: 11774
		Vbroadcasti64x2,
		// Token: 0x04002DFF RID: 11775
		Vbroadcasti64x4,
		// Token: 0x04002E00 RID: 11776
		Vbroadcastsd,
		// Token: 0x04002E01 RID: 11777
		Vbroadcastss,
		// Token: 0x04002E02 RID: 11778
		Vcmppd,
		// Token: 0x04002E03 RID: 11779
		Vcmpps,
		// Token: 0x04002E04 RID: 11780
		Vcmpsd,
		// Token: 0x04002E05 RID: 11781
		Vcmpss,
		// Token: 0x04002E06 RID: 11782
		Vcomisd,
		// Token: 0x04002E07 RID: 11783
		Vcomiss,
		// Token: 0x04002E08 RID: 11784
		Vcompresspd,
		// Token: 0x04002E09 RID: 11785
		Vcompressps,
		// Token: 0x04002E0A RID: 11786
		Vcvtdq2pd,
		// Token: 0x04002E0B RID: 11787
		Vcvtdq2ps,
		// Token: 0x04002E0C RID: 11788
		Vcvtne2ps2bf16,
		// Token: 0x04002E0D RID: 11789
		Vcvtneps2bf16,
		// Token: 0x04002E0E RID: 11790
		Vcvtpd2dq,
		// Token: 0x04002E0F RID: 11791
		Vcvtpd2ps,
		// Token: 0x04002E10 RID: 11792
		Vcvtpd2qq,
		// Token: 0x04002E11 RID: 11793
		Vcvtpd2udq,
		// Token: 0x04002E12 RID: 11794
		Vcvtpd2uqq,
		// Token: 0x04002E13 RID: 11795
		Vcvtph2ps,
		// Token: 0x04002E14 RID: 11796
		Vcvtps2dq,
		// Token: 0x04002E15 RID: 11797
		Vcvtps2pd,
		// Token: 0x04002E16 RID: 11798
		Vcvtps2ph,
		// Token: 0x04002E17 RID: 11799
		Vcvtps2qq,
		// Token: 0x04002E18 RID: 11800
		Vcvtps2udq,
		// Token: 0x04002E19 RID: 11801
		Vcvtps2uqq,
		// Token: 0x04002E1A RID: 11802
		Vcvtqq2pd,
		// Token: 0x04002E1B RID: 11803
		Vcvtqq2ps,
		// Token: 0x04002E1C RID: 11804
		Vcvtsd2si,
		// Token: 0x04002E1D RID: 11805
		Vcvtsd2ss,
		// Token: 0x04002E1E RID: 11806
		Vcvtsd2usi,
		// Token: 0x04002E1F RID: 11807
		Vcvtsi2sd,
		// Token: 0x04002E20 RID: 11808
		Vcvtsi2ss,
		// Token: 0x04002E21 RID: 11809
		Vcvtss2sd,
		// Token: 0x04002E22 RID: 11810
		Vcvtss2si,
		// Token: 0x04002E23 RID: 11811
		Vcvtss2usi,
		// Token: 0x04002E24 RID: 11812
		Vcvttpd2dq,
		// Token: 0x04002E25 RID: 11813
		Vcvttpd2qq,
		// Token: 0x04002E26 RID: 11814
		Vcvttpd2udq,
		// Token: 0x04002E27 RID: 11815
		Vcvttpd2uqq,
		// Token: 0x04002E28 RID: 11816
		Vcvttps2dq,
		// Token: 0x04002E29 RID: 11817
		Vcvttps2qq,
		// Token: 0x04002E2A RID: 11818
		Vcvttps2udq,
		// Token: 0x04002E2B RID: 11819
		Vcvttps2uqq,
		// Token: 0x04002E2C RID: 11820
		Vcvttsd2si,
		// Token: 0x04002E2D RID: 11821
		Vcvttsd2usi,
		// Token: 0x04002E2E RID: 11822
		Vcvttss2si,
		// Token: 0x04002E2F RID: 11823
		Vcvttss2usi,
		// Token: 0x04002E30 RID: 11824
		Vcvtudq2pd,
		// Token: 0x04002E31 RID: 11825
		Vcvtudq2ps,
		// Token: 0x04002E32 RID: 11826
		Vcvtuqq2pd,
		// Token: 0x04002E33 RID: 11827
		Vcvtuqq2ps,
		// Token: 0x04002E34 RID: 11828
		Vcvtusi2sd,
		// Token: 0x04002E35 RID: 11829
		Vcvtusi2ss,
		// Token: 0x04002E36 RID: 11830
		Vdbpsadbw,
		// Token: 0x04002E37 RID: 11831
		Vdivpd,
		// Token: 0x04002E38 RID: 11832
		Vdivps,
		// Token: 0x04002E39 RID: 11833
		Vdivsd,
		// Token: 0x04002E3A RID: 11834
		Vdivss,
		// Token: 0x04002E3B RID: 11835
		Vdpbf16ps,
		// Token: 0x04002E3C RID: 11836
		Vdppd,
		// Token: 0x04002E3D RID: 11837
		Vdpps,
		// Token: 0x04002E3E RID: 11838
		Verr,
		// Token: 0x04002E3F RID: 11839
		Verw,
		// Token: 0x04002E40 RID: 11840
		Vexp2pd,
		// Token: 0x04002E41 RID: 11841
		Vexp2ps,
		// Token: 0x04002E42 RID: 11842
		Vexpandpd,
		// Token: 0x04002E43 RID: 11843
		Vexpandps,
		// Token: 0x04002E44 RID: 11844
		Vextractf128,
		// Token: 0x04002E45 RID: 11845
		Vextractf32x4,
		// Token: 0x04002E46 RID: 11846
		Vextractf32x8,
		// Token: 0x04002E47 RID: 11847
		Vextractf64x2,
		// Token: 0x04002E48 RID: 11848
		Vextractf64x4,
		// Token: 0x04002E49 RID: 11849
		Vextracti128,
		// Token: 0x04002E4A RID: 11850
		Vextracti32x4,
		// Token: 0x04002E4B RID: 11851
		Vextracti32x8,
		// Token: 0x04002E4C RID: 11852
		Vextracti64x2,
		// Token: 0x04002E4D RID: 11853
		Vextracti64x4,
		// Token: 0x04002E4E RID: 11854
		Vextractps,
		// Token: 0x04002E4F RID: 11855
		Vfixupimmpd,
		// Token: 0x04002E50 RID: 11856
		Vfixupimmps,
		// Token: 0x04002E51 RID: 11857
		Vfixupimmsd,
		// Token: 0x04002E52 RID: 11858
		Vfixupimmss,
		// Token: 0x04002E53 RID: 11859
		Vfmadd132pd,
		// Token: 0x04002E54 RID: 11860
		Vfmadd132ps,
		// Token: 0x04002E55 RID: 11861
		Vfmadd132sd,
		// Token: 0x04002E56 RID: 11862
		Vfmadd132ss,
		// Token: 0x04002E57 RID: 11863
		Vfmadd213pd,
		// Token: 0x04002E58 RID: 11864
		Vfmadd213ps,
		// Token: 0x04002E59 RID: 11865
		Vfmadd213sd,
		// Token: 0x04002E5A RID: 11866
		Vfmadd213ss,
		// Token: 0x04002E5B RID: 11867
		Vfmadd231pd,
		// Token: 0x04002E5C RID: 11868
		Vfmadd231ps,
		// Token: 0x04002E5D RID: 11869
		Vfmadd231sd,
		// Token: 0x04002E5E RID: 11870
		Vfmadd231ss,
		// Token: 0x04002E5F RID: 11871
		Vfmaddpd,
		// Token: 0x04002E60 RID: 11872
		Vfmaddps,
		// Token: 0x04002E61 RID: 11873
		Vfmaddsd,
		// Token: 0x04002E62 RID: 11874
		Vfmaddss,
		// Token: 0x04002E63 RID: 11875
		Vfmaddsub132pd,
		// Token: 0x04002E64 RID: 11876
		Vfmaddsub132ps,
		// Token: 0x04002E65 RID: 11877
		Vfmaddsub213pd,
		// Token: 0x04002E66 RID: 11878
		Vfmaddsub213ps,
		// Token: 0x04002E67 RID: 11879
		Vfmaddsub231pd,
		// Token: 0x04002E68 RID: 11880
		Vfmaddsub231ps,
		// Token: 0x04002E69 RID: 11881
		Vfmaddsubpd,
		// Token: 0x04002E6A RID: 11882
		Vfmaddsubps,
		// Token: 0x04002E6B RID: 11883
		Vfmsub132pd,
		// Token: 0x04002E6C RID: 11884
		Vfmsub132ps,
		// Token: 0x04002E6D RID: 11885
		Vfmsub132sd,
		// Token: 0x04002E6E RID: 11886
		Vfmsub132ss,
		// Token: 0x04002E6F RID: 11887
		Vfmsub213pd,
		// Token: 0x04002E70 RID: 11888
		Vfmsub213ps,
		// Token: 0x04002E71 RID: 11889
		Vfmsub213sd,
		// Token: 0x04002E72 RID: 11890
		Vfmsub213ss,
		// Token: 0x04002E73 RID: 11891
		Vfmsub231pd,
		// Token: 0x04002E74 RID: 11892
		Vfmsub231ps,
		// Token: 0x04002E75 RID: 11893
		Vfmsub231sd,
		// Token: 0x04002E76 RID: 11894
		Vfmsub231ss,
		// Token: 0x04002E77 RID: 11895
		Vfmsubadd132pd,
		// Token: 0x04002E78 RID: 11896
		Vfmsubadd132ps,
		// Token: 0x04002E79 RID: 11897
		Vfmsubadd213pd,
		// Token: 0x04002E7A RID: 11898
		Vfmsubadd213ps,
		// Token: 0x04002E7B RID: 11899
		Vfmsubadd231pd,
		// Token: 0x04002E7C RID: 11900
		Vfmsubadd231ps,
		// Token: 0x04002E7D RID: 11901
		Vfmsubaddpd,
		// Token: 0x04002E7E RID: 11902
		Vfmsubaddps,
		// Token: 0x04002E7F RID: 11903
		Vfmsubpd,
		// Token: 0x04002E80 RID: 11904
		Vfmsubps,
		// Token: 0x04002E81 RID: 11905
		Vfmsubsd,
		// Token: 0x04002E82 RID: 11906
		Vfmsubss,
		// Token: 0x04002E83 RID: 11907
		Vfnmadd132pd,
		// Token: 0x04002E84 RID: 11908
		Vfnmadd132ps,
		// Token: 0x04002E85 RID: 11909
		Vfnmadd132sd,
		// Token: 0x04002E86 RID: 11910
		Vfnmadd132ss,
		// Token: 0x04002E87 RID: 11911
		Vfnmadd213pd,
		// Token: 0x04002E88 RID: 11912
		Vfnmadd213ps,
		// Token: 0x04002E89 RID: 11913
		Vfnmadd213sd,
		// Token: 0x04002E8A RID: 11914
		Vfnmadd213ss,
		// Token: 0x04002E8B RID: 11915
		Vfnmadd231pd,
		// Token: 0x04002E8C RID: 11916
		Vfnmadd231ps,
		// Token: 0x04002E8D RID: 11917
		Vfnmadd231sd,
		// Token: 0x04002E8E RID: 11918
		Vfnmadd231ss,
		// Token: 0x04002E8F RID: 11919
		Vfnmaddpd,
		// Token: 0x04002E90 RID: 11920
		Vfnmaddps,
		// Token: 0x04002E91 RID: 11921
		Vfnmaddsd,
		// Token: 0x04002E92 RID: 11922
		Vfnmaddss,
		// Token: 0x04002E93 RID: 11923
		Vfnmsub132pd,
		// Token: 0x04002E94 RID: 11924
		Vfnmsub132ps,
		// Token: 0x04002E95 RID: 11925
		Vfnmsub132sd,
		// Token: 0x04002E96 RID: 11926
		Vfnmsub132ss,
		// Token: 0x04002E97 RID: 11927
		Vfnmsub213pd,
		// Token: 0x04002E98 RID: 11928
		Vfnmsub213ps,
		// Token: 0x04002E99 RID: 11929
		Vfnmsub213sd,
		// Token: 0x04002E9A RID: 11930
		Vfnmsub213ss,
		// Token: 0x04002E9B RID: 11931
		Vfnmsub231pd,
		// Token: 0x04002E9C RID: 11932
		Vfnmsub231ps,
		// Token: 0x04002E9D RID: 11933
		Vfnmsub231sd,
		// Token: 0x04002E9E RID: 11934
		Vfnmsub231ss,
		// Token: 0x04002E9F RID: 11935
		Vfnmsubpd,
		// Token: 0x04002EA0 RID: 11936
		Vfnmsubps,
		// Token: 0x04002EA1 RID: 11937
		Vfnmsubsd,
		// Token: 0x04002EA2 RID: 11938
		Vfnmsubss,
		// Token: 0x04002EA3 RID: 11939
		Vfpclasspd,
		// Token: 0x04002EA4 RID: 11940
		Vfpclassps,
		// Token: 0x04002EA5 RID: 11941
		Vfpclasssd,
		// Token: 0x04002EA6 RID: 11942
		Vfpclassss,
		// Token: 0x04002EA7 RID: 11943
		Vfrczpd,
		// Token: 0x04002EA8 RID: 11944
		Vfrczps,
		// Token: 0x04002EA9 RID: 11945
		Vfrczsd,
		// Token: 0x04002EAA RID: 11946
		Vfrczss,
		// Token: 0x04002EAB RID: 11947
		Vgatherdpd,
		// Token: 0x04002EAC RID: 11948
		Vgatherdps,
		// Token: 0x04002EAD RID: 11949
		Vgatherpf0dpd,
		// Token: 0x04002EAE RID: 11950
		Vgatherpf0dps,
		// Token: 0x04002EAF RID: 11951
		Vgatherpf0qpd,
		// Token: 0x04002EB0 RID: 11952
		Vgatherpf0qps,
		// Token: 0x04002EB1 RID: 11953
		Vgatherpf1dpd,
		// Token: 0x04002EB2 RID: 11954
		Vgatherpf1dps,
		// Token: 0x04002EB3 RID: 11955
		Vgatherpf1qpd,
		// Token: 0x04002EB4 RID: 11956
		Vgatherpf1qps,
		// Token: 0x04002EB5 RID: 11957
		Vgatherqpd,
		// Token: 0x04002EB6 RID: 11958
		Vgatherqps,
		// Token: 0x04002EB7 RID: 11959
		Vgetexppd,
		// Token: 0x04002EB8 RID: 11960
		Vgetexpps,
		// Token: 0x04002EB9 RID: 11961
		Vgetexpsd,
		// Token: 0x04002EBA RID: 11962
		Vgetexpss,
		// Token: 0x04002EBB RID: 11963
		Vgetmantpd,
		// Token: 0x04002EBC RID: 11964
		Vgetmantps,
		// Token: 0x04002EBD RID: 11965
		Vgetmantsd,
		// Token: 0x04002EBE RID: 11966
		Vgetmantss,
		// Token: 0x04002EBF RID: 11967
		Vgf2p8affineinvqb,
		// Token: 0x04002EC0 RID: 11968
		Vgf2p8affineqb,
		// Token: 0x04002EC1 RID: 11969
		Vgf2p8mulb,
		// Token: 0x04002EC2 RID: 11970
		Vhaddpd,
		// Token: 0x04002EC3 RID: 11971
		Vhaddps,
		// Token: 0x04002EC4 RID: 11972
		Vhsubpd,
		// Token: 0x04002EC5 RID: 11973
		Vhsubps,
		// Token: 0x04002EC6 RID: 11974
		Vinsertf128,
		// Token: 0x04002EC7 RID: 11975
		Vinsertf32x4,
		// Token: 0x04002EC8 RID: 11976
		Vinsertf32x8,
		// Token: 0x04002EC9 RID: 11977
		Vinsertf64x2,
		// Token: 0x04002ECA RID: 11978
		Vinsertf64x4,
		// Token: 0x04002ECB RID: 11979
		Vinserti128,
		// Token: 0x04002ECC RID: 11980
		Vinserti32x4,
		// Token: 0x04002ECD RID: 11981
		Vinserti32x8,
		// Token: 0x04002ECE RID: 11982
		Vinserti64x2,
		// Token: 0x04002ECF RID: 11983
		Vinserti64x4,
		// Token: 0x04002ED0 RID: 11984
		Vinsertps,
		// Token: 0x04002ED1 RID: 11985
		Vlddqu,
		// Token: 0x04002ED2 RID: 11986
		Vldmxcsr,
		// Token: 0x04002ED3 RID: 11987
		Vmaskmovdqu,
		// Token: 0x04002ED4 RID: 11988
		Vmaskmovpd,
		// Token: 0x04002ED5 RID: 11989
		Vmaskmovps,
		// Token: 0x04002ED6 RID: 11990
		Vmaxpd,
		// Token: 0x04002ED7 RID: 11991
		Vmaxps,
		// Token: 0x04002ED8 RID: 11992
		Vmaxsd,
		// Token: 0x04002ED9 RID: 11993
		Vmaxss,
		// Token: 0x04002EDA RID: 11994
		Vmcall,
		// Token: 0x04002EDB RID: 11995
		Vmclear,
		// Token: 0x04002EDC RID: 11996
		Vmfunc,
		// Token: 0x04002EDD RID: 11997
		Vminpd,
		// Token: 0x04002EDE RID: 11998
		Vminps,
		// Token: 0x04002EDF RID: 11999
		Vminsd,
		// Token: 0x04002EE0 RID: 12000
		Vminss,
		// Token: 0x04002EE1 RID: 12001
		Vmlaunch,
		// Token: 0x04002EE2 RID: 12002
		Vmload,
		// Token: 0x04002EE3 RID: 12003
		Vmmcall,
		// Token: 0x04002EE4 RID: 12004
		Vmovapd,
		// Token: 0x04002EE5 RID: 12005
		Vmovaps,
		// Token: 0x04002EE6 RID: 12006
		Vmovd,
		// Token: 0x04002EE7 RID: 12007
		Vmovddup,
		// Token: 0x04002EE8 RID: 12008
		Vmovdqa,
		// Token: 0x04002EE9 RID: 12009
		Vmovdqa32,
		// Token: 0x04002EEA RID: 12010
		Vmovdqa64,
		// Token: 0x04002EEB RID: 12011
		Vmovdqu,
		// Token: 0x04002EEC RID: 12012
		Vmovdqu16,
		// Token: 0x04002EED RID: 12013
		Vmovdqu32,
		// Token: 0x04002EEE RID: 12014
		Vmovdqu64,
		// Token: 0x04002EEF RID: 12015
		Vmovdqu8,
		// Token: 0x04002EF0 RID: 12016
		Vmovhlps,
		// Token: 0x04002EF1 RID: 12017
		Vmovhpd,
		// Token: 0x04002EF2 RID: 12018
		Vmovhps,
		// Token: 0x04002EF3 RID: 12019
		Vmovlhps,
		// Token: 0x04002EF4 RID: 12020
		Vmovlpd,
		// Token: 0x04002EF5 RID: 12021
		Vmovlps,
		// Token: 0x04002EF6 RID: 12022
		Vmovmskpd,
		// Token: 0x04002EF7 RID: 12023
		Vmovmskps,
		// Token: 0x04002EF8 RID: 12024
		Vmovntdq,
		// Token: 0x04002EF9 RID: 12025
		Vmovntdqa,
		// Token: 0x04002EFA RID: 12026
		Vmovntpd,
		// Token: 0x04002EFB RID: 12027
		Vmovntps,
		// Token: 0x04002EFC RID: 12028
		Vmovq,
		// Token: 0x04002EFD RID: 12029
		Vmovsd,
		// Token: 0x04002EFE RID: 12030
		Vmovshdup,
		// Token: 0x04002EFF RID: 12031
		Vmovsldup,
		// Token: 0x04002F00 RID: 12032
		Vmovss,
		// Token: 0x04002F01 RID: 12033
		Vmovupd,
		// Token: 0x04002F02 RID: 12034
		Vmovups,
		// Token: 0x04002F03 RID: 12035
		Vmpsadbw,
		// Token: 0x04002F04 RID: 12036
		Vmptrld,
		// Token: 0x04002F05 RID: 12037
		Vmptrst,
		// Token: 0x04002F06 RID: 12038
		Vmread,
		// Token: 0x04002F07 RID: 12039
		Vmresume,
		// Token: 0x04002F08 RID: 12040
		Vmrun,
		// Token: 0x04002F09 RID: 12041
		Vmsave,
		// Token: 0x04002F0A RID: 12042
		Vmulpd,
		// Token: 0x04002F0B RID: 12043
		Vmulps,
		// Token: 0x04002F0C RID: 12044
		Vmulsd,
		// Token: 0x04002F0D RID: 12045
		Vmulss,
		// Token: 0x04002F0E RID: 12046
		Vmwrite,
		// Token: 0x04002F0F RID: 12047
		Vmxoff,
		// Token: 0x04002F10 RID: 12048
		Vmxon,
		// Token: 0x04002F11 RID: 12049
		Vorpd,
		// Token: 0x04002F12 RID: 12050
		Vorps,
		// Token: 0x04002F13 RID: 12051
		Vp2intersectd,
		// Token: 0x04002F14 RID: 12052
		Vp2intersectq,
		// Token: 0x04002F15 RID: 12053
		Vp4dpwssd,
		// Token: 0x04002F16 RID: 12054
		Vp4dpwssds,
		// Token: 0x04002F17 RID: 12055
		Vpabsb,
		// Token: 0x04002F18 RID: 12056
		Vpabsd,
		// Token: 0x04002F19 RID: 12057
		Vpabsq,
		// Token: 0x04002F1A RID: 12058
		Vpabsw,
		// Token: 0x04002F1B RID: 12059
		Vpackssdw,
		// Token: 0x04002F1C RID: 12060
		Vpacksswb,
		// Token: 0x04002F1D RID: 12061
		Vpackusdw,
		// Token: 0x04002F1E RID: 12062
		Vpackuswb,
		// Token: 0x04002F1F RID: 12063
		Vpaddb,
		// Token: 0x04002F20 RID: 12064
		Vpaddd,
		// Token: 0x04002F21 RID: 12065
		Vpaddq,
		// Token: 0x04002F22 RID: 12066
		Vpaddsb,
		// Token: 0x04002F23 RID: 12067
		Vpaddsw,
		// Token: 0x04002F24 RID: 12068
		Vpaddusb,
		// Token: 0x04002F25 RID: 12069
		Vpaddusw,
		// Token: 0x04002F26 RID: 12070
		Vpaddw,
		// Token: 0x04002F27 RID: 12071
		Vpalignr,
		// Token: 0x04002F28 RID: 12072
		Vpand,
		// Token: 0x04002F29 RID: 12073
		Vpandd,
		// Token: 0x04002F2A RID: 12074
		Vpandn,
		// Token: 0x04002F2B RID: 12075
		Vpandnd,
		// Token: 0x04002F2C RID: 12076
		Vpandnq,
		// Token: 0x04002F2D RID: 12077
		Vpandq,
		// Token: 0x04002F2E RID: 12078
		Vpavgb,
		// Token: 0x04002F2F RID: 12079
		Vpavgw,
		// Token: 0x04002F30 RID: 12080
		Vpblendd,
		// Token: 0x04002F31 RID: 12081
		Vpblendmb,
		// Token: 0x04002F32 RID: 12082
		Vpblendmd,
		// Token: 0x04002F33 RID: 12083
		Vpblendmq,
		// Token: 0x04002F34 RID: 12084
		Vpblendmw,
		// Token: 0x04002F35 RID: 12085
		Vpblendvb,
		// Token: 0x04002F36 RID: 12086
		Vpblendw,
		// Token: 0x04002F37 RID: 12087
		Vpbroadcastb,
		// Token: 0x04002F38 RID: 12088
		Vpbroadcastd,
		// Token: 0x04002F39 RID: 12089
		Vpbroadcastmb2q,
		// Token: 0x04002F3A RID: 12090
		Vpbroadcastmw2d,
		// Token: 0x04002F3B RID: 12091
		Vpbroadcastq,
		// Token: 0x04002F3C RID: 12092
		Vpbroadcastw,
		// Token: 0x04002F3D RID: 12093
		Vpclmulqdq,
		// Token: 0x04002F3E RID: 12094
		Vpcmov,
		// Token: 0x04002F3F RID: 12095
		Vpcmpb,
		// Token: 0x04002F40 RID: 12096
		Vpcmpd,
		// Token: 0x04002F41 RID: 12097
		Vpcmpeqb,
		// Token: 0x04002F42 RID: 12098
		Vpcmpeqd,
		// Token: 0x04002F43 RID: 12099
		Vpcmpeqq,
		// Token: 0x04002F44 RID: 12100
		Vpcmpeqw,
		// Token: 0x04002F45 RID: 12101
		Vpcmpestri,
		// Token: 0x04002F46 RID: 12102
		Vpcmpestri64,
		// Token: 0x04002F47 RID: 12103
		Vpcmpestrm,
		// Token: 0x04002F48 RID: 12104
		Vpcmpestrm64,
		// Token: 0x04002F49 RID: 12105
		Vpcmpgtb,
		// Token: 0x04002F4A RID: 12106
		Vpcmpgtd,
		// Token: 0x04002F4B RID: 12107
		Vpcmpgtq,
		// Token: 0x04002F4C RID: 12108
		Vpcmpgtw,
		// Token: 0x04002F4D RID: 12109
		Vpcmpistri,
		// Token: 0x04002F4E RID: 12110
		Vpcmpistrm,
		// Token: 0x04002F4F RID: 12111
		Vpcmpq,
		// Token: 0x04002F50 RID: 12112
		Vpcmpub,
		// Token: 0x04002F51 RID: 12113
		Vpcmpud,
		// Token: 0x04002F52 RID: 12114
		Vpcmpuq,
		// Token: 0x04002F53 RID: 12115
		Vpcmpuw,
		// Token: 0x04002F54 RID: 12116
		Vpcmpw,
		// Token: 0x04002F55 RID: 12117
		Vpcomb,
		// Token: 0x04002F56 RID: 12118
		Vpcomd,
		// Token: 0x04002F57 RID: 12119
		Vpcompressb,
		// Token: 0x04002F58 RID: 12120
		Vpcompressd,
		// Token: 0x04002F59 RID: 12121
		Vpcompressq,
		// Token: 0x04002F5A RID: 12122
		Vpcompressw,
		// Token: 0x04002F5B RID: 12123
		Vpcomq,
		// Token: 0x04002F5C RID: 12124
		Vpcomub,
		// Token: 0x04002F5D RID: 12125
		Vpcomud,
		// Token: 0x04002F5E RID: 12126
		Vpcomuq,
		// Token: 0x04002F5F RID: 12127
		Vpcomuw,
		// Token: 0x04002F60 RID: 12128
		Vpcomw,
		// Token: 0x04002F61 RID: 12129
		Vpconflictd,
		// Token: 0x04002F62 RID: 12130
		Vpconflictq,
		// Token: 0x04002F63 RID: 12131
		Vpdpbusd,
		// Token: 0x04002F64 RID: 12132
		Vpdpbusds,
		// Token: 0x04002F65 RID: 12133
		Vpdpwssd,
		// Token: 0x04002F66 RID: 12134
		Vpdpwssds,
		// Token: 0x04002F67 RID: 12135
		Vperm2f128,
		// Token: 0x04002F68 RID: 12136
		Vperm2i128,
		// Token: 0x04002F69 RID: 12137
		Vpermb,
		// Token: 0x04002F6A RID: 12138
		Vpermd,
		// Token: 0x04002F6B RID: 12139
		Vpermi2b,
		// Token: 0x04002F6C RID: 12140
		Vpermi2d,
		// Token: 0x04002F6D RID: 12141
		Vpermi2pd,
		// Token: 0x04002F6E RID: 12142
		Vpermi2ps,
		// Token: 0x04002F6F RID: 12143
		Vpermi2q,
		// Token: 0x04002F70 RID: 12144
		Vpermi2w,
		// Token: 0x04002F71 RID: 12145
		Vpermil2pd,
		// Token: 0x04002F72 RID: 12146
		Vpermil2ps,
		// Token: 0x04002F73 RID: 12147
		Vpermilpd,
		// Token: 0x04002F74 RID: 12148
		Vpermilps,
		// Token: 0x04002F75 RID: 12149
		Vpermpd,
		// Token: 0x04002F76 RID: 12150
		Vpermps,
		// Token: 0x04002F77 RID: 12151
		Vpermq,
		// Token: 0x04002F78 RID: 12152
		Vpermt2b,
		// Token: 0x04002F79 RID: 12153
		Vpermt2d,
		// Token: 0x04002F7A RID: 12154
		Vpermt2pd,
		// Token: 0x04002F7B RID: 12155
		Vpermt2ps,
		// Token: 0x04002F7C RID: 12156
		Vpermt2q,
		// Token: 0x04002F7D RID: 12157
		Vpermt2w,
		// Token: 0x04002F7E RID: 12158
		Vpermw,
		// Token: 0x04002F7F RID: 12159
		Vpexpandb,
		// Token: 0x04002F80 RID: 12160
		Vpexpandd,
		// Token: 0x04002F81 RID: 12161
		Vpexpandq,
		// Token: 0x04002F82 RID: 12162
		Vpexpandw,
		// Token: 0x04002F83 RID: 12163
		Vpextrb,
		// Token: 0x04002F84 RID: 12164
		Vpextrd,
		// Token: 0x04002F85 RID: 12165
		Vpextrq,
		// Token: 0x04002F86 RID: 12166
		Vpextrw,
		// Token: 0x04002F87 RID: 12167
		Vpgatherdd,
		// Token: 0x04002F88 RID: 12168
		Vpgatherdq,
		// Token: 0x04002F89 RID: 12169
		Vpgatherqd,
		// Token: 0x04002F8A RID: 12170
		Vpgatherqq,
		// Token: 0x04002F8B RID: 12171
		Vphaddbd,
		// Token: 0x04002F8C RID: 12172
		Vphaddbq,
		// Token: 0x04002F8D RID: 12173
		Vphaddbw,
		// Token: 0x04002F8E RID: 12174
		Vphaddd,
		// Token: 0x04002F8F RID: 12175
		Vphadddq,
		// Token: 0x04002F90 RID: 12176
		Vphaddsw,
		// Token: 0x04002F91 RID: 12177
		Vphaddubd,
		// Token: 0x04002F92 RID: 12178
		Vphaddubq,
		// Token: 0x04002F93 RID: 12179
		Vphaddubw,
		// Token: 0x04002F94 RID: 12180
		Vphaddudq,
		// Token: 0x04002F95 RID: 12181
		Vphadduwd,
		// Token: 0x04002F96 RID: 12182
		Vphadduwq,
		// Token: 0x04002F97 RID: 12183
		Vphaddw,
		// Token: 0x04002F98 RID: 12184
		Vphaddwd,
		// Token: 0x04002F99 RID: 12185
		Vphaddwq,
		// Token: 0x04002F9A RID: 12186
		Vphminposuw,
		// Token: 0x04002F9B RID: 12187
		Vphsubbw,
		// Token: 0x04002F9C RID: 12188
		Vphsubd,
		// Token: 0x04002F9D RID: 12189
		Vphsubdq,
		// Token: 0x04002F9E RID: 12190
		Vphsubsw,
		// Token: 0x04002F9F RID: 12191
		Vphsubw,
		// Token: 0x04002FA0 RID: 12192
		Vphsubwd,
		// Token: 0x04002FA1 RID: 12193
		Vpinsrb,
		// Token: 0x04002FA2 RID: 12194
		Vpinsrd,
		// Token: 0x04002FA3 RID: 12195
		Vpinsrq,
		// Token: 0x04002FA4 RID: 12196
		Vpinsrw,
		// Token: 0x04002FA5 RID: 12197
		Vplzcntd,
		// Token: 0x04002FA6 RID: 12198
		Vplzcntq,
		// Token: 0x04002FA7 RID: 12199
		Vpmacsdd,
		// Token: 0x04002FA8 RID: 12200
		Vpmacsdqh,
		// Token: 0x04002FA9 RID: 12201
		Vpmacsdql,
		// Token: 0x04002FAA RID: 12202
		Vpmacssdd,
		// Token: 0x04002FAB RID: 12203
		Vpmacssdqh,
		// Token: 0x04002FAC RID: 12204
		Vpmacssdql,
		// Token: 0x04002FAD RID: 12205
		Vpmacsswd,
		// Token: 0x04002FAE RID: 12206
		Vpmacssww,
		// Token: 0x04002FAF RID: 12207
		Vpmacswd,
		// Token: 0x04002FB0 RID: 12208
		Vpmacsww,
		// Token: 0x04002FB1 RID: 12209
		Vpmadcsswd,
		// Token: 0x04002FB2 RID: 12210
		Vpmadcswd,
		// Token: 0x04002FB3 RID: 12211
		Vpmadd52huq,
		// Token: 0x04002FB4 RID: 12212
		Vpmadd52luq,
		// Token: 0x04002FB5 RID: 12213
		Vpmaddubsw,
		// Token: 0x04002FB6 RID: 12214
		Vpmaddwd,
		// Token: 0x04002FB7 RID: 12215
		Vpmaskmovd,
		// Token: 0x04002FB8 RID: 12216
		Vpmaskmovq,
		// Token: 0x04002FB9 RID: 12217
		Vpmaxsb,
		// Token: 0x04002FBA RID: 12218
		Vpmaxsd,
		// Token: 0x04002FBB RID: 12219
		Vpmaxsq,
		// Token: 0x04002FBC RID: 12220
		Vpmaxsw,
		// Token: 0x04002FBD RID: 12221
		Vpmaxub,
		// Token: 0x04002FBE RID: 12222
		Vpmaxud,
		// Token: 0x04002FBF RID: 12223
		Vpmaxuq,
		// Token: 0x04002FC0 RID: 12224
		Vpmaxuw,
		// Token: 0x04002FC1 RID: 12225
		Vpminsb,
		// Token: 0x04002FC2 RID: 12226
		Vpminsd,
		// Token: 0x04002FC3 RID: 12227
		Vpminsq,
		// Token: 0x04002FC4 RID: 12228
		Vpminsw,
		// Token: 0x04002FC5 RID: 12229
		Vpminub,
		// Token: 0x04002FC6 RID: 12230
		Vpminud,
		// Token: 0x04002FC7 RID: 12231
		Vpminuq,
		// Token: 0x04002FC8 RID: 12232
		Vpminuw,
		// Token: 0x04002FC9 RID: 12233
		Vpmovb2m,
		// Token: 0x04002FCA RID: 12234
		Vpmovd2m,
		// Token: 0x04002FCB RID: 12235
		Vpmovdb,
		// Token: 0x04002FCC RID: 12236
		Vpmovdw,
		// Token: 0x04002FCD RID: 12237
		Vpmovm2b,
		// Token: 0x04002FCE RID: 12238
		Vpmovm2d,
		// Token: 0x04002FCF RID: 12239
		Vpmovm2q,
		// Token: 0x04002FD0 RID: 12240
		Vpmovm2w,
		// Token: 0x04002FD1 RID: 12241
		Vpmovmskb,
		// Token: 0x04002FD2 RID: 12242
		Vpmovq2m,
		// Token: 0x04002FD3 RID: 12243
		Vpmovqb,
		// Token: 0x04002FD4 RID: 12244
		Vpmovqd,
		// Token: 0x04002FD5 RID: 12245
		Vpmovqw,
		// Token: 0x04002FD6 RID: 12246
		Vpmovsdb,
		// Token: 0x04002FD7 RID: 12247
		Vpmovsdw,
		// Token: 0x04002FD8 RID: 12248
		Vpmovsqb,
		// Token: 0x04002FD9 RID: 12249
		Vpmovsqd,
		// Token: 0x04002FDA RID: 12250
		Vpmovsqw,
		// Token: 0x04002FDB RID: 12251
		Vpmovswb,
		// Token: 0x04002FDC RID: 12252
		Vpmovsxbd,
		// Token: 0x04002FDD RID: 12253
		Vpmovsxbq,
		// Token: 0x04002FDE RID: 12254
		Vpmovsxbw,
		// Token: 0x04002FDF RID: 12255
		Vpmovsxdq,
		// Token: 0x04002FE0 RID: 12256
		Vpmovsxwd,
		// Token: 0x04002FE1 RID: 12257
		Vpmovsxwq,
		// Token: 0x04002FE2 RID: 12258
		Vpmovusdb,
		// Token: 0x04002FE3 RID: 12259
		Vpmovusdw,
		// Token: 0x04002FE4 RID: 12260
		Vpmovusqb,
		// Token: 0x04002FE5 RID: 12261
		Vpmovusqd,
		// Token: 0x04002FE6 RID: 12262
		Vpmovusqw,
		// Token: 0x04002FE7 RID: 12263
		Vpmovuswb,
		// Token: 0x04002FE8 RID: 12264
		Vpmovw2m,
		// Token: 0x04002FE9 RID: 12265
		Vpmovwb,
		// Token: 0x04002FEA RID: 12266
		Vpmovzxbd,
		// Token: 0x04002FEB RID: 12267
		Vpmovzxbq,
		// Token: 0x04002FEC RID: 12268
		Vpmovzxbw,
		// Token: 0x04002FED RID: 12269
		Vpmovzxdq,
		// Token: 0x04002FEE RID: 12270
		Vpmovzxwd,
		// Token: 0x04002FEF RID: 12271
		Vpmovzxwq,
		// Token: 0x04002FF0 RID: 12272
		Vpmuldq,
		// Token: 0x04002FF1 RID: 12273
		Vpmulhrsw,
		// Token: 0x04002FF2 RID: 12274
		Vpmulhuw,
		// Token: 0x04002FF3 RID: 12275
		Vpmulhw,
		// Token: 0x04002FF4 RID: 12276
		Vpmulld,
		// Token: 0x04002FF5 RID: 12277
		Vpmullq,
		// Token: 0x04002FF6 RID: 12278
		Vpmullw,
		// Token: 0x04002FF7 RID: 12279
		Vpmultishiftqb,
		// Token: 0x04002FF8 RID: 12280
		Vpmuludq,
		// Token: 0x04002FF9 RID: 12281
		Vpopcntb,
		// Token: 0x04002FFA RID: 12282
		Vpopcntd,
		// Token: 0x04002FFB RID: 12283
		Vpopcntq,
		// Token: 0x04002FFC RID: 12284
		Vpopcntw,
		// Token: 0x04002FFD RID: 12285
		Vpor,
		// Token: 0x04002FFE RID: 12286
		Vpord,
		// Token: 0x04002FFF RID: 12287
		Vporq,
		// Token: 0x04003000 RID: 12288
		Vpperm,
		// Token: 0x04003001 RID: 12289
		Vprold,
		// Token: 0x04003002 RID: 12290
		Vprolq,
		// Token: 0x04003003 RID: 12291
		Vprolvd,
		// Token: 0x04003004 RID: 12292
		Vprolvq,
		// Token: 0x04003005 RID: 12293
		Vprord,
		// Token: 0x04003006 RID: 12294
		Vprorq,
		// Token: 0x04003007 RID: 12295
		Vprorvd,
		// Token: 0x04003008 RID: 12296
		Vprorvq,
		// Token: 0x04003009 RID: 12297
		Vprotb,
		// Token: 0x0400300A RID: 12298
		Vprotd,
		// Token: 0x0400300B RID: 12299
		Vprotq,
		// Token: 0x0400300C RID: 12300
		Vprotw,
		// Token: 0x0400300D RID: 12301
		Vpsadbw,
		// Token: 0x0400300E RID: 12302
		Vpscatterdd,
		// Token: 0x0400300F RID: 12303
		Vpscatterdq,
		// Token: 0x04003010 RID: 12304
		Vpscatterqd,
		// Token: 0x04003011 RID: 12305
		Vpscatterqq,
		// Token: 0x04003012 RID: 12306
		Vpshab,
		// Token: 0x04003013 RID: 12307
		Vpshad,
		// Token: 0x04003014 RID: 12308
		Vpshaq,
		// Token: 0x04003015 RID: 12309
		Vpshaw,
		// Token: 0x04003016 RID: 12310
		Vpshlb,
		// Token: 0x04003017 RID: 12311
		Vpshld,
		// Token: 0x04003018 RID: 12312
		Vpshldd,
		// Token: 0x04003019 RID: 12313
		Vpshldq,
		// Token: 0x0400301A RID: 12314
		Vpshldvd,
		// Token: 0x0400301B RID: 12315
		Vpshldvq,
		// Token: 0x0400301C RID: 12316
		Vpshldvw,
		// Token: 0x0400301D RID: 12317
		Vpshldw,
		// Token: 0x0400301E RID: 12318
		Vpshlq,
		// Token: 0x0400301F RID: 12319
		Vpshlw,
		// Token: 0x04003020 RID: 12320
		Vpshrdd,
		// Token: 0x04003021 RID: 12321
		Vpshrdq,
		// Token: 0x04003022 RID: 12322
		Vpshrdvd,
		// Token: 0x04003023 RID: 12323
		Vpshrdvq,
		// Token: 0x04003024 RID: 12324
		Vpshrdvw,
		// Token: 0x04003025 RID: 12325
		Vpshrdw,
		// Token: 0x04003026 RID: 12326
		Vpshufb,
		// Token: 0x04003027 RID: 12327
		Vpshufbitqmb,
		// Token: 0x04003028 RID: 12328
		Vpshufd,
		// Token: 0x04003029 RID: 12329
		Vpshufhw,
		// Token: 0x0400302A RID: 12330
		Vpshuflw,
		// Token: 0x0400302B RID: 12331
		Vpsignb,
		// Token: 0x0400302C RID: 12332
		Vpsignd,
		// Token: 0x0400302D RID: 12333
		Vpsignw,
		// Token: 0x0400302E RID: 12334
		Vpslld,
		// Token: 0x0400302F RID: 12335
		Vpslldq,
		// Token: 0x04003030 RID: 12336
		Vpsllq,
		// Token: 0x04003031 RID: 12337
		Vpsllvd,
		// Token: 0x04003032 RID: 12338
		Vpsllvq,
		// Token: 0x04003033 RID: 12339
		Vpsllvw,
		// Token: 0x04003034 RID: 12340
		Vpsllw,
		// Token: 0x04003035 RID: 12341
		Vpsrad,
		// Token: 0x04003036 RID: 12342
		Vpsraq,
		// Token: 0x04003037 RID: 12343
		Vpsravd,
		// Token: 0x04003038 RID: 12344
		Vpsravq,
		// Token: 0x04003039 RID: 12345
		Vpsravw,
		// Token: 0x0400303A RID: 12346
		Vpsraw,
		// Token: 0x0400303B RID: 12347
		Vpsrld,
		// Token: 0x0400303C RID: 12348
		Vpsrldq,
		// Token: 0x0400303D RID: 12349
		Vpsrlq,
		// Token: 0x0400303E RID: 12350
		Vpsrlvd,
		// Token: 0x0400303F RID: 12351
		Vpsrlvq,
		// Token: 0x04003040 RID: 12352
		Vpsrlvw,
		// Token: 0x04003041 RID: 12353
		Vpsrlw,
		// Token: 0x04003042 RID: 12354
		Vpsubb,
		// Token: 0x04003043 RID: 12355
		Vpsubd,
		// Token: 0x04003044 RID: 12356
		Vpsubq,
		// Token: 0x04003045 RID: 12357
		Vpsubsb,
		// Token: 0x04003046 RID: 12358
		Vpsubsw,
		// Token: 0x04003047 RID: 12359
		Vpsubusb,
		// Token: 0x04003048 RID: 12360
		Vpsubusw,
		// Token: 0x04003049 RID: 12361
		Vpsubw,
		// Token: 0x0400304A RID: 12362
		Vpternlogd,
		// Token: 0x0400304B RID: 12363
		Vpternlogq,
		// Token: 0x0400304C RID: 12364
		Vptest,
		// Token: 0x0400304D RID: 12365
		Vptestmb,
		// Token: 0x0400304E RID: 12366
		Vptestmd,
		// Token: 0x0400304F RID: 12367
		Vptestmq,
		// Token: 0x04003050 RID: 12368
		Vptestmw,
		// Token: 0x04003051 RID: 12369
		Vptestnmb,
		// Token: 0x04003052 RID: 12370
		Vptestnmd,
		// Token: 0x04003053 RID: 12371
		Vptestnmq,
		// Token: 0x04003054 RID: 12372
		Vptestnmw,
		// Token: 0x04003055 RID: 12373
		Vpunpckhbw,
		// Token: 0x04003056 RID: 12374
		Vpunpckhdq,
		// Token: 0x04003057 RID: 12375
		Vpunpckhqdq,
		// Token: 0x04003058 RID: 12376
		Vpunpckhwd,
		// Token: 0x04003059 RID: 12377
		Vpunpcklbw,
		// Token: 0x0400305A RID: 12378
		Vpunpckldq,
		// Token: 0x0400305B RID: 12379
		Vpunpcklqdq,
		// Token: 0x0400305C RID: 12380
		Vpunpcklwd,
		// Token: 0x0400305D RID: 12381
		Vpxor,
		// Token: 0x0400305E RID: 12382
		Vpxord,
		// Token: 0x0400305F RID: 12383
		Vpxorq,
		// Token: 0x04003060 RID: 12384
		Vrangepd,
		// Token: 0x04003061 RID: 12385
		Vrangeps,
		// Token: 0x04003062 RID: 12386
		Vrangesd,
		// Token: 0x04003063 RID: 12387
		Vrangess,
		// Token: 0x04003064 RID: 12388
		Vrcp14pd,
		// Token: 0x04003065 RID: 12389
		Vrcp14ps,
		// Token: 0x04003066 RID: 12390
		Vrcp14sd,
		// Token: 0x04003067 RID: 12391
		Vrcp14ss,
		// Token: 0x04003068 RID: 12392
		Vrcp28pd,
		// Token: 0x04003069 RID: 12393
		Vrcp28ps,
		// Token: 0x0400306A RID: 12394
		Vrcp28sd,
		// Token: 0x0400306B RID: 12395
		Vrcp28ss,
		// Token: 0x0400306C RID: 12396
		Vrcpps,
		// Token: 0x0400306D RID: 12397
		Vrcpss,
		// Token: 0x0400306E RID: 12398
		Vreducepd,
		// Token: 0x0400306F RID: 12399
		Vreduceps,
		// Token: 0x04003070 RID: 12400
		Vreducesd,
		// Token: 0x04003071 RID: 12401
		Vreducess,
		// Token: 0x04003072 RID: 12402
		Vrndscalepd,
		// Token: 0x04003073 RID: 12403
		Vrndscaleps,
		// Token: 0x04003074 RID: 12404
		Vrndscalesd,
		// Token: 0x04003075 RID: 12405
		Vrndscaless,
		// Token: 0x04003076 RID: 12406
		Vroundpd,
		// Token: 0x04003077 RID: 12407
		Vroundps,
		// Token: 0x04003078 RID: 12408
		Vroundsd,
		// Token: 0x04003079 RID: 12409
		Vroundss,
		// Token: 0x0400307A RID: 12410
		Vrsqrt14pd,
		// Token: 0x0400307B RID: 12411
		Vrsqrt14ps,
		// Token: 0x0400307C RID: 12412
		Vrsqrt14sd,
		// Token: 0x0400307D RID: 12413
		Vrsqrt14ss,
		// Token: 0x0400307E RID: 12414
		Vrsqrt28pd,
		// Token: 0x0400307F RID: 12415
		Vrsqrt28ps,
		// Token: 0x04003080 RID: 12416
		Vrsqrt28sd,
		// Token: 0x04003081 RID: 12417
		Vrsqrt28ss,
		// Token: 0x04003082 RID: 12418
		Vrsqrtps,
		// Token: 0x04003083 RID: 12419
		Vrsqrtss,
		// Token: 0x04003084 RID: 12420
		Vscalefpd,
		// Token: 0x04003085 RID: 12421
		Vscalefps,
		// Token: 0x04003086 RID: 12422
		Vscalefsd,
		// Token: 0x04003087 RID: 12423
		Vscalefss,
		// Token: 0x04003088 RID: 12424
		Vscatterdpd,
		// Token: 0x04003089 RID: 12425
		Vscatterdps,
		// Token: 0x0400308A RID: 12426
		Vscatterpf0dpd,
		// Token: 0x0400308B RID: 12427
		Vscatterpf0dps,
		// Token: 0x0400308C RID: 12428
		Vscatterpf0qpd,
		// Token: 0x0400308D RID: 12429
		Vscatterpf0qps,
		// Token: 0x0400308E RID: 12430
		Vscatterpf1dpd,
		// Token: 0x0400308F RID: 12431
		Vscatterpf1dps,
		// Token: 0x04003090 RID: 12432
		Vscatterpf1qpd,
		// Token: 0x04003091 RID: 12433
		Vscatterpf1qps,
		// Token: 0x04003092 RID: 12434
		Vscatterqpd,
		// Token: 0x04003093 RID: 12435
		Vscatterqps,
		// Token: 0x04003094 RID: 12436
		Vshuff32x4,
		// Token: 0x04003095 RID: 12437
		Vshuff64x2,
		// Token: 0x04003096 RID: 12438
		Vshufi32x4,
		// Token: 0x04003097 RID: 12439
		Vshufi64x2,
		// Token: 0x04003098 RID: 12440
		Vshufpd,
		// Token: 0x04003099 RID: 12441
		Vshufps,
		// Token: 0x0400309A RID: 12442
		Vsqrtpd,
		// Token: 0x0400309B RID: 12443
		Vsqrtps,
		// Token: 0x0400309C RID: 12444
		Vsqrtsd,
		// Token: 0x0400309D RID: 12445
		Vsqrtss,
		// Token: 0x0400309E RID: 12446
		Vstmxcsr,
		// Token: 0x0400309F RID: 12447
		Vsubpd,
		// Token: 0x040030A0 RID: 12448
		Vsubps,
		// Token: 0x040030A1 RID: 12449
		Vsubsd,
		// Token: 0x040030A2 RID: 12450
		Vsubss,
		// Token: 0x040030A3 RID: 12451
		Vtestpd,
		// Token: 0x040030A4 RID: 12452
		Vtestps,
		// Token: 0x040030A5 RID: 12453
		Vucomisd,
		// Token: 0x040030A6 RID: 12454
		Vucomiss,
		// Token: 0x040030A7 RID: 12455
		Vunpckhpd,
		// Token: 0x040030A8 RID: 12456
		Vunpckhps,
		// Token: 0x040030A9 RID: 12457
		Vunpcklpd,
		// Token: 0x040030AA RID: 12458
		Vunpcklps,
		// Token: 0x040030AB RID: 12459
		Vxorpd,
		// Token: 0x040030AC RID: 12460
		Vxorps,
		// Token: 0x040030AD RID: 12461
		Vzeroall,
		// Token: 0x040030AE RID: 12462
		Vzeroupper,
		// Token: 0x040030AF RID: 12463
		Wait,
		// Token: 0x040030B0 RID: 12464
		Wbinvd,
		// Token: 0x040030B1 RID: 12465
		Wbnoinvd,
		// Token: 0x040030B2 RID: 12466
		Wrfsbase,
		// Token: 0x040030B3 RID: 12467
		Wrgsbase,
		// Token: 0x040030B4 RID: 12468
		Wrmsr,
		// Token: 0x040030B5 RID: 12469
		Wrpkru,
		// Token: 0x040030B6 RID: 12470
		Wrssd,
		// Token: 0x040030B7 RID: 12471
		Wrssq,
		// Token: 0x040030B8 RID: 12472
		Wrussd,
		// Token: 0x040030B9 RID: 12473
		Wrussq,
		// Token: 0x040030BA RID: 12474
		Xabort,
		// Token: 0x040030BB RID: 12475
		Xadd,
		// Token: 0x040030BC RID: 12476
		Xbegin,
		// Token: 0x040030BD RID: 12477
		Xbts,
		// Token: 0x040030BE RID: 12478
		Xchg,
		// Token: 0x040030BF RID: 12479
		Xcryptcbc,
		// Token: 0x040030C0 RID: 12480
		Xcryptcfb,
		// Token: 0x040030C1 RID: 12481
		Xcryptctr,
		// Token: 0x040030C2 RID: 12482
		Xcryptecb,
		// Token: 0x040030C3 RID: 12483
		Xcryptofb,
		// Token: 0x040030C4 RID: 12484
		Xend,
		// Token: 0x040030C5 RID: 12485
		Xgetbv,
		// Token: 0x040030C6 RID: 12486
		Xlatb,
		// Token: 0x040030C7 RID: 12487
		Xor,
		// Token: 0x040030C8 RID: 12488
		Xorpd,
		// Token: 0x040030C9 RID: 12489
		Xorps,
		// Token: 0x040030CA RID: 12490
		Xrstor,
		// Token: 0x040030CB RID: 12491
		Xrstor64,
		// Token: 0x040030CC RID: 12492
		Xrstors,
		// Token: 0x040030CD RID: 12493
		Xrstors64,
		// Token: 0x040030CE RID: 12494
		Xsave,
		// Token: 0x040030CF RID: 12495
		Xsave64,
		// Token: 0x040030D0 RID: 12496
		Xsavec,
		// Token: 0x040030D1 RID: 12497
		Xsavec64,
		// Token: 0x040030D2 RID: 12498
		Xsaveopt,
		// Token: 0x040030D3 RID: 12499
		Xsaveopt64,
		// Token: 0x040030D4 RID: 12500
		Xsaves,
		// Token: 0x040030D5 RID: 12501
		Xsaves64,
		// Token: 0x040030D6 RID: 12502
		Xsetbv,
		// Token: 0x040030D7 RID: 12503
		Xsha1,
		// Token: 0x040030D8 RID: 12504
		Xsha256,
		// Token: 0x040030D9 RID: 12505
		Xstore,
		// Token: 0x040030DA RID: 12506
		Xtest,
		// Token: 0x040030DB RID: 12507
		Rmpadjust,
		// Token: 0x040030DC RID: 12508
		Rmpupdate,
		// Token: 0x040030DD RID: 12509
		Psmash,
		// Token: 0x040030DE RID: 12510
		Pvalidate,
		// Token: 0x040030DF RID: 12511
		Serialize,
		// Token: 0x040030E0 RID: 12512
		Xsusldtrk,
		// Token: 0x040030E1 RID: 12513
		Xresldtrk,
		// Token: 0x040030E2 RID: 12514
		Invlpgb,
		// Token: 0x040030E3 RID: 12515
		Tlbsync,
		// Token: 0x040030E4 RID: 12516
		Vmgexit,
		// Token: 0x040030E5 RID: 12517
		Getsecq,
		// Token: 0x040030E6 RID: 12518
		Sysexitq,
		// Token: 0x040030E7 RID: 12519
		Ldtilecfg,
		// Token: 0x040030E8 RID: 12520
		Tilerelease,
		// Token: 0x040030E9 RID: 12521
		Sttilecfg,
		// Token: 0x040030EA RID: 12522
		Tilezero,
		// Token: 0x040030EB RID: 12523
		Tileloaddt1,
		// Token: 0x040030EC RID: 12524
		Tilestored,
		// Token: 0x040030ED RID: 12525
		Tileloadd,
		// Token: 0x040030EE RID: 12526
		Tdpbf16ps,
		// Token: 0x040030EF RID: 12527
		Tdpbuud,
		// Token: 0x040030F0 RID: 12528
		Tdpbusd,
		// Token: 0x040030F1 RID: 12529
		Tdpbsud,
		// Token: 0x040030F2 RID: 12530
		Tdpbssd,
		// Token: 0x040030F3 RID: 12531
		Sysretq,
		// Token: 0x040030F4 RID: 12532
		Fnstdw,
		// Token: 0x040030F5 RID: 12533
		Fnstsg,
		// Token: 0x040030F6 RID: 12534
		Rdshr,
		// Token: 0x040030F7 RID: 12535
		Wrshr,
		// Token: 0x040030F8 RID: 12536
		Smint,
		// Token: 0x040030F9 RID: 12537
		Dmint,
		// Token: 0x040030FA RID: 12538
		Rdm,
		// Token: 0x040030FB RID: 12539
		Svdc,
		// Token: 0x040030FC RID: 12540
		Rsdc,
		// Token: 0x040030FD RID: 12541
		Svldt,
		// Token: 0x040030FE RID: 12542
		Rsldt,
		// Token: 0x040030FF RID: 12543
		Svts,
		// Token: 0x04003100 RID: 12544
		Rsts,
		// Token: 0x04003101 RID: 12545
		Bb0_reset,
		// Token: 0x04003102 RID: 12546
		Bb1_reset,
		// Token: 0x04003103 RID: 12547
		Cpu_write,
		// Token: 0x04003104 RID: 12548
		Cpu_read,
		// Token: 0x04003105 RID: 12549
		Altinst,
		// Token: 0x04003106 RID: 12550
		Paveb,
		// Token: 0x04003107 RID: 12551
		Paddsiw,
		// Token: 0x04003108 RID: 12552
		Pmagw,
		// Token: 0x04003109 RID: 12553
		Pdistib,
		// Token: 0x0400310A RID: 12554
		Psubsiw,
		// Token: 0x0400310B RID: 12555
		Pmvzb,
		// Token: 0x0400310C RID: 12556
		Pmvnzb,
		// Token: 0x0400310D RID: 12557
		Pmvlzb,
		// Token: 0x0400310E RID: 12558
		Pmvgezb,
		// Token: 0x0400310F RID: 12559
		Pmulhriw,
		// Token: 0x04003110 RID: 12560
		Pmachriw,
		// Token: 0x04003111 RID: 12561
		Ftstp,
		// Token: 0x04003112 RID: 12562
		Frint2,
		// Token: 0x04003113 RID: 12563
		Frichop,
		// Token: 0x04003114 RID: 12564
		Frinear,
		// Token: 0x04003115 RID: 12565
		Undoc,
		// Token: 0x04003116 RID: 12566
		Tdcall,
		// Token: 0x04003117 RID: 12567
		Seamret,
		// Token: 0x04003118 RID: 12568
		Seamops,
		// Token: 0x04003119 RID: 12569
		Seamcall,
		// Token: 0x0400311A RID: 12570
		Aesencwide128kl,
		// Token: 0x0400311B RID: 12571
		Aesdecwide128kl,
		// Token: 0x0400311C RID: 12572
		Aesencwide256kl,
		// Token: 0x0400311D RID: 12573
		Aesdecwide256kl,
		// Token: 0x0400311E RID: 12574
		Loadiwkey,
		// Token: 0x0400311F RID: 12575
		Aesenc128kl,
		// Token: 0x04003120 RID: 12576
		Aesdec128kl,
		// Token: 0x04003121 RID: 12577
		Aesenc256kl,
		// Token: 0x04003122 RID: 12578
		Aesdec256kl,
		// Token: 0x04003123 RID: 12579
		Encodekey128,
		// Token: 0x04003124 RID: 12580
		Encodekey256,
		// Token: 0x04003125 RID: 12581
		Pushad,
		// Token: 0x04003126 RID: 12582
		Popad,
		// Token: 0x04003127 RID: 12583
		Pushfd,
		// Token: 0x04003128 RID: 12584
		Pushfq,
		// Token: 0x04003129 RID: 12585
		Popfd,
		// Token: 0x0400312A RID: 12586
		Popfq,
		// Token: 0x0400312B RID: 12587
		Iretd,
		// Token: 0x0400312C RID: 12588
		Iretq,
		// Token: 0x0400312D RID: 12589
		Int3,
		// Token: 0x0400312E RID: 12590
		Uiret,
		// Token: 0x0400312F RID: 12591
		Testui,
		// Token: 0x04003130 RID: 12592
		Clui,
		// Token: 0x04003131 RID: 12593
		Stui,
		// Token: 0x04003132 RID: 12594
		Senduipi,
		// Token: 0x04003133 RID: 12595
		Hreset,
		// Token: 0x04003134 RID: 12596
		Ccs_hash,
		// Token: 0x04003135 RID: 12597
		Ccs_encrypt,
		// Token: 0x04003136 RID: 12598
		Lkgs,
		// Token: 0x04003137 RID: 12599
		Eretu,
		// Token: 0x04003138 RID: 12600
		Erets,
		// Token: 0x04003139 RID: 12601
		Storeall,
		// Token: 0x0400313A RID: 12602
		Vaddph,
		// Token: 0x0400313B RID: 12603
		Vaddsh,
		// Token: 0x0400313C RID: 12604
		Vcmpph,
		// Token: 0x0400313D RID: 12605
		Vcmpsh,
		// Token: 0x0400313E RID: 12606
		Vcomish,
		// Token: 0x0400313F RID: 12607
		Vcvtdq2ph,
		// Token: 0x04003140 RID: 12608
		Vcvtpd2ph,
		// Token: 0x04003141 RID: 12609
		Vcvtph2dq,
		// Token: 0x04003142 RID: 12610
		Vcvtph2pd,
		// Token: 0x04003143 RID: 12611
		Vcvtph2psx,
		// Token: 0x04003144 RID: 12612
		Vcvtph2qq,
		// Token: 0x04003145 RID: 12613
		Vcvtph2udq,
		// Token: 0x04003146 RID: 12614
		Vcvtph2uqq,
		// Token: 0x04003147 RID: 12615
		Vcvtph2uw,
		// Token: 0x04003148 RID: 12616
		Vcvtph2w,
		// Token: 0x04003149 RID: 12617
		Vcvtps2phx,
		// Token: 0x0400314A RID: 12618
		Vcvtqq2ph,
		// Token: 0x0400314B RID: 12619
		Vcvtsd2sh,
		// Token: 0x0400314C RID: 12620
		Vcvtsh2sd,
		// Token: 0x0400314D RID: 12621
		Vcvtsh2si,
		// Token: 0x0400314E RID: 12622
		Vcvtsh2ss,
		// Token: 0x0400314F RID: 12623
		Vcvtsh2usi,
		// Token: 0x04003150 RID: 12624
		Vcvtsi2sh,
		// Token: 0x04003151 RID: 12625
		Vcvtss2sh,
		// Token: 0x04003152 RID: 12626
		Vcvttph2dq,
		// Token: 0x04003153 RID: 12627
		Vcvttph2qq,
		// Token: 0x04003154 RID: 12628
		Vcvttph2udq,
		// Token: 0x04003155 RID: 12629
		Vcvttph2uqq,
		// Token: 0x04003156 RID: 12630
		Vcvttph2uw,
		// Token: 0x04003157 RID: 12631
		Vcvttph2w,
		// Token: 0x04003158 RID: 12632
		Vcvttsh2si,
		// Token: 0x04003159 RID: 12633
		Vcvttsh2usi,
		// Token: 0x0400315A RID: 12634
		Vcvtudq2ph,
		// Token: 0x0400315B RID: 12635
		Vcvtuqq2ph,
		// Token: 0x0400315C RID: 12636
		Vcvtusi2sh,
		// Token: 0x0400315D RID: 12637
		Vcvtuw2ph,
		// Token: 0x0400315E RID: 12638
		Vcvtw2ph,
		// Token: 0x0400315F RID: 12639
		Vdivph,
		// Token: 0x04003160 RID: 12640
		Vdivsh,
		// Token: 0x04003161 RID: 12641
		Vfcmaddcph,
		// Token: 0x04003162 RID: 12642
		Vfmaddcph,
		// Token: 0x04003163 RID: 12643
		Vfcmaddcsh,
		// Token: 0x04003164 RID: 12644
		Vfmaddcsh,
		// Token: 0x04003165 RID: 12645
		Vfcmulcph,
		// Token: 0x04003166 RID: 12646
		Vfmulcph,
		// Token: 0x04003167 RID: 12647
		Vfcmulcsh,
		// Token: 0x04003168 RID: 12648
		Vfmulcsh,
		// Token: 0x04003169 RID: 12649
		Vfmaddsub132ph,
		// Token: 0x0400316A RID: 12650
		Vfmaddsub213ph,
		// Token: 0x0400316B RID: 12651
		Vfmaddsub231ph,
		// Token: 0x0400316C RID: 12652
		Vfmsubadd132ph,
		// Token: 0x0400316D RID: 12653
		Vfmsubadd213ph,
		// Token: 0x0400316E RID: 12654
		Vfmsubadd231ph,
		// Token: 0x0400316F RID: 12655
		Vfmadd132ph,
		// Token: 0x04003170 RID: 12656
		Vfmadd213ph,
		// Token: 0x04003171 RID: 12657
		Vfmadd231ph,
		// Token: 0x04003172 RID: 12658
		Vfnmadd132ph,
		// Token: 0x04003173 RID: 12659
		Vfnmadd213ph,
		// Token: 0x04003174 RID: 12660
		Vfnmadd231ph,
		// Token: 0x04003175 RID: 12661
		Vfmadd132sh,
		// Token: 0x04003176 RID: 12662
		Vfmadd213sh,
		// Token: 0x04003177 RID: 12663
		Vfmadd231sh,
		// Token: 0x04003178 RID: 12664
		Vfnmadd132sh,
		// Token: 0x04003179 RID: 12665
		Vfnmadd213sh,
		// Token: 0x0400317A RID: 12666
		Vfnmadd231sh,
		// Token: 0x0400317B RID: 12667
		Vfmsub132ph,
		// Token: 0x0400317C RID: 12668
		Vfmsub213ph,
		// Token: 0x0400317D RID: 12669
		Vfmsub231ph,
		// Token: 0x0400317E RID: 12670
		Vfnmsub132ph,
		// Token: 0x0400317F RID: 12671
		Vfnmsub213ph,
		// Token: 0x04003180 RID: 12672
		Vfnmsub231ph,
		// Token: 0x04003181 RID: 12673
		Vfmsub132sh,
		// Token: 0x04003182 RID: 12674
		Vfmsub213sh,
		// Token: 0x04003183 RID: 12675
		Vfmsub231sh,
		// Token: 0x04003184 RID: 12676
		Vfnmsub132sh,
		// Token: 0x04003185 RID: 12677
		Vfnmsub213sh,
		// Token: 0x04003186 RID: 12678
		Vfnmsub231sh,
		// Token: 0x04003187 RID: 12679
		Vfpclassph,
		// Token: 0x04003188 RID: 12680
		Vfpclasssh,
		// Token: 0x04003189 RID: 12681
		Vgetexpph,
		// Token: 0x0400318A RID: 12682
		Vgetexpsh,
		// Token: 0x0400318B RID: 12683
		Vgetmantph,
		// Token: 0x0400318C RID: 12684
		Vgetmantsh,
		// Token: 0x0400318D RID: 12685
		Vmaxph,
		// Token: 0x0400318E RID: 12686
		Vmaxsh,
		// Token: 0x0400318F RID: 12687
		Vminph,
		// Token: 0x04003190 RID: 12688
		Vminsh,
		// Token: 0x04003191 RID: 12689
		Vmovsh,
		// Token: 0x04003192 RID: 12690
		Vmovw,
		// Token: 0x04003193 RID: 12691
		Vmulph,
		// Token: 0x04003194 RID: 12692
		Vmulsh,
		// Token: 0x04003195 RID: 12693
		Vrcpph,
		// Token: 0x04003196 RID: 12694
		Vrcpsh,
		// Token: 0x04003197 RID: 12695
		Vreduceph,
		// Token: 0x04003198 RID: 12696
		Vreducesh,
		// Token: 0x04003199 RID: 12697
		Vrndscaleph,
		// Token: 0x0400319A RID: 12698
		Vrndscalesh,
		// Token: 0x0400319B RID: 12699
		Vrsqrtph,
		// Token: 0x0400319C RID: 12700
		Vrsqrtsh,
		// Token: 0x0400319D RID: 12701
		Vscalefph,
		// Token: 0x0400319E RID: 12702
		Vscalefsh,
		// Token: 0x0400319F RID: 12703
		Vsqrtph,
		// Token: 0x040031A0 RID: 12704
		Vsqrtsh,
		// Token: 0x040031A1 RID: 12705
		Vsubph,
		// Token: 0x040031A2 RID: 12706
		Vsubsh,
		// Token: 0x040031A3 RID: 12707
		Vucomish,
		// Token: 0x040031A4 RID: 12708
		Rdudbg,
		// Token: 0x040031A5 RID: 12709
		Wrudbg,
		// Token: 0x040031A6 RID: 12710
		Clevict0,
		// Token: 0x040031A7 RID: 12711
		Clevict1,
		// Token: 0x040031A8 RID: 12712
		Delay,
		// Token: 0x040031A9 RID: 12713
		Jknzd,
		// Token: 0x040031AA RID: 12714
		Jkzd,
		// Token: 0x040031AB RID: 12715
		Kand,
		// Token: 0x040031AC RID: 12716
		Kandn,
		// Token: 0x040031AD RID: 12717
		Kandnr,
		// Token: 0x040031AE RID: 12718
		Kconcath,
		// Token: 0x040031AF RID: 12719
		Kconcatl,
		// Token: 0x040031B0 RID: 12720
		Kextract,
		// Token: 0x040031B1 RID: 12721
		Kmerge2l1h,
		// Token: 0x040031B2 RID: 12722
		Kmerge2l1l,
		// Token: 0x040031B3 RID: 12723
		Kmov,
		// Token: 0x040031B4 RID: 12724
		Knot,
		// Token: 0x040031B5 RID: 12725
		Kor,
		// Token: 0x040031B6 RID: 12726
		Kortest,
		// Token: 0x040031B7 RID: 12727
		Kxnor,
		// Token: 0x040031B8 RID: 12728
		Kxor,
		// Token: 0x040031B9 RID: 12729
		Spflt,
		// Token: 0x040031BA RID: 12730
		Tzcnti,
		// Token: 0x040031BB RID: 12731
		Vaddnpd,
		// Token: 0x040031BC RID: 12732
		Vaddnps,
		// Token: 0x040031BD RID: 12733
		Vaddsetsps,
		// Token: 0x040031BE RID: 12734
		Vcvtfxpntdq2ps,
		// Token: 0x040031BF RID: 12735
		Vcvtfxpntpd2dq,
		// Token: 0x040031C0 RID: 12736
		Vcvtfxpntpd2udq,
		// Token: 0x040031C1 RID: 12737
		Vcvtfxpntps2dq,
		// Token: 0x040031C2 RID: 12738
		Vcvtfxpntps2udq,
		// Token: 0x040031C3 RID: 12739
		Vcvtfxpntudq2ps,
		// Token: 0x040031C4 RID: 12740
		Vexp223ps,
		// Token: 0x040031C5 RID: 12741
		Vfixupnanpd,
		// Token: 0x040031C6 RID: 12742
		Vfixupnanps,
		// Token: 0x040031C7 RID: 12743
		Vfmadd233ps,
		// Token: 0x040031C8 RID: 12744
		Vgatherpf0hintdpd,
		// Token: 0x040031C9 RID: 12745
		Vgatherpf0hintdps,
		// Token: 0x040031CA RID: 12746
		Vgmaxabsps,
		// Token: 0x040031CB RID: 12747
		Vgmaxpd,
		// Token: 0x040031CC RID: 12748
		Vgmaxps,
		// Token: 0x040031CD RID: 12749
		Vgminpd,
		// Token: 0x040031CE RID: 12750
		Vgminps,
		// Token: 0x040031CF RID: 12751
		Vloadunpackhd,
		// Token: 0x040031D0 RID: 12752
		Vloadunpackhpd,
		// Token: 0x040031D1 RID: 12753
		Vloadunpackhps,
		// Token: 0x040031D2 RID: 12754
		Vloadunpackhq,
		// Token: 0x040031D3 RID: 12755
		Vloadunpackld,
		// Token: 0x040031D4 RID: 12756
		Vloadunpacklpd,
		// Token: 0x040031D5 RID: 12757
		Vloadunpacklps,
		// Token: 0x040031D6 RID: 12758
		Vloadunpacklq,
		// Token: 0x040031D7 RID: 12759
		Vlog2ps,
		// Token: 0x040031D8 RID: 12760
		Vmovnrapd,
		// Token: 0x040031D9 RID: 12761
		Vmovnraps,
		// Token: 0x040031DA RID: 12762
		Vmovnrngoapd,
		// Token: 0x040031DB RID: 12763
		Vmovnrngoaps,
		// Token: 0x040031DC RID: 12764
		Vpackstorehd,
		// Token: 0x040031DD RID: 12765
		Vpackstorehpd,
		// Token: 0x040031DE RID: 12766
		Vpackstorehps,
		// Token: 0x040031DF RID: 12767
		Vpackstorehq,
		// Token: 0x040031E0 RID: 12768
		Vpackstoreld,
		// Token: 0x040031E1 RID: 12769
		Vpackstorelpd,
		// Token: 0x040031E2 RID: 12770
		Vpackstorelps,
		// Token: 0x040031E3 RID: 12771
		Vpackstorelq,
		// Token: 0x040031E4 RID: 12772
		Vpadcd,
		// Token: 0x040031E5 RID: 12773
		Vpaddsetcd,
		// Token: 0x040031E6 RID: 12774
		Vpaddsetsd,
		// Token: 0x040031E7 RID: 12775
		Vpcmpltd,
		// Token: 0x040031E8 RID: 12776
		Vpermf32x4,
		// Token: 0x040031E9 RID: 12777
		Vpmadd231d,
		// Token: 0x040031EA RID: 12778
		Vpmadd233d,
		// Token: 0x040031EB RID: 12779
		Vpmulhd,
		// Token: 0x040031EC RID: 12780
		Vpmulhud,
		// Token: 0x040031ED RID: 12781
		Vprefetch0,
		// Token: 0x040031EE RID: 12782
		Vprefetch1,
		// Token: 0x040031EF RID: 12783
		Vprefetch2,
		// Token: 0x040031F0 RID: 12784
		Vprefetche0,
		// Token: 0x040031F1 RID: 12785
		Vprefetche1,
		// Token: 0x040031F2 RID: 12786
		Vprefetche2,
		// Token: 0x040031F3 RID: 12787
		Vprefetchenta,
		// Token: 0x040031F4 RID: 12788
		Vprefetchnta,
		// Token: 0x040031F5 RID: 12789
		Vpsbbd,
		// Token: 0x040031F6 RID: 12790
		Vpsbbrd,
		// Token: 0x040031F7 RID: 12791
		Vpsubrd,
		// Token: 0x040031F8 RID: 12792
		Vpsubrsetbd,
		// Token: 0x040031F9 RID: 12793
		Vpsubsetbd,
		// Token: 0x040031FA RID: 12794
		Vrcp23ps,
		// Token: 0x040031FB RID: 12795
		Vrndfxpntpd,
		// Token: 0x040031FC RID: 12796
		Vrndfxpntps,
		// Token: 0x040031FD RID: 12797
		Vrsqrt23ps,
		// Token: 0x040031FE RID: 12798
		Vscaleps,
		// Token: 0x040031FF RID: 12799
		Vscatterpf0hintdpd,
		// Token: 0x04003200 RID: 12800
		Vscatterpf0hintdps,
		// Token: 0x04003201 RID: 12801
		Vsubrpd,
		// Token: 0x04003202 RID: 12802
		Vsubrps,
		// Token: 0x04003203 RID: 12803
		Xsha512,
		// Token: 0x04003204 RID: 12804
		Xstore_alt,
		// Token: 0x04003205 RID: 12805
		Xsha512_alt,
		// Token: 0x04003206 RID: 12806
		Zero_bytes,
		// Token: 0x04003207 RID: 12807
		Aadd,
		// Token: 0x04003208 RID: 12808
		Aand,
		// Token: 0x04003209 RID: 12809
		Aor,
		// Token: 0x0400320A RID: 12810
		Axor,
		// Token: 0x0400320B RID: 12811
		Cmpbexadd,
		// Token: 0x0400320C RID: 12812
		Cmpbxadd,
		// Token: 0x0400320D RID: 12813
		Cmplexadd,
		// Token: 0x0400320E RID: 12814
		Cmplxadd,
		// Token: 0x0400320F RID: 12815
		Cmpnbexadd,
		// Token: 0x04003210 RID: 12816
		Cmpnbxadd,
		// Token: 0x04003211 RID: 12817
		Cmpnlexadd,
		// Token: 0x04003212 RID: 12818
		Cmpnlxadd,
		// Token: 0x04003213 RID: 12819
		Cmpnoxadd,
		// Token: 0x04003214 RID: 12820
		Cmpnpxadd,
		// Token: 0x04003215 RID: 12821
		Cmpnsxadd,
		// Token: 0x04003216 RID: 12822
		Cmpnzxadd,
		// Token: 0x04003217 RID: 12823
		Cmpoxadd,
		// Token: 0x04003218 RID: 12824
		Cmppxadd,
		// Token: 0x04003219 RID: 12825
		Cmpsxadd,
		// Token: 0x0400321A RID: 12826
		Cmpzxadd,
		// Token: 0x0400321B RID: 12827
		Prefetchit0,
		// Token: 0x0400321C RID: 12828
		Prefetchit1,
		// Token: 0x0400321D RID: 12829
		Rdmsrlist,
		// Token: 0x0400321E RID: 12830
		Rmpquery,
		// Token: 0x0400321F RID: 12831
		Tdpfp16ps,
		// Token: 0x04003220 RID: 12832
		Vbcstnebf162ps,
		// Token: 0x04003221 RID: 12833
		Vbcstnesh2ps,
		// Token: 0x04003222 RID: 12834
		Vcvtneebf162ps,
		// Token: 0x04003223 RID: 12835
		Vcvtneeph2ps,
		// Token: 0x04003224 RID: 12836
		Vcvtneobf162ps,
		// Token: 0x04003225 RID: 12837
		Vcvtneoph2ps,
		// Token: 0x04003226 RID: 12838
		Vpdpbssd,
		// Token: 0x04003227 RID: 12839
		Vpdpbssds,
		// Token: 0x04003228 RID: 12840
		Vpdpbsud,
		// Token: 0x04003229 RID: 12841
		Vpdpbsuds,
		// Token: 0x0400322A RID: 12842
		Vpdpbuud,
		// Token: 0x0400322B RID: 12843
		Vpdpbuuds,
		// Token: 0x0400322C RID: 12844
		Wrmsrlist,
		// Token: 0x0400322D RID: 12845
		Wrmsrns,
		// Token: 0x0400322E RID: 12846
		Tcmmrlfp16ps,
		// Token: 0x0400322F RID: 12847
		Tcmmimfp16ps,
		// Token: 0x04003230 RID: 12848
		Pbndkb,
		// Token: 0x04003231 RID: 12849
		Vpdpwsud,
		// Token: 0x04003232 RID: 12850
		Vpdpwsuds,
		// Token: 0x04003233 RID: 12851
		Vpdpwusd,
		// Token: 0x04003234 RID: 12852
		Vpdpwusds,
		// Token: 0x04003235 RID: 12853
		Vpdpwuud,
		// Token: 0x04003236 RID: 12854
		Vpdpwuuds,
		// Token: 0x04003237 RID: 12855
		Vsha512msg1,
		// Token: 0x04003238 RID: 12856
		Vsha512msg2,
		// Token: 0x04003239 RID: 12857
		Vsha512rnds2,
		// Token: 0x0400323A RID: 12858
		Vsm3msg1,
		// Token: 0x0400323B RID: 12859
		Vsm3msg2,
		// Token: 0x0400323C RID: 12860
		Vsm3rnds2,
		// Token: 0x0400323D RID: 12861
		Vsm4key4,
		// Token: 0x0400323E RID: 12862
		Vsm4rnds4
	}
}
