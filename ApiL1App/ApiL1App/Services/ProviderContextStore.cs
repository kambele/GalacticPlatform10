using ApiL1App.Models.Context;

namespace ApiL1App.Services;

public class ProviderContextStore
{
	private readonly object _sync = new();
	private ProviderContext? _context;
	private Dictionary<string, ClientAccountProfile> _accountIndex = new(StringComparer.OrdinalIgnoreCase);

	public void Set(ProviderContext context)
	{
		lock (_sync)
		{
			_context = context;
			_accountIndex = (context.ClientAccounts ?? new List<ClientAccountProfile>())
				.Where(x => !string.IsNullOrWhiteSpace(x.AccountIdentifier))
				.GroupBy(x => x.AccountIdentifier, StringComparer.OrdinalIgnoreCase)
				.ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
		}
	}

	public ProviderContext? Get()
	{
		lock (_sync)
		{
			return _context;
		}
	}

	public bool TryGetAccount(string accountIdentifier, out ClientAccountProfile? account)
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
			_context = null;
			_accountIndex.Clear();
		}
	}
}