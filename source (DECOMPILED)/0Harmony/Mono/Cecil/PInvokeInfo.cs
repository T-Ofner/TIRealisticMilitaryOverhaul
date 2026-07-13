using System;

namespace Mono.Cecil
{
	// Token: 0x0200026D RID: 621
	internal sealed class PInvokeInfo
	{
		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x0002E664 File Offset: 0x0002C864
		// (set) Token: 0x06000EF9 RID: 3833 RVA: 0x0002E66C File Offset: 0x0002C86C
		public PInvokeAttributes Attributes
		{
			get
			{
				return (PInvokeAttributes)this.attributes;
			}
			set
			{
				this.attributes = (ushort)value;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000EFA RID: 3834 RVA: 0x0002E675 File Offset: 0x0002C875
		// (set) Token: 0x06000EFB RID: 3835 RVA: 0x0002E67D File Offset: 0x0002C87D
		public string EntryPoint
		{
			get
			{
				return this.entry_point;
			}
			set
			{
				this.entry_point = value;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000EFC RID: 3836 RVA: 0x0002E686 File Offset: 0x0002C886
		// (set) Token: 0x06000EFD RID: 3837 RVA: 0x0002E68E File Offset: 0x0002C88E
		public ModuleReference Module
		{
			get
			{
				return this.module;
			}
			set
			{
				this.module = value;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x0002E697 File Offset: 0x0002C897
		// (set) Token: 0x06000EFF RID: 3839 RVA: 0x0002E6A5 File Offset: 0x0002C8A5
		public bool IsNoMangle
		{
			get
			{
				return this.attributes.GetAttributes(1);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(1, value);
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x0002E6BA File Offset: 0x0002C8BA
		// (set) Token: 0x06000F01 RID: 3841 RVA: 0x0002E6C9 File Offset: 0x0002C8C9
		public bool IsCharSetNotSpec
		{
			get
			{
				return this.attributes.GetMaskedAttributes(6, 0U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(6, 0U, value);
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x0002E6DF File Offset: 0x0002C8DF
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x0002E6EE File Offset: 0x0002C8EE
		public bool IsCharSetAnsi
		{
			get
			{
				return this.attributes.GetMaskedAttributes(6, 2U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(6, 2U, value);
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0002E704 File Offset: 0x0002C904
		// (set) Token: 0x06000F05 RID: 3845 RVA: 0x0002E713 File Offset: 0x0002C913
		public bool IsCharSetUnicode
		{
			get
			{
				return this.attributes.GetMaskedAttributes(6, 4U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(6, 4U, value);
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x0002E729 File Offset: 0x0002C929
		// (set) Token: 0x06000F07 RID: 3847 RVA: 0x0002E738 File Offset: 0x0002C938
		public bool IsCharSetAuto
		{
			get
			{
				return this.attributes.GetMaskedAttributes(6, 6U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(6, 6U, value);
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x0002E74E File Offset: 0x0002C94E
		// (set) Token: 0x06000F09 RID: 3849 RVA: 0x0002E75D File Offset: 0x0002C95D
		public bool SupportsLastError
		{
			get
			{
				return this.attributes.GetAttributes(64);
			}
			set
			{
				this.attributes = this.attributes.SetAttributes(64, value);
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x0002E773 File Offset: 0x0002C973
		// (set) Token: 0x06000F0B RID: 3851 RVA: 0x0002E78A File Offset: 0x0002C98A
		public bool IsCallConvWinapi
		{
			get
			{
				return this.attributes.GetMaskedAttributes(1792, 256U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(1792, 256U, value);
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x0002E7A8 File Offset: 0x0002C9A8
		// (set) Token: 0x06000F0D RID: 3853 RVA: 0x0002E7BF File Offset: 0x0002C9BF
		public bool IsCallConvCdecl
		{
			get
			{
				return this.attributes.GetMaskedAttributes(1792, 512U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(1792, 512U, value);
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000F0E RID: 3854 RVA: 0x0002E7DD File Offset: 0x0002C9DD
		// (set) Token: 0x06000F0F RID: 3855 RVA: 0x0002E7F4 File Offset: 0x0002C9F4
		public bool IsCallConvStdCall
		{
			get
			{
				return this.attributes.GetMaskedAttributes(1792, 768U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(1792, 768U, value);
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000F10 RID: 3856 RVA: 0x0002E812 File Offset: 0x0002CA12
		// (set) Token: 0x06000F11 RID: 3857 RVA: 0x0002E829 File Offset: 0x0002CA29
		public bool IsCallConvThiscall
		{
			get
			{
				return this.attributes.GetMaskedAttributes(1792, 1024U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(1792, 1024U, value);
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x0002E847 File Offset: 0x0002CA47
		// (set) Token: 0x06000F13 RID: 3859 RVA: 0x0002E85E File Offset: 0x0002CA5E
		public bool IsCallConvFastcall
		{
			get
			{
				return this.attributes.GetMaskedAttributes(1792, 1280U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(1792, 1280U, value);
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x0002E87C File Offset: 0x0002CA7C
		// (set) Token: 0x06000F15 RID: 3861 RVA: 0x0002E88D File Offset: 0x0002CA8D
		public bool IsBestFitEnabled
		{
			get
			{
				return this.attributes.GetMaskedAttributes(48, 16U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(48, 16U, value);
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000F16 RID: 3862 RVA: 0x0002E8A5 File Offset: 0x0002CAA5
		// (set) Token: 0x06000F17 RID: 3863 RVA: 0x0002E8B6 File Offset: 0x0002CAB6
		public bool IsBestFitDisabled
		{
			get
			{
				return this.attributes.GetMaskedAttributes(48, 32U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(48, 32U, value);
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x0002E8CE File Offset: 0x0002CACE
		// (set) Token: 0x06000F19 RID: 3865 RVA: 0x0002E8E5 File Offset: 0x0002CAE5
		public bool IsThrowOnUnmappableCharEnabled
		{
			get
			{
				return this.attributes.GetMaskedAttributes(12288, 4096U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(12288, 4096U, value);
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0002E903 File Offset: 0x0002CB03
		// (set) Token: 0x06000F1B RID: 3867 RVA: 0x0002E91A File Offset: 0x0002CB1A
		public bool IsThrowOnUnmappableCharDisabled
		{
			get
			{
				return this.attributes.GetMaskedAttributes(12288, 8192U);
			}
			set
			{
				this.attributes = this.attributes.SetMaskedAttributes(12288, 8192U, value);
			}
		}

		// Token: 0x06000F1C RID: 3868 RVA: 0x0002E938 File Offset: 0x0002CB38
		public PInvokeInfo(PInvokeAttributes attributes, string entryPoint, ModuleReference module)
		{
			this.attributes = (ushort)attributes;
			this.entry_point = entryPoint;
			this.module = module;
		}

		// Token: 0x040004C9 RID: 1225
		private ushort attributes;

		// Token: 0x040004CA RID: 1226
		private string entry_point;

		// Token: 0x040004CB RID: 1227
		private ModuleReference module;
	}
}
