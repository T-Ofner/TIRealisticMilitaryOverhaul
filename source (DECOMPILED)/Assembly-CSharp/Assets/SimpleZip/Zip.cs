using System;
using System.Text;
using Ionic.Zlib;

namespace Assets.SimpleZip
{
	// Token: 0x020004A3 RID: 1187
	public static class Zip
	{
		// Token: 0x06001AA8 RID: 6824 RVA: 0x00090794 File Offset: 0x0008E994
		public static byte[] Compress(string text)
		{
			return ZlibStream.CompressString(text);
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x0009079C File Offset: 0x0008E99C
		public static string CompressToString(string text)
		{
			return Convert.ToBase64String(Zip.Compress(text));
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x000907A9 File Offset: 0x0008E9A9
		public static string Decompress(byte[] bytes)
		{
			return Encoding.UTF8.GetString(ZlibStream.UncompressBuffer(bytes));
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x000907BB File Offset: 0x0008E9BB
		public static string Decompress(string data)
		{
			return Zip.Decompress(Convert.FromBase64String(data));
		}
	}
}
