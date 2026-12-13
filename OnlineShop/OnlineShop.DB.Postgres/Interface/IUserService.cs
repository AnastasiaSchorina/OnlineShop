namespace OnlineShop.DB.Postgres.Interface
{
    public interface IUserService
    {
        void ClearUserId();
        string GetUserId();
        void SetUserId(string userId);

    }

}
