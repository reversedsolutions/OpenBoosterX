using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class DateCreatedModel
{
	public DateTime DateCreated { get; set; }

	public string Name { get; set; } = string.Empty;


	public string Creator { get; set; } = string.Empty;


	public List<LanguageModel> Contents { get; set; }

	public List<StyleModel> Buttons { get; set; }
}
