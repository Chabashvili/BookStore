using BookStore.Models;

namespace BookStore.Services
{
    public class MockBooksRepository : IRepository<Book>
    {
        List<Book> _books;
        public MockBooksRepository()
        {
            _books = new List<Book>()
            {
                new Book()
                {
                   Id = 0,
                   Title = "C# Fundamentals",
                   Description = "Beginner friendly introduction to C# programming.",
                   Author = "Mark Johnson",
                   PublishDate = "January, 2018",
                   Price = 25.00,
                   image = "image0"
                },
                new Book()
                {
                   Id = 1,
                   Title = "Entity Framework Core Guide",
                   Description = "Master database access with EF Core.",
                   Author = "James Lee",
                   PublishDate = "November, 2021",
                   Price = 40.00,
                   image = "image1"
                },
                new Book()
                {
                   Id = 2,
                   Title = "React for Beginners",
                   Description = "Hands-on guide to building web apps with React.",
                   Author = "Emily Clark",
                   PublishDate = "May, 2021",
                   Price = 29.99,
                   image = "image2"
                },
                new Book()
                {
                   Id = 3,
                   Title = "Learning SQL",
                   Description = "Practical introduction to relational databases and SQL.",
                   Author = "David Brown",
                   PublishDate = "August, 2017",
                   Price = 21.00,
                   image = "image3"
                },
                new Book()
                {
                   Id = 4,
                   Title = "Python Crash Course",
                   Description = "A hands-on, project-based introduction to programming in Python.",
                   Author = "Eric Matthews",
                   PublishDate = "December, 2019",
                   Price = 32.00,
                   image = "image4"
                },
                new Book()
                {
                   Id = 5,
                   Title = "Learning Angular",
                   Description = "Build dynamic and modern web apps with Angular.",
                   Author = "Alicia Gomez",
                   PublishDate = "April, 2020",
                   Price = 35.00,
                   image = "image5"
                }
            };
        }
        public bool Add(Book item)
        {
            try
            {
                Book book = item;
                book.Id = _books.Max(x => x.Id) + 1;
                _books.Add(item);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool Delete(Book item)
        {
            throw new NotImplementedException();
        }

        public bool Edit(Book item)
        {
            throw new NotImplementedException();
        }

        public Book Get(int id)
        {
            return _books.FirstOrDefault(x => x.Id == id);
        }

        public IEnumerable<Book> GetAll()
        {
            return _books.ToList();
        }
    }
}
