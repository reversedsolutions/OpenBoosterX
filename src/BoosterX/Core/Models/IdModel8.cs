using IGDB;

namespace BoosterX.Core;

public sealed class IdModel8
{
	private IdentityOrValue<IdModel9> _identityOrValue;

	public long? Id { get; set; }

	public string Name { get; set; }

	public IdentityOrValue<IdModel9> GetIdentityOrValue()
	{
		return _identityOrValue;
	}

	public void SetIdentityOrValue(IdentityOrValue<IdModel9> identityOrValue)
	{
		_identityOrValue = identityOrValue;
	}
}
