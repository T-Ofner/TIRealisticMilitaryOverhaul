using System;
using System.Runtime.InteropServices;

namespace System.Security.Claims
{
	// Token: 0x02000633 RID: 1587
	[ComVisible(false)]
	public static class ClaimTypes
	{
		// Token: 0x04002320 RID: 8992
		internal const string ClaimTypeNamespace = "http://schemas.microsoft.com/ws/2008/06/identity/claims";

		// Token: 0x04002321 RID: 8993
		public const string AuthenticationInstant = "http://schemas.microsoft.com/ws/2008/06/identity/claims/authenticationinstant";

		// Token: 0x04002322 RID: 8994
		public const string AuthenticationMethod = "http://schemas.microsoft.com/ws/2008/06/identity/claims/authenticationmethod";

		// Token: 0x04002323 RID: 8995
		public const string CookiePath = "http://schemas.microsoft.com/ws/2008/06/identity/claims/cookiepath";

		// Token: 0x04002324 RID: 8996
		public const string DenyOnlyPrimarySid = "http://schemas.microsoft.com/ws/2008/06/identity/claims/denyonlyprimarysid";

		// Token: 0x04002325 RID: 8997
		public const string DenyOnlyPrimaryGroupSid = "http://schemas.microsoft.com/ws/2008/06/identity/claims/denyonlyprimarygroupsid";

		// Token: 0x04002326 RID: 8998
		public const string DenyOnlyWindowsDeviceGroup = "http://schemas.microsoft.com/ws/2008/06/identity/claims/denyonlywindowsdevicegroup";

		// Token: 0x04002327 RID: 8999
		public const string Dsa = "http://schemas.microsoft.com/ws/2008/06/identity/claims/dsa";

		// Token: 0x04002328 RID: 9000
		public const string Expiration = "http://schemas.microsoft.com/ws/2008/06/identity/claims/expiration";

		// Token: 0x04002329 RID: 9001
		public const string Expired = "http://schemas.microsoft.com/ws/2008/06/identity/claims/expired";

		// Token: 0x0400232A RID: 9002
		public const string GroupSid = "http://schemas.microsoft.com/ws/2008/06/identity/claims/groupsid";

		// Token: 0x0400232B RID: 9003
		public const string IsPersistent = "http://schemas.microsoft.com/ws/2008/06/identity/claims/ispersistent";

		// Token: 0x0400232C RID: 9004
		public const string PrimaryGroupSid = "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarygroupsid";

		// Token: 0x0400232D RID: 9005
		public const string PrimarySid = "http://schemas.microsoft.com/ws/2008/06/identity/claims/primarysid";

		// Token: 0x0400232E RID: 9006
		public const string Role = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

		// Token: 0x0400232F RID: 9007
		public const string SerialNumber = "http://schemas.microsoft.com/ws/2008/06/identity/claims/serialnumber";

		// Token: 0x04002330 RID: 9008
		public const string UserData = "http://schemas.microsoft.com/ws/2008/06/identity/claims/userdata";

		// Token: 0x04002331 RID: 9009
		public const string Version = "http://schemas.microsoft.com/ws/2008/06/identity/claims/version";

		// Token: 0x04002332 RID: 9010
		public const string WindowsAccountName = "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsaccountname";

		// Token: 0x04002333 RID: 9011
		public const string WindowsDeviceClaim = "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsdeviceclaim";

		// Token: 0x04002334 RID: 9012
		public const string WindowsDeviceGroup = "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsdevicegroup";

		// Token: 0x04002335 RID: 9013
		public const string WindowsUserClaim = "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsuserclaim";

		// Token: 0x04002336 RID: 9014
		public const string WindowsFqbnVersion = "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowsfqbnversion";

		// Token: 0x04002337 RID: 9015
		public const string WindowsSubAuthority = "http://schemas.microsoft.com/ws/2008/06/identity/claims/windowssubauthority";

		// Token: 0x04002338 RID: 9016
		internal const string ClaimType2005Namespace = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims";

		// Token: 0x04002339 RID: 9017
		public const string Anonymous = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/anonymous";

		// Token: 0x0400233A RID: 9018
		public const string Authentication = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/authentication";

		// Token: 0x0400233B RID: 9019
		public const string AuthorizationDecision = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/authorizationdecision";

		// Token: 0x0400233C RID: 9020
		public const string Country = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/country";

		// Token: 0x0400233D RID: 9021
		public const string DateOfBirth = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/dateofbirth";

		// Token: 0x0400233E RID: 9022
		public const string Dns = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/dns";

		// Token: 0x0400233F RID: 9023
		public const string DenyOnlySid = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/denyonlysid";

		// Token: 0x04002340 RID: 9024
		public const string Email = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress";

		// Token: 0x04002341 RID: 9025
		public const string Gender = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/gender";

		// Token: 0x04002342 RID: 9026
		public const string GivenName = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname";

		// Token: 0x04002343 RID: 9027
		public const string Hash = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/hash";

		// Token: 0x04002344 RID: 9028
		public const string HomePhone = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/homephone";

		// Token: 0x04002345 RID: 9029
		public const string Locality = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/locality";

		// Token: 0x04002346 RID: 9030
		public const string MobilePhone = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/mobilephone";

		// Token: 0x04002347 RID: 9031
		public const string Name = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";

		// Token: 0x04002348 RID: 9032
		public const string NameIdentifier = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";

		// Token: 0x04002349 RID: 9033
		public const string OtherPhone = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/otherphone";

		// Token: 0x0400234A RID: 9034
		public const string PostalCode = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/postalcode";

		// Token: 0x0400234B RID: 9035
		public const string Rsa = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/rsa";

		// Token: 0x0400234C RID: 9036
		public const string Sid = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/sid";

		// Token: 0x0400234D RID: 9037
		public const string Spn = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/spn";

		// Token: 0x0400234E RID: 9038
		public const string StateOrProvince = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/stateorprovince";

		// Token: 0x0400234F RID: 9039
		public const string StreetAddress = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/streetaddress";

		// Token: 0x04002350 RID: 9040
		public const string Surname = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname";

		// Token: 0x04002351 RID: 9041
		public const string System = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/system";

		// Token: 0x04002352 RID: 9042
		public const string Thumbprint = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/thumbprint";

		// Token: 0x04002353 RID: 9043
		public const string Upn = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/upn";

		// Token: 0x04002354 RID: 9044
		public const string Uri = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/uri";

		// Token: 0x04002355 RID: 9045
		public const string Webpage = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/webpage";

		// Token: 0x04002356 RID: 9046
		public const string X500DistinguishedName = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/x500distinguishedname";

		// Token: 0x04002357 RID: 9047
		internal const string ClaimType2009Namespace = "http://schemas.xmlsoap.org/ws/2009/09/identity/claims";

		// Token: 0x04002358 RID: 9048
		public const string Actor = "http://schemas.xmlsoap.org/ws/2009/09/identity/claims/actor";
	}
}
