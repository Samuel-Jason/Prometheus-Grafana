using System.Text.Json.Serialization;

namespace BackendERP.Models
{
    public class DolarApiResponse
    {
        [JsonPropertyName("USDBRL")]
        public Moeda Dolar { get; set; }
        public class Moeda
        {
            [JsonPropertyName("code")]
            public string Codigo { get; set; }

            [JsonPropertyName("codein")]
            public string CodigoDestino { get; set; }

            [JsonPropertyName("name")]
            public string Nome { get; set; }

            [JsonPropertyName("high")]
            public string Maxima { get; set; }

            [JsonPropertyName("low")]
            public string Minima { get; set; }

            [JsonPropertyName("varBid")]
            public string Variacao { get; set; }

            [JsonPropertyName("pctChange")]
            public string PorcentagemVariacao { get; set; }

            [JsonPropertyName("bid")]
            public string Compra { get; set; }

            [JsonPropertyName("ask")]
            public string Venda { get; set; }

            [JsonPropertyName("timestamp")]
            public string Timestamp { get; set; }

            [JsonPropertyName("create_date")]
            public string DataCriacao { get; set; }
        }
    }
}
