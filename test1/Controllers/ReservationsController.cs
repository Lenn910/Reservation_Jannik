using Microsoft.AspNetCore.Mvc;
using test1.Data;
using test1.Models;

namespace test1.Controllers
{
    public class ReservationsController : Controller
    {

        private readonly ApplicationDbContext _context;

        public ReservationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var allReservations = _context.Reservations.ToList();
            return View(allReservations);
        }

        public IActionResult Create()   // Zeigt eine View an
            
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Reservation reservation)
        {

            _context.Reservations.Add(reservation);
            _context.SaveChanges();
            // Safe reservation 

            return RedirectToAction("Index");   
        }
        

        public IActionResult Edit(int id)
        {
            var reservation = _context.Reservations.Find(id);

            return View(reservation);
        }
        [HttpPost]
        public IActionResult Edit(Reservation reservation)
        {
            _context.Reservations.Update(reservation);
            _context.SaveChanges();

            return RedirectToAction("Index"); 
        }

        public IActionResult Delete(int id)
        {
            var reservation = _context.Reservations.Find(id);

            _context.Reservations.Remove(reservation);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
