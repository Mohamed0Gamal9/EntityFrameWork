using EntityFrameWork.Contexts;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ITIDatabase context = new ITIDatabase();
            context.Database.Migrate();
        }
    }
}
