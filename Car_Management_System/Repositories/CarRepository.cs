using Car_Management_System.Data;
using Car_Management_System.Models;

namespace Car_Management_System.Repositories
{
    public class CarRepository : ICarRepository
    {
        private readonly CarDbContext _context;

        public CarRepository(CarDbContext context)
        {
            _context = context;
        }

        private readonly List<Car> cars=new List<Car>();

        public IEnumerable<Car> GetAll()
        {
            return _context.Cars.ToList();
        }

        //public Car? GetById(int id) => cars.FirstOrDefault(c => c.Id == id);
        public Car? GetById(int id)
        {
            return _context.Cars.Find(id);
        }
        //public IEnumerable<Car> GetByYear(int year)
        //{
        //    //foreach (var car in cars)
        //    //{
        //    //    if (car.Year == year)
        //    //    {
        //    //        cars.Add(car); 
        //    //    }
        //    //}
        //    //return cars;
        //   // return cars.Where(c => c.Year == year);
        //}
        public IEnumerable<Car> GetByYear(int year)
        {
            return _context.Cars.Where(c => c.Year == year).ToList();
        }

        //public void Add(Car car)
        //{
        //    //car.Id = cars.Max(c => c.Id) + 1;
        //    foreach (var item in cars)
        //    {
        //        if (car.Id.Equals(item.Id))
        //        {
        //            throw new Exception("Id Already Exists!!");
        //        }
        //    }

        //        cars.Add(car);
        //    }
        public void Add(Car car)
        {
    
            _context.Cars.Add(car);
            _context.SaveChanges();
        }


        //public void Update(int id, Car updatedCar)
        //{
        //    var car = GetById(id);
        //    if (car != null)

        //    { 

        //        car.Brand = updatedCar.Brand;
        //        car.Model = updatedCar.Model;
        //        car.Year= updatedCar.Year;
        //        car.Price = updatedCar.Price;

        //    }
        //}
        public void Update(Car updatedCar)
        {
            var existingCar = _context.Cars.Find(updatedCar.Id);
            if (existingCar != null)
            {
                existingCar.Brand = updatedCar.Brand;
                existingCar.Model = updatedCar.Model;
                existingCar.Year = updatedCar.Year;
                existingCar.Price = updatedCar.Price;

               // _context.Cars.Update(updatedCar);
                _context.SaveChanges();
            }
        }

        //public void Delete(int id)
        //{ 
        //    var car=GetById(id);
        //    if (car != null)
        //    { 
        //        cars.Remove(car);
        //    }
        //}
        public void Delete(int id)
        {
            var car = _context.Cars.Find(id);
            if (car != null)
            {
                _context.Cars.Remove(car);
                _context.SaveChanges();
            }
        }


    }
}
