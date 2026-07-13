using System;

namespace Mono.Cecil
{
	// Token: 0x0200029D RID: 669
	internal enum TokenType : uint
	{
		// Token: 0x040005EB RID: 1515
		Module,
		// Token: 0x040005EC RID: 1516
		TypeRef = 16777216U,
		// Token: 0x040005ED RID: 1517
		TypeDef = 33554432U,
		// Token: 0x040005EE RID: 1518
		Field = 67108864U,
		// Token: 0x040005EF RID: 1519
		Method = 100663296U,
		// Token: 0x040005F0 RID: 1520
		Param = 134217728U,
		// Token: 0x040005F1 RID: 1521
		InterfaceImpl = 150994944U,
		// Token: 0x040005F2 RID: 1522
		MemberRef = 167772160U,
		// Token: 0x040005F3 RID: 1523
		CustomAttribute = 201326592U,
		// Token: 0x040005F4 RID: 1524
		Permission = 234881024U,
		// Token: 0x040005F5 RID: 1525
		Signature = 285212672U,
		// Token: 0x040005F6 RID: 1526
		Event = 335544320U,
		// Token: 0x040005F7 RID: 1527
		Property = 385875968U,
		// Token: 0x040005F8 RID: 1528
		ModuleRef = 436207616U,
		// Token: 0x040005F9 RID: 1529
		TypeSpec = 452984832U,
		// Token: 0x040005FA RID: 1530
		Assembly = 536870912U,
		// Token: 0x040005FB RID: 1531
		AssemblyRef = 587202560U,
		// Token: 0x040005FC RID: 1532
		File = 637534208U,
		// Token: 0x040005FD RID: 1533
		ExportedType = 654311424U,
		// Token: 0x040005FE RID: 1534
		ManifestResource = 671088640U,
		// Token: 0x040005FF RID: 1535
		GenericParam = 704643072U,
		// Token: 0x04000600 RID: 1536
		MethodSpec = 721420288U,
		// Token: 0x04000601 RID: 1537
		GenericParamConstraint = 738197504U,
		// Token: 0x04000602 RID: 1538
		Document = 805306368U,
		// Token: 0x04000603 RID: 1539
		MethodDebugInformation = 822083584U,
		// Token: 0x04000604 RID: 1540
		LocalScope = 838860800U,
		// Token: 0x04000605 RID: 1541
		LocalVariable = 855638016U,
		// Token: 0x04000606 RID: 1542
		LocalConstant = 872415232U,
		// Token: 0x04000607 RID: 1543
		ImportScope = 889192448U,
		// Token: 0x04000608 RID: 1544
		StateMachineMethod = 905969664U,
		// Token: 0x04000609 RID: 1545
		CustomDebugInformation = 922746880U,
		// Token: 0x0400060A RID: 1546
		String = 1879048192U
	}
}
