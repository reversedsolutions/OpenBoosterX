using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using BoosterX.Modules.Common.Utils.GameFinder;
using GFinder.RegistryUtils;

namespace BoosterX.Core;

internal sealed class IBoosterXServiceEqualityComparerHandler : BoosterX.Core.EqualityComparerHandler<PathModel2, ValueRecord6>
{
	private readonly IBoosterXService _boosterXService;

	private readonly ICoreItem34Provider _coreItem34Provider;

	public override IEqualityComparer<ValueRecord6> Items => null;

	public IBoosterXServiceEqualityComparerHandler(IBoosterXService boosterXService, ICoreItem34Provider coreItem34Provider)
	{
		_boosterXService = boosterXService;
		_coreItem34Provider = coreItem34Provider;
	}

	[SpecialName]
	public override Func<PathModel2, ValueRecord6> CreateDisplayNameModel14()
	{
		return (PathModel2 pathModel25) => pathModel25.Id;
	}

	public override IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<PathModel2, ErrorMessage>> GetOneOf()
	{
		try
		{
			IRegistry3 registry4 = _boosterXService.ResolveIRegistry3(RegistryHive.LocalMachine, Registry64Mode.Registry32);
			IRegistry3 registry3 = registry4.ResolveIRegistry3("Software\\GOG.com\\Games");
			try
			{
				if (registry3 == null)
				{
					return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<PathModel2, ErrorMessage>[1]
					{
						new ErrorMessage("Unable to open HKEY_LOCAL_MACHINE\\Software\\GOG.com\\Games")
					};
				}
				string[] array = registry3.GetString().ToArray();
				if (array.Length == 0)
				{
					return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<PathModel2, ErrorMessage>[1]
					{
						new ErrorMessage("Registry key " + registry3.GetText() + " has no sub-keys")
					};
				}
				return array.Select((string value2) => ResolveOneOf(registry3, value2)).ToArray();
			}
			finally
			{
				if (registry3 != null)
				{
					registry3.Dispose();
				}
			}
		}
		catch (Exception exception)
		{
			return new BoosterX.Modules.Common.Utils.GameFinder.OneOf<PathModel2, ErrorMessage>[1]
			{
				new ErrorMessage(exception, "Exception looking for GOG games")
			};
		}
	}

	private BoosterX.Modules.Common.Utils.GameFinder.OneOf<PathModel2, ErrorMessage> ResolveOneOf(IRegistry3 registry3, string text)
	{
		try
		{
			using IRegistry3 registry4 = registry3.ResolveIRegistry3(text);
			if (registry4 == null)
			{
				return new ErrorMessage($"Unable to open {registry3}\\{text}");
			}
			BoosterX.Modules.Common.Utils.GameFinder.OneOf<long, ErrorMessage> oneOf = ResolveOneOfIRegistry3(registry4, text);
			if (oneOf.Validate())
			{
				return oneOf.Compute2();
			}
			if (!registry4.TryGetValue2("gameName", out var text2))
			{
				return new ErrorMessage(registry4.GetText() + " doesn't have a string value \"gameName\"");
			}
			if (!registry4.TryGetValue2("path", out var text3))
			{
				return new ErrorMessage(registry4.GetText() + " doesn't have a string value \"path\"");
			}
			if (!registry4.TryGetValue2("buildId", out var text4))
			{
				return new ErrorMessage(registry4.GetText() + " doesn't have a string value \"buildId\"");
			}
			if (!ulong.TryParse(text4, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				return new ErrorMessage("The value \"buildId\" of " + registry4.GetText() + " is not a number: \"" + text4 + "\"");
			}
			ValueRecord6? valueRecord = null;
			if (registry4.TryGetValue2("dependsOn", out var text5) && long.TryParse(text5, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
			{
				valueRecord = ValueRecord6.Create(result2);
			}
			return new PathModel2(ValueRecord6.Create(oneOf.Compute()), text2, _coreItem34Provider.CreateAbsolutePath(text3), result, valueRecord);
		}
		catch (Exception exception)
		{
			return new ErrorMessage(exception, $"Exception while parsing registry key {registry3}\\{text}");
		}
	}

	private static BoosterX.Modules.Common.Utils.GameFinder.OneOf<long, ErrorMessage> ResolveOneOfIRegistry3(IRegistry3 registry3, string text)
	{
		ErrorMessage? errorMessage = null;
		ErrorMessage? errorMessage2 = null;
		if (!long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			errorMessage = new ErrorMessage("`" + text + "` of `" + registry3.GetText() + "` is not a number!");
		}
		long result2 = -1L;
		if (registry3.TryGetValue2("gameID", out var text2))
		{
			if (!long.TryParse(text2, NumberStyles.Integer, CultureInfo.InvariantCulture, out result2))
			{
				errorMessage2 = new ErrorMessage("The value \"gameID\" of " + registry3.GetText() + " is not a number: \"" + text2 + "\"");
			}
		}
		else
		{
			errorMessage2 = new ErrorMessage(registry3.GetText() + " doesn't have a string value \"gameID\"");
		}
		if (errorMessage.HasValue && errorMessage2.HasValue)
		{
			return new ErrorMessage($"{errorMessage.Value} | {errorMessage2.Value}");
		}
		if (errorMessage.HasValue && !errorMessage2.HasValue)
		{
			return result2;
		}
		if (!errorMessage.HasValue && errorMessage2.HasValue)
		{
			return result;
		}
		return result2;
	}
}
