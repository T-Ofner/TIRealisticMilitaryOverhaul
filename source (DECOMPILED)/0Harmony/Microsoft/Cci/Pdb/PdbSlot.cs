using System;

namespace Microsoft.Cci.Pdb
{
	// Token: 0x02000424 RID: 1060
	internal class PdbSlot
	{
		// Token: 0x06001696 RID: 5782 RVA: 0x00047A28 File Offset: 0x00045C28
		internal PdbSlot(uint slot, uint typeToken, string name, ushort flags)
		{
			this.slot = slot;
			this.typeToken = typeToken;
			this.name = name;
			this.flags = flags;
		}

		// Token: 0x06001697 RID: 5783 RVA: 0x00047A50 File Offset: 0x00045C50
		internal PdbSlot(BitAccess bits)
		{
			AttrSlotSym attrSlotSym;
			bits.ReadUInt32(out attrSlotSym.index);
			bits.ReadUInt32(out attrSlotSym.typind);
			bits.ReadUInt32(out attrSlotSym.offCod);
			bits.ReadUInt16(out attrSlotSym.segCod);
			bits.ReadUInt16(out attrSlotSym.flags);
			bits.ReadCString(out attrSlotSym.name);
			this.slot = attrSlotSym.index;
			this.typeToken = attrSlotSym.typind;
			this.name = attrSlotSym.name;
			this.flags = attrSlotSym.flags;
		}

		// Token: 0x04000FA6 RID: 4006
		internal uint slot;

		// Token: 0x04000FA7 RID: 4007
		internal uint typeToken;

		// Token: 0x04000FA8 RID: 4008
		internal string name;

		// Token: 0x04000FA9 RID: 4009
		internal ushort flags;
	}
}
