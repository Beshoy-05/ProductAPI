using CompanyProductsApi.Models;

namespace CompanyProductsApi
{
    public partial class Form1 : Form
    {
        HttpClient httpClient = new HttpClient();
        public Form1()
        {
            InitializeComponent();
            httpClient.BaseAddress = new Uri("http://localhost:8099/");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            ShowAll_Click(sender, e);
        }


        private void Add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(price.Text))
            {
                MessageBox.Show("Please fill all fields before adding.");
                return;
            }

            Products newProduct = new Products
            {
                Name = name.Text,
                Price = decimal.Parse(price.Text)
            };

            HttpResponseMessage response2 = httpClient.PostAsJsonAsync("api/Product", newProduct).Result;

            if (response2.IsSuccessStatusCode)
            {
                MessageBox.Show("Product added successfully.");
                Form1_Load(sender, e);
            }
            else
            {
                MessageBox.Show("Error adding product: " + response2.ReasonPhrase);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(id.Text))
            {
                MessageBox.Show("Please enter a valid ID to delete.");
                return;
            }

            int productId = int.Parse(id.Text);
            HttpResponseMessage response3 = httpClient.DeleteAsync($"api/Product/{productId}").Result;

            if (response3.IsSuccessStatusCode)
            {
                MessageBox.Show("Product deleted successfully.");
                Form1_Load(sender, e);
            }
            else
            {
                MessageBox.Show("Error deleting product: " + response3.ReasonPhrase);
            }
        }

        private async void Update_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(id.Text, out int productId))
            {
                MessageBox.Show("Please enter a valid numeric ID.");
                return;
            }

            if (!decimal.TryParse(price.Text, out decimal productPrice))
            {
                MessageBox.Show("Please enter a valid numeric price.");
                return;
            }

            Products updatedProduct = new Products
            {
                Id = productId,
                Name = name.Text,
                Price = productPrice
            };

            HttpResponseMessage response = await httpClient.PutAsJsonAsync("api/Product", updatedProduct);

            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Product updated successfully.");
                Form1_Load(sender, e);
            }
            else
            {
                string error = await response.Content.ReadAsStringAsync();
                MessageBox.Show("Error updating product: " + error);
            }
        }

        private void ShowAll_Click(object sender, EventArgs e)
        {
            try
            {
                HttpResponseMessage response = httpClient.GetAsync("api/Product").Result;

                if (response.IsSuccessStatusCode)
                {
                    var products = response.Content.ReadAsAsync<List<Products>>().Result;

                    if (products != null && products.Any())
                    {
                        dataGridView1.DataSource = products;
                    }
                    else
                    {
                        dataGridView1.DataSource = null;

                    }
                }
                else
                {
                    dataGridView1.DataSource = null;
                    MessageBox.Show("Error retrieving products: " + response.ReasonPhrase);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }

        }

        private void ShowByID_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(id.Text))
            {
                MessageBox.Show("Please enter a product ID.");
                return;
            }

            int productId = int.Parse(id.Text);
            HttpResponseMessage response5 = httpClient.GetAsync($"api/Product/{productId}").Result;

            if (response5.IsSuccessStatusCode)
            {
                Products product = response5.Content.ReadAsAsync<Products>().Result;
                if (product != null)
                    dataGridView1.DataSource = new List<Products> { product };
                else
                    MessageBox.Show($"Product with ID {productId} not found.");
            }
            else
            {
                MessageBox.Show("Error retrieving product: " + response5.ReasonPhrase);
            }
        }

        private void DeleteAll_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete ALL products?",
                "Confirm Delete All",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No)
                return;

            HttpResponseMessage response6 = httpClient.DeleteAsync("api/Product").Result;

            if (response6.IsSuccessStatusCode)
            {
                dataGridView1.DataSource = null;
                MessageBox.Show("All products deleted successfully.");
            }
            else
            {
                MessageBox.Show("Error deleting all products: " + response6.ReasonPhrase);
            }
        }
    }
}
