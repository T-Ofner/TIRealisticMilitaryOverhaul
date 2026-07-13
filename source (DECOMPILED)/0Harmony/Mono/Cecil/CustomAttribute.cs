using System;
using System.Diagnostics;
using System.Threading;
using Mono.Collections.Generic;

namespace Mono.Cecil
{
	// Token: 0x02000210 RID: 528
	[DebuggerDisplay("{AttributeType}")]
	internal sealed class CustomAttribute : ICustomAttribute
	{
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00027305 File Offset: 0x00025505
		// (set) Token: 0x06000AE3 RID: 2787 RVA: 0x0002730D File Offset: 0x0002550D
		public MethodReference Constructor
		{
			get
			{
				return this.constructor;
			}
			set
			{
				this.constructor = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00027316 File Offset: 0x00025516
		public TypeReference AttributeType
		{
			get
			{
				return this.constructor.DeclaringType;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00027323 File Offset: 0x00025523
		public bool IsResolved
		{
			get
			{
				return this.resolved;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000AE6 RID: 2790 RVA: 0x0002732B File Offset: 0x0002552B
		public bool HasConstructorArguments
		{
			get
			{
				this.Resolve();
				return !this.arguments.IsNullOrEmpty<CustomAttributeArgument>();
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00027341 File Offset: 0x00025541
		public Collection<CustomAttributeArgument> ConstructorArguments
		{
			get
			{
				this.Resolve();
				if (this.arguments == null)
				{
					Interlocked.CompareExchange<Collection<CustomAttributeArgument>>(ref this.arguments, new Collection<CustomAttributeArgument>(), null);
				}
				return this.arguments;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x00027369 File Offset: 0x00025569
		public bool HasFields
		{
			get
			{
				this.Resolve();
				return !this.fields.IsNullOrEmpty<CustomAttributeNamedArgument>();
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0002737F File Offset: 0x0002557F
		public Collection<CustomAttributeNamedArgument> Fields
		{
			get
			{
				this.Resolve();
				if (this.fields == null)
				{
					Interlocked.CompareExchange<Collection<CustomAttributeNamedArgument>>(ref this.fields, new Collection<CustomAttributeNamedArgument>(), null);
				}
				return this.fields;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000AEA RID: 2794 RVA: 0x000273A7 File Offset: 0x000255A7
		public bool HasProperties
		{
			get
			{
				this.Resolve();
				return !this.properties.IsNullOrEmpty<CustomAttributeNamedArgument>();
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x000273BD File Offset: 0x000255BD
		public Collection<CustomAttributeNamedArgument> Properties
		{
			get
			{
				this.Resolve();
				if (this.properties == null)
				{
					Interlocked.CompareExchange<Collection<CustomAttributeNamedArgument>>(ref this.properties, new Collection<CustomAttributeNamedArgument>(), null);
				}
				return this.properties;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000AEC RID: 2796 RVA: 0x000273E5 File Offset: 0x000255E5
		internal bool HasImage
		{
			get
			{
				return this.constructor != null && this.constructor.HasImage;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x000273FC File Offset: 0x000255FC
		internal ModuleDefinition Module
		{
			get
			{
				return this.constructor.Module;
			}
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00027409 File Offset: 0x00025609
		internal CustomAttribute(uint signature, MethodReference constructor)
		{
			this.signature = signature;
			this.constructor = constructor;
			this.resolved = false;
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00027426 File Offset: 0x00025626
		public CustomAttribute(MethodReference constructor)
		{
			this.constructor = constructor;
			this.resolved = true;
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x0002743C File Offset: 0x0002563C
		public CustomAttribute(MethodReference constructor, byte[] blob)
		{
			this.constructor = constructor;
			this.resolved = false;
			this.blob = blob;
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x0002745C File Offset: 0x0002565C
		public byte[] GetBlob()
		{
			if (this.blob != null)
			{
				return this.blob;
			}
			if (!this.HasImage)
			{
				throw new NotSupportedException();
			}
			return this.Module.Read<CustomAttribute, byte[]>(ref this.blob, this, (CustomAttribute attribute, MetadataReader reader) => reader.ReadCustomAttributeBlob(attribute.signature));
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x000274B8 File Offset: 0x000256B8
		private void Resolve()
		{
			if (this.resolved || !this.HasImage)
			{
				return;
			}
			object syncRoot = this.Module.SyncRoot;
			lock (syncRoot)
			{
				if (!this.resolved)
				{
					this.Module.Read<CustomAttribute>(this, delegate(CustomAttribute attribute, MetadataReader reader)
					{
						try
						{
							reader.ReadCustomAttributeSignature(attribute);
							this.resolved = true;
						}
						catch (ResolutionException)
						{
							if (this.arguments != null)
							{
								this.arguments.Clear();
							}
							if (this.fields != null)
							{
								this.fields.Clear();
							}
							if (this.properties != null)
							{
								this.properties.Clear();
							}
							this.resolved = false;
						}
					});
				}
			}
		}

		// Token: 0x04000301 RID: 769
		internal CustomAttributeValueProjection projection;

		// Token: 0x04000302 RID: 770
		internal readonly uint signature;

		// Token: 0x04000303 RID: 771
		internal bool resolved;

		// Token: 0x04000304 RID: 772
		private MethodReference constructor;

		// Token: 0x04000305 RID: 773
		private byte[] blob;

		// Token: 0x04000306 RID: 774
		internal Collection<CustomAttributeArgument> arguments;

		// Token: 0x04000307 RID: 775
		internal Collection<CustomAttributeNamedArgument> fields;

		// Token: 0x04000308 RID: 776
		internal Collection<CustomAttributeNamedArgument> properties;
	}
}
