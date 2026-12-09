using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PIM_IV_Trabalho
{
    internal class Configlocal
    {
        
        private static readonly HttpClient _httpClient = new HttpClient();


        public static void AlterarEstilo(Form form, Color corDeFundo, Color corFonte)
        {
            // Mudar a cor de fundo do formulário
            form.BackColor = corDeFundo;

            // Percorrer todos os controles no formulário
            foreach (Control controle in form.Controls)
            {
                // Se for um Label, altere a cor da fonte
                if (controle is Label label)
                {
                    label.ForeColor = corFonte;
                }
            }
        }





        enum ThemeLight
        { back_Color = 0xF0F0F0,
          font_Color = 0x000000

        }

        enum ThemeBlack
        {
            back_Color = 0x000000,
            font_Color = 0xF0F0F0

        }

        public async Task<string> EnviarDadosPagamentoAsync(object paymentData)
        {

            try
            {

                var json = JsonSerializer.Serialize(paymentData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("https://jsonplaceholder.typicode.com/posts", content);


                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();

                }

                throw new HttpRequestException("Erro ao processar o pagamento.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao enviar dados do pagamento: {ex.Message}");
            }
        }

        

    }
}
