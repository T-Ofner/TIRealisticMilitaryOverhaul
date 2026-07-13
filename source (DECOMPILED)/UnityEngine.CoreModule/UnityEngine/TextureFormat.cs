using System;
using System.ComponentModel;

namespace UnityEngine
{
	// Token: 0x0200015F RID: 351
	public enum TextureFormat
	{
		// Token: 0x0400045B RID: 1115
		Alpha8 = 1,
		// Token: 0x0400045C RID: 1116
		ARGB4444,
		// Token: 0x0400045D RID: 1117
		RGB24,
		// Token: 0x0400045E RID: 1118
		RGBA32,
		// Token: 0x0400045F RID: 1119
		ARGB32,
		// Token: 0x04000460 RID: 1120
		RGB565 = 7,
		// Token: 0x04000461 RID: 1121
		R16 = 9,
		// Token: 0x04000462 RID: 1122
		DXT1,
		// Token: 0x04000463 RID: 1123
		DXT5 = 12,
		// Token: 0x04000464 RID: 1124
		RGBA4444,
		// Token: 0x04000465 RID: 1125
		BGRA32,
		// Token: 0x04000466 RID: 1126
		RHalf,
		// Token: 0x04000467 RID: 1127
		RGHalf,
		// Token: 0x04000468 RID: 1128
		RGBAHalf,
		// Token: 0x04000469 RID: 1129
		RFloat,
		// Token: 0x0400046A RID: 1130
		RGFloat,
		// Token: 0x0400046B RID: 1131
		RGBAFloat,
		// Token: 0x0400046C RID: 1132
		YUY2,
		// Token: 0x0400046D RID: 1133
		RGB9e5Float,
		// Token: 0x0400046E RID: 1134
		BC4 = 26,
		// Token: 0x0400046F RID: 1135
		BC5,
		// Token: 0x04000470 RID: 1136
		BC6H = 24,
		// Token: 0x04000471 RID: 1137
		BC7,
		// Token: 0x04000472 RID: 1138
		DXT1Crunched = 28,
		// Token: 0x04000473 RID: 1139
		DXT5Crunched,
		// Token: 0x04000474 RID: 1140
		PVRTC_RGB2,
		// Token: 0x04000475 RID: 1141
		PVRTC_RGBA2,
		// Token: 0x04000476 RID: 1142
		PVRTC_RGB4,
		// Token: 0x04000477 RID: 1143
		PVRTC_RGBA4,
		// Token: 0x04000478 RID: 1144
		ETC_RGB4,
		// Token: 0x04000479 RID: 1145
		EAC_R = 41,
		// Token: 0x0400047A RID: 1146
		EAC_R_SIGNED,
		// Token: 0x0400047B RID: 1147
		EAC_RG,
		// Token: 0x0400047C RID: 1148
		EAC_RG_SIGNED,
		// Token: 0x0400047D RID: 1149
		ETC2_RGB,
		// Token: 0x0400047E RID: 1150
		ETC2_RGBA1,
		// Token: 0x0400047F RID: 1151
		ETC2_RGBA8,
		// Token: 0x04000480 RID: 1152
		ASTC_4x4,
		// Token: 0x04000481 RID: 1153
		ASTC_5x5,
		// Token: 0x04000482 RID: 1154
		ASTC_6x6,
		// Token: 0x04000483 RID: 1155
		ASTC_8x8,
		// Token: 0x04000484 RID: 1156
		ASTC_10x10,
		// Token: 0x04000485 RID: 1157
		ASTC_12x12,
		// Token: 0x04000486 RID: 1158
		[Obsolete("Nintendo 3DS is no longer supported.")]
		ETC_RGB4_3DS = 60,
		// Token: 0x04000487 RID: 1159
		[Obsolete("Nintendo 3DS is no longer supported.")]
		ETC_RGBA8_3DS,
		// Token: 0x04000488 RID: 1160
		RG16,
		// Token: 0x04000489 RID: 1161
		R8,
		// Token: 0x0400048A RID: 1162
		ETC_RGB4Crunched,
		// Token: 0x0400048B RID: 1163
		ETC2_RGBA8Crunched,
		// Token: 0x0400048C RID: 1164
		ASTC_HDR_4x4,
		// Token: 0x0400048D RID: 1165
		ASTC_HDR_5x5,
		// Token: 0x0400048E RID: 1166
		ASTC_HDR_6x6,
		// Token: 0x0400048F RID: 1167
		ASTC_HDR_8x8,
		// Token: 0x04000490 RID: 1168
		ASTC_HDR_10x10,
		// Token: 0x04000491 RID: 1169
		ASTC_HDR_12x12,
		// Token: 0x04000492 RID: 1170
		RG32,
		// Token: 0x04000493 RID: 1171
		RGB48,
		// Token: 0x04000494 RID: 1172
		RGBA64,
		// Token: 0x04000495 RID: 1173
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Enum member TextureFormat.ASTC_RGB_4x4 has been deprecated. Use ASTC_4x4 instead (UnityUpgradable) -> ASTC_4x4")]
		ASTC_RGB_4x4 = 48,
		// Token: 0x04000496 RID: 1174
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Enum member TextureFormat.ASTC_RGB_5x5 has been deprecated. Use ASTC_5x5 instead (UnityUpgradable) -> ASTC_5x5")]
		ASTC_RGB_5x5,
		// Token: 0x04000497 RID: 1175
		[Obsolete("Enum member TextureFormat.ASTC_RGB_6x6 has been deprecated. Use ASTC_6x6 instead (UnityUpgradable) -> ASTC_6x6")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGB_6x6,
		// Token: 0x04000498 RID: 1176
		[Obsolete("Enum member TextureFormat.ASTC_RGB_8x8 has been deprecated. Use ASTC_8x8 instead (UnityUpgradable) -> ASTC_8x8")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGB_8x8,
		// Token: 0x04000499 RID: 1177
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Enum member TextureFormat.ASTC_RGB_10x10 has been deprecated. Use ASTC_10x10 instead (UnityUpgradable) -> ASTC_10x10")]
		ASTC_RGB_10x10,
		// Token: 0x0400049A RID: 1178
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Enum member TextureFormat.ASTC_RGB_12x12 has been deprecated. Use ASTC_12x12 instead (UnityUpgradable) -> ASTC_12x12")]
		ASTC_RGB_12x12,
		// Token: 0x0400049B RID: 1179
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_4x4 has been deprecated. Use ASTC_4x4 instead (UnityUpgradable) -> ASTC_4x4")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_4x4,
		// Token: 0x0400049C RID: 1180
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_5x5 has been deprecated. Use ASTC_5x5 instead (UnityUpgradable) -> ASTC_5x5")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_5x5,
		// Token: 0x0400049D RID: 1181
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_6x6 has been deprecated. Use ASTC_6x6 instead (UnityUpgradable) -> ASTC_6x6")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_6x6,
		// Token: 0x0400049E RID: 1182
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_8x8 has been deprecated. Use ASTC_8x8 instead (UnityUpgradable) -> ASTC_8x8")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_8x8,
		// Token: 0x0400049F RID: 1183
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_10x10 has been deprecated. Use ASTC_10x10 instead (UnityUpgradable) -> ASTC_10x10")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_10x10,
		// Token: 0x040004A0 RID: 1184
		[Obsolete("Enum member TextureFormat.ASTC_RGBA_12x12 has been deprecated. Use ASTC_12x12 instead (UnityUpgradable) -> ASTC_12x12")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		ASTC_RGBA_12x12
	}
}
