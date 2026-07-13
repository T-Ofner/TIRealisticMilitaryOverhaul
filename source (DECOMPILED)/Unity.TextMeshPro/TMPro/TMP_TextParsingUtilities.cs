using System;

namespace TMPro
{
	// Token: 0x02000062 RID: 98
	public class TMP_TextParsingUtilities
	{
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00022A07 File Offset: 0x00020C07
		public static TMP_TextParsingUtilities instance
		{
			get
			{
				return TMP_TextParsingUtilities.s_Instance;
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00022A10 File Offset: 0x00020C10
		public static int GetHashCode(string s)
		{
			int num = 0;
			for (int i = 0; i < s.Length; i++)
			{
				num = ((num << 5) + num) ^ (int)TMP_TextParsingUtilities.ToUpperASCIIFast(s[i]);
			}
			return num;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00022A44 File Offset: 0x00020C44
		public static int GetHashCodeCaseSensitive(string s)
		{
			int num = 0;
			for (int i = 0; i < s.Length; i++)
			{
				num = ((num << 5) + num) ^ (int)s[i];
			}
			return num;
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00022A73 File Offset: 0x00020C73
		public static char ToLowerASCIIFast(char c)
		{
			if ((int)c > "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-".Length - 1)
			{
				return c;
			}
			return "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-"[(int)c];
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00022A91 File Offset: 0x00020C91
		public static char ToUpperASCIIFast(char c)
		{
			if ((int)c > "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-".Length - 1)
			{
				return c;
			}
			return "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-"[(int)c];
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00022AAF File Offset: 0x00020CAF
		public static uint ToUpperASCIIFast(uint c)
		{
			if ((ulong)c > (ulong)((long)("-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-".Length - 1)))
			{
				return c;
			}
			return (uint)"-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-"[(int)c];
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00022ACF File Offset: 0x00020CCF
		public static uint ToLowerASCIIFast(uint c)
		{
			if ((ulong)c > (ulong)((long)("-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-".Length - 1)))
			{
				return c;
			}
			return (uint)"-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-"[(int)c];
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00022AEF File Offset: 0x00020CEF
		public static bool IsHighSurrogate(uint c)
		{
			return c > 55296U && c < 56319U;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00022B03 File Offset: 0x00020D03
		public static bool IsLowSurrogate(uint c)
		{
			return c > 56320U && c < 57343U;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00022B17 File Offset: 0x00020D17
		internal static uint ConvertToUTF32(uint highSurrogate, uint lowSurrogate)
		{
			return (highSurrogate - 55296U) * 1024U + (lowSurrogate - 56320U + 65536U);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00022B34 File Offset: 0x00020D34
		internal static bool IsDiacriticalMark(uint c)
		{
			return (c >= 768U && c <= 879U) || (c >= 6832U && c <= 6911U) || (c >= 7616U && c <= 7679U) || (c >= 8400U && c <= 8447U) || (c >= 65056U && c <= 65071U);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00022B98 File Offset: 0x00020D98
		internal static bool IsBaseGlyph(uint c)
		{
			return (c < 768U || c > 879U) && (c < 6832U || c > 6911U) && (c < 7616U || c > 7679U) && (c < 8400U || c > 8447U) && (c < 65056U || c > 65071U) && c != 3633U && (c < 3636U || c > 3642U) && (c < 3655U || c > 3662U) && (c < 1425U || c > 1469U) && c != 1471U && (c < 1473U || c > 1474U) && (c < 1476U || c > 1477U) && c != 1479U && (c < 1552U || c > 1562U) && (c < 1611U || c > 1631U) && c != 1648U && (c < 1750U || c > 1756U) && (c < 1759U || c > 1764U) && (c < 1767U || c > 1768U) && (c < 1770U || c > 1773U) && (c < 2259U || c > 2273U) && (c < 2275U || c > 2303U) && (c < 64434U || c > 64449U);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00022D24 File Offset: 0x00020F24
		internal static bool IsEmoji(uint c)
		{
			return c == 8205U || c == 8252U || c == 8265U || c == 8419U || c == 8482U || c == 8505U || (c >= 8596U && c <= 8601U) || (c >= 8617U && c <= 8618U) || (c >= 8986U && c <= 8987U) || c == 9000U || c == 9096U || c == 9167U || (c >= 9193U && c <= 9203U) || (c >= 9208U && c <= 9210U) || c == 9410U || (c >= 9642U && c <= 9643U) || c == 9654U || c == 9664U || (c >= 9723U && c <= 9726U) || (c >= 9728U && c <= 9733U) || (c >= 9735U && c <= 9746U) || (c >= 9748U && c <= 9861U) || (c >= 9872U && c <= 9989U) || (c >= 9992U && c <= 10002U) || c == 10004U || c == 10006U || c == 10013U || c == 10017U || c == 10024U || (c >= 10035U && c <= 10036U) || c == 10052U || c == 10055U || c == 10060U || c == 10062U || (c >= 10067U && c <= 10069U) || c == 10071U || (c >= 10083U && c <= 10087U) || (c >= 10133U && c <= 10135U) || c == 10145U || c == 10160U || c == 10175U || (c >= 10548U && c <= 10549U) || (c >= 11013U && c <= 11015U) || (c >= 11035U && c <= 11036U) || c == 11088U || c == 11093U || c == 12336U || c == 12349U || c == 12951U || c == 12953U || c == 65039U || (c >= 126976U && c <= 127231U) || (c >= 127245U && c <= 127247U) || c == 127279U || (c >= 127340U && c <= 127345U) || (c >= 127358U && c <= 127359U) || c == 127374U || (c >= 127377U && c <= 127386U) || (c >= 127405U && c <= 127487U) || (c >= 127489U && c <= 127503U) || c == 127514U || c == 127535U || (c >= 127538U && c <= 127546U) || (c >= 127548U && c <= 127551U) || (c >= 127561U && c <= 128317U) || (c >= 128326U && c <= 128591U) || (c >= 128640U && c <= 128767U) || (c >= 128884U && c <= 128895U) || (c >= 128981U && c <= 129023U) || (c >= 129036U && c <= 129039U) || (c >= 129096U && c <= 129103U) || (c >= 129114U && c <= 129119U) || (c >= 129160U && c <= 129167U) || (c >= 129198U && c <= 129279U) || (c >= 129292U && c <= 129338U) || (c >= 129340U && c <= 129349U) || (c >= 129351U && c <= 129791U) || (c >= 130048U && c <= 131069U) || (c >= 917536U && c <= 917631U);
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x000231E0 File Offset: 0x000213E0
		internal static bool IsHangul(uint c)
		{
			return (c >= 4352U && c <= 4607U) || (c >= 43360U && c <= 43391U) || (c >= 55216U && c <= 55295U) || (c >= 12592U && c <= 12687U) || (c >= 65440U && c <= 65500U) || (c >= 44032U && c <= 55215U);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00023254 File Offset: 0x00021454
		internal static bool IsCJK(uint c)
		{
			return (c >= 12544U && c <= 12591U) || (c >= 12704U && c <= 12735U) || (c >= 19968U && c <= 40959U) || (c >= 13312U && c <= 19903U) || (c >= 131072U && c <= 173791U) || (c >= 173824U && c <= 177983U) || (c >= 177984U && c <= 178207U) || (c >= 178208U && c <= 183983U) || (c >= 183984U && c <= 191456U) || (c >= 196608U && c <= 201546U) || (c >= 63744U && c <= 64255U) || (c >= 194560U && c <= 195103U) || (c >= 12032U && c <= 12255U) || (c >= 11904U && c <= 12031U) || (c >= 12736U && c <= 12783U) || (c >= 12272U && c <= 12287U) || (c >= 12352U && c <= 12447U) || (c >= 110848U && c <= 110895U) || (c >= 110576U && c <= 110591U) || (c >= 110592U && c <= 110847U) || (c >= 110896U && c <= 110959U) || (c >= 12688U && c <= 12703U) || (c >= 12448U && c <= 12543U) || (c >= 12784U && c <= 12799U) || (c >= 65381U && c <= 65439U);
		}

		// Token: 0x040004A9 RID: 1193
		private static readonly TMP_TextParsingUtilities s_Instance = new TMP_TextParsingUtilities();

		// Token: 0x040004AA RID: 1194
		private const string k_LookupStringL = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-";

		// Token: 0x040004AB RID: 1195
		private const string k_LookupStringU = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-";
	}
}
