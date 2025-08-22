using Car_Management_System.Models;
namespace Car_Management_System.Repositories
{
    public interface ICarRepository
    {

        IEnumerable<Car> GetAll();

        Car? GetById(int id);
        IEnumerable<Car> GetByYear(int year);
        void Add(Car car);
        void Update(Car car);
        void Delete(int id);

    }
}
