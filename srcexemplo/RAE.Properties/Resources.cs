using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace RAE.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "18.0.0.0")]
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
				ResourceManager resourceManager = new ResourceManager("Properties.Resources", typeof(Resources).Assembly);
				resourceMan = resourceManager;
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

	internal static Bitmap bullet_toggle_minus
	{
		get
		{
			object obj = ResourceManager.GetObject("bullet_toggle_minus", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap bullet_toggle_plus
	{
		get
		{
			object obj = ResourceManager.GetObject("bullet_toggle_plus", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap cross
	{
		get
		{
			object obj = ResourceManager.GetObject("cross", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap diskette
	{
		get
		{
			object obj = ResourceManager.GetObject("diskette", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap document_export
	{
		get
		{
			object obj = ResourceManager.GetObject("document_export", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap document_import
	{
		get
		{
			object obj = ResourceManager.GetObject("document_import", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap document_index
	{
		get
		{
			object obj = ResourceManager.GetObject("document_index", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap EditIcon
	{
		get
		{
			object obj = ResourceManager.GetObject("EditIcon", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap FaqIcon
	{
		get
		{
			object obj = ResourceManager.GetObject("FaqIcon", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap finish_and_merge
	{
		get
		{
			object obj = ResourceManager.GetObject("finish_and_merge", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap folder
	{
		get
		{
			object obj = ResourceManager.GetObject("folder", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap geolocation_sight
	{
		get
		{
			object obj = ResourceManager.GetObject("geolocation_sight", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap page_white_copy
	{
		get
		{
			object obj = ResourceManager.GetObject("page_white_copy", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap plus
	{
		get
		{
			object obj = ResourceManager.GetObject("plus", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap save_as
	{
		get
		{
			object obj = ResourceManager.GetObject("save_as", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal Resources()
	{
	}
}
