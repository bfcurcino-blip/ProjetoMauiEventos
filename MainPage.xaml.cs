using MauiAppEventos.Models;

namespace MauiAppEventos
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object? sender, EventArgs e)
        {
            try
            {
                Evento evento = new Evento
                {
                    NomeEvento = txt_nome.Text,
                    DataInicio = dt_inicio.Date.Value,
                    DataTermino = dt_termino.Date.Value,
                    NumeroParticipantes = Convert.ToInt32(txt_participantes.Text),
                    LocalEvento = txt_local.Text,
                    CustoPorParticipante = Convert.ToDouble(txt_custo.Text)
                };

                await DisplayAlert(
                    "Evento Cadastrado",
                    $"Evento: {evento.NomeEvento}\n" +
                    $"Local: {evento.LocalEvento}\n" +
                    $"Duração: {evento.Duracao} dias\n" +
                    $"Custo Total: R$ {evento.CustoTotal}",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", ex.Message, "OK");
            }
        }
    }
}