using System;
using System.Collections.Generic;
using System.Text;

namespace Mono.Cecil.Pdb
{
	// Token: 0x0200033C RID: 828
	internal class ModuleMetadata : IMetaDataEmit, IMetaDataImport
	{
		// Token: 0x06001558 RID: 5464 RVA: 0x00042C3F File Offset: 0x00040E3F
		public ModuleMetadata(ModuleDefinition module)
		{
			this.module = module;
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x00042C4E File Offset: 0x00040E4E
		private bool TryGetType(uint token, out TypeDefinition type)
		{
			if (this.types == null)
			{
				this.InitializeMetadata(this.module);
			}
			return this.types.TryGetValue(token, out type);
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x00042C71 File Offset: 0x00040E71
		private bool TryGetMethod(uint token, out MethodDefinition method)
		{
			if (this.methods == null)
			{
				this.InitializeMetadata(this.module);
			}
			return this.methods.TryGetValue(token, out method);
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x00042C94 File Offset: 0x00040E94
		private void InitializeMetadata(ModuleDefinition module)
		{
			this.types = new Dictionary<uint, TypeDefinition>();
			this.methods = new Dictionary<uint, MethodDefinition>();
			foreach (TypeDefinition typeDefinition in module.GetTypes())
			{
				this.types.Add(typeDefinition.MetadataToken.ToUInt32(), typeDefinition);
				this.InitializeMethods(typeDefinition);
			}
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x00042D14 File Offset: 0x00040F14
		private void InitializeMethods(TypeDefinition type)
		{
			foreach (MethodDefinition methodDefinition in type.Methods)
			{
				this.methods.Add(methodDefinition.MetadataToken.ToUInt32(), methodDefinition);
			}
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetModuleProps(string szName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x00042896 File Offset: 0x00040A96
		public void Save(string szFile, uint dwSaveFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x00042896 File Offset: 0x00040A96
		public void SaveToStream(IntPtr pIStream, uint dwSaveFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetSaveSize(uint fSave)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineTypeDef(IntPtr szTypeDef, uint dwTypeDefFlags, uint tkExtends, IntPtr rtkImplements)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineNestedType(IntPtr szTypeDef, uint dwTypeDefFlags, uint tkExtends, IntPtr rtkImplements, uint tdEncloser)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetHandler(object pUnk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineMethod(uint td, IntPtr zName, uint dwMethodFlags, IntPtr pvSigBlob, uint cbSigBlob, uint ulCodeRVA, uint dwImplFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x00042896 File Offset: 0x00040A96
		public void DefineMethodImpl(uint td, uint tkBody, uint tkDecl)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineTypeRefByName(uint tkResolutionScope, IntPtr szName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineImportType(IntPtr pAssemImport, IntPtr pbHashValue, uint cbHashValue, IMetaDataImport pImport, uint tdImport, IntPtr pAssemEmit)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineMemberRef(uint tkImport, string szName, IntPtr pvSigBlob, uint cbSigBlob)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineImportMember(IntPtr pAssemImport, IntPtr pbHashValue, uint cbHashValue, IMetaDataImport pImport, uint mbMember, IntPtr pAssemEmit, uint tkParent)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineEvent(uint td, string szEvent, uint dwEventFlags, uint tkEventType, uint mdAddOn, uint mdRemoveOn, uint mdFire, IntPtr rmdOtherMethods)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetClassLayout(uint td, uint dwPackSize, IntPtr rFieldOffsets, uint ulClassSize)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x00042896 File Offset: 0x00040A96
		public void DeleteClassLayout(uint td)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetFieldMarshal(uint tk, IntPtr pvNativeType, uint cbNativeType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x00042896 File Offset: 0x00040A96
		public void DeleteFieldMarshal(uint tk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefinePermissionSet(uint tk, uint dwAction, IntPtr pvPermission, uint cbPermission)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetRVA(uint md, uint ulRVA)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetTokenFromSig(IntPtr pvSig, uint cbSig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineModuleRef(string szName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetParent(uint mr, uint tk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetTokenFromTypeSpec(IntPtr pvSig, uint cbSig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x00042896 File Offset: 0x00040A96
		public void SaveToMemory(IntPtr pbData, uint cbData)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineUserString(string szString, uint cchString)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x00042896 File Offset: 0x00040A96
		public void DeleteToken(uint tkObj)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetMethodProps(uint md, uint dwMethodFlags, uint ulCodeRVA, uint dwImplFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetTypeDefProps(uint td, uint dwTypeDefFlags, uint tkExtends, IntPtr rtkImplements)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600157A RID: 5498 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetEventProps(uint ev, uint dwEventFlags, uint tkEventType, uint mdAddOn, uint mdRemoveOn, uint mdFire, IntPtr rmdOtherMethods)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x00042896 File Offset: 0x00040A96
		public uint SetPermissionSetProps(uint tk, uint dwAction, IntPtr pvPermission, uint cbPermission)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600157C RID: 5500 RVA: 0x00042896 File Offset: 0x00040A96
		public void DefinePinvokeMap(uint tk, uint dwMappingFlags, string szImportName, uint mrImportDLL)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600157D RID: 5501 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetPinvokeMap(uint tk, uint dwMappingFlags, string szImportName, uint mrImportDLL)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600157E RID: 5502 RVA: 0x00042896 File Offset: 0x00040A96
		public void DeletePinvokeMap(uint tk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600157F RID: 5503 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineCustomAttribute(uint tkObj, uint tkType, IntPtr pCustomAttribute, uint cbCustomAttribute)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001580 RID: 5504 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetCustomAttributeValue(uint pcv, IntPtr pCustomAttribute, uint cbCustomAttribute)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001581 RID: 5505 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineField(uint td, string szName, uint dwFieldFlags, IntPtr pvSigBlob, uint cbSigBlob, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001582 RID: 5506 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineProperty(uint td, string szProperty, uint dwPropFlags, IntPtr pvSig, uint cbSig, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue, uint mdSetter, uint mdGetter, IntPtr rmdOtherMethods)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001583 RID: 5507 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineParam(uint md, uint ulParamSeq, string szName, uint dwParamFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001584 RID: 5508 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetFieldProps(uint fd, uint dwFieldFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001585 RID: 5509 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetPropertyProps(uint pr, uint dwPropFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue, uint mdSetter, uint mdGetter, IntPtr rmdOtherMethods)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001586 RID: 5510 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetParamProps(uint pd, string szName, uint dwParamFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001587 RID: 5511 RVA: 0x00042896 File Offset: 0x00040A96
		public uint DefineSecurityAttributeSet(uint tkObj, IntPtr rSecAttrs, uint cSecAttrs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001588 RID: 5512 RVA: 0x00042896 File Offset: 0x00040A96
		public void ApplyEditAndContinue(object pImport)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001589 RID: 5513 RVA: 0x00042896 File Offset: 0x00040A96
		public uint TranslateSigWithScope(IntPtr pAssemImport, IntPtr pbHashValue, uint cbHashValue, IMetaDataImport import, IntPtr pbSigBlob, uint cbSigBlob, IntPtr pAssemEmit, IMetaDataEmit emit, IntPtr pvTranslatedSig, uint cbTranslatedSigMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600158A RID: 5514 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetMethodImplFlags(uint md, uint dwImplFlags)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600158B RID: 5515 RVA: 0x00042896 File Offset: 0x00040A96
		public void SetFieldRVA(uint fd, uint ulRVA)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600158C RID: 5516 RVA: 0x00042896 File Offset: 0x00040A96
		public void Merge(IMetaDataImport pImport, IntPtr pHostMapToken, object pHandler)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x00042896 File Offset: 0x00040A96
		public void MergeEnd()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x00042896 File Offset: 0x00040A96
		public void CloseEnum(uint hEnum)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x00042896 File Offset: 0x00040A96
		public uint CountEnum(uint hEnum)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x00042896 File Offset: 0x00040A96
		public void ResetEnum(uint hEnum, uint ulPos)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumTypeDefs(ref uint phEnum, uint[] rTypeDefs, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumInterfaceImpls(ref uint phEnum, uint td, uint[] rImpls, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumTypeRefs(ref uint phEnum, uint[] rTypeRefs, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x00042896 File Offset: 0x00040A96
		public uint FindTypeDefByName(string szTypeDef, uint tkEnclosingClass)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x00042896 File Offset: 0x00040A96
		public Guid GetScopeProps(StringBuilder szName, uint cchName, out uint pchName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetModuleFromScope()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x00042D7C File Offset: 0x00040F7C
		public unsafe uint GetTypeDefProps(uint td, char* szTypeDef, uint cchTypeDef, uint* pchTypeDef, uint* pdwTypeDefFlags, uint* ptkExtends)
		{
			TypeDefinition typeDefinition;
			if (!this.TryGetType(td, out typeDefinition))
			{
				return 2147500037U;
			}
			ModuleMetadata.WriteNameBuffer(typeDefinition.IsNested ? typeDefinition.Name : typeDefinition.FullName, szTypeDef, cchTypeDef, pchTypeDef);
			if (pdwTypeDefFlags != null)
			{
				*pdwTypeDefFlags = (uint)typeDefinition.Attributes;
			}
			if (ptkExtends != null)
			{
				*ptkExtends = ((typeDefinition.BaseType != null) ? typeDefinition.BaseType.MetadataToken.ToUInt32() : 0U);
			}
			return 0U;
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetInterfaceImplProps(uint iiImpl, out uint pClass)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetTypeRefProps(uint tr, out uint ptkResolutionScope, StringBuilder szName, uint cchName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x00042896 File Offset: 0x00040A96
		public uint ResolveTypeRef(uint tr, ref Guid riid, out object ppIScope)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumMembers(ref uint phEnum, uint cl, uint[] rMembers, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumMembersWithName(ref uint phEnum, uint cl, string szName, uint[] rMembers, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumMethods(ref uint phEnum, uint cl, IntPtr rMethods, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumMethodsWithName(ref uint phEnum, uint cl, string szName, uint[] rMethods, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumFields(ref uint phEnum, uint cl, IntPtr rFields, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumFieldsWithName(ref uint phEnum, uint cl, string szName, uint[] rFields, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumParams(ref uint phEnum, uint mb, uint[] rParams, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumMemberRefs(ref uint phEnum, uint tkParent, uint[] rMemberRefs, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumMethodImpls(ref uint phEnum, uint td, uint[] rMethodBody, uint[] rMethodDecl, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumPermissionSets(ref uint phEnum, uint tk, uint dwActions, uint[] rPermission, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x00042896 File Offset: 0x00040A96
		public uint FindMember(uint td, string szName, byte[] pvSigBlob, uint cbSigBlob)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x00042896 File Offset: 0x00040A96
		public uint FindMethod(uint td, string szName, byte[] pvSigBlob, uint cbSigBlob)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x00042896 File Offset: 0x00040A96
		public uint FindField(uint td, string szName, byte[] pvSigBlob, uint cbSigBlob)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x00042896 File Offset: 0x00040A96
		public uint FindMemberRef(uint td, string szName, byte[] pvSigBlob, uint cbSigBlob)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x00042DF0 File Offset: 0x00040FF0
		public unsafe uint GetMethodProps(uint mb, uint* pClass, char* szMethod, uint cchMethod, uint* pchMethod, uint* pdwAttr, IntPtr ppvSigBlob, IntPtr pcbSigBlob, uint* pulCodeRVA, uint* pdwImplFlags)
		{
			MethodDefinition methodDefinition;
			if (!this.TryGetMethod(mb, out methodDefinition))
			{
				return 2147500037U;
			}
			if (pClass != null)
			{
				*pClass = methodDefinition.DeclaringType.MetadataToken.ToUInt32();
			}
			ModuleMetadata.WriteNameBuffer(methodDefinition.Name, szMethod, cchMethod, pchMethod);
			if (pdwAttr != null)
			{
				*pdwAttr = (uint)methodDefinition.Attributes;
			}
			if (pulCodeRVA != null)
			{
				*pulCodeRVA = (uint)methodDefinition.RVA;
			}
			if (pdwImplFlags != null)
			{
				*pdwImplFlags = (uint)methodDefinition.ImplAttributes;
			}
			return 0U;
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x00042E68 File Offset: 0x00041068
		private unsafe static void WriteNameBuffer(string name, char* buffer, uint bufferLength, uint* actualLength)
		{
			long num = Math.Min((long)name.Length, (long)((ulong)(bufferLength - 1U)));
			if (actualLength != null)
			{
				*actualLength = (uint)num;
			}
			if (buffer != null && bufferLength > 0U)
			{
				int num2 = 0;
				while ((long)num2 < num)
				{
					buffer[num2] = name[num2];
					num2++;
				}
				buffer[(num + 1L) * 2L / 2L] = '\0';
			}
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetMemberRefProps(uint mr, ref uint ptk, StringBuilder szMember, uint cchMember, out uint pchMember, out IntPtr ppvSigBlob)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumProperties(ref uint phEnum, uint td, IntPtr rProperties, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumEvents(ref uint phEnum, uint td, IntPtr rEvents, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetEventProps(uint ev, out uint pClass, StringBuilder szEvent, uint cchEvent, out uint pchEvent, out uint pdwEventFlags, out uint ptkEventType, out uint pmdAddOn, out uint pmdRemoveOn, out uint pmdFire, uint[] rmdOtherMethod, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumMethodSemantics(ref uint phEnum, uint mb, uint[] rEventProp, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetMethodSemantics(uint mb, uint tkEventProp)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetClassLayout(uint td, out uint pdwPackSize, IntPtr rFieldOffset, uint cMax, out uint pcFieldOffset)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetFieldMarshal(uint tk, out IntPtr ppvNativeType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetRVA(uint tk, out uint pulCodeRVA)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetPermissionSetProps(uint pm, out uint pdwAction, out IntPtr ppvPermission)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetSigFromToken(uint mdSig, out IntPtr ppvSig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetModuleRefProps(uint mur, StringBuilder szName, uint cchName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumModuleRefs(ref uint phEnum, uint[] rModuleRefs, uint cmax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetTypeSpecFromToken(uint typespec, out IntPtr ppvSig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetNameFromToken(uint tk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumUnresolvedMethods(ref uint phEnum, uint[] rMethods, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetUserString(uint stk, StringBuilder szString, uint cchString)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetPinvokeMap(uint tk, out uint pdwMappingFlags, StringBuilder szImportName, uint cchImportName, out uint pchImportName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumSignatures(ref uint phEnum, uint[] rSignatures, uint cmax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumTypeSpecs(ref uint phEnum, uint[] rTypeSpecs, uint cmax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumUserStrings(ref uint phEnum, uint[] rStrings, uint cmax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x00042896 File Offset: 0x00040A96
		public int GetParamForMethodIndex(uint md, uint ulParamSeq, out uint pParam)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x00042896 File Offset: 0x00040A96
		public uint EnumCustomAttributes(ref uint phEnum, uint tk, uint tkType, uint[] rCustomAttributes, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetCustomAttributeProps(uint cv, out uint ptkObj, out uint ptkType, out IntPtr ppBlob)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x00042896 File Offset: 0x00040A96
		public uint FindTypeRef(uint tkResolutionScope, string szName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetMemberProps(uint mb, out uint pClass, StringBuilder szMember, uint cchMember, out uint pchMember, out uint pdwAttr, out IntPtr ppvSigBlob, out uint pcbSigBlob, out uint pulCodeRVA, out uint pdwImplFlags, out uint pdwCPlusTypeFlag, out IntPtr ppValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetFieldProps(uint mb, out uint pClass, StringBuilder szField, uint cchField, out uint pchField, out uint pdwAttr, out IntPtr ppvSigBlob, out uint pcbSigBlob, out uint pdwCPlusTypeFlag, out IntPtr ppValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetPropertyProps(uint prop, out uint pClass, StringBuilder szProperty, uint cchProperty, out uint pchProperty, out uint pdwPropFlags, out IntPtr ppvSig, out uint pbSig, out uint pdwCPlusTypeFlag, out IntPtr ppDefaultValue, out uint pcchDefaultValue, out uint pmdSetter, out uint pmdGetter, uint[] rmdOtherMethod, uint cMax)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetParamProps(uint tk, out uint pmd, out uint pulSequence, StringBuilder szName, uint cchName, out uint pchName, out uint pdwAttr, out uint pdwCPlusTypeFlag, out IntPtr ppValue)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetCustomAttributeByName(uint tkObj, string szName, out IntPtr ppData)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x00042896 File Offset: 0x00040A96
		public bool IsValidToken(uint tk)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015CA RID: 5578 RVA: 0x00042EC0 File Offset: 0x000410C0
		public unsafe uint GetNestedClassProps(uint tdNestedClass, uint* ptdEnclosingClass)
		{
			TypeDefinition typeDefinition;
			if (!this.TryGetType(tdNestedClass, out typeDefinition))
			{
				return 2147500037U;
			}
			if (ptdEnclosingClass != null)
			{
				*ptdEnclosingClass = (typeDefinition.IsNested ? typeDefinition.DeclaringType.MetadataToken.ToUInt32() : 0U);
			}
			return 0U;
		}

		// Token: 0x060015CB RID: 5579 RVA: 0x00042896 File Offset: 0x00040A96
		public uint GetNativeCallConvFromSig(IntPtr pvSig, uint cbSig)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x00042896 File Offset: 0x00040A96
		public int IsGlobal(uint pd)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000A99 RID: 2713
		private readonly ModuleDefinition module;

		// Token: 0x04000A9A RID: 2714
		private Dictionary<uint, TypeDefinition> types;

		// Token: 0x04000A9B RID: 2715
		private Dictionary<uint, MethodDefinition> methods;

		// Token: 0x04000A9C RID: 2716
		private const uint S_OK = 0U;

		// Token: 0x04000A9D RID: 2717
		private const uint E_FAIL = 2147500037U;
	}
}
