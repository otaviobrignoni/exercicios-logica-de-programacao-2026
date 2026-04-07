namespace Exercicios.ConsoleApp;
public static class Exercicios
{
    // 1. Crie um programa para calcular o volume de uma caixa retangular
    public static void Exercicio01()
    {
        RectangularBox box = new();
        WriteTitle("Volume de uma caixa retangular");

        box.Length = GetDecimal("Comprimento: ");
        box.Width = GetDecimal("Largura: ");
        box.Height = GetDecimal("Altura: ");

        WriteTitle("Volume de uma caixa retangular");
        Console.WriteLine($"Volume = {box.GetVolume():F2} m³");
        ReturnToMenu();
    }
    // 2. Crie um programa para converter a temperatura de graus Fahrenheit para graus Celsius
    public static void Exercicio02()
    {
        Temperature temp = new() { Type = TemperatureType.Fahrenheit };
        WriteTitle("Converter temperatura (F°→C°)");

        temp.Value = GetDecimal("Temperatura em Fahrenheit: ");
        temp.Convert(TemperatureType.Celsius);

        WriteTitle("Converter temperatura (F°→C°)");
        Console.WriteLine($"Temperatura em Celsius = {temp.Value:F2} °F");
        ReturnToMenu();
    }
    // 3. Crie um programa para calcular o volume de um Cilindro
    public static void Exercicio03()
    {
        Cylinder cyl = new();
        WriteTitle("Volume de um cilindro");

        cyl.Radius = GetDecimal("Raio: ");
        cyl.Height = GetDecimal("Altura: ");

        WriteTitle("Volume de um cilindro");
        Console.WriteLine($"Volume = {cyl.GetVolume():F2} m³");
        ReturnToMenu();
    }

    // 4. Crie um programa que calcule o consumo de combustível por quilômetro percorrido em uma viagem.
    // O programa deve solicitar ao usuário:
    // ● A quilometragem inicial do veículo no início da viagem.
    // ● A quilometragem final ao término da viagem.
    // ● A quantidade de combustível consumida durante a viagem (em litros).
    public static void Exercicio04()
    {
        while (true)
        {
            RouteStats route = new();
            WriteTitle("Consumo de combustível (km/L)");

            route.Start = GetDecimal("Quilometragem inicial: ");
            route.End = GetDecimal("Quilometragem final: ");
            route.ConsumedFuel = GetDecimal("Combustível consumido (L): ");

            if (route.End < route.Start)
            {
                ShowValidationMessage("A quilometragem final não pode ser menor que a inicial.");
                continue;
            }

            if (route.ConsumedFuel <= 0)
            {
                ShowValidationMessage("O combustível consumido deve ser maior que zero.");
                continue;
            }

            WriteTitle("Consumo de combustível (km/L)");
            Console.WriteLine($"Distância percorrida = {route.Length():F2} km");
            Console.WriteLine($"Consumo = {route.FuelConsumption():F2} km/L");
            ReturnToMenu();
            return;
        }
    }
    // 5. Crie um programa para calcular o volume de uma esfera
    public static void Exercicio05()
    {
        Sphere sphere = new();
        WriteTitle("Volume de uma esfera");

        sphere.Radius = GetDecimal("Raio: ");

        WriteTitle("Volume de uma esfera");
        Console.WriteLine($"Volume = {sphere.GetVolume():F2} m³");
        ReturnToMenu();
    }
    // 6. Crie um programa para converter a temperatura da escala Celsius para a escala Fahrenheit
    public static void Exercicio06()
    {
        Temperature temp = new() { Type = TemperatureType.Celsius };
        WriteTitle("Converter temperatura (C°→F°)");

        temp.Value = GetDecimal("Temperatura em Celsius: ");
        temp.Convert(TemperatureType.Fahrenheit);

        WriteTitle("Converter temperatura (C°→F°)");
        Console.WriteLine($"Temperatura em Fahrenheit = {temp.Value:F2} °F");
        ReturnToMenu();
    }

