using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Globalization
{
	// Token: 0x02000448 RID: 1096
	[ComVisible(true)]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public class RegionInfo
	{
		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x0600348B RID: 13451 RVA: 0x000C3174 File Offset: 0x000C1374
		public static RegionInfo CurrentRegion
		{
			get
			{
				RegionInfo regionInfo = RegionInfo.currentRegion;
				if (regionInfo == null)
				{
					CultureInfo currentCulture = CultureInfo.CurrentCulture;
					if (currentCulture != null)
					{
						regionInfo = new RegionInfo(currentCulture);
					}
					if (Interlocked.CompareExchange<RegionInfo>(ref RegionInfo.currentRegion, regionInfo, null) != null)
					{
						regionInfo = RegionInfo.currentRegion;
					}
				}
				return regionInfo;
			}
		}

		// Token: 0x0600348C RID: 13452 RVA: 0x000C31AF File Offset: 0x000C13AF
		public RegionInfo(int culture)
		{
			if (!this.GetByTerritory(CultureInfo.GetCultureInfo(culture)))
			{
				throw new ArgumentException(string.Format("Region ID {0} (0x{0:X4}) is not a supported region.", culture), "culture");
			}
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x000C31E0 File Offset: 0x000C13E0
		public RegionInfo(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException();
			}
			if (this.construct_internal_region_from_name(name.ToUpperInvariant()))
			{
				return;
			}
			if (!this.GetByTerritory(CultureInfo.GetCultureInfo(name)))
			{
				throw new ArgumentException(string.Format("Region name {0} is not supported.", name), "name");
			}
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x000C3230 File Offset: 0x000C1430
		private RegionInfo(CultureInfo ci)
		{
			if (ci.LCID == 127)
			{
				this.regionId = 244;
				this.iso2Name = "IV";
				this.iso3Name = "ivc";
				this.win3Name = "IVC";
				this.nativeName = (this.englishName = "Invariant Country");
				this.currencySymbol = "¤";
				this.isoCurrencySymbol = "XDR";
				this.currencyEnglishName = (this.currencyNativeName = "International Monetary Fund");
				return;
			}
			if (ci.Territory == null)
			{
				throw new NotImplementedException("Neutral region info");
			}
			this.construct_internal_region_from_name(ci.Territory.ToUpperInvariant());
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x000C32DD File Offset: 0x000C14DD
		private bool GetByTerritory(CultureInfo ci)
		{
			if (ci == null)
			{
				throw new Exception("INTERNAL ERROR: should not happen.");
			}
			return !ci.IsNeutralCulture && ci.Territory != null && this.construct_internal_region_from_name(ci.Territory.ToUpperInvariant());
		}

		// Token: 0x06003490 RID: 13456
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern bool construct_internal_region_from_name(string name);

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06003491 RID: 13457 RVA: 0x000C3310 File Offset: 0x000C1510
		[ComVisible(false)]
		public virtual string CurrencyEnglishName
		{
			get
			{
				return this.currencyEnglishName;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06003492 RID: 13458 RVA: 0x000C3318 File Offset: 0x000C1518
		public virtual string CurrencySymbol
		{
			get
			{
				return this.currencySymbol;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06003493 RID: 13459 RVA: 0x000C3320 File Offset: 0x000C1520
		[MonoTODO("DisplayName currently only returns the EnglishName")]
		public virtual string DisplayName
		{
			get
			{
				return this.englishName;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06003494 RID: 13460 RVA: 0x000C3320 File Offset: 0x000C1520
		public virtual string EnglishName
		{
			get
			{
				return this.englishName;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06003495 RID: 13461 RVA: 0x000C3328 File Offset: 0x000C1528
		[ComVisible(false)]
		public virtual int GeoId
		{
			get
			{
				return this.regionId;
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06003496 RID: 13462 RVA: 0x000C3330 File Offset: 0x000C1530
		public virtual bool IsMetric
		{
			get
			{
				string text = this.iso2Name;
				return !(text == "US") && !(text == "UK");
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06003497 RID: 13463 RVA: 0x000C3361 File Offset: 0x000C1561
		public virtual string ISOCurrencySymbol
		{
			get
			{
				return this.isoCurrencySymbol;
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06003498 RID: 13464 RVA: 0x000C3369 File Offset: 0x000C1569
		[ComVisible(false)]
		public virtual string NativeName
		{
			get
			{
				return this.nativeName;
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06003499 RID: 13465 RVA: 0x000C3371 File Offset: 0x000C1571
		[ComVisible(false)]
		public virtual string CurrencyNativeName
		{
			get
			{
				return this.currencyNativeName;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x0600349A RID: 13466 RVA: 0x000C3379 File Offset: 0x000C1579
		public virtual string Name
		{
			get
			{
				return this.iso2Name;
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x000C3381 File Offset: 0x000C1581
		public virtual string ThreeLetterISORegionName
		{
			get
			{
				return this.iso3Name;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x0600349C RID: 13468 RVA: 0x000C3389 File Offset: 0x000C1589
		public virtual string ThreeLetterWindowsRegionName
		{
			get
			{
				return this.win3Name;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x0600349D RID: 13469 RVA: 0x000C3379 File Offset: 0x000C1579
		public virtual string TwoLetterISORegionName
		{
			get
			{
				return this.iso2Name;
			}
		}

		// Token: 0x0600349E RID: 13470 RVA: 0x000C3394 File Offset: 0x000C1594
		public override bool Equals(object value)
		{
			RegionInfo regionInfo = value as RegionInfo;
			return regionInfo != null && this.Name == regionInfo.Name;
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x000C33BE File Offset: 0x000C15BE
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		// Token: 0x060034A0 RID: 13472 RVA: 0x000C33CB File Offset: 0x000C15CB
		public override string ToString()
		{
			return this.Name;
		}

		// Token: 0x060034A1 RID: 13473 RVA: 0x000C33D3 File Offset: 0x000C15D3
		internal static void ClearCachedData()
		{
			RegionInfo.currentRegion = null;
		}

		// Token: 0x04001C18 RID: 7192
		private static RegionInfo currentRegion;

		// Token: 0x04001C19 RID: 7193
		private int regionId;

		// Token: 0x04001C1A RID: 7194
		private string iso2Name;

		// Token: 0x04001C1B RID: 7195
		private string iso3Name;

		// Token: 0x04001C1C RID: 7196
		private string win3Name;

		// Token: 0x04001C1D RID: 7197
		private string englishName;

		// Token: 0x04001C1E RID: 7198
		private string nativeName;

		// Token: 0x04001C1F RID: 7199
		private string currencySymbol;

		// Token: 0x04001C20 RID: 7200
		private string isoCurrencySymbol;

		// Token: 0x04001C21 RID: 7201
		private string currencyEnglishName;

		// Token: 0x04001C22 RID: 7202
		private string currencyNativeName;
	}
}
