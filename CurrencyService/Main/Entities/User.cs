using System.Collections.Generic;

namespace Entities;

public class User
{
    public long Id { get; set; }
    public string Login { get; set; }
    public IEnumerable<CurrencyRate> CurrencyRates { get; set; }
}
