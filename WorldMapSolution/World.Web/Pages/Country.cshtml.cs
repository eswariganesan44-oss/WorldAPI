


using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using World.Web.DTO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace World.Web.Pages
{
    public class CountryModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CountryModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public List<CountryDto> countries { get; set; } = new List<CountryDto>();

        // Use Task instead of void
        public async Task OnGetAsync()
        {

            //var httpClient = _httpClientFactory.CreateClient("WorldAPI");
            //var response = await httpClient.GetAsync("api/Country");

            //if (response.IsSuccessStatusCode)
            //{
            //    countries = response.StatusCode == System.Net.HttpStatusCode.NoContent
            //        ? new List<CountryDto>()
            //        : await response.Content.ReadFromJsonAsync<List<CountryDto>>();
            //}
            //else
            //{
            //    countries = new List<CountryDto>();
            //    Console.WriteLine("API returned error: " + response.StatusCode);
            //}


            var httpClient = _httpClientFactory.CreateClient("WorldAPI");
            var response = await httpClient.GetAsync("api/Country");

            if (response.IsSuccessStatusCode)
            {
                countries  = response.StatusCode == System.Net.HttpStatusCode.NoContent
                    ? new List<CountryDto>()
                    : await response.Content.ReadFromJsonAsync<List<CountryDto>>();
            }
            else
            {
                countries = new List<CountryDto>();
                Console.WriteLine("API returned error: " + response.StatusCode);
            }


        }

    }
}
