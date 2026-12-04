using System;
using System.Threading;

namespace BoosterX.Core;

internal sealed class BiosServiceNameModel : NameModel16
{
	private readonly BiosService6 _biosService6;

	public BiosServiceNameModel()
		: this(new BiosService6())
	{
	}

	public BiosServiceNameModel(BiosService6 biosService6)
	{
		_biosService6 = biosService6;
		base.Name = "BIOS Safe Tweak";
	}

	protected override void DeletePath(object value)
	{
		if (value is IdModel idModel)
		{
			RunAction2("Applying BIOS safe tweak '" + idModel.Id + "'", (ProcessOption)0);
			ErrorMessageModel3 result = _biosService6.RunSynchronizedAsync(idModel, CancellationToken.None).GetAwaiter().GetResult();
			if (!result.GetFlag())
			{
				throw new InvalidOperationException(result.ErrorMessage);
			}
			RunAction2("Applied BIOS safe tweak '" + idModel.Id + "'", (ProcessOption)0);
		}
	}
}
