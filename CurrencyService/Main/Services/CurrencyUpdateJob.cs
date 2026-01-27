using Entities;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using System.Collections.Frozen;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Services;

public class CurrencyUpdateJob
{
    private const string _cbrUri = "http://www.cbr.ru/scripts/XML_daily.asp";
    private readonly HttpClient _httpClient;
    private readonly Repository _repository;

    public CurrencyUpdateJob(Repository repository)
    {
        _httpClient = new HttpClient();
        _repository = repository;
    }

    public async Task UpdateCurrenciesAsync(CancellationToken ctoken)
    {
        var response = await _httpClient.GetAsync(_cbrUri, ctoken);
        response.EnsureSuccessStatusCode();

        var xmlBytes = await response.Content.ReadAsByteArrayAsync(ctoken);
        Encoding windows1251Encoding = Encoding.GetEncoding("windows-1251");
        var xml = XDocument.Parse(windows1251Encoding.GetString(xmlBytes));

        var existingCurrencies = await _repository.CurrencyRates.ToListAsync(ctoken);
        var currenciesDict = existingCurrencies.ToFrozenDictionary(k => k.Name, v => v);
        foreach (var valute in xml.Root.Elements())
        {
            var currName = valute.Element("Name").Value.ToString();
            var unitRate = decimal.Parse(valute.Element("VunitRate").Value.ToString());
            if (currenciesDict.TryGetValue(currName, out var curr))
            {
                curr.UnitRate = unitRate;
            }
            else
            {
                _repository.Add(new CurrencyRate { Name = currName, UnitRate = unitRate });
            }
        }

        await _repository.SaveChangesAsync(ctoken);
    }
}
