using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Hosting;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Security.Policy;
using Unity;

namespace System
{
	// Token: 0x02000203 RID: 515
	[ClassInterface(ClassInterfaceType.None)]
	[ComVisible(true)]
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public sealed class AppDomainSetup : IAppDomainSetup
	{
		// Token: 0x060017E3 RID: 6115 RVA: 0x00002111 File Offset: 0x00000311
		public AppDomainSetup()
		{
		}

		// Token: 0x060017E4 RID: 6116 RVA: 0x0005D1AC File Offset: 0x0005B3AC
		internal AppDomainSetup(AppDomainSetup setup)
		{
			this.application_base = setup.application_base;
			this.application_name = setup.application_name;
			this.cache_path = setup.cache_path;
			this.configuration_file = setup.configuration_file;
			this.dynamic_base = setup.dynamic_base;
			this.license_file = setup.license_file;
			this.private_bin_path = setup.private_bin_path;
			this.private_bin_path_probe = setup.private_bin_path_probe;
			this.shadow_copy_directories = setup.shadow_copy_directories;
			this.shadow_copy_files = setup.shadow_copy_files;
			this.publisher_policy = setup.publisher_policy;
			this.path_changed = setup.path_changed;
			this.loader_optimization = setup.loader_optimization;
			this.disallow_binding_redirects = setup.disallow_binding_redirects;
			this.disallow_code_downloads = setup.disallow_code_downloads;
			this._activationArguments = setup._activationArguments;
			this.domain_initializer = setup.domain_initializer;
			this.application_trust = setup.application_trust;
			this.domain_initializer_args = setup.domain_initializer_args;
			this.disallow_appbase_probe = setup.disallow_appbase_probe;
			this.configuration_bytes = setup.configuration_bytes;
		}

		// Token: 0x060017E5 RID: 6117 RVA: 0x0005D2BB File Offset: 0x0005B4BB
		public AppDomainSetup(ActivationArguments activationArguments)
		{
			this._activationArguments = activationArguments;
		}

		// Token: 0x060017E6 RID: 6118 RVA: 0x0005D2CA File Offset: 0x0005B4CA
		public AppDomainSetup(ActivationContext activationContext)
		{
			this._activationArguments = new ActivationArguments(activationContext);
		}

		// Token: 0x060017E7 RID: 6119 RVA: 0x0005D2E0 File Offset: 0x0005B4E0
		private static string GetAppBase(string appBase)
		{
			if (appBase == null)
			{
				return null;
			}
			if (appBase.Length >= 8 && appBase.ToLower().StartsWith("file://"))
			{
				appBase = appBase.Substring(7);
				if (Path.DirectorySeparatorChar != '/')
				{
					appBase = appBase.Replace('/', Path.DirectorySeparatorChar);
				}
			}
			appBase = Path.GetFullPath(appBase);
			if (Path.DirectorySeparatorChar != '/')
			{
				bool flag = appBase.StartsWith("\\\\?\\", StringComparison.Ordinal);
				if (appBase.IndexOf(':', flag ? 6 : 2) != -1)
				{
					throw new NotSupportedException("The given path's format is not supported.");
				}
			}
			string directoryName = Path.GetDirectoryName(appBase);
			if (directoryName != null && directoryName.LastIndexOfAny(Path.GetInvalidPathChars()) >= 0)
			{
				throw new ArgumentException(string.Format(Locale.GetText("Invalid path characters in path: '{0}'"), appBase), "appBase");
			}
			string fileName = Path.GetFileName(appBase);
			if (fileName != null && fileName.LastIndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
			{
				throw new ArgumentException(string.Format(Locale.GetText("Invalid filename characters in path: '{0}'"), appBase), "appBase");
			}
			return appBase;
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x0005D3D0 File Offset: 0x0005B5D0
		// (set) Token: 0x060017E9 RID: 6121 RVA: 0x0005D3DD File Offset: 0x0005B5DD
		public string ApplicationBase
		{
			[SecuritySafeCritical]
			get
			{
				return AppDomainSetup.GetAppBase(this.application_base);
			}
			set
			{
				this.application_base = value;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060017EA RID: 6122 RVA: 0x0005D3E6 File Offset: 0x0005B5E6
		// (set) Token: 0x060017EB RID: 6123 RVA: 0x0005D3EE File Offset: 0x0005B5EE
		public string ApplicationName
		{
			get
			{
				return this.application_name;
			}
			set
			{
				this.application_name = value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060017EC RID: 6124 RVA: 0x0005D3F7 File Offset: 0x0005B5F7
		// (set) Token: 0x060017ED RID: 6125 RVA: 0x0005D3FF File Offset: 0x0005B5FF
		public string CachePath
		{
			[SecuritySafeCritical]
			get
			{
				return this.cache_path;
			}
			set
			{
				this.cache_path = value;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060017EE RID: 6126 RVA: 0x0005D408 File Offset: 0x0005B608
		// (set) Token: 0x060017EF RID: 6127 RVA: 0x0005D457 File Offset: 0x0005B657
		public string ConfigurationFile
		{
			[SecuritySafeCritical]
			get
			{
				if (this.configuration_file == null)
				{
					return null;
				}
				if (Path.IsPathRooted(this.configuration_file))
				{
					return this.configuration_file;
				}
				if (this.ApplicationBase == null)
				{
					throw new MemberAccessException("The ApplicationBase must be set before retrieving this property.");
				}
				return Path.Combine(this.ApplicationBase, this.configuration_file);
			}
			set
			{
				this.configuration_file = value;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060017F0 RID: 6128 RVA: 0x0005D460 File Offset: 0x0005B660
		// (set) Token: 0x060017F1 RID: 6129 RVA: 0x0005D468 File Offset: 0x0005B668
		public bool DisallowPublisherPolicy
		{
			get
			{
				return this.publisher_policy;
			}
			set
			{
				this.publisher_policy = value;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x0005D474 File Offset: 0x0005B674
		// (set) Token: 0x060017F3 RID: 6131 RVA: 0x0005D4C4 File Offset: 0x0005B6C4
		public string DynamicBase
		{
			[SecuritySafeCritical]
			get
			{
				if (this.dynamic_base == null)
				{
					return null;
				}
				if (Path.IsPathRooted(this.dynamic_base))
				{
					return this.dynamic_base;
				}
				if (this.ApplicationBase == null)
				{
					throw new MemberAccessException("The ApplicationBase must be set before retrieving this property.");
				}
				return Path.Combine(this.ApplicationBase, this.dynamic_base);
			}
			[SecuritySafeCritical]
			set
			{
				if (this.application_name == null)
				{
					throw new MemberAccessException("ApplicationName must be set before the DynamicBase can be set.");
				}
				this.dynamic_base = Path.Combine(value, ((uint)this.application_name.GetHashCode()).ToString("x"));
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060017F4 RID: 6132 RVA: 0x0005D508 File Offset: 0x0005B708
		// (set) Token: 0x060017F5 RID: 6133 RVA: 0x0005D510 File Offset: 0x0005B710
		public string LicenseFile
		{
			[SecuritySafeCritical]
			get
			{
				return this.license_file;
			}
			set
			{
				this.license_file = value;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x0005D519 File Offset: 0x0005B719
		// (set) Token: 0x060017F7 RID: 6135 RVA: 0x0005D521 File Offset: 0x0005B721
		[MonoLimitation("In Mono this is controlled by the --share-code flag")]
		public LoaderOptimization LoaderOptimization
		{
			get
			{
				return this.loader_optimization;
			}
			set
			{
				this.loader_optimization = value;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x0005D52A File Offset: 0x0005B72A
		// (set) Token: 0x060017F9 RID: 6137 RVA: 0x0005D532 File Offset: 0x0005B732
		public string PrivateBinPath
		{
			[SecuritySafeCritical]
			get
			{
				return this.private_bin_path;
			}
			set
			{
				this.private_bin_path = value;
				this.path_changed = true;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060017FA RID: 6138 RVA: 0x0005D542 File Offset: 0x0005B742
		// (set) Token: 0x060017FB RID: 6139 RVA: 0x0005D54A File Offset: 0x0005B74A
		public string PrivateBinPathProbe
		{
			get
			{
				return this.private_bin_path_probe;
			}
			set
			{
				this.private_bin_path_probe = value;
				this.path_changed = true;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060017FC RID: 6140 RVA: 0x0005D55A File Offset: 0x0005B75A
		// (set) Token: 0x060017FD RID: 6141 RVA: 0x0005D562 File Offset: 0x0005B762
		public string ShadowCopyDirectories
		{
			[SecuritySafeCritical]
			get
			{
				return this.shadow_copy_directories;
			}
			set
			{
				this.shadow_copy_directories = value;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060017FE RID: 6142 RVA: 0x0005D56B File Offset: 0x0005B76B
		// (set) Token: 0x060017FF RID: 6143 RVA: 0x0005D573 File Offset: 0x0005B773
		public string ShadowCopyFiles
		{
			get
			{
				return this.shadow_copy_files;
			}
			set
			{
				this.shadow_copy_files = value;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0005D57C File Offset: 0x0005B77C
		// (set) Token: 0x06001801 RID: 6145 RVA: 0x0005D584 File Offset: 0x0005B784
		public bool DisallowBindingRedirects
		{
			get
			{
				return this.disallow_binding_redirects;
			}
			set
			{
				this.disallow_binding_redirects = value;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x0005D58D File Offset: 0x0005B78D
		// (set) Token: 0x06001803 RID: 6147 RVA: 0x0005D595 File Offset: 0x0005B795
		public bool DisallowCodeDownload
		{
			get
			{
				return this.disallow_code_downloads;
			}
			set
			{
				this.disallow_code_downloads = value;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x0005D59E File Offset: 0x0005B79E
		// (set) Token: 0x06001805 RID: 6149 RVA: 0x0005D5A6 File Offset: 0x0005B7A6
		public string TargetFrameworkName { get; set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0005D5AF File Offset: 0x0005B7AF
		// (set) Token: 0x06001807 RID: 6151 RVA: 0x0005D5CC File Offset: 0x0005B7CC
		public ActivationArguments ActivationArguments
		{
			get
			{
				if (this._activationArguments != null)
				{
					return this._activationArguments;
				}
				this.DeserializeNonPrimitives();
				return this._activationArguments;
			}
			set
			{
				this._activationArguments = value;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0005D5D5 File Offset: 0x0005B7D5
		// (set) Token: 0x06001809 RID: 6153 RVA: 0x0005D5F2 File Offset: 0x0005B7F2
		[MonoLimitation("it needs to be invoked within the created domain")]
		public AppDomainInitializer AppDomainInitializer
		{
			get
			{
				if (this.domain_initializer != null)
				{
					return this.domain_initializer;
				}
				this.DeserializeNonPrimitives();
				return this.domain_initializer;
			}
			set
			{
				this.domain_initializer = value;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x0005D5FB File Offset: 0x0005B7FB
		// (set) Token: 0x0600180B RID: 6155 RVA: 0x0005D603 File Offset: 0x0005B803
		[MonoLimitation("it needs to be used to invoke the initializer within the created domain")]
		public string[] AppDomainInitializerArguments
		{
			get
			{
				return this.domain_initializer_args;
			}
			set
			{
				this.domain_initializer_args = value;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x0005D60C File Offset: 0x0005B80C
		// (set) Token: 0x0600180D RID: 6157 RVA: 0x0005D63C File Offset: 0x0005B83C
		[MonoNotSupported("This property exists but not considered.")]
		public ApplicationTrust ApplicationTrust
		{
			get
			{
				if (this.application_trust != null)
				{
					return this.application_trust;
				}
				this.DeserializeNonPrimitives();
				if (this.application_trust == null)
				{
					this.application_trust = new ApplicationTrust();
				}
				return this.application_trust;
			}
			set
			{
				this.application_trust = value;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x0005D645 File Offset: 0x0005B845
		// (set) Token: 0x0600180F RID: 6159 RVA: 0x0005D64D File Offset: 0x0005B84D
		[MonoNotSupported("This property exists but not considered.")]
		public bool DisallowApplicationBaseProbing
		{
			get
			{
				return this.disallow_appbase_probe;
			}
			set
			{
				this.disallow_appbase_probe = value;
			}
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x0005D656 File Offset: 0x0005B856
		[MonoNotSupported("This method exists but not considered.")]
		public byte[] GetConfigurationBytes()
		{
			if (this.configuration_bytes == null)
			{
				return null;
			}
			return this.configuration_bytes.Clone() as byte[];
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x0005D672 File Offset: 0x0005B872
		[MonoNotSupported("This method exists but not considered.")]
		public void SetConfigurationBytes(byte[] value)
		{
			this.configuration_bytes = value;
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0005D67C File Offset: 0x0005B87C
		private void DeserializeNonPrimitives()
		{
			lock (this)
			{
				if (this.serialized_non_primitives != null)
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					MemoryStream memoryStream = new MemoryStream(this.serialized_non_primitives);
					object[] array = (object[])binaryFormatter.Deserialize(memoryStream);
					this._activationArguments = (ActivationArguments)array[0];
					this.domain_initializer = (AppDomainInitializer)array[1];
					this.application_trust = (ApplicationTrust)array[2];
					this.serialized_non_primitives = null;
				}
			}
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x0005D70C File Offset: 0x0005B90C
		internal void SerializeNonPrimitives()
		{
			object[] array = new object[] { this._activationArguments, this.domain_initializer, this.application_trust };
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			MemoryStream memoryStream = new MemoryStream();
			binaryFormatter.Serialize(memoryStream, array);
			this.serialized_non_primitives = memoryStream.ToArray();
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x00002194 File Offset: 0x00000394
		[MonoTODO("not implemented, does not throw because it's used in testing moonlight")]
		public void SetCompatibilitySwitches(IEnumerable<string> switches)
		{
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06001815 RID: 6165 RVA: 0x00032521 File Offset: 0x00030721
		// (set) Token: 0x06001816 RID: 6166 RVA: 0x0001FB35 File Offset: 0x0001DD35
		public string AppDomainManagerAssembly
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06001817 RID: 6167 RVA: 0x00032521 File Offset: 0x00030721
		// (set) Token: 0x06001818 RID: 6168 RVA: 0x0001FB35 File Offset: 0x0001DD35
		public string AppDomainManagerType
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x00032521 File Offset: 0x00030721
		// (set) Token: 0x0600181A RID: 6170 RVA: 0x0001FB35 File Offset: 0x0001DD35
		public string[] PartialTrustVisibleAssemblies
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return null;
			}
			set
			{
				ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x0600181B RID: 6171 RVA: 0x0005D75C File Offset: 0x0005B95C
		// (set) Token: 0x0600181C RID: 6172 RVA: 0x0001FB35 File Offset: 0x0001DD35
		public bool SandboxInterop
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
			set
			{
				ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x0001FB35 File Offset: 0x0001DD35
		[SecurityCritical]
		public void SetNativeFunction(string functionName, int functionVersion, IntPtr functionPointer)
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000C63 RID: 3171
		private string application_base;

		// Token: 0x04000C64 RID: 3172
		private string application_name;

		// Token: 0x04000C65 RID: 3173
		private string cache_path;

		// Token: 0x04000C66 RID: 3174
		private string configuration_file;

		// Token: 0x04000C67 RID: 3175
		private string dynamic_base;

		// Token: 0x04000C68 RID: 3176
		private string license_file;

		// Token: 0x04000C69 RID: 3177
		private string private_bin_path;

		// Token: 0x04000C6A RID: 3178
		private string private_bin_path_probe;

		// Token: 0x04000C6B RID: 3179
		private string shadow_copy_directories;

		// Token: 0x04000C6C RID: 3180
		private string shadow_copy_files;

		// Token: 0x04000C6D RID: 3181
		private bool publisher_policy;

		// Token: 0x04000C6E RID: 3182
		private bool path_changed;

		// Token: 0x04000C6F RID: 3183
		private LoaderOptimization loader_optimization;

		// Token: 0x04000C70 RID: 3184
		private bool disallow_binding_redirects;

		// Token: 0x04000C71 RID: 3185
		private bool disallow_code_downloads;

		// Token: 0x04000C72 RID: 3186
		private ActivationArguments _activationArguments;

		// Token: 0x04000C73 RID: 3187
		private AppDomainInitializer domain_initializer;

		// Token: 0x04000C74 RID: 3188
		[NonSerialized]
		private ApplicationTrust application_trust;

		// Token: 0x04000C75 RID: 3189
		private string[] domain_initializer_args;

		// Token: 0x04000C76 RID: 3190
		private bool disallow_appbase_probe;

		// Token: 0x04000C77 RID: 3191
		private byte[] configuration_bytes;

		// Token: 0x04000C78 RID: 3192
		private byte[] serialized_non_primitives;
	}
}
