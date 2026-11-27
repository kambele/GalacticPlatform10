using ApiL1App.Models.Context;
using ApiL1App.Services;
using ApiL1App.Models.Context;

namespace ApiL1App.Services;

public interface IEventAuthorizationService
{
	bool TryAuthorizeAccount(string accountIdentifier, out ClientAccountProfile? clientAccount, out string failureReason);
}

public class EventAuthorizationService : IEventAuthorizationService
{
	private readonly ProviderContextStore _contextStore;

	public EventAuthorizationService(ProviderContextStore contextStore)
	{
		_contextStore = contextStore;
	}

	public bool TryAuthorizeAccount(string accountIdentifier, out ClientAccountProfile? clientAccount, out string failureReason)
	{
		clientAccount = null;
		failureReason = string.Empty;

		var context = _contextStore.Get();

		if (context == null || !context.IsAuthenticated)
		{
			failureReason = "Provider is not authenticated. Bootstrap authentication is required.";
			return false;
		}

		if (string.IsNullOrWhiteSpace(accountIdentifier))
		{
			failureReason = "accountIdentifier is required.";
			return false;
		}

		if (!_contextStore.TryGetAccount(accountIdentifier, out clientAccount))
		{
			failureReason = "accountIdentifier is not part of authenticated client accounts.";
			return false;
		}

		return true;
	}
}