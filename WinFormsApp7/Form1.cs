using System.ComponentModel;

namespace WinFormsApp7
{
    public partial class Form1 : Form
    {
        private readonly BindingList<Book> books = new BindingList<Book>();
        private int editIndex = -1; // editIndex = -1 new // >= 0 edit
        public Form1()
        {
            InitializeComponent();
            ConfigGrid();
        }

        private void ConfigGrid()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = books;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string isbn = txtIsbn.Text.Trim();
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            DateTime publishDate = txtPubDate.Value;
            string description = txtDescription.Text.Trim();

            if (editIndex >= 0 && editIndex < books.Count)
            {
                // edit
            }
            else
            {
                // new
                var book = new Book()
                {
                    ISBN = isbn,
                    Title = title,
                    Author = author,
                    PublishDate = publishDate.Date,
                    Description = description
                };
                books.Add(book);
            }

        }
    }
    public class Book
    {
        public string ISBN { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public DateTime PublishDate = DateTime.Now;
        public string Description = string.Empty;
    }
}
