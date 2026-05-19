namespace BlazorApp1.Services
{
    public interface IService<T>
    {

        List<T> GetAll();
        T GetByID(int id);


    }
}
