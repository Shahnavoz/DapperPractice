public interface IEntity
{
    int Id { get; set; }
}


public interface IRestourant<T> where T : IEntity
{
    void Add(T item);
    List<T> GetAll();
    void UpdateItemsById(T item);
    void DeleteItem(int id);
    T? GetByID(int id);
}