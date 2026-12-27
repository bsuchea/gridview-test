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

        private void clear()
        {
            txtIsbn.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtPubDate.Value = DateTime.Now.Date;
            txtDescription.Clear();
            txtIsbn.Focus();
            editIndex = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string isbn = txtIsbn.Text.Trim();
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            DateTime publishDate = txtPubDate.Value;
            string description = txtDescription.Text.Trim();

            bool duplicateIsbn = books.Where((b, idx)
                => idx != editIndex 
                && string.Equals(b.ISBN, isbn, 
                StringComparison.OrdinalIgnoreCase)
            ).Any();

            if (duplicateIsbn)
            {
                MessageBox.Show(
                    "Duplicated ISBN",
                    "This ISBN book already exsist",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (editIndex >= 0 && editIndex < books.Count)
            {
                // edit
                Book selected = books[editIndex];
                selected.ISBN = isbn;
                selected.Title = title;
                selected.Author = author;
                selected.PublishDate = publishDate.Date;
                selected.Description = description;
                books.ResetItem(editIndex);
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            clear();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            editIndex = e.RowIndex;
            Book book = books[editIndex];
            txtIsbn.Text = book.ISBN.ToString();
            txtTitle.Text = book.Title.ToString();
            txtAuthor.Text = book.Author.ToString();
            txtPubDate.Value = book.PublishDate.Date;
            txtDescription.Text = book.Description.ToString();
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
