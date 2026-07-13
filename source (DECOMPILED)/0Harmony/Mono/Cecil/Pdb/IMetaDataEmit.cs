using System;
using System.Runtime.InteropServices;

namespace Mono.Cecil.Pdb
{
	// Token: 0x0200033A RID: 826
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("BA3FEE4C-ECB9-4e41-83B7-183FA41CD859")]
	[ComImport]
	internal interface IMetaDataEmit
	{
		// Token: 0x060014E9 RID: 5353
		void SetModuleProps(string szName);

		// Token: 0x060014EA RID: 5354
		void Save(string szFile, uint dwSaveFlags);

		// Token: 0x060014EB RID: 5355
		void SaveToStream(IntPtr pIStream, uint dwSaveFlags);

		// Token: 0x060014EC RID: 5356
		uint GetSaveSize(uint fSave);

		// Token: 0x060014ED RID: 5357
		uint DefineTypeDef(IntPtr szTypeDef, uint dwTypeDefFlags, uint tkExtends, IntPtr rtkImplements);

		// Token: 0x060014EE RID: 5358
		uint DefineNestedType(IntPtr szTypeDef, uint dwTypeDefFlags, uint tkExtends, IntPtr rtkImplements, uint tdEncloser);

		// Token: 0x060014EF RID: 5359
		void SetHandler([MarshalAs(UnmanagedType.IUnknown)] [In] object pUnk);

		// Token: 0x060014F0 RID: 5360
		uint DefineMethod(uint td, IntPtr zName, uint dwMethodFlags, IntPtr pvSigBlob, uint cbSigBlob, uint ulCodeRVA, uint dwImplFlags);

		// Token: 0x060014F1 RID: 5361
		void DefineMethodImpl(uint td, uint tkBody, uint tkDecl);

		// Token: 0x060014F2 RID: 5362
		uint DefineTypeRefByName(uint tkResolutionScope, IntPtr szName);

		// Token: 0x060014F3 RID: 5363
		uint DefineImportType(IntPtr pAssemImport, IntPtr pbHashValue, uint cbHashValue, IMetaDataImport pImport, uint tdImport, IntPtr pAssemEmit);

		// Token: 0x060014F4 RID: 5364
		uint DefineMemberRef(uint tkImport, string szName, IntPtr pvSigBlob, uint cbSigBlob);

		// Token: 0x060014F5 RID: 5365
		uint DefineImportMember(IntPtr pAssemImport, IntPtr pbHashValue, uint cbHashValue, IMetaDataImport pImport, uint mbMember, IntPtr pAssemEmit, uint tkParent);

		// Token: 0x060014F6 RID: 5366
		uint DefineEvent(uint td, string szEvent, uint dwEventFlags, uint tkEventType, uint mdAddOn, uint mdRemoveOn, uint mdFire, IntPtr rmdOtherMethods);

		// Token: 0x060014F7 RID: 5367
		void SetClassLayout(uint td, uint dwPackSize, IntPtr rFieldOffsets, uint ulClassSize);

		// Token: 0x060014F8 RID: 5368
		void DeleteClassLayout(uint td);

		// Token: 0x060014F9 RID: 5369
		void SetFieldMarshal(uint tk, IntPtr pvNativeType, uint cbNativeType);

		// Token: 0x060014FA RID: 5370
		void DeleteFieldMarshal(uint tk);

		// Token: 0x060014FB RID: 5371
		uint DefinePermissionSet(uint tk, uint dwAction, IntPtr pvPermission, uint cbPermission);

		// Token: 0x060014FC RID: 5372
		void SetRVA(uint md, uint ulRVA);

		// Token: 0x060014FD RID: 5373
		uint GetTokenFromSig(IntPtr pvSig, uint cbSig);

		// Token: 0x060014FE RID: 5374
		uint DefineModuleRef(string szName);

		// Token: 0x060014FF RID: 5375
		void SetParent(uint mr, uint tk);

		// Token: 0x06001500 RID: 5376
		uint GetTokenFromTypeSpec(IntPtr pvSig, uint cbSig);

		// Token: 0x06001501 RID: 5377
		void SaveToMemory(IntPtr pbData, uint cbData);

		// Token: 0x06001502 RID: 5378
		uint DefineUserString(string szString, uint cchString);

		// Token: 0x06001503 RID: 5379
		void DeleteToken(uint tkObj);

		// Token: 0x06001504 RID: 5380
		void SetMethodProps(uint md, uint dwMethodFlags, uint ulCodeRVA, uint dwImplFlags);

		// Token: 0x06001505 RID: 5381
		void SetTypeDefProps(uint td, uint dwTypeDefFlags, uint tkExtends, IntPtr rtkImplements);

		// Token: 0x06001506 RID: 5382
		void SetEventProps(uint ev, uint dwEventFlags, uint tkEventType, uint mdAddOn, uint mdRemoveOn, uint mdFire, IntPtr rmdOtherMethods);

		// Token: 0x06001507 RID: 5383
		uint SetPermissionSetProps(uint tk, uint dwAction, IntPtr pvPermission, uint cbPermission);

		// Token: 0x06001508 RID: 5384
		void DefinePinvokeMap(uint tk, uint dwMappingFlags, string szImportName, uint mrImportDLL);

		// Token: 0x06001509 RID: 5385
		void SetPinvokeMap(uint tk, uint dwMappingFlags, string szImportName, uint mrImportDLL);

		// Token: 0x0600150A RID: 5386
		void DeletePinvokeMap(uint tk);

		// Token: 0x0600150B RID: 5387
		uint DefineCustomAttribute(uint tkObj, uint tkType, IntPtr pCustomAttribute, uint cbCustomAttribute);

		// Token: 0x0600150C RID: 5388
		void SetCustomAttributeValue(uint pcv, IntPtr pCustomAttribute, uint cbCustomAttribute);

		// Token: 0x0600150D RID: 5389
		uint DefineField(uint td, string szName, uint dwFieldFlags, IntPtr pvSigBlob, uint cbSigBlob, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue);

		// Token: 0x0600150E RID: 5390
		uint DefineProperty(uint td, string szProperty, uint dwPropFlags, IntPtr pvSig, uint cbSig, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue, uint mdSetter, uint mdGetter, IntPtr rmdOtherMethods);

		// Token: 0x0600150F RID: 5391
		uint DefineParam(uint md, uint ulParamSeq, string szName, uint dwParamFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue);

		// Token: 0x06001510 RID: 5392
		void SetFieldProps(uint fd, uint dwFieldFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue);

		// Token: 0x06001511 RID: 5393
		void SetPropertyProps(uint pr, uint dwPropFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue, uint mdSetter, uint mdGetter, IntPtr rmdOtherMethods);

		// Token: 0x06001512 RID: 5394
		void SetParamProps(uint pd, string szName, uint dwParamFlags, uint dwCPlusTypeFlag, IntPtr pValue, uint cchValue);

		// Token: 0x06001513 RID: 5395
		uint DefineSecurityAttributeSet(uint tkObj, IntPtr rSecAttrs, uint cSecAttrs);

		// Token: 0x06001514 RID: 5396
		void ApplyEditAndContinue([MarshalAs(UnmanagedType.IUnknown)] object pImport);

		// Token: 0x06001515 RID: 5397
		uint TranslateSigWithScope(IntPtr pAssemImport, IntPtr pbHashValue, uint cbHashValue, IMetaDataImport import, IntPtr pbSigBlob, uint cbSigBlob, IntPtr pAssemEmit, IMetaDataEmit emit, IntPtr pvTranslatedSig, uint cbTranslatedSigMax);

		// Token: 0x06001516 RID: 5398
		void SetMethodImplFlags(uint md, uint dwImplFlags);

		// Token: 0x06001517 RID: 5399
		void SetFieldRVA(uint fd, uint ulRVA);

		// Token: 0x06001518 RID: 5400
		void Merge(IMetaDataImport pImport, IntPtr pHostMapToken, [MarshalAs(UnmanagedType.IUnknown)] object pHandler);

		// Token: 0x06001519 RID: 5401
		void MergeEnd();
	}
}
