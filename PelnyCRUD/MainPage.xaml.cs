using SQLite;

namespace PelnyCRUD
{
    public partial class MainPage : ContentPage
    {
        NotatkaDatabase baza = new NotatkaDatabase();
        List<Notatka> wszystkieNotatki = new List<Notatka>();
        Notatka edytowanaNotatka=new Notatka();

        public MainPage()
        {
            InitializeComponent();
            aktualizacjaCollectionView();
        }

        public static class Constants
        {
            public const string DatabaseFilename = "MojaAplikacja2.db3";

            public const SQLite.SQLiteOpenFlags Flags =
                SQLite.SQLiteOpenFlags.ReadWrite |
                SQLite.SQLiteOpenFlags.Create |
                SQLite.SQLiteOpenFlags.SharedCache;

            public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
        }

        public class Notatka
        {
            [PrimaryKey, AutoIncrement]
            public int Id { get; set; }
            public string Tytul { get; set; }
            public string Tresc { get; set; }
            public DateTime DataUtworzenia { get; set; }
        }

        public class NotatkaDatabase
        {
            SQLiteAsyncConnection database;

            async Task Init()
            {
                if (database is not null) return;

                database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
                await database.CreateTableAsync<Notatka>();
            }
            public async Task<List<Notatka>> PobierzWszystkieAsync()
            {
                await Init();
                return await database.Table<Notatka>().ToListAsync();
            }
            public async Task<int> ZapiszNotatkeAsync(Notatka notatka)
            {
                await Init();
                if (notatka.Id != 0)
                {
                    return await database.UpdateAsync(notatka);
                }
                else
                {
                    return await database.InsertAsync(notatka);
                }
            }
            public async Task<int> UsunNotatkeAsync(Notatka notatka)
            {
                await Init();
                return await database.DeleteAsync(notatka);
            }
        }

        public async void aktualizacjaCollectionView()
        {
            /***********************
            nazwa funkcji: aktualizacjaCollectionView
            opis funkcji: aktualizuje notatki które są w NotatkiCollectionView
            parametry: brak
            zwracany typ i opis: brak
            autor: E.P.
            ************************/


            wszystkieNotatki = await baza.PobierzWszystkieAsync();
            NotatkiCollectionView.ItemsSource = wszystkieNotatki;
        }

        private async void DodajButton_Clicked(object sender, EventArgs e)
        {
            /***********************
            nazwa funkcji: DodajButton_Clicked
            opis funkcji: dodaje nowe notatki do bazy i czyści pola tekstowe
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ************************/

             Notatka nowaNotatka = new Notatka
             {
                 Tytul = TytulEntry.Text,
                 Tresc = TrescEditor.Text,
                 DataUtworzenia = DateTime.Now
            };
            
            await baza.ZapiszNotatkeAsync(nowaNotatka);
            aktualizacjaCollectionView();

            TytulEntry.Text = "";
            TrescEditor.Text = "";
        }
        private async void EdytujButton_Clicked(object sender, EventArgs e)
        {
            /***********************
            nazwa funkcji: EdytujButton_Clicked
            opis funkcji: edytuje notatki do bazy i czyści pola tekstowe
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ************************/

            edytowanaNotatka.Tresc = TrescEditor.Text;
            edytowanaNotatka.Tytul = TytulEntry.Text;
            await baza.ZapiszNotatkeAsync(edytowanaNotatka);
            aktualizacjaCollectionView();

            DodajEdytujButton.Text = "Dodaj notatkę";
            TytulEntry.Text = "";
            TrescEditor.Text = "";
            edytowanaNotatka = new Notatka();
            DodajEdytujButton.Clicked -= EdytujButton_Clicked;
            DodajEdytujButton.Clicked += DodajButton_Clicked;
        }

        private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e) 
        {
            /***********************
            nazwa funkcji: TapGestureRecognizer_Tapped
            opis funkcji: wyświetla alert z możliwościami usunięcia lub edytowania klikniętej notatki
            parametry: sender, e
            zwracany typ i opis: brak
            autor: E.P.
            ************************/

            var alert = await DisplayActionSheet("", "Anuluj", null, "Edytuj", "Usuń");
            if (alert == "Edytuj")
            {
                var element = (VerticalStackLayout)sender;
                var automationId = element.AutomationId;
                int id = int.Parse(automationId);

                for (int i = 0; i < wszystkieNotatki.Count; i++)
                {
                    if (id == wszystkieNotatki[i].Id)
                    {
                        edytowanaNotatka = wszystkieNotatki[i];
                    }
                }
                
                DodajEdytujButton.Text = "Zapisz zmiany";
                TytulEntry.Text = edytowanaNotatka.Tytul;
                TrescEditor.Text = edytowanaNotatka.Tresc;
                DodajEdytujButton.Clicked -= DodajButton_Clicked;
                DodajEdytujButton.Clicked += EdytujButton_Clicked;
            }
            else if(alert == "Usuń")
            {
                var potwierdzenie = await DisplayActionSheet("Czy na pewno chcesz usunąć?", "Anuluj", "Usuń");
                if ( potwierdzenie=="Usuń")
                {
                    var element = (VerticalStackLayout)sender;
                    var automationId = element.AutomationId;
                    int id = int.Parse(automationId);
                    Notatka notatka = new Notatka();
                    for (int i = 0; i < wszystkieNotatki.Count; i++)
                    {
                        if (id == wszystkieNotatki[i].Id)
                        {
                            notatka = wszystkieNotatki[i];
                        }
                    }

                    if (edytowanaNotatka.Id == notatka.Id)
                    {
                        DodajEdytujButton.Text = "Dodaj notatkę";
                        TytulEntry.Text = "";
                        TrescEditor.Text = "";
                        edytowanaNotatka = new Notatka();
                        DodajEdytujButton.Clicked -= EdytujButton_Clicked;
                        DodajEdytujButton.Clicked += DodajButton_Clicked;
                    }

                    await baza.UsunNotatkeAsync(notatka);
                    aktualizacjaCollectionView();

                } 
            }
        }
    }

}
