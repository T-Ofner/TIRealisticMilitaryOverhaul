using System;

namespace Mono.Cecil
{
	// Token: 0x02000266 RID: 614
	internal enum NativeType
	{
		// Token: 0x0400047C RID: 1148
		None = 102,
		// Token: 0x0400047D RID: 1149
		Boolean = 2,
		// Token: 0x0400047E RID: 1150
		I1,
		// Token: 0x0400047F RID: 1151
		U1,
		// Token: 0x04000480 RID: 1152
		I2,
		// Token: 0x04000481 RID: 1153
		U2,
		// Token: 0x04000482 RID: 1154
		I4,
		// Token: 0x04000483 RID: 1155
		U4,
		// Token: 0x04000484 RID: 1156
		I8,
		// Token: 0x04000485 RID: 1157
		U8,
		// Token: 0x04000486 RID: 1158
		R4,
		// Token: 0x04000487 RID: 1159
		R8,
		// Token: 0x04000488 RID: 1160
		LPStr = 20,
		// Token: 0x04000489 RID: 1161
		Int = 31,
		// Token: 0x0400048A RID: 1162
		UInt,
		// Token: 0x0400048B RID: 1163
		Func = 38,
		// Token: 0x0400048C RID: 1164
		Array = 42,
		// Token: 0x0400048D RID: 1165
		Currency = 15,
		// Token: 0x0400048E RID: 1166
		BStr = 19,
		// Token: 0x0400048F RID: 1167
		LPWStr = 21,
		// Token: 0x04000490 RID: 1168
		LPTStr,
		// Token: 0x04000491 RID: 1169
		FixedSysString,
		// Token: 0x04000492 RID: 1170
		IUnknown = 25,
		// Token: 0x04000493 RID: 1171
		IDispatch,
		// Token: 0x04000494 RID: 1172
		Struct,
		// Token: 0x04000495 RID: 1173
		IntF,
		// Token: 0x04000496 RID: 1174
		SafeArray,
		// Token: 0x04000497 RID: 1175
		FixedArray,
		// Token: 0x04000498 RID: 1176
		ByValStr = 34,
		// Token: 0x04000499 RID: 1177
		ANSIBStr,
		// Token: 0x0400049A RID: 1178
		TBStr,
		// Token: 0x0400049B RID: 1179
		VariantBool,
		// Token: 0x0400049C RID: 1180
		ASAny = 40,
		// Token: 0x0400049D RID: 1181
		LPStruct = 43,
		// Token: 0x0400049E RID: 1182
		CustomMarshaler,
		// Token: 0x0400049F RID: 1183
		Error,
		// Token: 0x040004A0 RID: 1184
		Max = 80
	}
}
