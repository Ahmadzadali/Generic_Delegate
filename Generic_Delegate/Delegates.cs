namespace Generic_Delegate
{
    public delegate T GetByIdDelegate<T>(int id);
    public delegate void DeleteDelegate<T>(int id);
    public delegate List<T> SearchDelegate<T>(Predicate<T> predicate);
    public delegate List<T> GetAllDelegate<T>();
}
