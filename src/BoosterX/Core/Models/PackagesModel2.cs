using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Core;

public sealed class PackagesModel2
{
	private string _text;

	public IReadOnlyList<AppXPackage> Packages { get; set; } = new List<AppXPackage>();


	public bool HasResults => Packages.Count > 0;

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public int CalculateValue()
	{
		return Packages.Count;
	}

	public static PackagesModel2 Create(string value)
	{
		PackagesModel2 packagesModel = new PackagesModel2();
		packagesModel.SetText(value);
		packagesModel.Packages = new List<AppXPackage>();
		return packagesModel;
	}
}
