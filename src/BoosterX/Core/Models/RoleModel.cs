using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class RoleModel
{
	public string Role { get; set; } = string.Empty;


	public string Content { get; set; } = string.Empty;


	public List<MimeTypeModel> Images { get; set; } = new List<MimeTypeModel>();

}
