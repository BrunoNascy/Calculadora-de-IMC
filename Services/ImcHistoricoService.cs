namespace CalculadoraIMC.Services;

public class ImcHistoricoService
{
    private readonly string _caminhoArquivo;

    public ImcHistoricoService()
    {
        _caminhoArquivo = "historico-imc.txt";
    }

    public double CalcularImc(double peso, double altura)
    {
        return peso / (altura * altura);
    }

    public string ObterClassificacao(double imc)
    {
        if (imc < 18.5)
            return "Abaixo do peso";
        else if (imc < 25)
            return "Peso normal";
        else if (imc < 30)
            return "Sobrepeso";
        else if (imc < 35)
            return "Obesidade Grau I";
        else if (imc < 40)
            return "Obesidade Grau II";
        else
            return "Obesidade Grau III";
    }

    public void SalvarRegistro(double peso, double altura, double imc, string classificacao)
    {
        var linha = $"{DateTime.Now:dd/MM/yyyy HH:mm:ss}|{peso:F2}|{altura:F2}|{imc:F2}|{classificacao}";
        File.AppendAllText(_caminhoArquivo, linha + Environment.NewLine);
    }
    public List<RegistroImc> CarregarHistorico()
    {
        var registros = new List<RegistroImc>();

        if (!File.Exists(_caminhoArquivo))
            return registros;

        var linhas = File.ReadAllLines(_caminhoArquivo);

        foreach (var linha in linhas)
        {
            if (string.IsNullOrWhiteSpace(linha))
                continue;

            var partes = linha.Split('|');
            if (partes.Length == 5)
            {
                registros.Add(new RegistroImc
                {
                    Data = partes[0],
                    Peso = double.Parse(partes[1]),
                    Altura = double.Parse(partes[2]),
                    Imc = double.Parse(partes[3]),
                    Classificacao = partes[4]
                });
            }
        }

        registros.Reverse();
        return registros;
    }
}

public class RegistroImc
{
    public string Data { get; set; } = string.Empty;
    public double Peso { get; set; }
    public double Altura { get; set; }
    public double Imc { get; set; }
    public string Classificacao { get; set; } = string.Empty;
}
