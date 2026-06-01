using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace LibraryApp
{
    public class LibraryManager
    {
        private readonly string _connectionString;

        public LibraryManager()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["LibraryDatabase"].ConnectionString;
        }

        public async Task<List<Book>> GetAllBooks()
        {
            List<Book> books = new List<Book>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    SqlCommand cmd = new SqlCommand("SELECT Id, Title, Author, [Year] FROM Books", conn);
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Book b = new Book();
                            b.Id = reader.GetInt32(0);
                            b.Title = reader.GetString(1);
                            b.Author = reader.GetString(2);
                            b.Year = reader.GetInt32(3);

                            books.Add(b);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Не удалось загрузить список книг. Проверьте подключение к базе данных.", ex);
            }

            return books;
        }

        public async Task AddBook(Book book)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    string sql = "INSERT INTO Books (Title, Author, [Year]) VALUES (@Title, @Author, @Year)";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 200).Value = book.Title;
                    cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 200).Value = book.Author;
                    cmd.Parameters.Add("@Year", SqlDbType.Int).Value = book.Year;

                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Не удалось добавить книгу. Проверьте подключение к базе данных.", ex);
            }
        }

        public async Task DeleteBook(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    string sql = "DELETE FROM Books WHERE Id = @Id";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Не удалось удалить книгу. Проверьте подключение к базе данных.", ex);
            }
        }

        public async Task<List<Book>> SearchByTitle(string part)
        {
            List<Book> result = new List<Book>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    string sql = "SELECT Id, Title, Author, [Year] FROM Books WHERE LOWER(Title) LIKE @Part";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.Add("@Part", SqlDbType.NVarChar, 200).Value = "%" + part.ToLower() + "%";

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Book b = new Book();
                            b.Id = reader.GetInt32(0);
                            b.Title = reader.GetString(1);
                            b.Author = reader.GetString(2);
                            b.Year = reader.GetInt32(3);

                            result.Add(b);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Не удалось выполнить поиск по названию. Проверьте подключение к базе данных.", ex);
            }

            return result;
        }

        public async Task<List<Book>> SearchByAuthor(string part)
        {
            List<Book> result = new List<Book>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    await conn.OpenAsync();

                    string sql = "SELECT Id, Title, Author, [Year] FROM Books WHERE LOWER(Author) LIKE @Part";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.Add("@Part", SqlDbType.NVarChar, 200).Value = "%" + part.ToLower() + "%";

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Book b = new Book();
                            b.Id = reader.GetInt32(0);
                            b.Title = reader.GetString(1);
                            b.Author = reader.GetString(2);
                            b.Year = reader.GetInt32(3);

                            result.Add(b);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException("Не удалось выполнить поиск по автору. Проверьте подключение к базе данных.", ex);
            }

            return result;
        }
    }
}
