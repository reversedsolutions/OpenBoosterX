using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class VersionModel14
{
	public int Version { get; set; } = 1;


	public Guid? SelectedConversationId { get; set; }

	public List<TitleModel2> Conversations { get; set; } = new List<TitleModel2>();

}
