using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
 * {
  "cep": "45910-000",
  "logradouro": "",
  "complemento": "",
  "unidade": "",
  "bairro": "",
  "localidade": "Alcobaça",
  "uf": "BA",
  "estado": "Bahia",
  "regiao": "Nordeste",
  "ibge": "2900801",
  "gia": "",
  "ddd": "73",
  "siafi": "3315"
}
 * 
 * 
 */
namespace CadClientesComCEP
{
    public class BuscaCepCorreios
    {
        private readonly HttpClient _httpClient;

        public BuscaCepCorreios()
        {
            _httpClient = new HttpClient();
        }

        public async Task<Endereco> BuscarCep(string cep)
        {
            try
            {
                // Construir a URL da API
                string url = $"https://viacep.com.br/ws/{cep}/json/";

                // Solicitar dados da API
                HttpResponseMessage resposta = await _httpClient.GetAsync(url);

                // Verificar se a requisição foi bem-sucedida
                resposta.EnsureSuccessStatusCode();

                // Converter a resposta para JSON
                string json = await resposta.Content.ReadAsStringAsync();

                // Parsear o JSON para um objeto
                var resultado = Newtonsoft.Json.JsonConvert.DeserializeObject<Endereco>(json);

                return new Endereco { Cep = resultado?.Cep, Logradouro = resultado?.Logradouro, Bairro = resultado?.Bairro, Localidade = resultado?.Localidade, Estado = resultado?.Estado, DDD = resultado?.DDD  };

            }
            catch (HttpRequestException ex)
            {
                // Tratar erros de requisição HTTP
                Console.Error.WriteLine($"Erro na requisição: {ex.Message}");
            }
            catch (Newtonsoft.Json.JsonException ex)
            {
                // Tratar erros ao parsear o JSON
                Console.Error.WriteLine($"Erro ao parsear JSON: {ex.Message}");
            }
            return null;
        }
    }

}
