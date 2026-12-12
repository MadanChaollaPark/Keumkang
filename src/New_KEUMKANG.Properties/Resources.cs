using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace New_KEUMKANG.Properties
{
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	internal class Resources
	{
		private static ResourceManager resourceMan;

		private static CultureInfo resourceCulture;

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (resourceMan == null)
				{
					resourceMan = new ResourceManager("New_KEUMKANG.Properties.Resources", typeof(Resources).Assembly);
				}
				return resourceMan;
			}
		}

		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return resourceCulture;
			}
			set
			{
				resourceCulture = value;
			}
		}

		internal static Bitmap border => (Bitmap)ResourceManager.GetObject("border", resourceCulture);

		internal static Bitmap btn_any => (Bitmap)ResourceManager.GetObject("btn_any", resourceCulture);

		internal static Bitmap btn_close => (Bitmap)ResourceManager.GetObject("btn_close", resourceCulture);

		internal static Bitmap btn_home => (Bitmap)ResourceManager.GetObject("btn_home", resourceCulture);

		internal static Bitmap btn_login => (Bitmap)ResourceManager.GetObject("btn_login", resourceCulture);

		internal static Bitmap form_bg_chukwonmun => (Bitmap)ResourceManager.GetObject("form_bg_chukwonmun", resourceCulture);

		internal static Bitmap in_bg => (Bitmap)ResourceManager.GetObject("in_bg", resourceCulture);

		internal static Bitmap KKICON => (Bitmap)ResourceManager.GetObject("KKICON", resourceCulture);

		internal static Bitmap kkicon_resize => (Bitmap)ResourceManager.GetObject("kkicon_resize", resourceCulture);

		internal static Bitmap KKICON1 => (Bitmap)ResourceManager.GetObject("KKICON1", resourceCulture);

		internal static Bitmap m_bg => (Bitmap)ResourceManager.GetObject("m_bg", resourceCulture);

		internal static Bitmap sinsu_bg1 => (Bitmap)ResourceManager.GetObject("sinsu_bg1", resourceCulture);

		internal static Bitmap table => (Bitmap)ResourceManager.GetObject("table", resourceCulture);

		internal Resources()
		{
		}
	}
}
