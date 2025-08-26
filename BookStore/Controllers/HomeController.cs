using BookStore.Models;
using BookStore.Services;
using BookStore.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Controllers
{
    // [Route("Home")] // Domain routing
    // [Route("[controller]/[action]") // Routing by controller and ctor name
    public class HomeController : Controller
    {
        List<Book> _book;
        IRepository<Book> _bookRepo;
        IRepository<Carousel> _CarouselRepo;
        IRepository<Order> _OrdersRepo;
        public HomeController()
        {
            _book = new List<Book>();
            _bookRepo = new MockBooksRepository();
            _CarouselRepo = new MockCarouselRepository();
            _OrdersRepo = new MockOrdersRepository();
        }

        // The home page

        //[Route("Index")] // Custom domain routing
        //[Route("[action]")] // ctor name routing
        public IActionResult Index()
        {
            HomeIndexViewModel model = new HomeIndexViewModel()
            {
                Books = _bookRepo.GetAll(),
                Carousels = _CarouselRepo.GetAll(),
            };
            return View(model);
        }

        [HttpGet]
        public IActionResult AddBook()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            if (ModelState.IsValid)
            {
                Book item = new Book()
                {
                    Id = _bookRepo.GetAll().Max(m => m.Id),
                    Title = book.Title,
                    Description = book.Description,
                    Author = book.Author,
                    PublishDate = book.PublishDate,
                    Price = book.Price,
                    image = book.image
                };
                _bookRepo.Add(item);
                return RedirectToAction("Index");
            }
            else
            {
                return View();
            }
        }

        // The about page
        public IActionResult About()
        {
            return View();
        }

        // The contact us page
        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            Book book = _bookRepo.Get(id);
            return View(book);
        }

        [HttpGet]
        public IActionResult Order(int? id)
        {
            if (id != null && id >= 0)
            {
                OrderViewModel model = new OrderViewModel()
                {
                    BookToOrder = _bookRepo.Get((int)id),
                    OrderDetails = new Order()
                    {
                        BookId = (int)id,
                    }
                };
                return View(model);
            }
            return View();
        }

        [HttpPost]
        public IActionResult Order(int id, Order orderDetails)
        {
            if (ModelState.IsValid)
            {
                if (_bookRepo.GetAll().Count(x => x.Id == id) >= 1)
                {
                    orderDetails.BookId = id;
                    _OrdersRepo.Add(orderDetails);
                    return RedirectToAction("ThankYou");
                }
                else
                {
                    return View();
                }
            }
            else
            {
                return View(new OrderViewModel()
                {
                    OrderDetails = orderDetails,
                    BookToOrder = _bookRepo.Get(id)
                });
            }
        }

        public IActionResult ThankYou()
        {
            return View();
        }

        //public IActionResult OrdersList()
        //{
        //    var orders = _OrdersRepo.GetAll();
        //    if(orders == null || !orders.Any())
        //    {
        //        ViewBag.Message = "No orders found.";
        //    }
        //    Console.WriteLine(orders.Count());
        //    return View(orders);
        //    //return View(_OrdersRepo.GetAll());
        //}
        public IActionResult Test()
        {
            ViewBag.BookName = "New name for the book";
            return View(new Book()
            {
                Id = 5,
                Title = "Look forward",
                Author = "John Doe",
                Description = "Never look back"
            });
        }
    }
}
