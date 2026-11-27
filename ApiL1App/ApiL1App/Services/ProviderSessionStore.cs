using ApiL1App.Models.ApiLayerApp;

namespace ApiL1App.Services;

public class ProviderSessionStore
{
	private readonly object _sync = new();
	private ProviderLoginResponse? _loginResponse;
	private Dictionary<string, ClientAccountInfo> _accountIndex = new(StringComparer.OrdinalIgnoreCase);

	public void Set(ProviderLoginResponse response)
	{
		if (response == null) throw new ArgumentNullException(nameof(response));

		lock (_sync)
		{
			_loginResponse = response;
			_accountIndex = (response.ClientAccounts ?? new List<ClientAccountInfo>())
				.Where(x => !string.IsNullOrWhiteSpace(x.AccountIdentifier) && x.IsActive)
				.GroupBy(x => x.AccountIdentifier, StringComparer.OrdinalIgnoreCase)
				.ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
		}
	}

	public ProviderLoginResponse? Get()
	{
		lock (_sync)
		{
			return _loginResponse;
		}
	}

	public bool IsAuthenticated
	{
		get
		{
			lock (_sync)
			{
				return _loginResponse?.Authenticated == true;
			}
		}
	}

	public bool TryGetClientAccount(string accountIdentifier, out ClientAccountInfo? account)
	{
		lock (_sync)
		{
			return _accountIndex.TryGetValue(accountIdentifier, out account);
		}
	}

	public void Clear()
	{
		lock (_sync)
		{
			_loginResponse = null;
			_accountIndex.Clear();
		}
	}
}