using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryApp
{
    public partial class Form1 : Form
    {
        private readonly LibraryManager _libraryManager;

        public Form1()
        {
            InitializeComponent();
            _libraryManager = new LibraryManager();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                List<Book> books = await _libraryManager.GetAllBooks();
                dataGrid.DataSource = null;
                dataGrid.DataSource = books;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string yearText = txtYear.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Введите название книги");
                return;
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Введите автора книги");
                return;
            }

            int year;
            if (!int.TryParse(yearText, out year) || year < 0 || year > DateTime.Now.Year)
            {
                MessageBox.Show("Год издания должен быть целым числом от 0 до текущего года");
                return;
            }

            Book b = new Book();
            b.Title = title;
            b.Author = author;
            b.Year = year;

            try
            {
                await _libraryManager.AddBook(b);
                await LoadData();

                txtTitle.Clear();
                txtAuthor.Clear();
                txtYear.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGrid.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Вы действительно хотите удалить?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    return;
                }

                Book selected = (Book)dataGrid.SelectedRows[0].DataBoundItem;

                try
                {
                    await _libraryManager.DeleteBook(selected.Id);
                    await LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для удаления");
            }
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    await LoadData();
                    return;
                }

                if (cmbSearchType.SelectedIndex == 0)
                {
                    dataGrid.DataSource = await _libraryManager.SearchByTitle(searchTerm);
                }
                else
                {
                    dataGrid.DataSource = await _libraryManager.SearchByAuthor(searchTerm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
