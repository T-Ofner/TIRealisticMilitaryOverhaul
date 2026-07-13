using System;
using System.Runtime.CompilerServices;

namespace Iced.Intel
{
	// Token: 0x02000613 RID: 1555
	internal static class IcedFeatures
	{
		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06002003 RID: 8195 RVA: 0x0001908C File Offset: 0x0001728C
		public static bool HasGasFormatter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06002004 RID: 8196 RVA: 0x0001908C File Offset: 0x0001728C
		public static bool HasIntelFormatter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06002005 RID: 8197 RVA: 0x0001908C File Offset: 0x0001728C
		public static bool HasMasmFormatter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06002006 RID: 8198 RVA: 0x0001908C File Offset: 0x0001728C
		public static bool HasNasmFormatter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06002007 RID: 8199 RVA: 0x0001908C File Offset: 0x0001728C
		public static bool HasFastFormatter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06002008 RID: 8200 RVA: 0x000196B5 File Offset: 0x000178B5
		public static bool HasDecoder
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06002009 RID: 8201 RVA: 0x000196B5 File Offset: 0x000178B5
		public static bool HasEncoder
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x0600200A RID: 8202 RVA: 0x000196B5 File Offset: 0x000178B5
		public static bool HasBlockEncoder
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x0600200B RID: 8203 RVA: 0x0001908C File Offset: 0x0001728C
		public static bool HasOpCodeInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x0001908C File Offset: 0x0001728C
		public static bool HasInstructionInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x00068C42 File Offset: 0x00066E42
		public static void Initialize()
		{
			RuntimeHelpers.RunClassConstructor(typeof(Decoder).TypeHandle);
		}
	}
}
