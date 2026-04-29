using System.Globalization;
using agenda_fuso_horario;

class Program
{
    static void Main()
    {
        Agenda agenda = new Agenda();
        string timezonePadrao = TimeZoneInfo.Local.Id;

        while (true)
        {
            Console.WriteLine("\n1 - Adicionar compromisso");
            Console.WriteLine("2 - Ver compromissos de hoje");
            Console.WriteLine("3 - Ver compromissos por data");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    AdicionarCompromisso(agenda);
                    break;

                case "2":
                    Console.Write($"Timezone (ENTER = padrão {timezonePadrao}): ");
                    string tzHoje = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(tzHoje))
                        tzHoje = timezonePadrao;

                    agenda.ListarPorData(DateTime.Now, tzHoje);
                    break;

                case "3":
                    Console.Write("Data (dd/MM/yyyy): ");
                    DateTime data = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                    Console.Write($"Timezone (ENTER = padrão {timezonePadrao}): ");
                    string tz = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(tz))
                        tz = timezonePadrao;

                    agenda.ListarPorData(data, tz);
                    break;

                case "0":
                    return;
            }
        }
    }

    static void AdicionarCompromisso(Agenda agenda)
    {
        Console.Write("Descrição: ");
        string descricao = Console.ReadLine();

        Console.Write("Data e hora (dd/MM/yyyy HH:mm): ");
        DateTime dataLocal = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

        // No caso do teste final, foi feito em um linux, entao se utilizou America/Sao_Paulo
        Console.Write("Timezone (ex: E. South America Standard Time): ");
        string timezoneId = Console.ReadLine();

        agenda.Adicionar(descricao, dataLocal, timezoneId);

        Console.WriteLine("Compromisso adicionado!");
    }
}