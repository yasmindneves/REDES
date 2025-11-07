using System;
using System.Net.Http;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace APODApp
{
    // Classe que representa os campos relevantes da resposta APOD
    public class ApodResponse
    {
        public string Date { get; set; }
        public string Title { get; set; }
        public string Explanation { get; set; }
        public string Url { get; set; }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            // 1. Solicitar data ao usuário (permitir vazio para data atual)
            Console.Write("Digite uma data no formato AAAA-MM-DD: ");
            string dateInput = Console.ReadLine();
            if (dateInput == null) dateInput = "";
            dateInput = dateInput.Trim();

            // 2. Montar URL da API APOD com chave de API e data (se fornecida)
            string apiKey = "22HfNcFMgYoXpugJd7iKfhkFIZH1CrbUQImoWv2E";  // Chave de API personalizada
            string url = $"https://api.nasa.gov/planetary/apod?api_key={apiKey}";
            if (!string.IsNullOrEmpty(dateInput))
            {
                url += $"&date={dateInput}";
            }

            // Fazer requisição GET à API
            using HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            string json = await response.Content.ReadAsStringAsync();

            // 3. Desserializar JSON na classe ApodResponse e exibir dados
            JsonSerializerOptions options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            ApodResponse apodData = JsonSerializer.Deserialize<ApodResponse>(json, options);

            Console.WriteLine();  // linha em branco para separar o input da saída
            Console.WriteLine($"Data: {apodData.Date}");
            Console.WriteLine($"Título: {apodData.Title}");
            // Pegar primeiros 250 caracteres da explicação
            string explanationSnippet = apodData.Explanation;
            if (explanationSnippet.Length > 250)
            {
                explanationSnippet = explanationSnippet.Substring(0, 250);
            }
            Console.WriteLine($"Explicação: {explanationSnippet}");
            Console.WriteLine($"Link da imagem: {apodData.Url}");

            // 4. Salvar JSON completo em arquivo local
            File.WriteAllText("apod_result.json", json);
        }
    }
}
