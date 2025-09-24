using BackendERP.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Prometheus;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace BackendERP.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private static readonly Counter DolarRequestsTotal = Metrics
            .CreateCounter("dolar_requests_total", "Número total de requisições para a cotação do dólar");
        
        private static readonly Histogram DolarRequestDuration = Metrics
            .CreateHistogram("dolar_request_duration_seconds", "Tempo de resposta das requisições do dólar");

        [HttpGet]
        public ActionResult<string> Index()
        {
            return Ok("API Running");
        }

        [HttpGet("cotacao")]
        public async Task<ActionResult> Cotacao()
        {
            DolarRequestsTotal.Inc();
            using (DolarRequestDuration.NewTimer())
            {
                var url = "https://economia.awesomeapi.com.br/json/last/USD-BRL";
                DolarApiResponse cotacaoObjeto = null;
                string erro = null;

                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "PostmanRuntime/7.37.3");
                    httpClient.DefaultRequestHeaders.Add("Accept", "*/*");

                    try
                    {
                        var response = await httpClient.GetAsync(url);
                        response.EnsureSuccessStatusCode();

                        var jsonString = await response.Content.ReadAsStringAsync();
                        cotacaoObjeto = JsonSerializer.Deserialize<DolarApiResponse>(jsonString);
                    }
                    catch (Exception ex)
                    {
                        erro = $"Erro ao buscar cotação: {ex.Message}";
                    }
                }

                if (erro != null)
                    return BadRequest(erro);

                return Ok(cotacaoObjeto.Dolar);
            }
        }

        [HttpPost]
        public ActionResult<string> Create([FromBody] IFormCollection collection)
        {
            try
            {
                return Ok("Created successfully");
            }
            catch
            {
                return BadRequest("Error creating resource");
            }
        }

        [HttpPut("{id}")]
        public ActionResult<string> Edit(int id, [FromBody] IFormCollection collection)
        {
            try
            {
                return Ok($"Updated resource {id}");
            }
            catch
            {
                return BadRequest($"Error updating resource {id}");
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<string> Delete(int id)
        {
            try
            {
                return Ok($"Deleted resource {id}");
            }
            catch
            {
                return BadRequest($"Error deleting resource {id}");
            }
        }
    }
}
