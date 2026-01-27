using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class CurrencyRate
{
    public long Id { get; set; }
    public string Name { get; set; }
    public decimal UnitRate { get; set; }
    public IEnumerable<User> Users { get; set; }
}