    // 7. Crie um programa para calcular o salário total de um vendedor.
    // Deverá ser informado o salário base e o total de vendas.
    // A comissão é calculada com um percentual (informado pelo usuário) sobre o total de vendas.
    public static void Exercicio07()
    {
        while (true)
        {
            Employee employee = new();
            WriteTitle("Salário com comissão de vendas");

            employee.BaseSalary = GetDecimal("Salário base: ");
            employee.Sales = GetDecimal("Total de vendas: ");
            employee.CommissionPercentage = GetDecimal("Percentual de comissão (%): ");

            if (employee.BaseSalary < 0 || employee.Sales < 0 || employee.CommissionPercentage < 0)
            {
                ShowValidationMessage("Os valores não podem ser negativos.");
                continue;
            }

            WriteTitle("Salário com comissão de vendas");
            Console.WriteLine($"Comissão = {employee.Commission():C2}");
            Console.WriteLine($"Salário total = {employee.Salary():C2}");
            ReturnToMenu();
            return;
        }
    }
    // 8. Crie um programa para calcular o volume de uma lata de óleo
    public static void Exercicio08()
    {
        Cylinder oilCan = new();
        WriteTitle("Volume de uma lata de óleo");

        oilCan.Radius = GetDecimal("Raio: ");
        oilCan.Height = GetDecimal("Altura: ");

        WriteTitle("Volume de uma lata de óleo");
        Console.WriteLine($"Volume = {oilCan.GetVolume():F2} m³");
        ReturnToMenu();
    }
    // 9. Crie um programa para calcular a média harmônica das notas de um aluno
    public static void Exercicio09()
    {
        while (true)
        {
            WriteTitle("Calcular média harmônica");
            Student student = new();

            while (true)
            {
                decimal score = GetDecimal("Digite uma nota: ");
                Test t = new()
                {
                    Score = score
                };
                student.AddTest(t);
                if (!Continue("Deseja adicionar outra nota? (ENTER para sim, ESC para não)")) break;
            }
            if (student.Tests.Any(t => t.Score <= 0))
            {
                ShowValidationMessage("Nenhuma nota pode ser zero na média harmônica.");
                continue;
            }


            WriteTitle("Calcular média harmônica");
            Console.WriteLine($"Média harmônica = {student.HarmonicAverage():F2}");
            ReturnToMenu();
            return;
        }
    }

    // 10. Crie um programa para calcular a média ponderada de duas provas realizadas por um aluno
    public static void Exercicio10()
    {
        while (true)
        {
            WriteTitle("Calcular média ponderada");
            Student student = new();

            while (true)
            {
                decimal score = GetDecimal("Digite uma nota: ");
                decimal weight = GetDecimal("Digite o peso da nota: ");
                Test t = new()
                {
                    Score = score,
                    Weight = weight
                };
                student.AddTest(t);
                if (!Continue("Deseja adicionar outra prova? (ENTER para sim, ESC para não)")) break;
            }

            if (student.Tests.Any(t => t.Weight == 0))
            {
                ShowValidationMessage("Os pesos não podem ser zero.");
                continue;
            }

            WriteTitle("Calcular média ponderada");
            Console.WriteLine($"Média ponderada = {student.WeightedAverage():F2}");
            ReturnToMenu();
            return;
        }
    }

    private static void WriteTitle(string title)
    {
        int width = title.Length + 2;

        Console.Clear();
        Console.WriteLine("┌" + new string('─', width) + "┐");
        Console.WriteLine("│ " + title + " │");
        Console.WriteLine("└" + new string('─', width) + "┘");
        Console.WriteLine();
    }
    private static decimal GetDecimal(string text)
    {
        while (true)
        {
            Console.Write(text);
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, out decimal value))
                return value;

            Console.WriteLine("Valor inválido. Tente novamente.");
        }
    }
    private static void ShowValidationMessage(string message)
    {
        Console.WriteLine();
        Console.WriteLine(message);
        Console.WriteLine("Pressione qualquer tecla para tentar novamente...");
        Console.ReadKey(true);
        Console.Clear();
    }

    private static void ReturnToMenu()
    {
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para voltar...");
        Console.ReadKey(true);
    }
    public static bool Continue(string msg)
    {
        Console.WriteLine(msg);

        while (true)
        {
            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.Enter:
                    return true;

                case ConsoleKey.Escape:
                    Console.CursorVisible = true;
                    return false;
            }
        }
    }
}