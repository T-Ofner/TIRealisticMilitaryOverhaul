using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	// Token: 0x0200062B RID: 1579
	[ComVisible(false)]
	public enum WellKnownSidType
	{
		// Token: 0x04002292 RID: 8850
		NullSid,
		// Token: 0x04002293 RID: 8851
		WorldSid,
		// Token: 0x04002294 RID: 8852
		LocalSid,
		// Token: 0x04002295 RID: 8853
		CreatorOwnerSid,
		// Token: 0x04002296 RID: 8854
		CreatorGroupSid,
		// Token: 0x04002297 RID: 8855
		CreatorOwnerServerSid,
		// Token: 0x04002298 RID: 8856
		CreatorGroupServerSid,
		// Token: 0x04002299 RID: 8857
		NTAuthoritySid,
		// Token: 0x0400229A RID: 8858
		DialupSid,
		// Token: 0x0400229B RID: 8859
		NetworkSid,
		// Token: 0x0400229C RID: 8860
		BatchSid,
		// Token: 0x0400229D RID: 8861
		InteractiveSid,
		// Token: 0x0400229E RID: 8862
		ServiceSid,
		// Token: 0x0400229F RID: 8863
		AnonymousSid,
		// Token: 0x040022A0 RID: 8864
		ProxySid,
		// Token: 0x040022A1 RID: 8865
		EnterpriseControllersSid,
		// Token: 0x040022A2 RID: 8866
		SelfSid,
		// Token: 0x040022A3 RID: 8867
		AuthenticatedUserSid,
		// Token: 0x040022A4 RID: 8868
		RestrictedCodeSid,
		// Token: 0x040022A5 RID: 8869
		TerminalServerSid,
		// Token: 0x040022A6 RID: 8870
		RemoteLogonIdSid,
		// Token: 0x040022A7 RID: 8871
		LogonIdsSid,
		// Token: 0x040022A8 RID: 8872
		LocalSystemSid,
		// Token: 0x040022A9 RID: 8873
		LocalServiceSid,
		// Token: 0x040022AA RID: 8874
		NetworkServiceSid,
		// Token: 0x040022AB RID: 8875
		BuiltinDomainSid,
		// Token: 0x040022AC RID: 8876
		BuiltinAdministratorsSid,
		// Token: 0x040022AD RID: 8877
		BuiltinUsersSid,
		// Token: 0x040022AE RID: 8878
		BuiltinGuestsSid,
		// Token: 0x040022AF RID: 8879
		BuiltinPowerUsersSid,
		// Token: 0x040022B0 RID: 8880
		BuiltinAccountOperatorsSid,
		// Token: 0x040022B1 RID: 8881
		BuiltinSystemOperatorsSid,
		// Token: 0x040022B2 RID: 8882
		BuiltinPrintOperatorsSid,
		// Token: 0x040022B3 RID: 8883
		BuiltinBackupOperatorsSid,
		// Token: 0x040022B4 RID: 8884
		BuiltinReplicatorSid,
		// Token: 0x040022B5 RID: 8885
		BuiltinPreWindows2000CompatibleAccessSid,
		// Token: 0x040022B6 RID: 8886
		BuiltinRemoteDesktopUsersSid,
		// Token: 0x040022B7 RID: 8887
		BuiltinNetworkConfigurationOperatorsSid,
		// Token: 0x040022B8 RID: 8888
		AccountAdministratorSid,
		// Token: 0x040022B9 RID: 8889
		AccountGuestSid,
		// Token: 0x040022BA RID: 8890
		AccountKrbtgtSid,
		// Token: 0x040022BB RID: 8891
		AccountDomainAdminsSid,
		// Token: 0x040022BC RID: 8892
		AccountDomainUsersSid,
		// Token: 0x040022BD RID: 8893
		AccountDomainGuestsSid,
		// Token: 0x040022BE RID: 8894
		AccountComputersSid,
		// Token: 0x040022BF RID: 8895
		AccountControllersSid,
		// Token: 0x040022C0 RID: 8896
		AccountCertAdminsSid,
		// Token: 0x040022C1 RID: 8897
		AccountSchemaAdminsSid,
		// Token: 0x040022C2 RID: 8898
		AccountEnterpriseAdminsSid,
		// Token: 0x040022C3 RID: 8899
		AccountPolicyAdminsSid,
		// Token: 0x040022C4 RID: 8900
		AccountRasAndIasServersSid,
		// Token: 0x040022C5 RID: 8901
		NtlmAuthenticationSid,
		// Token: 0x040022C6 RID: 8902
		DigestAuthenticationSid,
		// Token: 0x040022C7 RID: 8903
		SChannelAuthenticationSid,
		// Token: 0x040022C8 RID: 8904
		ThisOrganizationSid,
		// Token: 0x040022C9 RID: 8905
		OtherOrganizationSid,
		// Token: 0x040022CA RID: 8906
		BuiltinIncomingForestTrustBuildersSid,
		// Token: 0x040022CB RID: 8907
		BuiltinPerformanceMonitoringUsersSid,
		// Token: 0x040022CC RID: 8908
		BuiltinPerformanceLoggingUsersSid,
		// Token: 0x040022CD RID: 8909
		BuiltinAuthorizationAccessSid,
		// Token: 0x040022CE RID: 8910
		WinBuiltinTerminalServerLicenseServersSid,
		// Token: 0x040022CF RID: 8911
		MaxDefined = 60,
		// Token: 0x040022D0 RID: 8912
		WinBuiltinDCOMUsersSid,
		// Token: 0x040022D1 RID: 8913
		WinBuiltinIUsersSid,
		// Token: 0x040022D2 RID: 8914
		WinIUserSid,
		// Token: 0x040022D3 RID: 8915
		WinBuiltinCryptoOperatorsSid,
		// Token: 0x040022D4 RID: 8916
		WinUntrustedLabelSid,
		// Token: 0x040022D5 RID: 8917
		WinLowLabelSid,
		// Token: 0x040022D6 RID: 8918
		WinMediumLabelSid,
		// Token: 0x040022D7 RID: 8919
		WinHighLabelSid,
		// Token: 0x040022D8 RID: 8920
		WinSystemLabelSid,
		// Token: 0x040022D9 RID: 8921
		WinWriteRestrictedCodeSid,
		// Token: 0x040022DA RID: 8922
		WinCreatorOwnerRightsSid,
		// Token: 0x040022DB RID: 8923
		WinCacheablePrincipalsGroupSid,
		// Token: 0x040022DC RID: 8924
		WinNonCacheablePrincipalsGroupSid,
		// Token: 0x040022DD RID: 8925
		WinEnterpriseReadonlyControllersSid,
		// Token: 0x040022DE RID: 8926
		WinAccountReadonlyControllersSid,
		// Token: 0x040022DF RID: 8927
		WinBuiltinEventLogReadersGroup,
		// Token: 0x040022E0 RID: 8928
		WinNewEnterpriseReadonlyControllersSid,
		// Token: 0x040022E1 RID: 8929
		WinBuiltinCertSvcDComAccessGroup,
		// Token: 0x040022E2 RID: 8930
		WinMediumPlusLabelSid,
		// Token: 0x040022E3 RID: 8931
		WinLocalLogonSid,
		// Token: 0x040022E4 RID: 8932
		WinConsoleLogonSid,
		// Token: 0x040022E5 RID: 8933
		WinThisOrganizationCertificateSid,
		// Token: 0x040022E6 RID: 8934
		WinApplicationPackageAuthoritySid,
		// Token: 0x040022E7 RID: 8935
		WinBuiltinAnyPackageSid,
		// Token: 0x040022E8 RID: 8936
		WinCapabilityInternetClientSid,
		// Token: 0x040022E9 RID: 8937
		WinCapabilityInternetClientServerSid,
		// Token: 0x040022EA RID: 8938
		WinCapabilityPrivateNetworkClientServerSid,
		// Token: 0x040022EB RID: 8939
		WinCapabilityPicturesLibrarySid,
		// Token: 0x040022EC RID: 8940
		WinCapabilityVideosLibrarySid,
		// Token: 0x040022ED RID: 8941
		WinCapabilityMusicLibrarySid,
		// Token: 0x040022EE RID: 8942
		WinCapabilityDocumentsLibrarySid,
		// Token: 0x040022EF RID: 8943
		WinCapabilitySharedUserCertificatesSid,
		// Token: 0x040022F0 RID: 8944
		WinCapabilityEnterpriseAuthenticationSid,
		// Token: 0x040022F1 RID: 8945
		WinCapabilityRemovableStorageSid
	}
}
