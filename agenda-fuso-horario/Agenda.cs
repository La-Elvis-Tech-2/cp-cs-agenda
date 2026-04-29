namespace agenda_fuso_horario;

class Agenda
{
private List<Compromisso> compromissos = new List<Compromisso>();

    public void Adicionar(string descricao, DateTime dataLocal, string timezoneId)
    {
        TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
        DateTime dataUtc = TimeZoneInfo.ConvertTimeToUtc(dataLocal, tz);

        compromissos.Add(new Compromisso
        {
            Descricao = descricao,
            DataUtc = dataUtc
        });
    }

    public void ListarPorData(DateTime data, string timezoneId)
    {
        TimeZoneInfo tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);

        // força como unspecified
        DateTime inicioLocal = DateTime.SpecifyKind(data.Date, DateTimeKind.Unspecified);
        DateTime fimLocal = inicioLocal.AddDays(1);

        DateTime inicioUtc = TimeZoneInfo.ConvertTimeToUtc(inicioLocal, tz);
        DateTime fimUtc = TimeZoneInfo.ConvertTimeToUtc(fimLocal, tz);

        var lista = compromissos
            .Where(c => c.DataUtc >= inicioUtc && c.DataUtc < fimUtc)
            .Select(c => new
            {
                c.Descricao,
                DataLocal = TimeZoneInfo.ConvertTimeFromUtc(c.DataUtc, tz)
            })
            .OrderBy(c => c.DataLocal);

        Console.WriteLine($"\nCompromissos em {data:dd/MM/yyyy} ({timezoneId}):");

        foreach (var item in lista)
        {
            Console.WriteLine($"{item.DataLocal:HH:mm} - {item.Descricao}");
        }
    }
}