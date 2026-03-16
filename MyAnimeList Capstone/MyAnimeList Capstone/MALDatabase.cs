using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace MyAnimeList_Capstone
{
    public partial class MALDatabase : Form
    {
        // Instantiate HttpClient once per app (static)
        private static readonly HttpClient client = new HttpClient();

        public MALDatabase()
        {
            InitializeComponent();
            // Start the API call when the form loads
            this.Load += MALDatabase_Load;
        }

        private async void MALDatabase_Load(object? sender, EventArgs e)
        {
            try
            {
                // Step 1: Call the API and get the data
                Repository? anime = await CallApiAsync();

                // Step 2: Check if data was returned
                if (anime is null)
                {
                    MessageBox.Show("No data returned from API.", "API Result");
                    return;
                }

                // Step 3: Add the data to the ListView
                AddAnimeToListView(anime);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "API error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddAnimeToListView(Repository anime)
        {
            // Step 4: Create a new ListViewItem with the title as the first column
            ListViewItem item = new ListViewItem(anime.Title);

            // Step 5: Add subitems for each additional column (in order)
            item.SubItems.Add(anime.StartDate.ToShortDateString());  // Start Date
            item.SubItems.Add(anime.EndDate.ToShortDateString());    // End Date
            item.SubItems.Add(anime.Rating);                          // Genre (using Rating here - see note)
            item.SubItems.Add(anime.Mean.ToString("F2"));             // Rating (mean score)

            // Step 6: Add the item to the ListView
            listView1.Items.Add(item);
        }

        private static async Task<Repository?> CallApiAsync()
        {
            // Only set base address once (HttpClient reuses this)
            if (client.BaseAddress is null)
            {
                client.BaseAddress = new Uri("https://api.myanimelist.net/v2/");
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var token = Environment.GetEnvironmentVariable("MAL_ACCESS_TOKEN");
                if (!string.IsNullOrWhiteSpace(token))
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }

            // Step 7: Request specific fields from the API
            // The MAL API requires you to specify which fields you want
            string url = "anime/1?fields=id,title,start_date,end_date,mean,rating";
            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            // Step 8: Deserialize JSON to your Repository model
            Repository? anime = JsonConvert.DeserializeObject<Repository>(json);

            return anime;
        }
    }
}