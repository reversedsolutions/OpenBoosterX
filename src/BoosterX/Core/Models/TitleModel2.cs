using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class TitleModel2
{
	public Guid Id { get; set; } = Guid.NewGuid();


	public string Title { get; set; } = string.Empty;


	public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;


	public DateTime UpdatedUtc { get; set; } = DateTime.UtcNow;


	public DateTime LastMessageUtc { get; set; }

	public int ModelIndex { get; set; }

	public string ModelId { get; set; } = string.Empty;


	public string ReasoningEffort { get; set; } = string.Empty;


	public int CatalogVersion { get; set; }

	public Dictionary<string, string> ReasoningByModel { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);


	public bool IsCreationMode { get; set; }

	public List<RoleModel> Transcript { get; set; } = new List<RoleModel>();


	public List<IsUserModel> DisplayMessages { get; set; } = new List<IsUserModel>();

}
