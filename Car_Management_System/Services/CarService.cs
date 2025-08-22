using Car_Management_System.Repositories;
using Car_Management_System.Models;

namespace Car_Management_System.Services
{
    public class CarService
    {
        private readonly ICarRepository carRepository;

        public CarService(ICarRepository carRepository)
        {
            this.carRepository= carRepository;
        }

        public IEnumerable<Car> GetAllCars() => carRepository.GetAll();

        public Car? GetCarById(int id) => carRepository.GetById(id);

        public void AddCar(Car car) => carRepository.Add(car);

        public void UpdateCar(int id, Car car) => carRepository.Update(car);

        public void DeleteCar(int id) => carRepository.Delete(id);

        public IEnumerable<Car> GetCarByYear(int year) => carRepository.GetByYear(year);
    }
}
